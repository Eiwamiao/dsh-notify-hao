# Windows native approval notification prototype

This is a throwaway proof of concept for sending an approval through a Windows App SDK app notification and receiving the button result.

## What it proves

- An unpackaged .NET console helper can call `AppNotificationManager.Default.Register()` and show a native Windows app notification.
- `AppNotificationBuilder` can add two buttons: 「拒绝」 and 「允许一次」.
- Windows activates the running helper when a button is clicked and passes back `decision=rejected` or `decision=allowed-once`.
- The helper records the activation as JSON at `%LOCALAPPDATA%\DshNotifyNativePrototype\activation.json`.

Verified on 2026-12-19:

- Clicking 「允许一次」 produced `decision=allowed-once`.
- Clicking 「拒绝」 produced `decision=rejected`.
- The toast contains the expected button arguments:
  `<action content='拒绝' arguments='decision=rejected'/>`
  `<action content='允许一次' arguments='decision=allowed-once'/>`

## Run

```powershell
dotnet build .\prototype\windows-approval-helper\DshNotifyNativePrototype.csproj -c Release
.\prototype\windows-approval-helper\bin\Release\net10.0-windows10.0.19041.0\win-x64\DshNotifyNativePrototype.exe
```

The helper registers, shows the test notification, waits for a button click, writes the activation JSON, then unregisters and exits.

## Prototype-only details

- It uses Windows App SDK 2.7.2 and a self-contained build.
- It sets the notification scenario to `Urgent` because Windows can otherwise hide the banner while a full-screen application is active. The shipping plugin should not bypass Do Not Disturb by default.
- The activation argument contains only the clicked button's argument (`decision=...`); the root launch arguments are not included in the click event.
- The self-contained build is about 232 MB. Shipping this needs trimming or a different deployment approach.
- This does **not** yet touch the DSH Host/Client, read a real approval request, or call `PendingApproval.answer(...)`.
