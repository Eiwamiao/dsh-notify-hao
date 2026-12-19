using System.Text;
using System.Text.Json;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace DshNotifyNativePrototype;

internal sealed class NotificationPayload
{
    public string Title { get; set; } = "";

    public string Body { get; set; } = "";
}

internal static class Program
{
    private static readonly ManualResetEventSlim Activated = new(false);
    private static string? decision;

    [STAThread]
    private static int Main(string[] args)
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
        if (title.Length == 0)
        {
            Console.Error.WriteLine("notification title is empty");
            return 64;
        }

        AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
        AppNotificationManager.Default.Register();

        var builder = new AppNotificationBuilder()
            .AddText(title)
            .AddText(payload.Body)
            .AddButton(new AppNotificationButton("拒绝").AddArgument("decision", "rejected"))
            .AddButton(new AppNotificationButton("允许一次").AddArgument("decision", "allowed-once"));
        if (AppNotificationBuilder.IsUrgentScenarioSupported())
        {
            builder.SetScenario(AppNotificationScenario.Urgent);
        }

        AppNotificationManager.Default.Show(builder.BuildNotification());
        Console.WriteLine("SHOWN");
        Console.Out.Flush();

        if (!Activated.Wait(TimeSpan.FromMinutes(5)))
        {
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
