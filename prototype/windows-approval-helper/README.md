# Windows native approval notification helper

This is the Windows App SDK helper behind `dsh-notify-hao`'s approval notifications.

The full cause-and-effect record of the 2026-12-19 consecutive-approval missed-banner bug — including the real timeline, wrong turn, root cause, cancel-protocol fix, and verification logs — is in [the incident record](INCIDENT-2026-12-19.md) (Chinese). Read it before changing the native slot or cancellation protocol.

## Runtime protocol

The Host starts it as:

```text
DshNotifyNativePrototype.exe --show
```

and writes one JSON object as the first line of stdin, then keeps stdin open:

```json
{ "title": "…", "body": "…", "timeoutSeconds": 60 }
```

The helper registers `AppNotificationManager`, shows a Windows app notification with:

- 「拒绝」 → `decision=rejected`
- 「允许一次」 → `decision=allowed-once`

Both buttons carry a white transparent 16×16 PNG icon: `dsh-reject.png` (✕) and `dsh-allow.png` (✓). Windows switches the entire action row to icon-above-label buttons as soon as any button has an icon, so the helper only applies icons when both PNGs exist and otherwise falls back to text-only buttons. On builds that support button styles, 「拒绝」 uses `AppNotificationButtonStyle.Critical` (red) and 「允许一次」 uses `AppNotificationButtonStyle.Success` (green), guarded by `IsButtonStyleSupported()`. Both PNGs are copied to the build output next to `dsh-icon.ico` and ship inside `native/win-x64`.

It prints `RESULT allowed-once` or `RESULT rejected` to stdout when a button is clicked. With a positive `timeoutSeconds`, it waits that long and then removes the notification by tag/group (`dsh-approval` / `dsh-notify-hao`) and prints `RESULT expired`; `0` means it never closes the notification itself. Other notification clicks (the body) are ignored. The helper calls `MuteAudio()` so the plugin's own alert remains the only sound.

The Host can write a line `cancel` to stdin when the approval has been answered in the DSH UI. The helper then removes its tag/group notification, prints `RESULT cancelled` and exits before the timeout, releasing the single native slot for a later approval. This avoids a stale helper causing a 409 and a full-screen-suppressed Web Notification fallback.

The helper queries `SHQueryUserNotificationState` before building the notification. State 5 (`QUNS_ACCEPTS_NOTIFICATIONS`) selects `Reminder` (the banner stays on screen until handled or removed); any other state or a failed query selects `Urgent` where supported so the banner can still appear in full-screen (Windows may move it to the notification centre after about 10 seconds). It also calls `MuteAudio()`. The notification is removed by tag/group when `timeoutSeconds` expires.

Measured on the Bilibili desktop client: a genuinely full-screen window keeps the state at 2 for the whole session; state 5 appeared only when leaving full-screen. Do not try to test the full-screen path by waiting for state 5.

Each run appends diagnostic lines (`START`, `TIMEOUT`, `REGISTERED`, `SETTING`, `FOCUS`, `STATE`, `SCENARIO`, `EXISTING before-show/after-show`, `SHOWN`, `ACTIVATION`, `CANCEL`, `RESULT`) to `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log`. The title and body are not logged. The file rotates to `.old` at 512 KB. `FOCUS` is a best-effort undocumented WNF Focus Assist read (`0` means off).

In a full-screen app, Windows 11 shows the `Urgent` notification first as a privacy view: a 「新的重要通知」 row with a 「查看通知」 button, not the body or compact button row. Clicking it reveals the complete approval notification. This is Windows behaviour, not missing action buttons in the helper.

The helper registers a custom unpackaged-app display name and icon with `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)`. `dsh-icon.ico` is copied to the build output; if it is missing or registration fails, the helper falls back to `Register()`.

The Host owns the `dsh-notify-hao` side: `lib/index.js` starts the helper on `POST /notify-hao/native-approval` and exposes `GET ?id=` for polling; `lib/client.js` turns the result into `PendingApproval.answer(...)`. When a native-attempted approval leaves the pending list (including an answer given in the DSH UI), the Client posts `{ cancel: true, requestKey }` and the Host writes `cancel` to the helper. A missing helper, a non-Windows host, or another genuinely concurrent native approval falls back to the ordinary browser `Notification`.

## Build

```powershell
dotnet build .\prototype\windows-approval-helper\DshNotifyNativePrototype.csproj -c Release
```

The project references only `Microsoft.WindowsAppSDK.Foundation` 2.7.2, because `AppNotificationManager` lives there. The full `Microsoft.WindowsAppSDK` meta-package pulled in unused WinUI, AI/ML, Search, and Widgets payloads (about 232 MiB instead of 124 MiB). The Release build output is copied as a whole to the repository's `native/win-x64` directory and listed in `package.json`'s `files`; the Host resolves it there. Rebuild and replace that whole directory when the helper changes — the exe alone is not enough.

## Prototype history

The first proof of concept was verified against Windows: a toast with both buttons appeared and each button produced its expected `decision` argument. The helper now reads dynamic title/body from stdin and is connected to DSH's Host/Client flow.

Verified end to end in the test profile: a new approval started one helper, clicking the native notification button resolved the pending approval in DSH (`allowed-once`), and the helper exited. State selection was checked both ways: state 5 chose Reminder, and a temporary full-screen window produced state 2, which chose Urgent. A plain Reminder trial failed the full-screen check. The packaged helper was also extracted from the actual `.tgz` and run from `package/native/win-x64` in both states.

## Packaging notes

- The self-contained `Microsoft.WindowsAppSDK.Foundation` 2.7.2 build is 266 files, 129,653,123 bytes (about 124 MiB) uncompressed; `pnpm pack` produces a 52,380,592-byte (about 49.95 MiB) `.tgz` (under npm's ~100 MB publish limit). The largest shipped file is 23.73 MiB, under GitHub's 100 MiB per-file limit.
- The full build output is in `native/win-x64` in the repository. `package.json`'s `files` list includes `native/win-x64`, so the npm tarball contains all 266 helper files (verified with a tarball listing and by running the extracted helper).
- The helper is unpackaged and calls `AppNotificationManager.Default.Register("DeepSeek Harness", iconUri)` (with a `Register()` fallback); Windows handles the COM notification activation for it.
- The notification display name is `DeepSeek Harness` with the DSH icon (`dsh-icon.ico`, extracted from the installed DSH executable); it no longer shows `DshNotifyNativePrototype`.
