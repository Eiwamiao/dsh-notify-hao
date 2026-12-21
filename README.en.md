<p align="center">
  <img src="assets/notify-settings-screen-shot.png" alt="DSH Notifications settings page" width="720">
</p>

<h1 align="center">dsh-notify-hao</h1>

<p align="center">
  <a href="https://github.com/deepseek-ai/deepseek-harness"><img src="https://img.shields.io/badge/dsh-plugin-8b5cf6.svg" alt="DeepSeek Harness plugin"></a>
  <a href="https://www.npmjs.com/package/dsh-notify-hao"><img src="https://img.shields.io/npm/v/dsh-notify-hao.svg" alt="npm version"></a>
  <a href="https://www.npmjs.com/package/dsh-notify-hao"><img src="https://img.shields.io/npm/dm/dsh-notify-hao.svg" alt="npm downloads"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="license: MIT"></a>
  <a href="#changelog"><img src="https://img.shields.io/badge/Changelog-6b7280" alt="Changelog"></a>
</p>

<p align="center">
  <a href="#modification-source"><img src="https://img.shields.io/badge/Modification_source-6b7280" alt="Modification source"></a>
</p>

<p align="center">English | <a href="README.md">中文</a></p>

<img align="left" width="4" height="232" src="assets/readme-accent-line.svg" alt="">**System notifications in DSH, just like Codex and Grok!**

When a decision is needed or a task completes, your DSH lets you know through a chime and a pop-up (the chime's sound, how long the pop-up stays — all yours to decide!). It also reaches you while you are working elsewhere; click the pop-up in the bottom-right corner to jump straight back to the conversation.

**Install**: DSH → **Plugins** in the left sidebar → Add plugin, paste the line below and press **Install**:

(Include the version — a release younger than 24 hours is resolved back to the previous one by pnpm's `minimumReleaseAge`.)

```
dsh-notify-hao@1.4.0
```

---

## 🎨 Consistent with DSH's design language

Every visual detail of the settings section comes from DSH's own design system: row geometry, dividers, type sizes and spacing use the official design tokens, the sound picker is the official `Menu` primitive, the icons come from the official family, and the layout follows the native text-left, control-right row shape. Installing it does not introduce a visually disjoint third-party block into your settings.

## ✨ What it can do

| What | What you get |
|---|---|
| **Your decision is needed** | A chime when the agent raises an approval, a plan review, or a question — separate sounds for approvals and questions |
| **Task finished** | A chime when a session goes from running to idle |
| **Pop-up alerts** | An OS notification whenever the agent needs a decision or finishes a task, with a type icon before the conversation name: `❓` for a question, `❗` for an approval/decision, `✅` for completion. This includes while the window is minimised, covered, or merely unfocused. On Windows, approvals can show 「拒绝」/「允许一次」 buttons; questions show a read-only option image preview that returns you to DSH to choose; completion notifications include a reply box whose 「发送」 sends the reply as a new user message to that conversation. Plus a mark on the window title (the taskbar on Windows; the Window menu, Mission Control and the Dock's window list on macOS) |
| **Missed it? It reminds again** | Unanswered decisions re-ping every 1/5/15/30 minutes — and **stop for good once you have seen them**, even if you switch away again |
| **Only what you care about** | Sub-agents (background tasks) are completely silent by default — only your own conversation is announced |
| **Quiet when it should be** | Quiet hours (e.g. 22:00–08:00, wrapping past midnight), notify-only-when-away, individual sound and popup switches, or disable the whole plugin from the Plugins page |
| **Your sound, your way** | Nine built-in sounds, levelled to each other; **up to three of your own clips**, named and assignable to any alert (mp3 / wav / ogg / m4a / flac, up to 15s and 3MB each, at least 0.15s and not silent); volume — each feature with its own toggle |
| **Update checks** | Checks npm and its mainland mirror in parallel for a newer version and gives the matching update steps: **click this plugin under Plugins and click Update to <version>** to update in place; a web profile gets the command line. A failed check lists what each source reported, and the row also flags an install the profile's lockfile does not match |

## 💡 Why

DSH tells you things visually — status dots, sidebar marks. The moment you switch to another window, you can neither see nor hear anything, while the agent may be stuck waiting for one sentence from you.

This plugin turns "it is waiting for you" and "it is done" into sound. With system notifications and the title mark you know what happened even while away; and once you come back and see it, it goes quiet — the repeat reminder only chases decisions you have **never** seen.

## 🔔 Sounds

Bell · Chime · Ding · Drop · Pulse · Arc · Coin · Success · Knock — nine built-in sounds, all synthesized live with Web Audio: no audio files, no network requests.

Or upload your own audio (mp3 / wav / ogg / m4a / flac, up to 15s and 3MB each, at least 0.15s and not silent, validated and loudness-normalized), or pick "None" for notifications only. Each trigger (approval / question / completion) gets its own sound, with preview right in the settings.

## ⚙️ Settings

Settings → **Notifications** (between General and Models). Every feature has its own toggle, styled exactly like DSH's own preference pages:

volume · per-trigger sounds with preview · Notification richness (Simple / Rich) · Popup personalization (hide content or controls per notification type) · sub-agent alerts · window title alert · repeat interval · quiet hours · away-only mode · up to three named clips of your own · update checks (upgrades happen in the Plugins panel)

The page is split into five sections: “Only when you are away from the page” is unboxed and its description uses the primary text color across two lines; “Popups”, “Popup personalization”, “Sounds”, and “Other” are thin-bordered cards. The first section holds the mode switch; “Popups” holds the current mode's “Enable popup notifications”, “Popup display time”, and “Notification richness”; “Popup personalization” holds the “Enable popup personalization” switch and Hide content / Hide controls buttons for Approval, Question, Plan review, and Task completion; “Sounds” holds that mode's “Enable sound”, volume, trigger sounds, and custom sounds. The away mode and the always mode each save their own set. Fresh defaults: away mode on — sound on, popup off, 60 seconds; always mode — sound on, popup on, 60 seconds. Popup display time accepts 0 or a positive integer; 0 means the plugin does not close the notification itself. On Windows, a native interactive approval notification also uses the current mode's “Popup display time”; the helper removes it when that time expires. The helper checks the Windows notification state first: a normal desktop uses the Reminder scenario so the banner stays until handled or removed; a full-screen/presentation state uses Urgent so the banner can still appear (Windows may move it into the notification centre after about 10 seconds, but it stays there until its display time expires). The settings page has no extra overall switch: to stop using notifications, disable the plugin from the DSH Plugins page; to silence just one kind of alert, use that feature's own switch. Turning on the current mode's “Enable popup notifications” requests OS-notification permission and shows its status under the row; when permission is denied or unavailable, only the OS popup is skipped and sounds, title marks, and other features keep working.

“Notification richness” offers “Simple” or “Rich”: Simple question notifications show only the alert type and a generic prompt, while Rich shows the numbered option-image preview on Windows (Rich is the default). While “Enable popup personalization” is off, the four rows below are disabled and faded; with it on, question notifications are controlled by “Hide content” and “Hide controls” instead of “Notification richness”. Hide content switches to a generic title and prompt; Hide controls hides the notification's buttons, reply box, or question return button, while clicking the notification still returns to DSH. Plan review has no in-notification controls yet, so Hide controls does not change its display.

Everything applies immediately — no restart needed.

## 📦 Install

### 🖱️ Simplest: two clicks inside DSH (recommended)

1. In DSH open the **Plugins** panel in the left sidebar and press **Add plugin**;
2. Paste the package name **with a version** (this plugin is published on [npm](https://www.npmjs.com/package/dsh-notify-hao)):

   ```
   dsh-notify-hao@1.4.0
   ```

   Do not drop the version: pnpm's `minimumReleaseAge` policy keeps a release younger than 24 hours out of automatic resolution, so the bare name resolves to the previous one. The current version is on [npm](https://www.npmjs.com/package/dsh-notify-hao?activeTab=versions).
   (A local directory path works too, but it pins no version.)
3. Press **Install**, then **restart DSH** once.

The "install source" dropdown above the box picks the download mirror (mainland China mirror by default; leave it alone unless downloads are slow). DSH warns that a plugin runs with your permissions — this one only reads session state and plays sounds locally. Its only outbound requests are the update check, which asks npm and its mainland mirror in parallel (at most one real check a day, and it can be switched off in Settings); clicking a notification asks **your own DSH** to raise the window and open that conversation, and nothing else leaves the machine.

### ⬆️ Upgrading

**Upgrades are installed by the package manager**, so the profile's lockfile moves with the files — a DSH plugin cannot install its own update durably (the manager refuses a package that is already declared, and its remove-then-install step unloads the very code that would finish the install). The plugin therefore only *checks*, and tells you where to install:

- **Desktop**: **Plugins** in the sidebar → find and click this plugin (its card carries an **Update available** tag when there is a newer version) → click **Update to <version>** and confirm (no uninstall-and-add).
- **On a `web` profile**: `dsh plugin --profile <your profile> add dsh-notify-hao@<version>`.

Uninstalling keeps your settings: preferences and uploaded audio live in the profile (`cordis.patch.yml` and `notify-hao/sounds/`), so a reinstall restores them.

If the update row says the install is not registered by the package manager (it still records an older version), follow the prompt to reinstall it once.

### 🛠️ Other ways

**Command line** — one command against the profile you actually use:

```sh
dsh plugin --profile <your profile> add dsh-notify-hao@1.4.0
```

**Local tarball** — in the package directory run `pnpm pack` to create the `.tgz`, then install it by its **path on disk**:

```sh
dsh plugin --profile <your profile> add ./dsh-notify-hao-1.4.0.tgz
```

(`dsh plugin add` hands its argument straight to the package manager, so it takes a local file path — a download URL will not work.)

**Local directory** — for development or trying unreleased changes:

```sh
dsh plugin --profile <your profile> add ./dsh-notify-hao
```

**By hand** — add `"dsh-notify-hao": "1.4.0"` to `dependencies` in the profile's `package.json`, append `"dsh-notify-hao"` to `dsh.profile.bundles`, then run a package install (e.g. `pnpm install`) in the profile directory so the dependency lands in `node_modules`.

The command line writes `dsh.profile.bundles` and installs the dependency for you. The package ships prebuilt artifacts and declares no lifecycle scripts, so nothing is built at install time. **Restart DSH** after installing (everyday upgrades that touch only the client half hot-reload).

## ⚠️ Known limitations

- **Where custom audio lives**: each file is stored by content hash under `profiles/<profile>/notify-hao/sounds/<sha256>.<ext>`, and the config keeps only its name. **Back up (or move) the whole profile directory** — copying `cordis.patch.yml` alone does not carry the audio. After uninstalling, at most the last file stays behind (a few hundred KB).
- **Hand-edited config**: preferences live in the profile's `cordis.patch.yml`; values must match the schema (volume 0–100, a preset id, `HH:MM` times) or the plugin declines to load — just fix the value. The settings UI only ever writes valid values.
- **Upgrades are installed by the package manager, not by the plugin**: writing files in place never updated the profile's lockfile, so the next plugin install silently restored the old version. The update row still checks npm and its mainland mirror and reports a newer version, then gives the update steps: click this plugin under **Plugins** and click **Update to <version>**, or run `dsh plugin add` on a web profile.
- **Multiple windows** elect one page to speak: sounds, system notifications and repeat reminders therefore fire once for the whole GUI, not once per window. Title marks stay per-window, because each window has its own title. If the speaking page closes or crashes, another takes over within seconds.
- **Where the macOS title mark shows up**: the Desktop hides the title-bar text by the platform's own convention (`titleBarStyle: "hiddenInset"`), so the mark is not drawn on the bar. It is still the window's real title, so it appears in the Window menu, the Mission Control / App Exposé window labels, and the Dock icon's window list ("Waiting for you <session> — DeepSeek Harness"). The switch works as usual, and the settings row says where to look; "Finished" is still unread news and retires when you return.
- **Click-to-return** is fully implemented and tested on Windows; macOS / Linux fall back to the system deep link and are unverified. The in-app conversation jump is a Client navigation and does not depend on that OS focus route.
- **A click is slower when the window was closed to the tray**: that case goes through the deep link so Electron can `show()` the window itself (otherwise the frame comes back while the page stays paused) — about 0.5–1.5s slower. On the welcome screen the deep link may do nothing.
- **Third-party desktop wrappers** (e.g. DSH NEXT) register no `dsh://` protocol and expose no focus API, so clicking a notification cannot return you to the window there — the gap is on the host side, not something a plugin can close.
- **The window is found by its title** — deliberately without inspecting other processes (that trips security software). If DSH ever changes its title format, click-to-return silently stops working; sounds and notifications are unaffected.
- **The nav glyph** uses the official `settings.section.icon` slot; if the shell changes that slot, it may fall back to the official gear — cosmetic only.
- **Notification permission** is granted on the Desktop; under restrictive policies the row shows how to allow it manually, everything else keeps working.
- **macOS system notifications**: the desktop shell grants every permission request, so settings always say "granted" — whether a banner actually appears is up to macOS (System Settings → Notifications → DeepSeek Harness), and unsigned development builds may fail silently. "It says granted but nothing shows" is usually not this plugin.
- **Popup display time** is the number of seconds the plugin waits before calling `Notification.close()` (0 means the plugin never closes it itself); a native Windows approval notification is removed by the helper at the same deadline. The helper picks the scenario from the Windows notification state: Reminder on a normal desktop (the banner stays until handled or removed), Urgent for a full-screen/presentation state (the banner can appear, but Windows may move it into the notification centre after about 10 seconds).
- **Windows native approval buttons**: Windows `approval` requests use a Windows App SDK interactive notification when the native helper is available, with 「拒绝」/「允许一次」 buttons that answer the same DSH pending approval directly. If an approval is answered in the DSH UI, the Client asks the old helper to remove its notification and exit, releasing the single native slot so a later request can still use the native path. A missing helper, a non-Windows host, or a genuinely concurrent native approval falls back to the normal system notification. Starting with v1.3.0, the complete Foundation-only self-contained helper in `native/win-x64` is included in `package.json`'s `files` (`pnpm pack` is about 49.95 MB), verified by extracting and running it from the actual tarball.
- **Native Windows question previews and completion replies**: question previews share the native helper and single notification slot with approvals; if the slot is occupied by another native notification, the helper is unavailable, or the host is not Windows, the plugin falls back to an ordinary system notification (without the option image or reply box). The preview is read-only and shows the first question's first 20 options; long option labels are truncated with an ellipsis. The toast is cancelled when the question is answered or withdrawn in DSH. A completion reply is sent as a new user message to the original conversation; sub-agent completions, hidden controls, and fallback notifications have no reply box.
- **“View notification” in full-screen**: in a full-screen app, Windows 11 shows `Urgent` notifications first as a privacy view — “New important notification” + “View notification” — instead of the body and 「拒绝」/「允许一次」 buttons. The full approval notification is shown after clicking “View notification”. This is Windows behaviour.
- **App name and icon**: the helper registers the unpackaged app identity with `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)`, so the notification no longer shows `DshNotifyNativePrototype`.
- **Windows native approval log**: each helper run writes `START`, `TIMEOUT`, `REGISTERED`, `SETTING`, `FOCUS`, `STATE`, `SCENARIO`, `EXISTING before-show/after-show`, `SHOWN`, `CANCEL`, and `RESULT` to `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log` (no title or body), rotating to `.old` after 512 KB. `FOCUS` is a best-effort WNF Focus Assist diagnostic (`0` means off; query failures are logged too). If a full-screen approval shows no banner, first check whether there is a `START` at that time, then what `STATE`, `SCENARIO`, `SETTING`, and `FOCUS` say.
- **Consecutive-approval missed-banner incident record**: the real 2026-12-19 timeline, root cause, cancel-protocol fix, verification logs, the earlier full-screen-state misread (an exit-instant lag was mistaken for “state changes to 5 while full-screen”), and other troubleshooting lessons are in the [incident record](prototype/windows-approval-helper/INCIDENT-2026-12-19.md) (Chinese). It documents a deterministic 409 fallback bug, distinct from the Windows random suppression case; do not conflate the two.

## 🧩 Design notes

For anyone hacking on the code (exact details live in the source comments):

- **Triggers never touch the event waterfall**: approval/question requests are waterfall events that a late listener can miss, so this plugin reads `uiSession.sessionStatus` (the same aggregated pending/running facts the sidebar status dots use) and just observes.
- **Repeat cadence**: unanswered decisions are checked every 15s; **seen means done** — appearing while you are at the window, or coming back to it, ends the reminders for good (switching away does not re-arm); a new question replacing an old one resets the timer. A reminder that comes due during quiet hours is dropped rather than deferred.
- **Click-to-return**: a renderer cannot raise an OS window, so a click POSTs to the Host's fenced `/notify-hao/focus` route and the Host raises it. The same click also calls the Client's `uiWorkspace.openSession(sessionId)`, so the alert's conversation is shown as soon as the window returns. On Windows the Host calls `user32.dll` through DSH's own bundled `koffi` (no new dependency, window calls only, no PowerShell — that shape trips security software and gets blamed on DSH); Desktop vs browser is derived from the `Origin` header, so a browser click never drags the Desktop window forward.
- **Notification collapsing**: the `tag` is not handed to the platform (a superseded toast swallows clicks aimed at it); the plugin closes the old notification itself and holds every generation's object so a late click always has a handler.
- **Windows native approval buttons**: the Host's `/notify-hao/native-approval` starts the helper on `POST {title, body, requestKey}` and returns a job id; the Client polls `GET ?id=` and, on `allowed-once` or `rejected`, calls the current `PendingApproval.answer(outcome)`, sharing the same pending object as DSH's approval card. A retry for the same approval reuses the active job; only one native approval waits at a time. When a previously native-attempted approval disappears from the pending list (including an answer given in the DSH UI), the Client sends `POST {cancel:true, requestKey}`; the Host writes a `cancel` line to the helper's stdin, and the helper removes its tag/group notification and exits. This releases the slot so a later request is not rejected with 409 and pushed to an ordinary Web Notification. The helper removes the notification when the current mode's “Popup display time” expires (0 means it never closes it itself).
- **Native Windows questions and completion replies**: the Client sends the first question's first 20 option labels to the helper as a read-only image preview; clicking the toast or “返回 DSH 选择答案” returns to DSH, and when the question leaves the pending list the Client uses the same cancel protocol to remove its toast. For a completion reply, the helper returns the text and the Client calls the current session's `conversation.send(reply)` to send a new user message. This shares the native notification slot with approvals and falls back to an ordinary system notification when the native path is unavailable.
- **Scenario chosen from state**: the helper calls `SHQueryUserNotificationState`; state 5 (`QUNS_ACCEPTS_NOTIFICATIONS`) selects `Reminder`, while any other state or a failed query selects `Urgent`. With the Bilibili desktop client actually full-screen we measured state 2, and state returned to 5 only after leaving full-screen, so do not test full-screen by waiting for state 5. In Windows 11's full-screen privacy view, the `Urgent` buttons are visible only after clicking “View notification”.
- **Title mark**: prefix add/remove only, so DSH's own title management is untouched; the written prefix is remembered verbatim, so a language switch neither stacks nor leaks it. "Finished" is unread news — set by a finish that happens while the page is hidden, retired when you return — not a standing idle fact, so it does not reappear on every later switch-away. The macOS Desktop draws no title-bar text by the platform's convention, so the same mark is read from the Window menu, Mission Control and the Dock's window list (see Known limitations); the switch stays available there and only the row's copy says where to look.
- **Quiet hours mean forgotten, not queued**: a decision or finish that arrives during the quiet range is not recorded at all — no sound, no notification, no title mark — and nothing that was missed overnight is delivered when the window ends.
- **Cooldown and robustness**: the same trigger does not fire twice within 2s for the same session (a second conversation's decision still rings); volume is guarded with `Number.isFinite` (a hand-edited `.nan` falls back to the default); a refused write snaps the control back and shows an error row; toggles disable mid-write against double-tap races.
- **The volume slider** is uncontrolled: dragging paints one CSS custom property and only the release commits, so it never stutters or snaps back.
- **Theme and layout**: `--dsw-alias-*` tokens throughout, section and row geometry copied from the official preference pages; sound pickers use the official `Menu` dropdown so nothing scrolls sideways.
- **Plugin detail page opens at the top**: DSH 0.3.0's plugin manager shares one scroll container between the list and detail pages and does not reset it when the view changes; after its card is clicked, the Client sets the detail page's enclosing `[data-plugin-body]` `scrollTop` to zero on the next frame. This applies only to this plugin and does not change DSH itself.

<a id="changelog"></a>

## 📜 Changelog (Latest) [![View full changelog](https://img.shields.io/badge/View_full_changelog-6b7280)](CHANGELOG.md)

### v1.4.0 (2026-12-21)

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

#### Problems encountered and how they were resolved

- **Styles not taking effect**: The new style rules were added, but the `css` map was missing the new class names, so the page appeared unchanged. After filling in the map, the Simple / Rich segmented control and the independent button styles finally applied.
- **Layout feedback**: The hide buttons for the four notification types were first built as one shared track, then changed to two independent buttons; Simple / Rich first sat below the title and was later moved to the right of the row. This release describes the final layout.
- **Question notification approach**: We first implemented option buttons inside the native notification that answered directly, then removed that on request and replaced it with a read-only option image preview. Clicking the notification or “返回 DSH 选择答案” only returns to DSH; it never answers the pending interaction from the toast.
- **Hide controls not forwarded**: A pre-release check found that the Host omitted `hideControls` when building the helper payload, so “Hide controls” did not affect question notifications. It is now forwarded, and the helper omits the “返回 DSH 选择答案” button when the flag is set.
- **Toast body and option-image height limits**: A Windows toast body is capped at roughly four lines. The helper shrinks its option-image budget according to an estimated body line count; when the body exceeds four lines it breaks the text into four lines with an ellipsis and shows only the top half of the first option card. The line count is estimated (about 22 CJK characters per line), not measured by the system's exact layout.

<a id="modification-source"></a>

## Modification source

> This package is a modified fork of [dsh-plugin-notify-sounds](https://github.com/BillCx330/dsh-plugin-notify-sounds) (forked from upstream v1.9.8; fork repository: [Eiwamiao/dsh-notify-hao](https://github.com/Eiwamiao/dsh-notify-hao)), originally by **`BillCx330`** and distributed under the MIT License; the original copyright and permission notice is in [LICENSE](LICENSE). Uninstall or disable the original `dsh-plugin-notify-sounds` before installing this fork — do not enable both.

> **Renamed:** this package was previously published as `dsh-plugin-task-completion-notifications`. Uninstall the old package before installing `dsh-notify-hao`; do not enable both.
