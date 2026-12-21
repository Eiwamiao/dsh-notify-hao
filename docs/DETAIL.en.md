[![View GitHub homepage](btn-github.en.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main) [![View usage guide](btn-readme.en.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main#dsh-notify-hao-usage) [![View full changelog](btn-changelog.en.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main#dsh-notify-hao-changelog)

## Usage guide

1. Open **Settings → Notifications** (between “General” and “Models”).
2. Choose when to be reminded: with “Only when you are away from the page” on, reminders appear only while the page is hidden or unfocused; with it off, the current mode applies all the time. Away mode and always mode each save their own sounds, popups, and popup display time.
3. Sounds: in the “Sounds” card, turn on “Enable sound” for the current mode, set the volume, and pick a sound for approvals, questions, and completion. Use “Preview” to listen; pick “None” to silence one trigger.
4. Popups: in the “Popups” card, turn on “Enable popup notifications” for the current mode and set “Popup display time” (0 means the plugin never closes it). The first enable asks for OS notification permission; on Windows, approval requests use the native interactive notification with 「拒绝」/「允许一次」 buttons and completion notifications include a reply box when the helper is available.
5. Choose “Notification richness”: “Simple” shows only the alert type and a generic prompt; “Rich” (the default) shows the option-image preview for questions on Windows. The completion reply box is independent of this setting.
6. Popup personalization: turn on “Enable popup personalization”, then set “Hide content” and “Hide controls” separately for approval, question, plan review, and completion notifications; the rows are disabled while the master switch is off.
7. “App icon badge alert”: when on, while the page is hidden the taskbar (Dock on macOS) icon shows the pending / finished reminder count, which clears on return.
8. “Preview window title content”: choose up to two of DSH, Current conversation name, and Task status in click order, with a Default or Space connector; by default only Current conversation name is selected. With no selection the DSH default title is used; Task status appears only while the page is hidden with pending or unread completions, and clears on return.
9. “Auto-remove notification history from Notification Center”: off by default; when on, entering a conversation or returning to DSH removes this plugin's notifications still in Notification Center, and a notification is removed after it is activated.
10. Custom sounds: add up to three under “Other”. Supported formats are mp3 / wav / ogg / m4a / flac; each file must be at most 3 MB and 0.15–15 seconds long, and may not be silent. Added sounds become available in the sound pickers above.
11. More options: the same “Other” card has sub-agent alerts, repeat interval, quiet hours, and automatic update checks.
12. To stop all notifications, disable this plugin on the DSH **Plugins** page; to silence just one kind, use its own switch.

Clicking a system notification returns to the window and opens that conversation. To install or update, add `dsh-notify-hao@<version>` under **Plugins**; when a newer version exists, click **Update to <version>** on this plugin's page.

## Changelog

### v1.5.0 - 2026-12-21

**Version note**: this release is `v1.5.0` as specified by the maintainer; `1.4.1`–`1.4.9` were not released (skipped).

#### Plugin improvements

- Added “App icon badge alert”: while the page is hidden, the taskbar icon (Dock on macOS) shows a numeric badge for pending and unread completion reminders, capped at 99, and clears when you return to the page. Only the elected speaking page writes it, avoiding duplicate counts across windows; muted pending items and already-seen completions are not counted, and a session counts once.
- Added “Preview window title content”: choose up to two of DSH, Current conversation name, and Task status in click order, joined by Default (space, em dash, space) or Space (three spaces). Selected options are highlighted with order numbers 1/2. The default selection is Current conversation name only; with no selection, or when neither chosen piece has content, DSH's own title is used. Missing pieces are skipped. Task status shows 待处理 / 已完成 only while the page is in the background with pending or unread completions, and clears after returning to DSH. The old window-title text prefix from App icon badge alert is now this title-content choice; App icon badge alert controls only the numeric badge.
- Added “Auto-remove notification history from Notification Center” (off by default): when on, entering a conversation or returning to DSH removes this plugin's notifications from Notification Center; opening, sending a reply, allowing, or rejecting from a notification also removes that toast. When off, the system's default retention applies.
- Improved the Windows native notification slot: when a previous question preview or completion notification still holds the native helper, a new native notification no longer falls back directly to a plain text notification. It cancels the old non-approval notification and starts a new helper after the old process exits. A new notification may replace an old one when its priority is not lower, including another of the same kind; a pending approval is never replaced.
- Fixed a race where a cancel request arriving just after a notification click had recorded allow, reject, reply, or open could overwrite the click result.

#### Layout improvements

- In “Other”, added the “App icon badge alert” switch (renamed from “Window title alert”), the “Auto-remove notification history from Notification Center” switch, and the “Preview window title content” row. The row has three option buttons numbered in click order, a “Connector” segmented choice of “Default / Space” on the right, and a caption that changes with the latest click.
- Removed the obsolete window-title prefix explanation from the “App icon badge alert” row; it now describes only the numeric badge.
- Added matching Chinese and English captions for the new settings.

#### Bug fixes

- None.

#### GitHub interface updates

- Updated both READMEs and the plugin detail page's usage guide with App icon badge alert, Preview window title content, auto-removal of notification history, and native notification replacement; also refreshed the install-version examples.
- Added v1.5.0 entries to both READMEs, both full changelogs, and the plugin detail changelog; updated `HANDOFF.md`, `AGENTS.md`, and the helper README for the new settings and native notification protocol.

### v1.4.0 - 2026-12-21

**Version note**: this release is `v1.4.0` as specified by the maintainer; the `1.3.2`–`1.3.9` versions were not released (skipped).

#### Plugin improvements

- Added the “Notification richness” setting: the former “Use image preview for questions” now offers “Simple / Rich”. In Simple mode, question notifications show only the alert type and a generic prompt; in Rich mode, Windows shows an image preview of the question's options. Rich is the default; when the native path is unavailable, the plugin falls back to an ordinary text notification.
- Added native Windows question notifications: numbered option cards show the first question's first 20 choices (up to two lines each with an ellipsis; the body is capped at four lines and gets an ellipsis when longer, and the option image shrinks to the remaining space). The notification is a read-only preview and cannot answer from the toast. Clicking the notification or the “返回 DSH 选择答案” button returns to DSH and opens that conversation; the toast disappears automatically once the question is answered or withdrawn in DSH.
- Added a reply box to Windows task-completion notifications: type a reply and click “发送” to send it as a new user message to that conversation without stealing focus; clicking the notification body returns to DSH and opens that conversation. Completion notifications from sub-agents, and those with controls hidden, still use an ordinary system notification.
- Added “Popup personalization”: with “Enable popup personalization” on, each of Approval, Question, Plan review, and Task completion can independently set “Hide content” and “Hide controls”. Hiding content switches to a generic title and prompt; hiding controls removes the buttons, the reply box, or the question's return button from the notification, while clicking the notification can still return to DSH. Plan review currently has no in-notification controls, so Hide controls does not change its display yet. Once “Enable popup personalization” is on, question notifications are controlled by these two toggles instead of “Notification richness”.
- The “拒绝” / “允许一次” buttons, cancellation protocol, and single-slot fallback of approval notifications are unchanged. The Windows native helper now serves approval, question-preview, and completion-reply notifications from one binary and one native notification slot.

#### Layout improvements

- **Plugin layout improvements**: Added a “Popup personalization” group to Settings — an “Enable popup personalization” switch at the top and four rows for Approval, Question, Plan review, and Task completion below it, each with two independent buttons, “Hide content” and “Hide controls”, on the right. While the master switch is off, those four rows fade and their buttons are disabled; turning it on restores them.
- Replaced the “Use image preview for questions” row with “Notification richness”, using a shared-track “Simple / Rich” segmented control on the right of the row. The selected option is highlighted, and the caption below switches between “Simple: shows only the type of agent notification” and “Rich: shows richer notification content, closer to Codex-style alerts”. The row fades when disabled by “Enable popup personalization”.
- Updated the related copy: “Simplification” → “Popup personalization” and “Enable detailed simplification controls” → “Enable popup personalization”, with the descriptions and both language dictionaries kept in sync.

#### Bug fixes

- None.

#### GitHub interface updates

- Updated both READMEs and the plugin detail page's usage guide with Notification richness, Popup personalization, native Windows question previews, and the task-completion reply box; also refreshed the install-version examples.
- Added v1.4.0 entries to both READMEs, both full changelogs, and the plugin detail changelog; updated `HANDOFF.md`, `AGENTS.md`, and the helper README for the new settings and native notification protocol.

### v1.3.1 - 2026-12-19

#### Plugin improvements

- The Windows native approval notification buttons now carry white transparent 16×16 PNG icons; when button styles are supported, 「拒绝」 uses Critical (red) and 「允许一次」 uses Success (green). If either icon is missing, both fall back to text-only buttons.

##### Plugin detail page

- The detail page description now follows the DSH interface language through `meta.description` in `locale/zh.json` / `locale/en.json`; the Chinese version uses the new two-paragraph copy and `package.json`'s default `description` is Chinese as well.
- The detail page now uses dedicated English and Chinese documents (`docs/DETAIL.zh.md` / `docs/DETAIL.en.md`) independent of the GitHub README, with a usage guide and every released changelog entry (v1.3.0, v1.1.0, v1.0.0); the detail-page changelog omits the “Problems encountered and how they were resolved” section.
- Three local SVG badge buttons now sit at the top of the detail page: “View GitHub homepage” opens the repository's main branch; “View usage guide” jumps to the usage tutorial inside the document; “View full changelog” jumps to the changelog section.
- The settings screenshot was removed from the detail page.
- Fixed the detail page opening partway down after the plugin is clicked from a scrolled list; it now starts at the top.

#### Layout improvements

- None.

#### Bug fixes

- None.

#### GitHub interface updates

- Updated the upgrade instructions in both READMEs: removed the outdated DSH 0.2.2 / 0.2.1 and upstream plugin 1.8.0 / 1.7.0 / 1.6.9 notes and switched to the current flow “Plugins in the sidebar → click this plugin → Update to <version>”; also corrected the version examples and the “click this plugin” wording.
- Added the “v1.2.x was not released (skipped)” note to the latest README changelog and the v1.3.0 entry in CHANGELOG.
- Added the `HANDOFF.md` maintenance handover and updated `AGENTS.md` (maintenance rules, communication conventions, test-branch cleanup and plugin detail page requirements).

### v1.3.0 - 2026-12-19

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

### v1.1.0 - 2026-12-18

#### Plugin improvements

- Renamed the package from `dsh-plugin-task-completion-notifications` to `dsh-notify-hao`; the settings namespace, routes, custom-sound directory, CSS identifiers, notification tags, and multi-window keys changed from `notify-sounds` to `notify-hao`. Old settings are not migrated.
- Stopping all notifications is now done by disabling the plugin on the DSH Plugins page rather than an in-page master switch; sounds, popups, title marks, and repeat reminders keep their own switches.
- Turning on a mode's “Enable popup notifications” now requests OS-notification permission and shows the status under that row; a denied or unavailable permission affects only popups, not sounds, title marks, or other features.
- Legacy `enabled: false` migrates to both modes' sounds, popups, title marks, and repeat reminders off; `systemNotify: false` migrates to both modes' popups off. Until migration completes, the old values remain runtime offline gates.

#### Layout improvements

- Renamed the settings entry and page heading from “Sounds” to “Notifications” (Chinese: 「通知」).
- Enlarged the Notifications heading and removed the page intro below it.
- Grouped the settings into four sections — “Only when you are away from the page”, “Popups”, “Sounds”, and “Other”. Popups, Sounds, and Other are cards with DSH's thin border, radius, and background; the away-only section is unboxed.
- The away-only description now uses primary text colour over two lines and has a short accent vertical line on the left.
- Removed the leftover indentation from the popup and sound switches so every row in a card aligns on the left.
- Removed the in-page “Enable notifications” and “System notifications” master switches; moved the notification-permission status under the current mode's “Enable popup notifications” row.
- Renamed “Enable popup” to “Enable popup notifications” and removed the explanatory captions under the popup and sound controls (including volume and the three trigger sounds).
- Extended the custom-sound caption to mp3 / wav / ogg / m4a / flac, up to 3 files, each at most 3MB, 0.15–15 seconds long, and not silent or nearly silent.
- Added “None” (Chinese: 「无」) to the top of all three sound menus, removed the old “No sound” item at the bottom, and changed the custom-sound caption to “Pick one above after adding. …”.

#### Bug fixes

- Fixed the default volume dropping from 60% to 30% in the new namespace by resetting its volume-scale migration marker.
- Fixed the three Preview buttons shifting left/right with the selected sound's name length: the sound menus now use a fixed column width with ellipsis and a full-name tooltip.
- Fixed the custom-sound caption omitting real limits (FLAC, 3MB, 0.15 second minimum, rejected silent files).

#### GitHub interface updates

- Updated both README titles, npm version/download badges, npm links, and install commands to `dsh-notify-hao` / `dsh-notify-hao@1.1.0`; added a rename notice telling users to uninstall the old package first.
- Updated the README feature and settings descriptions for the removed master switches, notification permission, popups, sounds, and custom-sound limits.
- After release, renamed the GitHub repository to `dsh-notify-hao`, updated the package repository/homepage/bugs fields and repository links in README and AGENTS, filled the repository description, homepage, and topics, and created the GitHub Release `v1.1.0`.
- Made the README default page Chinese: `README.md` is now Chinese, the English version moved to `README.en.md`, `README.zh.md` was removed, and language-switch links and packaged file lists were updated.
- Added a settings screenshot at the top of both READMEs and centred the title, badges, and language links; replaced it with the more compact `assets/notify-settings-screen-shot.png`.
- Localized the Chinese README's Changelog badge and heading to 「更新日志」 while keeping “Changelog” in English.
- The README changelog now shows only the latest version, with heading「更新日志（最新）」and one「查看全部更新日志」badge on the right; the previous two language jump badges were removed.
- Moved the source and rename notes below the changelog, and added a 「修改来源」 badge and heading below the top badges.
- Refreshed the README tagline, introduction, and install instruction; added a purple decorative vertical line to the left of the intro and install text while keeping normal text colour.

### v1.0.0 - 2026-12-15

First release as `dsh-plugin-task-completion-notifications` (renamed from `dsh-plugin-notify-sounds-hao`), a modified fork of `dsh-plugin-notify-sounds` v1.9.8.

#### Plugin improvements

- System notifications are on by default.
- Under “Only when you are away from the page”, “Enable sound”, “Enable popup”, and “Popup display time” are saved independently per mode; away mode defaults: sound on, popup off, 1 second; always mode defaults: sound on, popup on, 10 seconds.
- Popup display time accepts only 0 or a positive integer; 0 means the plugin does not close the notification itself. Invalid input reverts to the last saved valid value.
- Clicking a system notification also opens the conversation the alert belongs to, while keeping the existing host focus request.
- With “System notifications” on, DSH no longer needs to be unfocused or the page hidden for notifications to appear; enable “Only when you are away from the page” if you only want reminders while away.

#### Layout improvements

- Added three rows under “Only when you are away from the page”: “Enable sound”, “Enable popup”, and the numeric “Popup display time” input below “Enable popup”, with child-row indentation.
- When “Enable popup” is off, the whole “Popup display time” row is greyed out and its input is disabled.
- Removed the separate “Unit: seconds” line and placed “seconds” inside the numeric input.

#### Bug fixes

- Fixed system notifications only making a sound without appearing while the DSH window was focused: removed the extra `pageIsAway()` requirement for system notifications.
- Fixed the insufficient child-row indentation and the separate seconds-unit line in the settings page.

#### GitHub interface updates

- Updated the Chinese and English README package names, repository links, install commands, and new settings documentation.
- The README changelog now keeps only this version; removed the original author's older releases, added upstream/fork attribution including upstream v1.9.8, and set the author `BillCx330` in bold inline code.
- Added a Changelog badge at the top of README and a `#changelog` anchor; added a full changelog link and `CHANGELOG.md`, then split it into Chinese and English files with language links, moving the jump buttons to the right of the changelog heading.
- Added `AGENTS.md` maintenance rules; added both changelogs to `package.json`'s `files` list.
- Switched from the multi-plugin `Eiwamiao/DSH` repository to a single-plugin repository, renamed it to `dsh-plugin-task-completion-notifications`, fast-forwarded the development branch into `main`, and updated the remote, repository links, and package repository / homepage / bugs fields.
- Created the GitHub Release `v1.0.0` with the Chinese and English notes and the `.tgz` attachment.
