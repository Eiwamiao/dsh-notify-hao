using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace DshNotifyNativePrototype;

internal static class Program
{
    private static readonly string ResultDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DshNotifyNativePrototype");
    private static readonly string ActivationPath = Path.Combine(ResultDirectory, "activation.json");
    private static readonly ManualResetEventSlim Activated = new(false);

    [STAThread]
    private static int Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Directory.CreateDirectory(ResultDirectory);
        var testId = "approval-" + DateTimeOffset.Now.ToUnixTimeMilliseconds();

        AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
        AppNotificationManager.Default.Register();
        Console.WriteLine("REGISTERED");
        Console.WriteLine("SETTING " + AppNotificationManager.Default.Setting);

        var builder = new AppNotificationBuilder()
            .AddArgument("action", "approval")
            .AddArgument("testId", testId)
            .AddText("申请一个权限")
            .AddText("允许本次操作使用 danger-full-access 权限：读取当前工作区外的目录信息（原型测试）")
            .AddButton(new AppNotificationButton("拒绝").AddArgument("decision", "rejected"))
            .AddButton(new AppNotificationButton("允许一次").AddArgument("decision", "allowed-once"));
        Console.WriteLine("URGENT-SUPPORTED " + AppNotificationBuilder.IsUrgentScenarioSupported());
        if (AppNotificationBuilder.IsUrgentScenarioSupported())
        {
            builder.SetScenario(AppNotificationScenario.Urgent);
        }
        var notification = builder.BuildNotification();
        Console.WriteLine("PAYLOAD " + notification.Payload);

        AppNotificationManager.Default.Show(notification);
        Console.WriteLine("SHOWN " + testId);
        Console.Out.Flush();

        if (!Activated.Wait(TimeSpan.FromMinutes(5)))
        {
            Console.WriteLine("TIMEOUT waiting for a notification button");
            AppNotificationManager.Default.Unregister();
            return 2;
        }

        AppNotificationManager.Default.Unregister();
        return 0;
    }

    private static void OnNotificationInvoked(
        AppNotificationManager sender,
        AppNotificationActivatedEventArgs args)
    {
        var decision = Extract(args.Argument, "decision");
        var record = new
        {
            ReceivedAt = DateTimeOffset.Now.ToString("O"),
            Argument = args.Argument,
            Action = Extract(args.Argument, "action"),
            TestId = Extract(args.Argument, "testId"),
            Decision = decision,
        };

        Directory.CreateDirectory(ResultDirectory);
        File.WriteAllText(
            ActivationPath,
            JsonSerializer.Serialize(record, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            }));
        Console.WriteLine("ACTIVATED " + args.Argument);
        Console.WriteLine("DECISION " + decision);
        Console.Out.Flush();

        if (decision is "allowed-once" or "rejected")
        {
            Activated.Set();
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
