# Changelog

[中文](CHANGELOG.zh.md)

## Unreleased (test branch)

- Added a Windows native approval-notification helper: an `approval` request shows a Windows App SDK interactive notification with 「拒绝」/「允许一次」 buttons; a click writes `rejected` or `allowed-once` back through `PendingApproval.answer`, sharing the same pending object as DSH's own approval card.
- If the helper is missing, fails to start, the host is not Windows, or another native approval is already waiting, the Client falls back to the ordinary system notification. Retries for the same approval reuse the already-started helper so they do not show duplicates.
- The default “Popup display time” is now 60 seconds for both away mode and always mode. Native Windows approval notifications pass the current mode's popup time to the helper, which removes the notification by tag/group when it expires (0 means it does not close it itself). The helper uses `SHQueryUserNotificationState` to choose the scenario: Reminder on a normal desktop (the banner stays until handled or removed), Urgent for a full-screen/presentation state (it can appear in full-screen, though Windows may move the banner into the notification centre after about 10 seconds), and Urgent when the query fails. A plain Reminder test stayed for 60 seconds on the desktop but produced only the chime in full-screen, so the scenario is now chosen by state. The helper also appends `START`, `TIMEOUT`, `STATE`, `SCENARIO`, `SHOWN`, `RESULT`, and related diagnostics to `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log` (no title or body) so a missing full-screen banner can be traced to whether the helper ran and which scenario it chose.
- In full-screen mode Windows 11 shows `Urgent` notifications as a privacy view: “New important notification” and “View notification” first, with the body and 「拒绝」/「允许一次」 buttons after clicking through. The helper now registers the display name and icon via `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)` instead of showing `DshNotifyNativePrototype`.
- Fixed the single-native-slot problem after consecutive approvals: if an approval is answered in the DSH UI, the Client now asks the Host to send `cancel` to the old helper, which removes its notification and exits immediately. A later request can use the native notification again instead of being rejected with 409 and falling back to an ordinary Web Notification that is hidden in full-screen mode. See the [incident record](prototype/windows-approval-helper/INCIDENT-2026-12-19.md) (Chinese) for the full timeline and verification logs.
- Not in the npm package yet: the helper was verified from the profile's `native/win-x64`. `package.json`'s version and `files` list are unchanged.

## v1.1.0 - 2026-12-18

- Renamed the package from `dsh-plugin-task-completion-notifications` to `dsh-notify-hao`; its settings namespace, routes, uploaded-sound directory, CSS identifiers, notification tags, and alert channel/leader keys now use `notify-hao` instead of `notify-sounds`. Old settings are not migrated.
- Reset the volume-scale migration marker for the new `notify-hao` namespace so a fresh config keeps the default 60% volume instead of immediately halving it to 30%.
- Renamed the settings entry and page heading from “Sounds” / “Notification sounds” to “Notifications” (Chinese: “通知”).
- The three Preview buttons for approval, question, and completion alerts stay aligned regardless of the selected sound's name length.
- Removed the in-page master switches (“Enable notifications” and “System notifications”): disabling the plugin in DSH is the all-off action, while sounds, popups, title marks, and repeat reminders each keep their own switch.
- Opening a mode's “Enable popup notifications” now requests OS-notification permission and shows the permission status under that row; a denied or unavailable permission only affects popups.
- Legacy `enabled: false` preferences migrate to both modes' sound and popup switches off plus titleFlash and renotify off; `systemNotify: false` migrates to both popup switches off. Until migration succeeds, the legacy value remains a runtime opt-out.
- Enlarged the Notifications page heading and removed the intro paragraph below it.
- Grouped the Notifications settings into four sections — “Only when you are away from the page”, “Popups”, “Sounds”, and “Other” — using DSH's settings-card styling for Popups, Sounds, and Other; the away-only section is unboxed.
- Removed the leftover indentation from the popup and sound-mode switches so every row in a card aligns on the left.
- The away-only description now uses the primary text color across two lines, spelling out that popup enablement, popup display time, and sound enablement are saved independently for the off/on states.
- Added a short accent bar to the left of the away-only description.
- Renamed “Enable popup” to “Enable popup notifications” and removed the explanatory captions from the popup and sound controls (including volume and the three trigger rows).
- Updated the custom-sound caption and docs to state the actual limits: mp3 / wav / ogg / m4a / flac, up to 3 files, each at most 3MB, 0.15–15 seconds long, and not silent.
- Moved the “None” option to the top of all three sound menus (Chinese label: “无”) and rewrote the custom-sound caption to “Pick one above after adding. Supports …”.

## v1.0.0 - 2026-12-15

First release as `dsh-plugin-task-completion-notifications` (renamed from `dsh-plugin-notify-sounds-hao`). Modified fork of `dsh-plugin-notify-sounds` v1.9.8:

- System notifications are on by default.
- Under "Only when you are away from the page", "Enable sound", "Enable popup", and "Popup display time" are saved independently for the away mode and the always mode.
- Popup display time accepts only 0 or a positive integer; 0 means the plugin does not close the notification itself.
- Clicking a system notification also opens the conversation the alert belongs to.
- Settings indentation and the in-field unit display were adjusted.
