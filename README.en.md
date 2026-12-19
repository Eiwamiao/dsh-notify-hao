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
dsh-notify-hao@1.1.0
```

---

## 🎨 Consistent with DSH's design language

Every visual detail of the settings section comes from DSH's own design system: row geometry, dividers, type sizes and spacing use the official design tokens, the sound picker is the official `Menu` primitive, the icons come from the official family, and the layout follows the native text-left, control-right row shape. Installing it does not introduce a visually disjoint third-party block into your settings.

## ✨ What it can do

| What | What you get |
|---|---|
| **Your decision is needed** | A chime when the agent raises an approval, a plan review, or a question — separate sounds for approvals and questions |
| **Task finished** | A chime when a session goes from running to idle |
| **Pop-up alerts** | An OS notification whenever the agent needs a decision or finishes a task (body is the approval reason or the question itself; **click to return to the window and open that conversation**); the title puts a type icon before the conversation name: `❓` for a question, `❗` for an approval/decision, `✅` for completion. This includes while the window is minimised, covered, or merely unfocused. On Windows, approval requests with the native helper available use a native interactive notification with 「拒绝」/「允许一次」 buttons; a button click answers the approval directly. Plus a mark on the window title (the taskbar on Windows; the Window menu, Mission Control and the Dock's window list on macOS) |
| **Missed it? It reminds again** | Unanswered decisions re-ping every 1/5/15/30 minutes — and **stop for good once you have seen them**, even if you switch away again |
| **Only what you care about** | Sub-agents (background tasks) are completely silent by default — only your own conversation is announced |
| **Quiet when it should be** | Quiet hours (e.g. 22:00–08:00, wrapping past midnight), notify-only-when-away, individual sound and popup switches, or disable the whole plugin from the Plugins page |
| **Your sound, your way** | Nine built-in sounds, levelled to each other; **up to three of your own clips**, named and assignable to any alert (mp3 / wav / ogg / m4a / flac, up to 15s and 3MB each, at least 0.15s and not silent); volume — each feature with its own toggle |
| **Update checks** | Checks npm and its mainland mirror in parallel for a newer version and gives the shortest route for your shell: **0.2.2 and later update in place from the Plugins panel**; 0.2.1 and earlier get the uninstall-and-add steps; a web profile gets the command line. A failed check lists what each source reported, and the row also flags an install the profile's lockfile does not match |

## 💡 Why

DSH tells you things visually — status dots, sidebar marks. The moment you switch to another window, you can neither see nor hear anything, while the agent may be stuck waiting for one sentence from you.

This plugin turns "it is waiting for you" and "it is done" into sound. With system notifications and the title mark you know what happened even while away; and once you come back and see it, it goes quiet — the repeat reminder only chases decisions you have **never** seen.

## 🔔 Sounds

Bell · Chime · Ding · Drop · Pulse · Arc · Coin · Success · Knock — nine built-in sounds, all synthesized live with Web Audio: no audio files, no network requests.

Or upload your own audio (mp3 / wav / ogg / m4a / flac, up to 15s and 3MB each, at least 0.15s and not silent, validated and loudness-normalized), or pick "None" for notifications only. Each trigger (approval / question / completion) gets its own sound, with preview right in the settings.

## ⚙️ Settings

Settings → **Notifications** (between General and Models). Every feature has its own toggle, styled exactly like DSH's own preference pages:

volume · per-trigger sounds with preview · sub-agent alerts · window title alert · repeat interval · quiet hours · away-only mode · up to three named clips of your own · update checks (upgrades happen in the Plugins panel)

The page is split into four sections: “Only when you are away from the page” is unboxed and its description uses the primary text color across two lines; “Popups”, “Sounds”, and “Other” are thin-bordered cards. The first section holds the mode switch; “Popups” holds the current mode's “Enable popup notifications” and “Popup display time”; “Sounds” holds that mode's “Enable sound”, volume, trigger sounds, and custom sounds. The away mode and the always mode each save their own set. Fresh defaults: away mode on — sound on, popup off, 60 seconds; always mode — sound on, popup on, 60 seconds. Popup display time accepts 0 or a positive integer; 0 means the plugin does not close the notification itself. On Windows, a native interactive approval notification also uses the current mode's “Popup display time”; the helper removes it when that time expires. The helper checks the Windows notification state first: a normal desktop uses the Reminder scenario so the banner stays until handled or removed; a full-screen/presentation state uses Urgent so the banner can still appear (Windows may move it into the notification centre after about 10 seconds, but it stays there until its display time expires). The settings page has no extra overall switch: to stop using notifications, disable the plugin from the DSH Plugins page; to silence just one kind of alert, use that feature's own switch. Turning on the current mode's “Enable popup notifications” requests OS-notification permission and shows its status under the row; when permission is denied or unavailable, only the OS popup is skipped and sounds, title marks, and other features keep working.

Everything applies immediately — no restart needed.

## 📦 Install

### 🖱️ Simplest: two clicks inside DSH (recommended)

1. In DSH open the **Plugins** panel in the left sidebar and press **Add plugin**;
2. Paste the package name **with a version** (this plugin is published on [npm](https://www.npmjs.com/package/dsh-notify-hao)):

   ```
   dsh-notify-hao@1.1.0
   ```

   Do not drop the version: pnpm's `minimumReleaseAge` policy keeps a release younger than 24 hours out of automatic resolution, so the bare name resolves to the previous one. The current version is on [npm](https://www.npmjs.com/package/dsh-notify-hao?activeTab=versions).
   (A local directory path works too, but it pins no version.)
3. Press **Install**, then **restart DSH** once.

The "install source" dropdown above the box picks the download mirror (mainland China mirror by default; leave it alone unless downloads are slow). DSH warns that a plugin runs with your permissions — this one only reads session state and plays sounds locally. Its only outbound requests are the update check, which asks npm and its mainland mirror in parallel (at most one real check a day, and it can be switched off in Settings); clicking a notification asks **your own DSH** to raise the window and open that conversation, and nothing else leaves the machine.

### ⬆️ Upgrading

**Upgrades are installed by the package manager**, so the profile's lockfile moves with the files — a DSH plugin cannot install its own update durably (the manager refuses a package that is already declared, and its remove-then-install step unloads the very code that would finish the install). The plugin therefore only *checks*, and tells you where to install:

- **0.2.2 and later**: **Plugins** in the sidebar → the row shows its version state, click update (no uninstall-and-add).
- **0.2.1 and earlier**: **Plugins** in the left sidebar → uninstall this plugin under *Installed plugins* → **Add plugin** → paste `dsh-notify-hao@<version>` → Install → restart DSH. (Keep the version: pnpm's `minimumReleaseAge` policy keeps a freshly published version out of automatic resolution for its first 24 hours, so the bare name can resolve to the previous release.)

Uninstalling keeps your settings: preferences and uploaded audio live in the profile (`cordis.patch.yml` and `notify-hao/sounds/`), so a reinstall restores them — including a clip migrated out of a pre-1.9.0 install.
- **On a `web` profile**: `dsh plugin --profile <your profile> add dsh-notify-hao@<version>`.

The update row also warns when the running version is not what the profile's lockfile records — the state left behind by the pre-1.8.0 self-updater. One reinstall through the package manager fixes it for good.

### 🛠️ Other ways

**Command line** — one command against the profile you actually use:

```sh
dsh plugin --profile <your profile> add dsh-notify-hao@1.1.0
```

**Local tarball** — in the package directory run `pnpm pack` to create the `.tgz`, then install it by its **path on disk**:

```sh
dsh plugin --profile <your profile> add ./dsh-notify-hao-1.1.0.tgz
```

(`dsh plugin add` hands its argument straight to the package manager, so it takes a local file path — a download URL will not work.)

**Local directory** — for development or trying unreleased changes:

```sh
dsh plugin --profile <your profile> add ./dsh-notify-hao
```

**By hand** — add `"dsh-notify-hao": "1.1.0"` to `dependencies` in the profile's `package.json`, append `"dsh-notify-hao"` to `dsh.profile.bundles`, then run a package install (e.g. `pnpm install`) in the profile directory so the dependency lands in `node_modules`.

The command line writes `dsh.profile.bundles` and installs the dependency for you. The package ships prebuilt artifacts and declares no lifecycle scripts, so nothing is built at install time. **Restart DSH** after installing (everyday upgrades that touch only the client half hot-reload).

## ⚠️ Known limitations

- **Where custom audio lives**: each file is stored by content hash under `profiles/<profile>/notify-hao/sounds/<sha256>.<ext>`, and the config keeps only its name. **Back up (or move) the whole profile directory** — copying `cordis.patch.yml` alone does not carry the audio. After uninstalling, at most the last file stays behind (a few hundred KB).
- **Hand-edited config**: preferences live in the profile's `cordis.patch.yml`; values must match the schema (volume 0–100, a preset id, `HH:MM` times) or the plugin declines to load — just fix the value. The settings UI only ever writes valid values.
- **Upgrades are installed by the package manager, not by the plugin**: 1.8.0 removed the self-installer (writing files in place never updated the profile's lockfile, so the next plugin install silently restored the old version). The update row still checks npm and its mainland mirror and reports a newer version, then gives the shortest route for your shell: **0.2.2 and later click Update in the Plugins panel**; 0.2.1 and earlier uninstall and add again; a web profile runs `dsh plugin add`.
- **Versions up to 1.7.0** reach 1.8.0 through their own updater (1.8.0 keeps the same seven filenames), but that arrival is not registered with pnpm: reinstall once through the package manager as above and every later upgrade stays in place. Versions up to 1.6.9 cannot install a release that adds a file — their fixed whitelist refuses it safely; the same one-time reinstall fixes that too.
- **Multiple windows** elect one page to speak (since 1.7.0): sounds, system notifications and repeat reminders therefore fire once for the whole GUI, not once per window. Title marks stay per-window, because each window has its own title. If the speaking page closes or crashes, another takes over within seconds.
- **Where the macOS title mark shows up**: the Desktop hides the title-bar text by the platform's own convention (`titleBarStyle: "hiddenInset"`), so the mark is not drawn on the bar. It is still the window's real title, so it appears in the Window menu, the Mission Control / App Exposé window labels, and the Dock icon's window list ("Waiting for you <session> — DeepSeek Harness"). The switch works as usual, and the settings row says where to look; "Finished" is still unread news and retires when you return.
- **Click-to-return** is fully implemented and tested on Windows; macOS / Linux fall back to the system deep link and are unverified. The in-app conversation jump is a Client navigation and does not depend on that OS focus route.
- **A click is slower when the window was closed to the tray**: that case goes through the deep link so Electron can `show()` the window itself (otherwise the frame comes back while the page stays paused) — about 0.5–1.5s slower. On the welcome screen the deep link may do nothing.
- **Third-party desktop wrappers** (e.g. DSH NEXT) register no `dsh://` protocol and expose no focus API, so clicking a notification cannot return you to the window there — the gap is on the host side, not something a plugin can close.
- **The window is found by its title** — deliberately without inspecting other processes (that trips security software). If DSH ever changes its title format, click-to-return silently stops working; sounds and notifications are unaffected.
- **The nav glyph** depends on the settings panel's DOM structure and silently falls back to the official gear after a DSH redesign — cosmetic only.
- **Notification permission** is granted on the Desktop; under restrictive policies the row shows how to allow it manually, everything else keeps working.
- **macOS system notifications**: the desktop shell grants every permission request, so settings always say "granted" — whether a banner actually appears is up to macOS (System Settings → Notifications → DeepSeek Harness), and unsigned development builds may fail silently. "It says granted but nothing shows" is usually not this plugin.
- **Popup display time** is the number of seconds the plugin waits before calling `Notification.close()` (0 means the plugin never closes it itself); a native Windows approval notification is removed by the helper at the same deadline. The helper picks the scenario from the Windows notification state: Reminder on a normal desktop (the banner stays until handled or removed), Urgent for a full-screen/presentation state (the banner can appear, but Windows may move it into the notification centre after about 10 seconds).
- **Windows native approval buttons (test branch)**: Windows `approval` requests use a Windows App SDK interactive notification when the native helper is available, with 「拒绝」/「允许一次」 buttons that answer the same DSH pending approval directly. If an approval is answered in the DSH UI, the Client asks the old helper to remove its notification and exit, releasing the single native slot so a later request can still use the native path. A missing helper, a non-Windows host, or a genuinely concurrent native approval falls back to the normal system notification. This is not in the npm package yet; the test branch has added the complete Foundation-only self-contained helper in `native/win-x64` to `package.json`'s `files` (`pnpm pack` is about 49.95 MB) and verified it by extracting and running it from the actual tarball.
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
- **Scenario chosen from state**: the helper calls `SHQueryUserNotificationState`; state 5 (`QUNS_ACCEPTS_NOTIFICATIONS`) selects `Reminder`, while any other state or a failed query selects `Urgent`. With the Bilibili desktop client actually full-screen we measured state 2, and state returned to 5 only after leaving full-screen, so do not test full-screen by waiting for state 5. In Windows 11's full-screen privacy view, the `Urgent` buttons are visible only after clicking “View notification”.
- **Title mark**: prefix add/remove only, so DSH's own title management is untouched; the written prefix is remembered verbatim, so a language switch neither stacks nor leaks it. "Finished" is unread news — set by a finish that happens while the page is hidden, retired when you return — not a standing idle fact, so it does not reappear on every later switch-away. The macOS Desktop draws no title-bar text by the platform's convention, so the same mark is read from the Window menu, Mission Control and the Dock's window list (see Known limitations); the switch stays available there and only the row's copy says where to look.
- **Quiet hours mean forgotten, not queued**: a decision or finish that arrives during the quiet range is not recorded at all — no sound, no notification, no title mark — and nothing that was missed overnight is delivered when the window ends.
- **Cooldown and robustness**: the same trigger does not fire twice within 2s for the same session (a second conversation's decision still rings); volume is guarded with `Number.isFinite` (a hand-edited `.nan` falls back to the default); a refused write snaps the control back and shows an error row; toggles disable mid-write against double-tap races.
- **The volume slider** is uncontrolled: dragging paints one CSS custom property and only the release commits, so it never stutters or snaps back.
- **Theme and layout**: `--dsw-alias-*` tokens throughout, section and row geometry copied from the official preference pages; sound pickers use the official `Menu` dropdown so nothing scrolls sideways.

<a id="changelog"></a>

## 📜 Changelog (Latest) [![View full changelog](https://img.shields.io/badge/View_full_changelog-6b7280)](CHANGELOG.md)

### v1.1.0 (2026-12-18)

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

#### Problems encountered and how they were resolved

- **Overlapping master switches**: “Enable notifications”, “System notifications”, and the per-mode “Enable popup” overlapped and were hard to understand. After discussion the two master switches were removed: stopping everything is now the DSH Plugins page, and permission requests moved to “Enable popup notifications”; old `enabled` / `systemNotify` values were migrated.
- **Rename decision**: we first considered keeping the `notify-sounds` namespace to avoid config migration, then confirmed there was only one user and renamed everything to `notify-hao` (old settings are not migrated). The new namespace's volume migration marker was reset to fix the 60%→30% halving.
- **Custom-sound limits**: after the user checked, the old caption was missing FLAC, 3MB, the 0.15 second minimum, and the silent-file limit; the caption and error messages now match the real validation.
- **Local test installation**: before release the local profile used a repo link; switching back to the npm package left the old link behind, so pnpm repeatedly moved temporary directories to `.ignored` and installs hung. Cleaning the leftovers and restarting DSH fixed it; fresh installs are unaffected.
- **npm publish delay**: querying `dsh-notify-hao@1.1.0` shortly after publishing still returned 404; after npm propagated it, the release was confirmed online with `latest` at `1.1.0`.
- **GitHub still stale after release**: after the npm rename, the GitHub repo name, About, and Release were still old; the repo was renamed, links updated, and the `v1.1.0` Release added.

<a id="modification-source"></a>

## Modification source

> This package is a modified fork of [dsh-plugin-notify-sounds](https://github.com/BillCx330/dsh-plugin-notify-sounds) (forked from upstream v1.9.8; fork repository: [Eiwamiao/dsh-notify-hao](https://github.com/Eiwamiao/dsh-notify-hao)), originally by **`BillCx330`** and distributed under the MIT License; the original copyright and permission notice is in [LICENSE](LICENSE). Uninstall or disable the original `dsh-plugin-notify-sounds` before installing this fork — do not enable both.

> **Renamed:** this package was previously published as `dsh-plugin-task-completion-notifications`. Uninstall the old package before installing `dsh-notify-hao`; do not enable both.
