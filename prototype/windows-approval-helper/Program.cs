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
}

internal static class Program
{
    private const string NotificationTag = "dsh-approval";
    private const string NotificationGroup = "dsh-notify-hao";
    private const string DisplayName = "DeepSeek Harness";
    private const int QUNS_ACCEPTS_NOTIFICATIONS = 5;
    private const uint MONITOR_DEFAULTTONEAREST = 2;
    private static readonly ManualResetEventSlim Activated = new(false);
    private static string? decision;

    [DllImport("shell32.dll")]
    private static extern int SHQueryUserNotificationState(out int state);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr window, out WinRect rect);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetMonitorInfoW(IntPtr monitor, ref MonitorInfo info);

    [StructLayout(LayoutKind.Sequential)]
    private struct WinRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public int Size;
        public WinRect Monitor;
        public WinRect Work;
        public uint Flags;
    }

    [STAThread]
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (!args.Contains("--show", StringComparer.Ordinal))
        {
            Console.Error.WriteLine("usage: DshNotifyNativePrototype --show (JSON notification payload on stdin)");
            return 64;
        }

        NotificationPayload payload;
        try
        {
            using var reader = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
            payload = JsonSerializer.Deserialize<NotificationPayload>(
                reader.ReadToEnd(),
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

        AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
        var iconPath = Path.Combine(AppContext.BaseDirectory, "dsh-icon.ico");
        try
        {
            if (File.Exists(iconPath))
            {
                AppNotificationManager.Default.Register(DisplayName, new Uri(iconPath));
                Console.WriteLine("REGISTERED " + DisplayName);
            }
            else
            {
                AppNotificationManager.Default.Register();
                Console.Error.WriteLine("dsh-icon.ico is missing; registered default notification identity");
            }
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("custom notification identity failed: " + error.Message);
            AppNotificationManager.Default.Register();
        }

        var builder = new AppNotificationBuilder()
            .AddText(title)
            .AddText(payload.Body)
            .AddButton(new AppNotificationButton("拒绝").AddArgument("decision", "rejected"))
            .AddButton(new AppNotificationButton("允许一次").AddArgument("decision", "allowed-once"))
            .MuteAudio();
        if (UseReminderScenario())
        {
            builder.SetScenario(AppNotificationScenario.Reminder);
            Console.WriteLine("SCENARIO reminder");
        }
        else if (AppNotificationBuilder.IsUrgentScenarioSupported())
        {
            builder.SetScenario(AppNotificationScenario.Urgent);
            Console.WriteLine("SCENARIO urgent");
        }
        else
        {
            builder.SetScenario(AppNotificationScenario.Reminder);
            Console.WriteLine("SCENARIO reminder (Urgent unsupported)");
        }
        var notification = builder.BuildNotification();
        notification.Tag = NotificationTag;
        notification.Group = NotificationGroup;
        AppNotificationManager.Default.Show(notification);
        Console.WriteLine("SHOWN");
        Console.Out.Flush();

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
                AppNotificationManager.Default.Unregister();
                return 1;
            }
            var remaining = await AppNotificationManager.Default.GetAllAsync();
            Console.WriteLine("REMAINING " + remaining.Count((item) => item.Tag == NotificationTag && item.Group == NotificationGroup));
            Console.WriteLine("RESULT expired");
            Console.Out.Flush();
            AppNotificationManager.Default.Unregister();
            return 2;
        }

        Console.WriteLine("RESULT " + decision);
        Console.Out.Flush();
        AppNotificationManager.Default.Unregister();
        return 0;
    }

    private static bool UseReminderScenario()
    {
        try
        {
            var hr = SHQueryUserNotificationState(out var state);
            Console.WriteLine("NOTIFICATION_STATE " + state);
            if (hr != 0) return false;
            var foregroundFullscreen = IsForegroundWindowFullScreen();
            Console.WriteLine("FOREGROUND_FULLSCREEN " + (foregroundFullscreen ? 1 : 0));
            return state == QUNS_ACCEPTS_NOTIFICATIONS && !foregroundFullscreen;
        }
        catch
        {
            return false;
        }
    }

    private static bool IsForegroundWindowFullScreen()
    {
        var window = GetForegroundWindow();
        if (window == IntPtr.Zero) return false;
        if (!GetWindowRect(window, out var rect)) return false;
        var monitor = MonitorFromWindow(window, MONITOR_DEFAULTTONEAREST);
        if (monitor == IntPtr.Zero) return false;
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (!GetMonitorInfoW(monitor, ref info)) return false;
        return rect.Left <= info.Monitor.Left
            && rect.Top <= info.Monitor.Top
            && rect.Right >= info.Monitor.Right
            && rect.Bottom >= info.Monitor.Bottom;
    }

    private static void OnNotificationInvoked(
        AppNotificationManager sender,
        AppNotificationActivatedEventArgs args)
    {
        var value = Extract(args.Argument, "decision");
        if (value is not ("allowed-once" or "rejected"))
        {
            Console.Error.WriteLine("ignored notification activation without a decision: " + args.Argument);
            Console.Error.Flush();
            return;
        }

        decision = value;
        Activated.Set();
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
