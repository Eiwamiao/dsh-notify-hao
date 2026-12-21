# Changelog

[中文](CHANGELOG.zh.md)

## v1.5.0 - 2026-12-21

**Version note**: this release is `v1.5.0` as specified by the maintainer; `1.4.1`–`1.4.9` were not released (skipped).

### Plugin improvements

- Added “App icon badge alert”: while the page is hidden, the taskbar icon (Dock on macOS) shows a numeric badge for pending and unread completion reminders, capped at 99, and clears when you return to the page. Only the elected speaking page writes it, avoiding duplicate counts across windows; muted pending items and already-seen completions are not counted, and a session counts once.
- Added “Preview window title content”: choose up to two of DSH, Current conversation name, and Task status in click order, joined by Default (space, em dash, space) or Space (three spaces). Selected options are highlighted with order numbers 1/2. The default selection is Current conversation name only; with no selection, or when neither chosen piece has content, DSH's own title is used. Missing pieces are skipped. Task status shows 待处理 / 已完成 only while the page is in the background with pending or unread completions, and clears after returning to DSH. The old window-title text prefix from App icon badge alert is now this title-content choice; App icon badge alert controls only the numeric badge.
- Added “Auto-remove notification history from Notification Center” (off by default): when on, entering a conversation or returning to DSH removes this plugin's notifications from Notification Center; opening, sending a reply, allowing, or rejecting from a notification also removes that toast. When off, the system's default retention applies.
- Improved the Windows native notification slot: when a previous question preview or completion notification still holds the native helper, a new native notification no longer falls back directly to a plain text notification. It cancels the old non-approval notification and starts a new helper after the old process exits. A new notification may replace an old one when its priority is not lower, including another of the same kind; a pending approval is never replaced.
- Fixed a race where a cancel request arriving just after a notification click had recorded allow, reject, reply, or open could overwrite the click result.

### Layout improvements

- In “Other”, added the “App icon badge alert” switch (renamed from “Window title alert”), the “Auto-remove notification history from Notification Center” switch, and the “Preview window title content” row. The row has three option buttons numbered in click order, a “Connector” segmented choice of “Default / Space” on the right, and a caption that changes with the latest click.
- Removed the obsolete window-title prefix explanation from the “App icon badge alert” row; it now describes only the numeric badge.
- Added matching Chinese and English captions for the new settings.

### Bug fixes

- None.

### GitHub interface updates

- Updated both READMEs and the plugin detail page's usage guide with App icon badge alert, Preview window title content, auto-removal of notification history, and native notification replacement; also refreshed the install-version examples.
- Added v1.5.0 entries to both READMEs, both full changelogs, and the plugin detail changelog; updated `HANDOFF.md`, `AGENTS.md`, and the helper README for the new settings and native notification protocol.

### Problems encountered and how they were resolved

- **Why the native notification slot stays occupied for 60 seconds**: Windows App SDK has no event for a notification being collected into Notification Center. The helper must stay running to receive a later click or reply from the center; it waits until the user clicks, a cancel arrives, or “Popup display time” expires. A question could therefore be pushed into a generic plain-text notification by a previous completion notification. A new notification can now cancel and take over an old non-approval helper; a waiting approval is never replaced. An old non-approval helper may still live until timeout or until a newer notification replaces it; it is not released exactly when the banner is collected.
- **Window-title multi-select refinements**: We first added a separate “Hide conversation name in window title” switch, then replaced it with the requested “Preview window title content” multi-select (click order, at most two, order numbers, connector, dynamic captions). Only the multi-select ships; the old `hideSessionName` field stays in the schema for saved-profile compatibility but is neither displayed nor behavior-affecting.
- **Default for notification-history cleanup**: Initially history notifications were removed automatically after a click or a return to the page; this became an off-by-default opt-in switch so the system's normal retention is not overridden unexpectedly.
- **Decoupling Task status from the badge**: The numeric badge and the window-title Task status originally shared the old window-title-alert switch and prefix logic. They are now split: App icon badge alert controls only the numeric badge, and Task status is controlled by the title-content selection.

## v1.4.0 - 2026-12-21

**Version note**: this release is `v1.4.0` as specified by the maintainer; the `1.3.2`–`1.3.9` versions were not released (skipped).

### Plugin improvements

- Added the “Notification richness” setting: the former “Use image preview for questions” now offers “Simple / Rich”. In Simple mode, question notifications show only the alert type and a generic prompt; in Rich mode, Windows shows an image preview of the question's options. Rich is the default; when the native path is unavailable, the plugin falls back to an ordinary text notification.
- Added native Windows question notifications: numbered option cards show the first question's first 20 choices (up to two lines each with an ellipsis; the body is capped at four lines and gets an ellipsis when longer, and the option image shrinks to the remaining space). The notification is a read-only preview and cannot answer from the toast. Clicking the notification or the “返回 DSH 选择答案” button returns to DSH and opens that conversation; the toast disappears automatically once the question is answered or withdrawn in DSH.
- Added a reply box to Windows task-completion notifications: type a reply and click “发送” to send it as a new user message to that conversation without stealing focus; clicking the notification body returns to DSH and opens that conversation. Completion notifications from sub-agents, and those with controls hidden, still use an ordinary system notification.
- Added “Popup personalization”: with “Enable popup personalization” on, each of Approval, Question, Plan review, and Task completion can independently set “Hide content” and “Hide controls”. Hiding content switches to a generic title and prompt; hiding controls removes the buttons, the reply box, or the question's return button from the notification, while clicking the notification can still return to DSH. Plan review currently has no in-notification controls, so Hide controls does not change its display yet. Once “Enable popup personalization” is on, question notifications are controlled by these two toggles instead of “Notification richness”.
- The “拒绝” / “允许一次” buttons, cancellation protocol, and single-slot fallback of approval notifications are unchanged. The Windows native helper now serves approval, question-preview, and completion-reply notifications from one binary and one native notification slot.

### Layout improvements

- **Plugin layout improvements**: Added a “Popup personalization” group to Settings — an “Enable popup personalization” switch at the top and four rows for Approval, Question, Plan review, and Task completion below it, each with two independent buttons, “Hide content” and “Hide controls”, on the right. While the master switch is off, those four rows fade and their buttons are disabled; turning it on restores them.
- Replaced the “Use image preview for questions” row with “Notification richness”, using a shared-track “Simple / Rich” segmented control on the right of the row. The selected option is highlighted, and the caption below switches between “Simple: shows only the type of agent notification” and “Rich: shows richer notification content, closer to Codex-style alerts”. The row fades when disabled by “Enable popup personalization”.
- Updated the related copy: “Simplification” → “Popup personalization” and “Enable detailed simplification controls” → “Enable popup personalization”, with the descriptions and both language dictionaries kept in sync.

### Bug fixes

- None.

### GitHub interface updates

- Updated both READMEs and the plugin detail page's usage guide with Notification richness, Popup personalization, native Windows question previews, and the task-completion reply box; also refreshed the install-version examples.
- Added v1.4.0 entries to both READMEs, both full changelogs, and the plugin detail changelog; updated `HANDOFF.md`, `AGENTS.md`, and the helper README for the new settings and native notification protocol.

### Problems encountered and how they were resolved

- **Styles not taking effect**: The new style rules were added, but the `css` map was missing the new class names, so the page appeared unchanged. After filling in the map, the Simple / Rich segmented control and the independent button styles finally applied.
- **Layout feedback**: The hide buttons for the four notification types were first built as one shared track, then changed to two independent buttons; Simple / Rich first sat below the title and was later moved to the right of the row. This release describes the final layout.
- **Question notification approach**: We first implemented option buttons inside the native notification that answered directly, then removed that on request and replaced it with a read-only option image preview. Clicking the notification or “返回 DSH 选择答案” only returns to DSH; it never answers the pending interaction from the toast.
- **Hide controls not forwarded**: A pre-release check found that the Host omitted `hideControls` when building the helper payload, so “Hide controls” did not affect question notifications. It is now forwarded, and the helper omits the “返回 DSH 选择答案” button when the flag is set.
- **Toast body and option-image height limits**: A Windows toast body is capped at roughly four lines. The helper shrinks its option-image budget according to an estimated body line count; when the body exceeds four lines it breaks the text into four lines with an ellipsis and shows only the top half of the first option card. The line count is estimated (about 22 CJK characters per line), not measured by the system's exact layout.

## v1.3.1 - 2026-12-19

### Plugin improvements

- The Windows native approval notification buttons now carry white transparent 16×16 PNG icons; when button styles are supported, 「拒绝」 uses Critical (red) and 「允许一次」 uses Success (green). If either icon is missing, both fall back to text-only buttons.

#### Plugin detail page

- The detail page description now follows the DSH interface language through `meta.description` in `locale/zh.json` / `locale/en.json`; the Chinese version uses the new two-paragraph copy and `package.json`'s default `description` is Chinese as well.
- The detail page now uses dedicated English and Chinese documents (`docs/DETAIL.zh.md` / `docs/DETAIL.en.md`) independent of the GitHub README, with a usage guide and every released changelog entry (v1.3.0, v1.1.0, v1.0.0); the detail-page changelog omits the “Problems encountered and how they were resolved” section.
- Three local SVG badge buttons now sit at the top of the detail page: “View GitHub homepage” opens the repository's main branch; “View usage guide” jumps to the usage tutorial inside the document; “View full changelog” jumps to the changelog section.
- The settings screenshot was removed from the detail page.
- Fixed the detail page opening partway down after the plugin is clicked from a scrolled list; it now starts at the top.

### Layout improvements

- None.

### Bug fixes

- None.

### GitHub interface updates

- Updated the upgrade instructions in both READMEs: removed the outdated DSH 0.2.2 / 0.2.1 and upstream plugin 1.8.0 / 1.7.0 / 1.6.9 notes and switched to the current flow “Plugins in the sidebar → click this plugin → Update to <version>”; also corrected the version examples and the “click this plugin” wording.
- Added the “v1.2.x was not released (skipped)” note to the latest README changelog and the v1.3.0 entry in CHANGELOG.
- Added the `HANDOFF.md` maintenance handover and updated `AGENTS.md` (maintenance rules, communication conventions, test-branch cleanup and plugin detail page requirements).

### Problems encountered and how they were resolved

- **Markdown limits on the detail page**: DSH omits raw HTML (so the README's top screenshot, badges and `<h1>` do not appear there) and does not render fragment-only `#` links as clickable links. The detail page therefore uses dedicated documents and local SVG badges, with Client click interception keyed by an absolute GitHub URL plus heading text for in-page jumps.
- **Shared scroll position between list and detail**: DSH 0.3.0's plugin manager shares one scroll container between the list and detail views without resetting it, so clicking this plugin from low in the list opened its document partway down. The plugin Client resets `[data-plugin-body]`'s `scrollTop` on the next frame without modifying DSH itself.
- **Plugin-manager metadata cache**: after replacing locale / README files in a locally installed copy, refreshing the page did not always show the new content; the Host has to reread the metadata (a management operation or a DSH restart). Other users receive these changes only by installing a new npm release.

## v1.3.0 - 2026-12-19

**Version note**: this release is `v1.3.0` as specified by the maintainer; `v1.2.0` / the `1.2.x` series was not released (skipped).

### Plugin improvements

- Added Windows native approval notifications: an `approval` request on Windows shows a Windows App SDK interactive notification with 「拒绝」/「允许一次」 buttons; the click result goes back through `PendingApproval.answer`, sharing the same pending object as DSH's approval card. If the helper is unavailable, fails to start, the host is not Windows, or another native approval is already waiting, the plugin falls back to an ordinary system notification; retries for the same approval reuse the active job.
- Native approval notifications use the current mode's “Popup display time”; both away mode and always mode now default to 60 seconds, with 0 still meaning the plugin never closes the notification itself. The notification is removed by tag/group at the deadline.
- The helper picks its scenario with `SHQueryUserNotificationState`: state 5 (`QUNS_ACCEPTS_NOTIFICATIONS`) selects `Reminder`; any other state or a failed query selects `Urgent` (falling back to `Reminder` when the system lacks Urgent support). The Bilibili desktop client reported state 2 during real full-screen use and returned to 5 only after leaving full-screen.
- The helper registers its display name and icon with `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)`; notifications no longer show `DshNotifyNativePrototype`.
- Notification titles now carry a type icon: question `❓`, approval/decision `❗`, task completion `✅`.
- Each helper run writes diagnostics such as `START`, `STATE`, `SCENARIO`, `SETTING`, `FOCUS`, `EXISTING`, `CANCEL`, and `RESULT` to `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log` (no title or body; rotates to `.old` after 512 KB).
- Bundled the Windows native approval helper into the npm package: the csproj now references `Microsoft.WindowsAppSDK.Foundation` 2.7.2 for only the notification components; the complete self-contained output (`native/win-x64`, 264 files, about 124 MiB) is in `package.json`'s `files`, and `pnpm pack` produces a tarball of about 49.95 MB. The helper extracted from the actual tarball was verified in both `STATE 5 → Reminder` and `STATE 2 → Urgent`.

### Layout improvements

- None.

### Bug fixes

- Fixed the full-screen approval case where only the sound played and no banner appeared: full-screen now uses `Urgent` instead of the `Reminder` scenario that Windows suppresses.
- Fixed lost banners during consecutive approvals: after an approval was answered in the DSH UI, the old helper did not receive the answer and kept holding the single native slot until timeout; the next approval then received 409 and fell back to an ordinary Web Notification, which full-screen Windows hides. The Client now tells the Host to send `cancel` to the old helper; the helper removes its notification and exits immediately, freeing the slot.
- Fixed a state-snapshot refresh being mistaken for a new approval (a fresh object for the same approval could trigger another native attempt and a 409 fallback); detection now uses a stable `approvalKey`.
- Fixed native notifications showing the helper file name `DshNotifyNativePrototype` and not the DSH icon.

### GitHub interface updates

- None.

### Problems encountered and how they were resolved

- **Full-screen notification scenario**: `Reminder` stayed for 60 seconds on a normal desktop but produced only the chime in full-screen. Switching to `Urgent` made the banner appear in full-screen (Windows may move it to the notification centre after about 10 seconds; the helper still keeps it until the configured deadline). The final logic chooses the scenario from the Windows state.
- **Misreading full-screen state**: I once treated “state becomes 5 at the instant full-screen is left while the window rectangle has not updated yet” as “state changes from 2 to 5 during full-screen”, and added a foreground-window-rectangle fallback. That was wrong and was reverted (`d6bfeeb` added it, `e69deac` removed it). Real full-screen is state 2; do not wait for state 5 or use the window rectangle to judge full-screen.
- **Window operations disturbed the test**: using CUA to switch conversations or click the input while Bilibili was full-screen broke full-screen. Later testing used read-only state checks and did not touch windows.
- **Consecutive-approval 409**: the timeline confirmed that answering in the DSH UI does not notify the helper, so the old helper continued to hold the slot and the next approval fell back to an ordinary notification. After the fix the logs showed `CANCEL → RESULT cancelled`, then a new helper successfully logged `STATE 2 → urgent → SHOWN`. See the [incident record](prototype/windows-approval-helper/INCIDENT-2026-12-19.md) for the full account.
- **Windows 11 full-screen privacy view**: in full-screen, `Urgent` may first show “New important notification / View notification”; the body and buttons appear after clicking it. This is not the plugin losing its buttons.
- **One still-unexplained miss**: at `16:24:23` the helper logged `STATE 2 / SCENARIO urgent / SHOWN`, and the Windows notification platform also recorded receipt and delivery, but the user saw no banner and nothing was clicked within 60 seconds. This was different from the consecutive-approval 409 and has not been explained yet; `SETTING`, `FOCUS`, `EXISTING`, and other fields were added afterward for the next reproduction.
- **Helper package size**: referencing the full `Microsoft.WindowsAppSDK` meta-package pulled in unused WinUI / AI / ML / Search / Widgets and produced a 232 MiB self-contained output (520 files). Switching to `Microsoft.WindowsAppSDK.Foundation` alone reduced it to about 124 MiB (264 files); the actual `pnpm pack` tarball is 49.95 MB, below npm's roughly 100 MB publish limit. The helper extracted from that tarball was run in both states successfully.

## v1.1.0 - 2026-12-18

### Plugin improvements

- Renamed the package from `dsh-plugin-task-completion-notifications` to `dsh-notify-hao`; the settings namespace, routes, custom-sound directory, CSS identifiers, notification tags, and multi-window keys changed from `notify-sounds` to `notify-hao`. Old settings are not migrated.
- Stopping all notifications is now done by disabling the plugin on the DSH Plugins page rather than an in-page master switch; sounds, popups, title marks, and repeat reminders keep their own switches.
- Turning on a mode's “Enable popup notifications” now requests OS-notification permission and shows the status under that row; a denied or unavailable permission affects only popups, not sounds, title marks, or other features.
- Legacy `enabled: false` migrates to both modes' sounds, popups, title marks, and repeat reminders off; `systemNotify: false` migrates to both modes' popups off. Until migration completes, the old values remain runtime offline gates.

### Layout improvements

- Renamed the settings entry and page heading from “Sounds” to “Notifications” (Chinese: 「通知」).
- Enlarged the Notifications heading and removed the page intro below it.
- Grouped the settings into four sections — “Only when you are away from the page”, “Popups”, “Sounds”, and “Other”. Popups, Sounds, and Other are cards with DSH's thin border, radius, and background; the away-only section is unboxed.
- The away-only description now uses primary text colour over two lines and has a short accent vertical line on the left.
- Removed the leftover indentation from the popup and sound switches so every row in a card aligns on the left.
- Removed the in-page “Enable notifications” and “System notifications” master switches; moved the notification-permission status under the current mode's “Enable popup notifications” row.
- Renamed “Enable popup” to “Enable popup notifications” and removed the explanatory captions under the popup and sound controls (including volume and the three trigger sounds).
- Extended the custom-sound caption to mp3 / wav / ogg / m4a / flac, up to 3 files, each at most 3MB, 0.15–15 seconds long, and not silent or nearly silent.
- Added “None” (Chinese: 「无」) to the top of all three sound menus, removed the old “No sound” item at the bottom, and changed the custom-sound caption to “Pick one above after adding. …”.

### Bug fixes

- Fixed the default volume dropping from 60% to 30% in the new namespace by resetting its volume-scale migration marker.
- Fixed the three Preview buttons shifting left/right with the selected sound's name length: the sound menus now use a fixed column width with ellipsis and a full-name tooltip.
- Fixed the custom-sound caption omitting real limits (FLAC, 3MB, 0.15 second minimum, rejected silent files).

### GitHub interface updates

- Updated both README titles, npm version/download badges, npm links, and install commands to `dsh-notify-hao` / `dsh-notify-hao@1.1.0`; added a rename notice telling users to uninstall the old package first.
- Updated the README feature and settings descriptions for the removed master switches, notification permission, popups, sounds, and custom-sound limits.
- After release, renamed the GitHub repository to `dsh-notify-hao`, updated the package repository/homepage/bugs fields and repository links in README and AGENTS, filled the repository description, homepage, and topics, and created the GitHub Release `v1.1.0`.
- Made the README default page Chinese: `README.md` is now Chinese, the English version moved to `README.en.md`, `README.zh.md` was removed, and language-switch links and packaged file lists were updated.
- Added a settings screenshot at the top of both READMEs and centred the title, badges, and language links; replaced it with the more compact `assets/notify-settings-screen-shot.png`.
- Localized the Chinese README's Changelog badge and heading to 「更新日志」 while keeping “Changelog” in English.
- The README changelog now shows only the latest version, with heading「更新日志（最新）」and one「查看全部更新日志」badge on the right; the previous two language jump badges were removed.
- Moved the source and rename notes below the changelog, and added a 「修改来源」 badge and heading below the top badges.
- Refreshed the README tagline, introduction, and install instruction; added a purple decorative vertical line to the left of the intro and install text while keeping normal text colour.

### Problems encountered and how they were resolved

- **Overlapping master switches**: “Enable notifications”, “System notifications”, and the per-mode “Enable popup” overlapped and were hard to understand. After discussion the two master switches were removed: stopping everything is now the DSH Plugins page, and permission requests moved to “Enable popup notifications”; old `enabled` / `systemNotify` values were migrated.
- **Rename decision**: we first considered keeping the `notify-sounds` namespace to avoid config migration, then confirmed there was only one user and renamed everything to `notify-hao` (old settings are not migrated). The new namespace's volume migration marker was reset to fix the 60%→30% halving.
- **Custom-sound limits**: after the user checked, the old caption was missing FLAC, 3MB, the 0.15 second minimum, and the silent-file limit; the caption and error messages now match the real validation.
- **Local test installation**: before release the local profile used a repo link; switching back to the npm package left the old link behind, so pnpm repeatedly moved temporary directories to `.ignored` and installs hung. Cleaning the leftovers and restarting DSH fixed it; fresh installs are unaffected.
- **npm publish delay**: querying `dsh-notify-hao@1.1.0` shortly after publishing still returned 404; after npm propagated it, the release was confirmed online with `latest` at `1.1.0`.
- **GitHub still stale after release**: after the npm rename, the GitHub repo name, About, and Release were still old; the repo was renamed, links updated, and the `v1.1.0` Release added.

## v1.0.0 - 2026-12-15

First release as `dsh-plugin-task-completion-notifications` (renamed from `dsh-plugin-notify-sounds-hao`), a modified fork of `dsh-plugin-notify-sounds` v1.9.8.

### Plugin improvements

- System notifications are on by default.
- Under “Only when you are away from the page”, “Enable sound”, “Enable popup”, and “Popup display time” are saved independently per mode; away mode defaults: sound on, popup off, 1 second; always mode defaults: sound on, popup on, 10 seconds.
- Popup display time accepts only 0 or a positive integer; 0 means the plugin does not close the notification itself. Invalid input reverts to the last saved valid value.
- Clicking a system notification also opens the conversation the alert belongs to, while keeping the existing host focus request.
- With “System notifications” on, DSH no longer needs to be unfocused or the page hidden for notifications to appear; enable “Only when you are away from the page” if you only want reminders while away.

### Layout improvements

- Added three rows under “Only when you are away from the page”: “Enable sound”, “Enable popup”, and the numeric “Popup display time” input below “Enable popup”, with child-row indentation.
- When “Enable popup” is off, the whole “Popup display time” row is greyed out and its input is disabled.
- Removed the separate “Unit: seconds” line and placed “seconds” inside the numeric input.

### Bug fixes

- Fixed system notifications only making a sound without appearing while the DSH window was focused: removed the extra `pageIsAway()` requirement for system notifications.
- Fixed the insufficient child-row indentation and the separate seconds-unit line in the settings page.

### GitHub interface updates

- Updated the Chinese and English README package names, repository links, install commands, and new settings documentation.
- The README changelog now keeps only this version; removed the original author's older releases, added upstream/fork attribution including upstream v1.9.8, and set the author `BillCx330` in bold inline code.
- Added a Changelog badge at the top of README and a `#changelog` anchor; added a full changelog link and `CHANGELOG.md`, then split it into Chinese and English files with language links, moving the jump buttons to the right of the changelog heading.
- Added `AGENTS.md` maintenance rules; added both changelogs to `package.json`'s `files` list.
- Switched from the multi-plugin `Eiwamiao/DSH` repository to a single-plugin repository, renamed it to `dsh-plugin-task-completion-notifications`, fast-forwarded the development branch into `main`, and updated the remote, repository links, and package repository / homepage / bugs fields.
- Created the GitHub Release `v1.0.0` with the Chinese and English notes and the `.tgz` attachment.

### Problems encountered and how they were resolved

- **Sound only, no popup**: the profile's `dsh.profile.bundles` did not contain the plugin, so it was actually disabled; re-enabled it from the plugin manager. Another cause was code only showing system notifications when `pageAway()` was true; that restriction was removed.
- **New package accidentally published as 1.1.0**: the new package started at 1.1.0 to avoid the old repo's existing `v1.0.0` tag; the user wanted it to start at 1.0.0 again. Deleted the GitHub `v1.1.0` tag and Release, unpublished npm 1.1.0, set the version back to 1.0.0, and republished. Unpublishing one npm version required 2FA and was completed with the phone Passkey.
- **Old package and branch leftovers**: the old npm package `dsh-plugin-notify-sounds-hao` was deprecated and later removed; the old repository branch was deleted, leaving only `main`. This also resolved the branch-per-plugin setup leaving the default branch without plugin code and causing tag/Release conflicts.
- **Old package name leftovers**: README, package fields, and links still had the old name; all were updated. The first historical commit message also contained the old name; after confirmation the Git history was rewritten and force-pushed, moving the `v1.0.0` tag and Release; npm's already-published `gitHead` could not be changed.
- **npm 2FA blocked publishing**: direct `npm publish` after web login returned 403 pending 2FA/Passkey; after enabling Passkey the publish completed. The npm token exposed during this process was revoked as advised.
