# 更新记录

[English](CHANGELOG.md)

## v1.1.0 - 2026-12-15

插件包名与仓库更名为 `dsh-plugin-task-completion-notifications`；旧包名 `dsh-plugin-notify-sounds-hao` 已弃用。已有设置、路由与功能保持不变。

## v1.0.0 - 2026-12-15

基于 `dsh-plugin-notify-sounds` v1.9.8 的修改版：

- 系统通知默认开启。
- 「仅在离开页面时提示」下新增按模式独立保存的「启用提示音」「启用弹窗」「弹窗显示时间」。
- 弹窗显示时间只接受 0 或正整数；0 表示插件不主动关闭通知。
- 点击系统通知会打开该提醒所属的会话。
- 调整了设置页缩进与“秒”单位显示。
