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

The notification uses `AppNotificationScenario.Urgent` (where supported) and `MuteAudio()`. Windows may move the banner into the notification centre after about 10 seconds; the notification then stays there until `timeoutSeconds` removes it by tag/group. A Reminder-scenario trial kept the banner on screen for 60 seconds on the desktop but produced no banner during full-screen use, so it was reverted.

The Host owns the `dsh-notify-hao` side: `lib/index.js` starts the helper on `POST /notify-hao/native-approval` and exposes `GET ?id=` for polling; `lib/client.js` turns the result into `PendingApproval.answer(...)`. A missing helper, a non-Windows host, or another native approval already occupying the single slot falls back to the ordinary browser `Notification`.

## Build

```powershell
dotnet build .\prototype\windows-approval-helper\DshNotifyNativePrototype.csproj -c Release
```

The local verification build was copied to the test profile at `native/win-x64` so the Host could run it. A shipped npm package still needs the helper included under that directory (with `package.json` `files` updated); that packaging step is not done yet.

## Prototype history

The first proof of concept was verified against Windows: a toast with both buttons appeared and each button produced its expected `decision` argument. The helper now reads dynamic title/body from stdin and is connected to DSH's Host/Client flow.

Verified end to end in the test profile: a new approval started one helper, clicking the native notification button resolved the pending approval in DSH (`allowed-once`), and the helper exited. The final scenario is `Urgent`, because the Reminder trial failed the full-screen check.

## Packaging notes

- Self-contained Windows App SDK 2.7.2 build output is about 232 MB.
- The helper is unpackaged and calls `AppNotificationManager.Default.Register()`; Windows handles the COM notification activation for it.
- The visible app name in the prototype is `DshNotifyNativePrototype`.
