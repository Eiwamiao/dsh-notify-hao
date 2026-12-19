# Windows native approval notification helper

This is the Windows App SDK helper behind `dsh-notify-hao`'s approval notifications.

## Runtime protocol

The Host starts it as:

```text
DshNotifyNativePrototype.exe --show
```

and writes one JSON object to stdin:

```json
{ "title": "…", "body": "…", "timeoutSeconds": 60 }
```

The helper registers `AppNotificationManager`, shows a Windows app notification with:

- 「拒绝」 → `decision=rejected`
- 「允许一次」 → `decision=allowed-once`

It prints `RESULT allowed-once` or `RESULT rejected` to stdout when a button is clicked. With a positive `timeoutSeconds`, it waits that long and then removes the notification by tag/group (`dsh-approval` / `dsh-notify-hao`) and prints `RESULT expired`; `0` means it never closes the notification itself. Other notification clicks (the body) are ignored. The helper calls `MuteAudio()` so the plugin's own alert remains the only sound.

The helper queries `SHQueryUserNotificationState` and checks whether the foreground window covers its whole monitor before building the notification. Only state 5 (`QUNS_ACCEPTS_NOTIFICATIONS`) with a non-full-screen foreground window selects `Reminder` (the banner stays on screen until handled or removed); any other state, a full-screen foreground window, or a failed query selects `Urgent` where supported so the banner can still appear in full-screen (Windows may move it to the notification centre after about 10 seconds). This also covers browser video full-screen when SHQuery still reports 5. It also calls `MuteAudio()`. The notification is removed by tag/group when `timeoutSeconds` expires.

In a full-screen app, Windows 11 shows the `Urgent` notification first as a privacy view: a 「新的重要通知」 row with a 「查看通知」 button, not the body or compact button row. Clicking it reveals the complete approval notification. This is Windows behaviour, not missing action buttons in the helper.

The helper registers a custom unpackaged-app display name and icon with `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)`. `dsh-icon.ico` is copied to the build output; if it is missing or registration fails, the helper falls back to `Register()`.

The Host owns the `dsh-notify-hao` side: `lib/index.js` starts the helper on `POST /notify-hao/native-approval` and exposes `GET ?id=` for polling; `lib/client.js` turns the result into `PendingApproval.answer(...)`. A missing helper, a non-Windows host, or another native approval already occupying the single slot falls back to the ordinary browser `Notification`.

## Build

```powershell
dotnet build .\prototype\windows-approval-helper\DshNotifyNativePrototype.csproj -c Release
```

The local verification build was copied to the test profile at `native/win-x64` so the Host could run it. A shipped npm package still needs the helper included under that directory (with `package.json` `files` updated); that packaging step is not done yet.

## Prototype history

The first proof of concept was verified against Windows: a toast with both buttons appeared and each button produced its expected `decision` argument. The helper now reads dynamic title/body from stdin and is connected to DSH's Host/Client flow.

Verified end to end in the test profile: a new approval started one helper, clicking the native notification button resolved the pending approval in DSH (`allowed-once`), and the helper exited. State selection was checked both ways: state 5 chose Reminder, and a temporary full-screen window produced state 2, which chose Urgent. A plain Reminder trial failed the full-screen check.

## Packaging notes

- Self-contained Windows App SDK 2.7.2 build output is about 232 MB.
- The helper is unpackaged and calls `AppNotificationManager.Default.Register("DeepSeek Harness", iconUri)` (with a `Register()` fallback); Windows handles the COM notification activation for it.
- The notification display name is `DeepSeek Harness` with the DSH icon (`dsh-icon.ico`, extracted from the installed DSH executable); it no longer shows `DshNotifyNativePrototype`.
