[![查看GitHub主页](btn-github.zh.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main) [![查看使用说明](btn-readme.zh.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main#dsh-notify-hao-usage) [![查看完整更新日志](btn-changelog.zh.svg)](https://github.com/Eiwamiao/dsh-notify-hao/tree/main#dsh-notify-hao-changelog)

## 使用教程

1. 进入 **设置 → 通知**（位于「通用设置」与「模型」之间）。
2. 决定提醒时机：打开「仅在离开页面时提示」后，只在页面不可见或失焦时提醒；关闭后始终按当前模式提醒。离开模式与始终模式各自保存提示音、弹窗与弹窗显示时间。
3. 设置提示音：在「提示音」区域打开当前模式的「启用提示音」，调整音量，并为审批、提问、完成分别选择音效。点「试听」可以预览，选「无」可关闭某一类提示音。
4. 设置弹窗：在「弹窗」区域打开当前模式的「启用弹窗通知」，并设置弹窗显示时间（0 表示插件不主动关闭）。首次开启会申请系统通知权限；Windows 上的审批通知会使用带「拒绝」「允许一次」按钮的原生交互通知（helper 可用时）。
5. 添加自定义音效：在「其它」区域添加，最多 3 个；支持 mp3 / wav / ogg / m4a / flac，每个不超过 3MB、时长 0.15–15 秒，不能是静音文件。添加后可在上面的选音菜单中选用。
6. 其它选项：同一区域还可以开关子智能体提醒与窗口标题提醒，设置重复提醒间隔、静音时段，以及是否自动检查更新。
7. 想完全停用通知：在 DSH 左侧栏「插件」页停用本插件；只想关掉某一类提醒时，使用对应的功能开关即可。

点击系统通知会回到窗口并打开对应对话。安装或升级时，在左侧栏「插件」里安装 `dsh-notify-hao@<版本>`；有新版本时在本插件详情页点「更新到 <版本>」。

## 更新日志（最新）

### v1.3.0（2026-12-19）

**版本号说明**：本版按发布者指定直接发布 `v1.3.0`，`v1.2.0` / `1.2.x` 未发布（跳过）。

#### 插件优化

- 新增 Windows 原生审批通知：Windows 上的 `approval` 请求会显示带「拒绝」「允许一次」按钮的 Windows App SDK 交互通知，按钮结果通过 `PendingApproval.answer` 回写，和 DSH 审批卡共用同一个待处理对象。helper 不可用、启动失败、非 Windows 或另一个原生审批正在等待时，回退普通系统通知；同一审批的重试复用 active job。
- 原生审批通知使用当前模式的「弹窗显示时间」；离开模式与始终模式的默认值都是 60 秒，0 仍表示插件不主动关闭。到点按 tag/group 移除通知。
- helper 用 `SHQueryUserNotificationState` 选择场景：状态 5（`QUNS_ACCEPTS_NOTIFICATIONS`）用 `Reminder`，其它状态或查询失败用 `Urgent`（系统不支持时退回 `Reminder`）。B 站客户端真正全屏时状态是 2，退出全屏后才回到 5。
- helper 通过 `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)` 注册通知显示名与图标，通知里不再显示 `DshNotifyNativePrototype`。
- 通知标题按类型带图标：提问 `❓`、审批/决策 `❗`、任务完成 `✅`。
- helper 会把每次运行的 `START`、`STATE`、`SCENARIO`、`SETTING`、`FOCUS`、`EXISTING`、`CANCEL`、`RESULT` 等诊断信息写入 `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log`（不记录标题和正文，超过 512KB 轮换为 `.old`）。
- 将 Windows 原生审批 helper 正式纳入 npm 包：csproj 改用 `Microsoft.WindowsAppSDK.Foundation` 2.7.2，只带通知所需组件；完整自包含输出（`native/win-x64`，264 个文件、约 124 MiB）列入 `package.json` 的 `files`，`pnpm pack` 的 tarball 约 49.95 MB。实际 tarball 解包后的 helper 已分别验证 `STATE 5 → Reminder` 与 `STATE 2 → Urgent`。

#### 排版优化

- 无。

#### bug修复

- 修复全屏下审批通知只有提示音、没有横幅的问题：全屏时不再使用会被 Windows 抑制的 `Reminder`，改用 `Urgent`。
- 修复连续审批时的丢横幅问题：在 DSH 界面回答审批后，旧 helper 原本不会收到通知，会一直占着唯一的 native slot 到超时；此时下一个审批会收到 409，并回退为全屏下会被隐藏的普通 Web Notification。现在 Client 会通知 Host 向旧 helper 发送 `cancel`，helper 清理通知并立即退出，释放 slot。
- 修复同一审批因状态快照刷新产生新对象而被误认为新审批、重复尝试启动 helper 并触发 409 回退的问题；判断改用稳定的 `approvalKey`。
- 修复原生通知曾显示 helper 文件名 `DshNotifyNativePrototype`、且图标不是 DSH 图标的问题。

#### github界面更新

- 无。

#### 遇到的问题与解决

- **全屏提醒策略**：先试过 `Reminder`，普通桌面能留 60 秒，但全屏实测只有提示音不弹横幅；后来改用 `Urgent`（Windows 约 10 秒后会把横幅收进通知中心，helper 仍会保留通知到设定时间）。最终按 Windows 状态自动选择场景。
- **全屏判断误读**：排查时曾把“退出全屏瞬间状态变成 5、窗口矩形还没更新”误当成“全屏期间 state 会从 2 变 5”，并加过前台窗口矩形兜底；确认误读后已回退（`d6bfeeb` 加入、`e69deac` 移除）。真实全屏是 state 2，不要靠等 state 5 或窗口矩形来判断全屏。
- **窗口操作干扰测试**：全屏测试时用 CUA 切会话或点输入框会破坏全屏；后来只用只读的状态检测，不再操作窗口。
- **连续审批 409**：确认过时间线：在 DSH 界面点「允许一次」不会通知 helper，旧 helper 继续占 slot，新审批因此回退成普通通知。修复后用日志验证了 `CANCEL → RESULT cancelled`，随后新 helper 正常 `STATE 2 → urgent → SHOWN`。完整过程见 [事故记录](https://github.com/Eiwamiao/dsh-notify-hao/blob/main/prototype/windows-approval-helper/INCIDENT-2026-12-19.md)。
- **Windows 11 全屏隐私视图**：全屏下 `Urgent` 可能先显示「新的重要通知 / 查看通知」，点开后才有正文和按钮；这不是插件丢按钮。
- **仍未定位的一次异常**：`16:24:23` 那次 helper 记录了 `STATE 2 / SCENARIO urgent / SHOWN`，Windows 通知平台也收到并投递了，但用户没有看到横幅，60 秒内也没有任何点击。这次与连续审批 409 不同，原因尚未确认；后续已增加 `SETTING`、`FOCUS`、`EXISTING` 等日志供再次复现时对比。
- **helper 打包体积**：直接引用完整 `Microsoft.WindowsAppSDK` 元包会带入未使用的 WinUI / AI / ML / Search / Widgets，自包含输出约 232 MiB（520 个文件）；改为只引用 `Microsoft.WindowsAppSDK.Foundation` 后降到约 124 MiB（264 个文件），实际 `pnpm pack` tarball 为 49.95 MB，低于 npm 约 100 MB 的发布限制。已从生成的 tarball 解包并运行 helper，验证两种场景都正常。
