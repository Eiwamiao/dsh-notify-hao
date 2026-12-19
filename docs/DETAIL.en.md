[![View GitHub homepage](btn-github.en.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main) [![View usage guide](btn-readme.en.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main#dsh-notify-hao-usage) [![View full changelog](btn-changelog.en.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main#dsh-notify-hao-changelog)

## Usage guide

1. Open **Settings → Notifications** (between “General” and “Models”).
2. Choose when to be reminded: with “Only when you are away from the page” on, reminders appear only while the page is hidden or unfocused; with it off, the current mode applies all the time. Away mode and always mode each save their own sounds, popups, and popup display time.
3. Sounds: in the “Sounds” card, turn on “Enable sound” for the current mode, set the volume, and pick a sound for approvals, questions, and completion. Use “Preview” to listen; pick “None” to silence one trigger.
4. Popups: in the “Popups” card, turn on “Enable popup notifications” for the current mode and set “Popup display time” (0 means the plugin never closes it). The first enable asks for OS notification permission; on Windows, approval requests use the native interactive notification with 「拒绝」/「允许一次」 buttons when the helper is available.
5. Custom sounds: add up to three under “Other”. Supported formats are mp3 / wav / ogg / m4a / flac; each file must be at most 3 MB and 0.15–15 seconds long, and may not be silent. Added sounds become available in the sound pickers above.
6. More options: the same “Other” card has sub-agent alerts, window title alerts, repeat interval, quiet hours, and automatic update checks.
7. To stop all notifications, disable this plugin on the DSH **Plugins** page; to silence just one kind, use its own switch.

Clicking a system notification returns to the window and opens that conversation. To install or update, add `dsh-notify-hao@<version>` under **Plugins**; when a newer version exists, click **Update to <version>** on this plugin's page.

## Changelog (Latest)

### v1.3.0 (2026-12-19)

**Version note**: this release is `v1.3.0` as specified by the maintainer; `v1.2.0` / the `1.2.x` series was not released (skipped).

#### Plugin improvements

- Added Windows native approval notifications: an `approval` request on Windows shows a Windows App SDK interactive notification with 「拒绝」/「允许一次」 buttons; the click result goes back through `PendingApproval.answer`, sharing the same pending object as DSH's approval card. If the helper is unavailable, fails to start, the host is not Windows, or another native approval is already waiting, the plugin falls back to an ordinary system notification; retries for the same approval reuse the active job.
- Native approval notifications use the current mode's “Popup display time”; both away mode and always mode now default to 60 seconds, with 0 still meaning the plugin never closes the notification itself. The notification is removed by tag/group at the deadline.
- The helper picks its scenario with `SHQueryUserNotificationState`: state 5 (`QUNS_ACCEPTS_NOTIFICATIONS`) selects `Reminder`; any other state or a failed query selects `Urgent` (falling back to `Reminder` when the system lacks Urgent support). The Bilibili desktop client reported state 2 during real full-screen use and returned to 5 only after leaving full-screen.
- The helper registers its display name and icon with `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)`; notifications no longer show `DshNotifyNativePrototype`.
- Notification titles now carry a type icon: question `❓`, approval/decision `❗`, task completion `✅`.
- Each helper run writes diagnostics such as `START`, `STATE`, `SCENARIO`, `SETTING`, `FOCUS`, `EXISTING`, `CANCEL`, and `RESULT` to `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log` (no title or body; rotates to `.old` after 512 KB).
- Bundled the Windows native approval helper into the npm package: the csproj now references `Microsoft.WindowsAppSDK.Foundation` 2.7.2 for only the notification components; the complete self-contained output (`native/win-x64`, 264 files, about 124 MiB) is in `package.json`'s `files`, and `pnpm pack` produces a tarball of about 49.95 MB. The helper extracted from the actual tarball was verified in both `STATE 5 → Reminder` and `STATE 2 → Urgent`.

#### Layout improvements

- None.

#### Bug fixes

- Fixed the full-screen approval case where only the sound played and no banner appeared: full-screen now uses `Urgent` instead of the `Reminder` scenario that Windows suppresses.
- Fixed lost banners during consecutive approvals: after an approval was answered in the DSH UI, the old helper did not receive the answer and kept holding the single native slot until timeout; the next approval then received 409 and fell back to an ordinary Web Notification, which full-screen Windows hides. The Client now tells the Host to send `cancel` to the old helper; the helper removes its notification and exits immediately, freeing the slot.
- Fixed a state-snapshot refresh being mistaken for a new approval (a fresh object for the same approval could trigger another native attempt and a 409 fallback); detection now uses a stable `approvalKey`.
- Fixed native notifications showing the helper file name `DshNotifyNativePrototype` and not the DSH icon.

#### GitHub interface updates

- None.

#### Problems encountered and how they were resolved

- **Full-screen notification scenario**: `Reminder` stayed for 60 seconds on a normal desktop but produced only the chime in full-screen. Switching to `Urgent` made the banner appear in full-screen (Windows may move it to the notification centre after about 10 seconds; the helper still keeps it until the configured deadline). The final logic chooses the scenario from the Windows state.
- **Misreading full-screen state**: I once treated “state becomes 5 at the instant full-screen is left while the window rectangle has not updated yet” as “state changes from 2 to 5 during full-screen”, and added a foreground-window-rectangle fallback. That was wrong and was reverted (`d6bfeeb` added it, `e69deac` removed it). Real full-screen is state 2; do not wait for state 5 or use the window rectangle to judge full-screen.
- **Window operations disturbed the test**: using CUA to switch conversations or click the input while Bilibili was full-screen broke full-screen. Later testing used read-only state checks and did not touch windows.
- **Consecutive-approval 409**: the timeline confirmed that answering in the DSH UI does not notify the helper, so the old helper continued to hold the slot and the next approval fell back to an ordinary notification. After the fix the logs showed `CANCEL → RESULT cancelled`, then a new helper successfully logged `STATE 2 → urgent → SHOWN`. See the [incident record](https://github.com/Eiwamiao/dsh-notify-hao/blob/main/prototype/windows-approval-helper/INCIDENT-2026-12-19.md) for the full account.
- **Windows 11 full-screen privacy view**: in full-screen, `Urgent` may first show “New important notification / View notification”; the body and buttons appear after clicking it. This is not the plugin losing its buttons.
- **One still-unexplained miss**: at `16:24:23` the helper logged `STATE 2 / SCENARIO urgent / SHOWN`, and the Windows notification platform also recorded receipt and delivery, but the user saw no banner and nothing was clicked within 60 seconds. This was different from the consecutive-approval 409 and has not been explained yet; `SETTING`, `FOCUS`, `EXISTING`, and other fields were added afterward for the next reproduction.
- **Helper package size**: referencing the full `Microsoft.WindowsAppSDK` meta-package pulled in unused WinUI / AI / ML / Search / Widgets and produced a 232 MiB self-contained output (520 files). Switching to `Microsoft.WindowsAppSDK.Foundation` alone reduced it to about 124 MiB (264 files); the actual `pnpm pack` tarball is 49.95 MB, below npm's roughly 100 MB publish limit. The helper extracted from that tarball was run in both states successfully.
