# Changelog

[中文](CHANGELOG.zh.md)

## v1.1.0 - 2026-12-15

Package and repository renamed to `dsh-plugin-task-completion-notifications`. The previous `dsh-plugin-notify-sounds-hao` package name is deprecated; existing settings, routes, and behavior are unchanged.

## v1.0.0 - 2026-12-15

Modified fork of `dsh-plugin-notify-sounds` v1.9.8:

- System notifications are on by default.
- Under "Only when you are away from the page", "Enable sound", "Enable popup", and "Popup display time" are saved independently for the away mode and the always mode.
- Popup display time accepts only 0 or a positive integer; 0 means the plugin does not close the notification itself.
- Clicking a system notification also opens the conversation the alert belongs to.
- Settings indentation and the in-field unit display were adjusted.
