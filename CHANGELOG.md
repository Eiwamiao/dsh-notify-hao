# Changelog

[中文](CHANGELOG.zh.md)

## Unreleased

- Renamed the settings entry and page heading from “Sounds” / “Notification sounds” to “Notifications” (Chinese: “通知”).
- The three Preview buttons for approval, question, and completion alerts stay aligned regardless of the selected sound's name length.
- Updated the master switch copy to “Enable notifications” and “Turn off to stop all notifications”.
- Merged the separate System notifications switch into Enable notifications: turning the master switch on requests notification permission, and OS popups are gated by the master switch plus the current mode's Enable popup. Legacy `systemNotify: false` preferences migrate to both mode popup switches off.
- Enlarged the Notifications page heading and rewrote its introduction.

## v1.0.0 - 2026-12-15

First release as `dsh-plugin-task-completion-notifications` (renamed from `dsh-plugin-notify-sounds-hao`). Modified fork of `dsh-plugin-notify-sounds` v1.9.8:

- System notifications are on by default.
- Under "Only when you are away from the page", "Enable sound", "Enable popup", and "Popup display time" are saved independently for the away mode and the always mode.
- Popup display time accepts only 0 or a positive integer; 0 means the plugin does not close the notification itself.
- Clicking a system notification also opens the conversation the alert belongs to.
- Settings indentation and the in-field unit display were adjusted.
