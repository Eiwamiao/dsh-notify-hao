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

## 更新日志

### v1.3.0 - 2026-12-19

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

### v1.1.0 - 2026-12-18

#### 插件优化

- 包名由 `dsh-plugin-task-completion-notifications` 改为 `dsh-notify-hao`；设置命名空间、路由、自定义音频存储目录、CSS 标识、通知标签和多窗口通信键由 `notify-sounds` 统一改为 `notify-hao`。旧设置不迁移。
- 取消页面内的整体总开关后，停止全部通知改为在 DSH 插件页停用插件；提示音、弹窗、窗口标题提醒和重复提醒各自仍保留独立开关。
- 打开当前模式的「启用弹窗通知」时申请系统通知权限，并在该行下方显示授权状态；权限被拒绝或不可用时只影响弹窗，不影响提示音、窗口标题提醒等功能。
- 旧配置中的 `enabled: false` 会迁移为两套模式的提示音与弹窗、窗口标题提醒和重复提醒都关闭；`systemNotify: false` 会迁移为两套模式的弹窗都关闭。迁移完成前旧值仍作为运行时的兼容关闭标记。

#### 排版优化

- 设置页入口和页面标题由「提示音」改为「通知」，英文界面为 “Notifications”。
- 放大「通知」页面标题，并移除标题下的页面简介。
- 设置项分成四个区域：「仅在离开页面时提示」「弹窗」「提示音」「其它」；「弹窗」「提示音」「其它」是带细边框、圆角和 DSH 卡片底色的卡片，「仅在离开页面时提示」不加边框。
- 「仅在离开页面时提示」的说明改为正文色、分两行显示，并在左侧增加一条短的主题色装饰竖线。
- 移除弹窗与提示音开关行的遗留缩进，使卡片内各行统一左对齐。
- 删除页面内的「启用通知」「系统通知」两个总开关；系统通知权限状态移到当前模式的「启用弹窗通知」行下方。
- 将「启用弹窗」改名为「启用弹窗通知」，并删除弹窗与提示音相关控件下的说明小字（包括音量与三种触发音效）。
- 自定义音效说明补全为：支持 mp3 / wav / ogg / m4a / flac，最多 3 个，每个不超过 3MB、时长 0.15–15 秒、不能静音或近乎无声。
- 审批、提问、完成三个选音下拉菜单最上方均新增「无」（英文为 “None”），并去掉原来的底部「无声」项；自定义音效说明改为「添加后即可在上面选用。……」。

#### bug修复

- 修复新命名空间下默认音量 60% 会立即被减半成 30% 的问题：重置了 `notify-hao` 命名空间的音量缩放迁移标记。
- 修复三个「试听」按钮因所选音效名称长短不同而左右错位的问题：选音下拉改为固定列宽，较长名称省略显示并提供完整名称提示。
- 修复自定义音效说明没有写全实际限制（FLAC、3MB、0.15 秒下限、静音文件会被拒绝）的问题。

#### github界面更新

- 中英文 README 的标题、npm 版本/下载徽章、npm 链接和安装命令全部改为 `dsh-notify-hao` / `dsh-notify-hao@1.1.0`；加入改名说明，提醒安装新包前先卸载旧包。
- README 的功能与设置说明同步更新：移除总开关相关描述，更新权限、弹窗、提示音和自定义音效限制的说明。
- 发布后把 GitHub 仓库改名为 `dsh-notify-hao`，同步包内的 repository / homepage / bugs 字段以及 README、AGENTS 中的仓库链接；填写仓库简介、Homepage 和 topics，并创建 GitHub Release `v1.1.0`。
- README 默认页改为中文：`README.md` 使用中文，英文版改为 `README.en.md`，删除 `README.zh.md`；同步语言切换链接和打包文件清单。
- 中英文 README 顶部加入设置页截图，标题、徽章和语言切换居中；截图换成更紧凑的 `assets/notify-settings-screen-shot.png`。
- 中文 README 的 Changelog 徽章和标题改为「更新日志」，英文版保持 “Changelog”。
- README 更新日志区改为只展示最新一版，标题改为「更新日志（最新）」，右侧只保留一个「查看全部更新日志」徽章；移除原先标题右侧的两个语言跳转徽章。
- 将来源声明和改名说明移到更新日志之后，并在顶部徽章下新增「修改来源」徽章和大标题。
- 更新 README 顶部标语、功能简介和安装说明；给标语、简介和安装说明左侧加一条紫色装饰竖线，正文保持正常文字颜色。

### v1.0.0 - 2026-12-15

首个以 `dsh-plugin-task-completion-notifications` 包名发布的版本（由 `dsh-plugin-notify-sounds-hao` 更名而来）。基于 `dsh-plugin-notify-sounds` v1.9.8 的修改版。

#### 插件优化

- 系统通知默认开启。
- 「仅在离开页面时提示」下新增按模式独立保存的「启用提示音」「启用弹窗」「弹窗显示时间」；离开模式默认：提示音开、弹窗关、显示 1 秒；始终模式默认：提示音开、弹窗开、显示 10 秒。
- 弹窗显示时间只接受 0 或正整数；0 表示插件不主动关闭通知。输入非法值后恢复为上次保存的有效值。
- 点击系统通知会打开该提醒所属的会话，同时保留原有的宿主唤窗逻辑。
- 「系统通知」开启后不再要求 DSH 窗口失焦或页面隐藏才弹窗；只想在离开页面时提醒，可打开「仅在离开页面时提示」。

#### 排版优化

- 在「仅在离开页面时提示」下新增三行：子项「启用提示音」「启用弹窗」以及「启用弹窗」下方的数值输入框「弹窗显示时间」，并给子项增加缩进。
- 「启用弹窗」关闭时，「弹窗显示时间」整行变灰，输入框禁用。
- 删除「单位：秒」这一行说明，将「秒」直接显示在数值输入框内。

#### bug修复

- 修复开启「系统通知」时，DSH 窗口在前台/聚焦状态只有提示音、不弹系统通知的问题：移除了系统通知对 `pageIsAway()` 的额外限制。
- 修复设置页新增子项缩进不足、以及「秒」单位只以额外一行说明显示的问题。

#### github界面更新

- 中英文 README 更新包名、仓库链接、安装命令和新增设置说明。
- README 的更新记录只保留本版，删除原作者旧版本更新记录；补充上游版本与修改版仓库来源说明，作者 `BillCx330` 改为加粗行内代码。
- README 顶部新增 Changelog 跳转徽章并添加 `#changelog` 锚点；新增完整更新日志按钮和 `CHANGELOG.md`，随后拆成中英文两份、加入语言切换链接，并把跳转按钮移到更新日志标题右侧。
- 新建 `AGENTS.md` 维护规范；`package.json` 的 `files` 加入中英文 CHANGELOG。
- 仓库从多插件的 `Eiwamiao/DSH` 改为单插件仓库，重命名为 `dsh-plugin-task-completion-notifications`，将分支快进合并到 `main` 并更新 remote、仓库链接和包内 repository / homepage / bugs 字段。
- 创建 GitHub Release `v1.0.0`，包含中英文说明和 `.tgz` 附件。
