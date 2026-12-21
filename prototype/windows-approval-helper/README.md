# Windows native notification helper

This is the Windows App SDK helper behind `dsh-notify-hao`'s native Windows notifications: approval, question preview, and task-completion reply.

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

Optional fields select the other notification types:

- `choices`: an array of option labels (an empty array is valid) — selects the read-only question preview.
- `reply: true` — selects the completion-reply text box.
- `hideControls: true` — used with `choices`; omits the 「返回 DSH 选择答案」 button (clicking the body still opens DSH).
- `removeAfterActivation: true` — after an activation (allow, reject, open, or send), remove this toast from Notification Center before reporting the result.

The helper registers `AppNotificationManager` and shows one of three notification types:

- **Approval** (the default when neither `choices` nor `reply` is set):
  - 「拒绝」 → `decision=rejected`
  - 「允许一次」 → `decision=allowed-once`

  Both buttons carry a white transparent 16×16 PNG icon: `dsh-reject.png` (✕) and `dsh-allow.png` (✓). Windows switches the entire action row to icon-above-label buttons as soon as any button has an icon, so the helper only applies icons when both PNGs exist and otherwise falls back to text-only buttons. On builds that support button styles, 「拒绝」 uses `AppNotificationButtonStyle.Critical` (red) and 「允许一次」 uses `AppNotificationButtonStyle.Success` (green), guarded by `IsButtonStyleSupported()`. Both PNGs are copied to the build output next to `dsh-icon.ico` and ship inside `native/win-x64`.
  It prints `RESULT allowed-once` or `RESULT rejected` to stdout when a button is clicked. With a positive `timeoutSeconds`, it waits that long and then removes the notification by tag/group (`dsh-approval` / `dsh-notify-hao`) and prints `RESULT expired`; `0` means it never closes the notification itself. Approval body clicks are ignored.
- **Question preview** (`choices` is present, including `[]`): shows the supplied labels as numbered inline-image cards (`OptionPreviewImage`, drawn with `System.Drawing.Common`); `HideControls` omits the 「返回 DSH 选择答案」 button. Labels are rendered to at most two lines with an ellipsis (the Client sends at most 20). A Windows toast body is capped at about four lines, so `OptionPreviewImage.FitBodyForToast` manually breaks longer bodies into four lines with an ellipsis, and the image height shrinks with the estimated body line count; when the body exceeds four lines only the top half of the first option card is shown. Clicking the body or the button prints `RESULT opened` and exits; no answer is collected.
- **Completion reply** (`reply: true`): adds a text box (`reply`) and a 「发送」 button (`action=send`, `SetInputId("reply")`). A non-empty reply is trimmed and printed as `RESULT reply <base64 UTF-8 text>`; an empty reply is logged and ignored. Clicking the body prints `RESULT opened`. The Host decodes the text and the Client sends it with the session conversation's `send(reply)` as a new user message.

The Host can write a line `cancel` to stdin for any active notification. A cancel that arrives after a click has already recorded a decision, reply, or open result does not overwrite that result. Otherwise the helper removes its tag/group notification, prints `RESULT cancelled`, and exits before the timeout, releasing the single native slot for a later notification. This avoids a stale helper causing a 409 and a full-screen-suppressed Web Notification fallback.

The helper queries `SHQueryUserNotificationState` before building the notification. State 5 (`QUNS_ACCEPTS_NOTIFICATIONS`) selects `Reminder` (the banner stays on screen until handled or removed); any other state or a failed query selects `Urgent` where supported so the banner can still appear in full-screen (Windows may move it to the notification centre after about 10 seconds). It also calls `MuteAudio()`. The notification is removed by tag/group when `timeoutSeconds` expires.

Measured on the Bilibili desktop client: a genuinely full-screen window keeps the state at 2 for the whole session; state 5 appeared only when leaving full-screen. Do not try to test the full-screen path by waiting for state 5.

Each run appends diagnostic lines (`START`, `TIMEOUT`, `REGISTERED`, `SETTING`, `FOCUS`, `STATE`, `SCENARIO`, `EXISTING before-show/after-show`, `SHOWN`, `ACTIVATION`, `CANCEL`, `RESULT`, plus `PREVIEW`, `PREVIEW_IMAGE`, `REPLY_MODE`, `BODY_ELLIPSIZED`) to `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log`. The title, body, and reply text are not logged. The file rotates to `.old` at 512 KB. `FOCUS` is a best-effort undocumented WNF Focus Assist read (`0` means off).

In a full-screen app, Windows 11 shows the `Urgent` notification first as a privacy view: a 「新的重要通知」 row with a 「查看通知」 button, not the body or compact button row. Clicking it reveals the complete notification. This is Windows behaviour, not missing action buttons in the helper.

The helper registers a custom unpackaged-app display name and icon with `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)`. `dsh-icon.ico` is copied to the build output; if it is missing or registration fails, the helper falls back to `Register()`.

The Host owns the `dsh-notify-hao` side: `lib/index.js` starts the helper on `POST /notify-hao/native-approval` (the route name is kept for compatibility) and exposes `GET ?id=` for polling. The route accepts `choices`, `reply`, `hideControls`, and `removeAfterActivation`; responses include `status`, and the completion reply text when present. The Host serializes ownership of the single helper slot. A pending approval is never replaced. A new question preview or completion reply may replace an old non-approval helper when its priority is not lower: the Host writes `cancel`, waits for the old process to exit and unregister, then starts the new helper. Priority order is approval (3) > question preview (2) > completion reply (1); a waiting approval or a lower-priority new notification gets HTTP 409 and the Client falls back to an ordinary notification. `lib/client.js` turns approval results into `PendingApproval.answer(...)`, opens DSH for question previews, and sends completion replies through `conversation.send(reply)`. When a native-attempted notification leaves the pending list (including the question being answered in the DSH UI), the Client posts `{ cancel: true, requestKey }` and the Host writes `cancel` to the helper. A missing helper, a non-Windows host, an approval holding the slot, or a new notification with lower priority than an old non-approval helper falls back to the ordinary browser `Notification`.

## Build

```powershell
dotnet build .\prototype\windows-approval-helper\DshNotifyNativePrototype.csproj -c Release
```

The project references `Microsoft.WindowsAppSDK.Foundation` 2.7.2, because `AppNotificationManager` lives there, and `System.Drawing.Common` 8.0.0 for the option-preview PNG. The full `Microsoft.WindowsAppSDK` meta-package pulled in unused WinUI, AI/ML, Search, and Widgets payloads (about 232 MiB instead of 124 MiB). The Release build output is copied as a whole to the repository's `native/win-x64` directory and listed in `package.json`'s `files`; the Host resolves it there. Rebuild and replace that whole directory when the helper changes — the exe alone is not enough.

Source files: `Program.cs` (notification modes, activation, cancellation, logging), `OptionPreviewImage.cs` (the question option image, body line estimate, and ellipsis handling), `DshNotifyNativePrototype.csproj`, plus the three image assets.

## Prototype history

The first proof of concept was verified against Windows: a toast with both buttons appeared and each button produced its expected `decision` argument. The helper now reads dynamic title/body from stdin and is connected to DSH's Host/Client flow.

Verified end to end in the test profile: a new approval started one helper, clicking the native notification button resolved the pending approval in DSH (`allowed-once`), and the helper exited. State selection was checked both ways: state 5 chose Reminder, and a temporary full-screen window produced state 2, which chose Urgent. A plain Reminder trial failed the full-screen check. The packaged helper was also extracted from the actual `.tgz` and run from `package/native/win-x64` in both states.

v1.4.0 added the question preview, completion reply, and `opened` result. The option preview image and the helper reply flow were validated end to end in the local test profile. v1.5.0 adds `removeAfterActivation`, the cancel-result guard, and Host-side slot preemption; the native helper binary and the `native/win-x64` output were rebuilt for that release.

## Packaging notes

- The self-contained build is 268 files, 130,432,720 bytes (about 124.4 MiB) uncompressed. (v1.3.1: 266 files, 129,653,123 bytes.) `pnpm pack` produces the 52,742,219-byte tarball (about 50.30 MiB) for v1.5.0; all helper files are in `native/win-x64`.
- The full build output is in `native/win-x64` in the repository. `package.json`'s `files` list includes `native/win-x64`, so the npm tarball contains all 268 helper files (verify with a tarball listing and by running the extracted helper).
- The helper is unpackaged and calls `AppNotificationManager.Default.Register("DeepSeek Harness", iconUri)` (with a `Register()` fallback); Windows handles the COM notification activation for it.
- The notification display name is `DeepSeek Harness` with the DSH icon (`dsh-icon.ico`, extracted from the installed DSH executable); it no longer shows `DshNotifyNativePrototype`.
