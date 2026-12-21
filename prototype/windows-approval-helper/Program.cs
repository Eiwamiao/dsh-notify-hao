using System.Text;
using System.Text.Json;
using System.Runtime.InteropServices;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace DshNotifyNativePrototype;

internal sealed class NotificationPayload
{
    public string Title { get; set; } = "";

    public string Body { get; set; } = "";

    public int TimeoutSeconds { get; set; } = 60;

    // A non-null array selects the question-preview notification. Empty means
    // the question has no options; the array itself still selects preview mode.
    public string[]? Choices { get; set; }

    // Completion notifications: show a text box and send it as a new conversation message.
    public bool Reply { get; set; }

    // Per-type simplification: hide the question's return button (the body click still opens DSH).
    public bool HideControls { get; set; }

    // Opt-in: remove the toast from Notification Center after an activation.
    public bool RemoveAfterActivation { get; set; }
}

internal static class Program
{
    private const string NotificationTag = "dsh-approval";
    private const string NotificationGroup = "dsh-notify-hao";
    private const string DisplayName = "DeepSeek Harness";
    private const int QUNS_ACCEPTS_NOTIFICATIONS = 5;
    private static readonly ManualResetEventSlim Activated = new(false);
    private static readonly object LogLock = new();
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "dsh-notify-hao",
        "native-approval.log");
    private static string? decision;
    private static bool questionPreviewMode;
    private static bool opened;
    private static bool replyMode;
    private static string? replyText;

    [DllImport("shell32.dll")]
    private static extern int SHQueryUserNotificationState(out int state);

    [DllImport("ntdll.dll")]
    private static extern int NtQueryWnfStateData(
        ref ulong stateName,
        IntPtr typeId,
        IntPtr explicitScope,
        out uint changeStamp,
        byte[] buffer,
        ref uint bufferSize);

    [STAThread]
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (!args.Contains("--show", StringComparer.Ordinal))
        {
            Console.Error.WriteLine("usage: DshNotifyNativePrototype --show (JSON notification payload on stdin)");
            return 64;
        }

        Log("START");

        var reader = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
        NotificationPayload payload;
        try
        {
            payload = JsonSerializer.Deserialize<NotificationPayload>(
                reader.ReadLine() ?? "",
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new NotificationPayload();
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("invalid notification payload: " + error.Message);
            return 65;
        }

        var title = payload.Title.Trim();
        if (title.Length == 0 || payload.TimeoutSeconds < 0)
        {
            Console.Error.WriteLine("notification title is empty or timeout is negative");
            return 64;
        }
        Log("TIMEOUT " + payload.TimeoutSeconds);

        var choices = payload.Choices ?? Array.Empty<string>();
        if (choices.Length > 50 || choices.Any((choice) =>
                string.IsNullOrWhiteSpace(choice) || choice.Length > 200))
        {
            Console.Error.WriteLine("notification choices must be at most fifty non-empty labels");
            return 64;
        }
        questionPreviewMode = payload.Choices != null;
        if (questionPreviewMode) Log("PREVIEW " + choices.Length);
        replyMode = payload.Reply;
        if (replyMode) Log("REPLY_MODE");

        _ = Task.Run(() =>
        {
            try
            {
                while (reader.ReadLine() is { } line)
                {
                    if (line.Trim() != "cancel") continue;
                    Log("CANCEL");
                    // A click may have already recorded a result. Cancelling the
                    // toast afterwards (for example when the page becomes visible)
                    // must not overwrite an answer or a reply that is being returned.
                    if (decision == null && replyText == null && !opened) decision = "cancelled";
                    Activated.Set();
                    break;
                }
            }
            catch
            {
                // The stdin cancel reader is best-effort and must not affect the toast.
            }
        });

        AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
        var iconPath = Path.Combine(AppContext.BaseDirectory, "dsh-icon.ico");
        try
        {
            if (File.Exists(iconPath))
            {
                AppNotificationManager.Default.Register(DisplayName, new Uri(iconPath));
                Console.WriteLine("REGISTERED " + DisplayName);
                Log("REGISTERED custom");
            }
            else
            {
                AppNotificationManager.Default.Register();
                Console.Error.WriteLine("dsh-icon.ico is missing; registered default notification identity");
                Log("REGISTERED default");
            }
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("custom notification identity failed: " + error.Message);
            Log("REGISTERED default after-error");
            AppNotificationManager.Default.Register();
        }
        try
        {
            Log("SETTING " + AppNotificationManager.Default.Setting);
        }
        catch (Exception error)
        {
            Log("SETTING query-exception " + error.Message);
        }
        LogFocusState();

        var shownBody = questionPreviewMode ? OptionPreviewImage.FitBodyForToast(payload.Body) : payload.Body;
        if (!string.Equals(shownBody, payload.Body, StringComparison.Ordinal)) Log("BODY_ELLIPSIZED");
        var builder = new AppNotificationBuilder()
            .AddText(title)
            .AddText(shownBody)
            .MuteAudio();
        if (questionPreviewMode)
        {
            if (choices.Length > 0)
            {
                try
                {
                    var previewPath = OptionPreviewImage.Render(choices, payload.Body, Path.GetDirectoryName(LogPath)!);
                    builder.SetInlineImage(new Uri(previewPath));
                    Log("PREVIEW_IMAGE " + previewPath);
                }
                catch (Exception error)
                {
                    Log("PREVIEW_IMAGE error " + error.Message);
                    Console.Error.WriteLine("could not render question preview image: " + error.Message);
                    var optionLines = string.Join("\n", choices.Select((choice, index) => (index + 1) + ". " + choice.Trim()));
                    builder.AddText(optionLines, new AppNotificationTextProperties().SetMaxLines(3));
                }
            }
            if (!payload.HideControls)
            {
                builder.AddButton(new AppNotificationButton("返回 DSH 选择答案")
                    .AddArgument("action", "open"));
            }
        }
        else if (replyMode)
        {
            builder.AddTextBox("reply", "给 DSH 的会话回复…", "回复");
            builder.AddButton(new AppNotificationButton("发送")
                .AddArgument("action", "send")
                .SetInputId("reply"));
        }
        else
        {
            var rejectButton = new AppNotificationButton("拒绝")
                .AddArgument("decision", "rejected");
            var allowButton = new AppNotificationButton("允许一次")
                .AddArgument("decision", "allowed-once");
            var rejectIconPath = Path.Combine(AppContext.BaseDirectory, "dsh-reject.png");
            var allowIconPath = Path.Combine(AppContext.BaseDirectory, "dsh-allow.png");
            if (File.Exists(rejectIconPath) && File.Exists(allowIconPath))
            {
                // Windows switches the whole action row to icon buttons, so either every button
                // gets an icon or none of them does.
                rejectButton.SetIcon(new Uri(rejectIconPath));
                allowButton.SetIcon(new Uri(allowIconPath));
            }
            else
            {
                Console.Error.WriteLine("button icons are missing; using text-only buttons");
            }
            if (AppNotificationButton.IsButtonStyleSupported())
            {
                rejectButton.SetButtonStyle(AppNotificationButtonStyle.Critical);
                allowButton.SetButtonStyle(AppNotificationButtonStyle.Success);
            }
            builder.AddButton(rejectButton);
            builder.AddButton(allowButton);
        }
        if (UseReminderScenario())
        {
            builder.SetScenario(AppNotificationScenario.Reminder);
            Console.WriteLine("SCENARIO reminder");
            Log("SCENARIO reminder");
        }
        else if (AppNotificationBuilder.IsUrgentScenarioSupported())
        {
            builder.SetScenario(AppNotificationScenario.Urgent);
            Console.WriteLine("SCENARIO urgent");
            Log("SCENARIO urgent");
        }
        else
        {
            builder.SetScenario(AppNotificationScenario.Reminder);
            Console.WriteLine("SCENARIO reminder (Urgent unsupported)");
            Log("SCENARIO reminder (Urgent unsupported)");
        }
        var notification = builder.BuildNotification();
        notification.Tag = NotificationTag;
        notification.Group = NotificationGroup;
        try
        {
            var before = await AppNotificationManager.Default.GetAllAsync();
            Log("EXISTING before-show=" + before.Count((item) => item.Tag == NotificationTag && item.Group == NotificationGroup));
        }
        catch (Exception error)
        {
            Log("EXISTING before-show-exception " + error.Message);
        }
        AppNotificationManager.Default.Show(notification);
        Console.WriteLine("SHOWN");
        Console.Out.Flush();
        Log("SHOWN");
        try
        {
            var after = await AppNotificationManager.Default.GetAllAsync();
            Log("EXISTING after-show=" + after.Count((item) => item.Tag == NotificationTag && item.Group == NotificationGroup));
        }
        catch (Exception error)
        {
            Log("EXISTING after-show-exception " + error.Message);
        }

        var timeout = payload.TimeoutSeconds == 0 ? Timeout.InfiniteTimeSpan : TimeSpan.FromSeconds(payload.TimeoutSeconds);
        if (!await Task.Run(() => Activated.Wait(timeout)))
        {
            try
            {
                await AppNotificationManager.Default.RemoveByTagAndGroupAsync(NotificationTag, NotificationGroup);
            }
            catch (Exception error)
            {
                Console.Error.WriteLine("could not remove expired notification: " + error.Message);
                Log("ERROR remove " + error.Message);
                AppNotificationManager.Default.Unregister();
                return 1;
            }
            var remaining = await AppNotificationManager.Default.GetAllAsync();
            var remainingCount = remaining.Count((item) => item.Tag == NotificationTag && item.Group == NotificationGroup);
            Console.WriteLine("REMAINING " + remainingCount);
            Console.WriteLine("RESULT expired");
            Console.Out.Flush();
            Log("RESULT expired remaining=" + remainingCount);
            AppNotificationManager.Default.Unregister();
            return 2;
        }

        if (payload.RemoveAfterActivation)
        {
            // Clicking a button or the body activates the helper: remove the toast
            // from Notification Center before reporting the result. Unregister alone
            // stops activation events but leaves the already-posted toast behind, so
            // entering the conversation would still show it in Windows' notification
            // history.
            try
            {
                await AppNotificationManager.Default.RemoveByTagAndGroupAsync(NotificationTag, NotificationGroup);
                Log("REMOVED after activation");
            }
            catch (Exception error)
            {
                Console.Error.WriteLine("could not remove activated notification: " + error.Message);
                Log("ERROR remove-activated " + error.Message);
            }
        }


        if (decision == "cancelled")
        {
            try
            {
                await AppNotificationManager.Default.RemoveByTagAndGroupAsync(NotificationTag, NotificationGroup);
            }
            catch (Exception error)
            {
                Console.Error.WriteLine("could not remove cancelled notification: " + error.Message);
                Log("ERROR remove-cancelled " + error.Message);
                AppNotificationManager.Default.Unregister();
                return 1;
            }
            Console.WriteLine("RESULT cancelled");
            Console.Out.Flush();
            Log("RESULT cancelled");
            AppNotificationManager.Default.Unregister();
            return 0;
        }

        if (replyText != null)
        {
            Console.WriteLine("RESULT reply " + Convert.ToBase64String(Encoding.UTF8.GetBytes(replyText)));
            Console.Out.Flush();
            Log("RESULT reply length=" + replyText.Length);
            AppNotificationManager.Default.Unregister();
            return 0;
        }

        if (opened)
        {
            Console.WriteLine("RESULT opened");
            Console.Out.Flush();
            Log("RESULT opened");
            AppNotificationManager.Default.Unregister();
            return 0;
        }

        Console.WriteLine("RESULT " + decision);
        Console.Out.Flush();
        Log("RESULT " + decision);
        AppNotificationManager.Default.Unregister();
        return 0;
    }

    private static bool UseReminderScenario()
    {
        try
        {
            var hr = SHQueryUserNotificationState(out var state);
            Console.WriteLine("NOTIFICATION_STATE " + state);
            Log("STATE " + state + " hr=" + hr);
            if (hr != 0) return false;
            return state == QUNS_ACCEPTS_NOTIFICATIONS;
        }
        catch (Exception error)
        {
            Log("STATE query-exception " + error.Message);
            return false;
        }
    }

    private static void OnNotificationInvoked(
        AppNotificationManager sender,
        AppNotificationActivatedEventArgs args)
    {
        if (questionPreviewMode)
        {
            // Both the body and the 「返回 DSH 选择答案」 button open DSH. No answer
            // is collected or sent from this notification.
            Log("ACTIVATION open");
            opened = true;
            Activated.Set();
            return;
        }

        if (replyMode)
        {
            if (Extract(args.Argument, "action") == "send")
            {
                var text = "";
                if (args.UserInput.TryGetValue("reply", out var inputValue)) text = inputValue;
                if (!string.IsNullOrWhiteSpace(text))
                {
                    Log("ACTIVATION reply length=" + text.Length);
                    replyText = text.Trim();
                    Activated.Set();
                    return;
                }
                Log("ACTIVATION empty-reply");
                return;
            }
            Log("ACTIVATION open");
            opened = true;
            Activated.Set();
            return;
        }

        var value = Extract(args.Argument, "decision");
        if (value is not ("allowed-once" or "rejected"))
        {
            Log("ACTIVATION no-decision");
            Console.Error.WriteLine("ignored notification activation without a decision: " + args.Argument);
            Console.Error.Flush();
            return;
        }

        Log("ACTIVATION decision=" + value);
        decision = value;
        Activated.Set();
    }

    private static void LogFocusState()
    {
        try
        {
            // WNF_SHEL_QUIETHOURS_ACTIVE_PROFILE_CHANGED. Best-effort diagnostic;
            // this is not a documented API and must never affect the notification.
            ulong stateName = 0x0d83063ea3bf1c75UL;
            var buffer = new byte[4];
            uint bufferSize = (uint)buffer.Length;
            var status = NtQueryWnfStateData(
                ref stateName,
                IntPtr.Zero,
                IntPtr.Zero,
                out _,
                buffer,
                ref bufferSize);
            if (status == 0 && bufferSize >= 4)
            {
                Log("FOCUS quietProfile=" + BitConverter.ToInt32(buffer, 0));
            }
            else
            {
                Log("FOCUS unavailable status=0x" + status.ToString("X8"));
            }
        }
        catch (Exception error)
        {
            Log("FOCUS query-exception " + error.Message);
        }
    }

    private static void Log(string message)
    {
        try
        {
            var directory = Path.GetDirectoryName(LogPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            var line = DateTimeOffset.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz")
                + " [" + Environment.ProcessId + "] " + message + Environment.NewLine;
            lock (LogLock)
            {
                if (File.Exists(LogPath) && new FileInfo(LogPath).Length > 512 * 1024)
                {
                    File.Move(LogPath, LogPath + ".old", true);
                }
                File.AppendAllText(LogPath, line, new UTF8Encoding(false));
            }
        }
        catch
        {
            // Diagnostic logging must never interfere with the notification.
        }
    }

    private static string Extract(string? argument, string key)
    {
        if (string.IsNullOrEmpty(argument)) return "";
        foreach (var pair in argument.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=');
            if (separator <= 0) continue;
            var name = Uri.UnescapeDataString(pair[..separator]).Replace('+', ' ');
            if (name != key) continue;
            return Uri.UnescapeDataString(pair[(separator + 1)..]).Replace('+', ' ');
        }
        return "";
    }
}
