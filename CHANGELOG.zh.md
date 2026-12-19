# 更新日志

[English](CHANGELOG.md)

## 未发布（测试分支）

- 新增 Windows 原生审批通知 helper：`approval` 待审批请求会弹出带「拒绝」「允许一次」按钮的 Windows App SDK 交互通知；点击后通过 `PendingApproval.answer` 回写为 `rejected` 或 `allowed-once`，与 DSH 自己的审批卡共用同一个待处理对象。
- 原生 helper 不可用、启动失败、非 Windows 或另一个原生审批正在等待时回退到普通系统通知；同一审批的重试会复用已启动的 helper，避免重复弹窗。
- 离开模式与始终模式的默认「弹窗显示时间」都改为 60 秒。Windows 原生审批通知会把当前模式的弹窗时间传给 helper：到点按 tag/group 移除通知（0 表示不主动关闭）。helper 用 `SHQueryUserNotificationState` 判断通知环境：普通桌面用 `Reminder`（横幅保持到处理或到期）；全屏/演示等状态用 `Urgent`（全屏可弹，Windows 可能在约 10 秒后把横幅收进通知中心）；查询失败用 `Urgent`。曾直接使用 `Reminder`：普通桌面可停留 60 秒，但全屏实测只有提示音、不弹横幅，所以改成按状态选择。helper 会把每次运行的 `START`、`TIMEOUT`、`STATE`、`SCENARIO`、`SHOWN`、`RESULT` 等写入 `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log`（不记录通知标题和正文），下次排查“全屏有时没有横幅”时先看日志。
- 全屏下 Windows 11 的 `Urgent` 通知使用隐私视图：先显示「新的重要通知」和「查看通知」，点击后才显示正文与「拒绝 / 允许一次」按钮。helper 通过 `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)` 注册显示名和图标，不再显示 `DshNotifyNativePrototype`。
- 修复连续审批时旧 helper 占着唯一原生通知槽位的问题：审批若在 DSH 界面被回答，Client 现在会通知 Host 向旧 helper 发送 `cancel`，helper 移除自己的通知并立即退出。之后的新申请可以继续使用原生通知；不会再因为旧 helper 尚未超时而 409 回退成全屏下看不见的普通 Web Notification。完整前因后果和实测日志见 [事故记录](prototype/windows-approval-helper/INCIDENT-2026-12-19.md)。
- 该功能尚未随 npm 包发布，验证时 helper 放在 profile 的 `native/win-x64` 中；`package.json` 版本号与 `files` 白名单尚未改动。

## v1.1.0 - 2026-12-18

- 包名由 `dsh-plugin-task-completion-notifications` 改为 `dsh-notify-hao`；设置命名空间、路由、自定义音频存储目录、CSS 标识、通知标签以及多窗口通信键由 `notify-sounds` 统一改为 `notify-hao`。旧设置不迁移。
- 新的 `notify-hao` 命名空间不再沿用旧音量缩放迁移标记，避免新配置把默认音量 60% 立即减半成 30%。
- 设置页入口与页面标题由「提示音」改为「通知」（英文界面同步改为 “Notifications”）。
- 审批、提问、完成三项提醒的「试听」按钮保持对齐，不再随所选音效名称长度左右错位。
- 移除设置页的「启用通知」「系统通知」总开关：整体停用由 DSH 插件页负责，提示音、弹窗、窗口标题提醒和重复提醒各自保留独立开关。
- 打开当前模式的「启用弹窗通知」时申请系统通知权限，并在该行下方显示权限状态；权限被拒绝或不可用只影响弹窗。
- 旧配置中的 `enabled: false` 会迁移为两套模式的提示音与弹窗、窗口标题提醒和重复提醒都关闭；`systemNotify: false` 会迁移为两套模式的弹窗都关闭；迁移完成前旧值仍作为运行时的兼容关闭标记。
- 放大「通知」页面标题，并移除标题下的简介文字。
- 将「通知」设置页分成四个区域：「仅在离开页面时提示」「弹窗」「提示音」「其它」；「弹窗」「提示音」「其它」沿用 DSH 设置卡片的细边框与圆角风格，「仅在离开页面时提示」不加边框。
- 移除弹窗与提示音开关行的遗留缩进，使卡片内所有行统一左对齐。
- 将「仅在离开页面时提示」的说明改为正文色并分两行显示，明确弹窗是否启用、弹窗显示时间、提示音是否启用按关闭/开启分别独立保存。
- 在该说明左侧添加一条短的主题色装饰竖线。
- 将「启用弹窗」改为「启用弹窗通知」，并删除弹窗与提示音相关控件下的说明小字（包括音量与三种触发音效）。
- 更新自定义音效说明与文档，写明实际限制：支持 mp3 / wav / ogg / m4a / flac，最多 3 个，每个不超过 3MB、时长 0.15–15 秒且不能静音。
- 三个选音下拉的最上方均加入「无」选项（英文为 “None”），并将自定义音效说明改为「添加后即可在上面选用。……」。

## v1.0.0 - 2026-12-15

首个以 `dsh-plugin-task-completion-notifications` 包名发布的版本（由 `dsh-plugin-notify-sounds-hao` 更名而来）。基于 `dsh-plugin-notify-sounds` v1.9.8 的修改版：

- 系统通知默认开启。
- 「仅在离开页面时提示」下新增按模式独立保存的「启用提示音」「启用弹窗」「弹窗显示时间」。
- 弹窗显示时间只接受 0 或正整数；0 表示插件不主动关闭通知。
- 点击系统通知会打开该提醒所属的会话。
- 调整了设置页缩进与“秒”单位显示。
