# AI 维护规范

本文件面向未来维护本仓库的 AI 助手。开始改动前，先完整阅读本文件、`HANDOFF.md`、`README.md`、`README.en.md`、`CHANGELOG.md`、`CHANGELOG.zh.md` 和 `package.json`。

## 项目定位

- 包名：`dsh-notify-hao`
- 类型：DeepSeek Harness 插件组合包（bundle），同时包含 Host 端和 Client 端
- 来源：基于 `dsh-plugin-notify-sounds` v1.9.8 的修改版
- 仓库：https://github.com/Eiwamiao/dsh-notify-hao
- 当前版本：以 `package.json` 的 `version` 为准
- 许可证：MIT。原版权为 `Copyright (c) 2026 BillCx330`，见 `LICENSE`
- 运行代码是预构建的 `lib/index.js` 和 `lib/client.js`，本仓库没有构建脚本，不要假设有源码目录
- 发布包根目录就是本仓库根目录
- 1.1.0 起包名由 `dsh-plugin-task-completion-notifications` 改为 `dsh-notify-hao`，内部标识由 `notify-sounds` 统一改为 `notify-hao`；旧版本设置不迁移

**重要**：不要同时启用上游 `dsh-plugin-notify-sounds` 和本修改版。两者没有配置冲突保护，可能重复发声、重复弹窗或发生设置冲突。

## 目录与职责

- `package.json`
  - 包名、版本、exports、`files` 白名单
  - `dsh.bundle.patch` 指向 `cordis.patch.yml`
  - `dsh.client` 声明 Client 端和注入依赖
  - `engines.dsh` 声明兼容的 DSH 版本
  - `repository`、`homepage`、`bugs` 指向 `Eiwamiao/dsh-notify-hao`
- `cordis.patch.yml`
  - Host 端 Loader 插入行
  - 当前行 id 为 `notify-hao`，name 为 `dsh-notify-hao`
- `lib/index.js`
  - Host 端
  - 导出 Config schema、更新检查路由、焦点路由、目标模式路由、音频存储路由
  - 更新检查的包名常量是 `UPDATE_PACKAGE`
- `lib/client.js`
  - Client 端，浏览器模块
  - 包括提示音引擎、系统通知、设置页 UI、中英文字典
  - 顶部模块注册的 `id` 必须等于包名
- `README.md` / `README.en.md`
  - 中文、英文说明文档；`README.md` 为默认中文，英文版为 `README.en.md`
  - 两份内容保持同步
- `locale/zh.json` / `locale/en.json`
  - 插件管理器页面的本地化元数据：`meta.description` 是当前界面语言的简介，`meta.detail` 指向该语言的详情文档
  - `package.json` 的 `description` 是中文默认简介；新增语言时两处一起维护
- `docs/DETAIL.zh.md` / `docs/DETAIL.en.md`
  - DSH 插件详情页专用文档，包含使用教程与全部更新日志；与 GitHub README 独立
  - 详情文档与 `locale/*.json` 的 `meta.detail` 必须一起随 `package.json` 的 `files` 分发
  - 具体要求见「插件详情页约定」一节
- `CHANGELOG.md` / `CHANGELOG.zh.md`
  - 英文、中文完整更新日志
  - 两份内容保持同步
- `LICENSE`
  - MIT 许可证，保留原作者的版权和许可声明

## 不可破坏的约定

以下内容没有明确要求时不要改：

1. **包名必须一致**
   修改包名或重命名包时，以下位置必须一起改：
   - `package.json` 的 `name`
   - `cordis.patch.yml` 插入行的 `name`
   - `lib/client.js` 顶部模块注册的 `id`
   - `lib/client.js` 中 `STYLE_TAG_ID` 和 `tag.dataset.plugin`
   - `lib/index.js` 中 `UPDATE_PACKAGE`
   - `lib/client.js` 中更新提示文案里的安装命令包名

2. **配置标识稳定**
   - 设置命名空间保持 `notify-hao`
   - 路由路径保持 `/notify-hao/*`
   - 已存在的配置字段名不要随意重命名
   - 后续版本若必须迁移配置，先明确写出迁移方案，并保留旧字段的读取兼容

3. **中英文同步**
   - `README.md` 与 `README.en.md` 同步
   - `CHANGELOG.md` 与 `CHANGELOG.zh.md` 同步
   - `lib/client.js` 中所有 locale key 必须同时加入 `zh` 和 `en` 字典

4. **保留 DSH 元数据**
   - `package.json` 中的 `dsh.bundle`、`dsh.client`、`exports` 不要破坏
   - `cordis.patch.yml` 的插入行必须存在
   - 发布文件白名单 `files` 必须包含所有运行时需要的文件；新增需要随 npm 分发的文件时要同步加入 `files`

5. **许可证不得随意删除**
   - 保留 `LICENSE`
   - 保留原作者 BillCx330 的版权声明和 MIT 许可声明
   - 可以在保留原声明的前提下追加上游之外的新版权声明，但不能替换或删除原声明
   - README 的修改来源声明（位于更新日志之后，二级标题为「修改来源」/「Modification source」）应继续指向上游项目与当前 fork 仓库

## 当前行为的关键约定

本修改版在 v1.9.8 基础上新增/调整了以下行为，维护时不要破坏：

- 设置页不显示整体的「启用通知」总开关，也不显示独立的「系统通知」开关；整体停用由 DSH 插件页负责，设置页只保留各项功能的独立开关
- 打开当前模式的「启用弹窗通知」时申请系统通知权限，并在该行下方显示权限状态；权限请求被拒绝时写回关闭，不得影响提示音、角标与窗口标题等其他功能
- `enabled` 仅作为旧配置的迁移兼容字段保留：旧值 `false` 会迁移为关闭两套模式的提示音和弹窗、图标角标提醒和重复提醒，随后复位为 `true`；迁移完成前 `enabled === false` 仍作为兼容闸门静音所有自动提醒；不要重新把它显示为设置行
- `systemNotify` 仅作为旧配置的迁移兼容字段保留：旧值 `false` 会迁移为 `alwaysPopup` 与 `awayPopup` 都关闭，随后复位为 `true`；迁移完成前 `systemNotify === false` 仍阻止弹窗；不要重新把它显示为设置行
- `onlyWhenHidden` 默认关闭
- 设置页在「仅在离开页面时提示」下有模式独立设置：`awaySound`、`awayPopup`、`awayPopupSeconds` 与 `alwaysSound`、`alwaysPopup`、`alwaysPopupSeconds`
- 默认值：

  | 模式 | 提示音 | 弹窗 | 弹窗显示时间 |
  |---|---|---|---|
  | 离开模式 | 开 | 关 | 60 秒 |
  | 始终模式 | 开 | 开 | 60 秒 |

- 两种模式的设置各自保存，切换 `onlyWhenHidden` 只切换当前显示的那套，不会覆盖另一套
- 「图标角标提醒」沿用配置字段 `titleFlash`（默认 false）：只控制页面处于后台时任务栏（macOS 为 Dock）图标的数字角标，不控制窗口标题。角标统计非静音待处理数量与按 session 去重的未读完成数量，上限 99；仅 `alertLeader.isLeader()` 的页面写入，回到页面 / 0 时 `clearAppBadge()`。
- 窗口标题由 `windowTitleContent`（默认 `["session"]`，值为 `dsh` / `session` / `status`，按点击顺序、最多两项）和 `windowTitleSeparator`（默认 `default` 或 `space`，后者为三个空格）控制。全不选或所选片段都没有内容时使用 DSH 自身标题；`status` 只在页面处于后台且有待处理 / 未读完成时显示 `待处理` / `已完成`，与 `titleFlash` 相互独立。`hideSessionName` 是未发布的原型旧字段，保留读取兼容但不再显示，也不影响行为。
- `autoRemoveHistory` 默认 false：开启后，进入对话或页面重新可见时清除本插件留在系统通知中心的历史通知（取消 live `Notification`，并向 Host 发 `{cancel:true,cancelAll:true}`）；原生通知收到 `removeAfterActivation` 后会在激活时移除。关闭时按系统默认行为保留。
- 声音开关控制当前模式是否播放提示音
- 弹窗必须同时满足：当前模式的弹窗开关开启，且系统通知权限已授权（权限检查在 `showSystemNotification` 中进行）；权限被拒绝或被撤销时不得影响声音、角标与窗口标题等其他开关
- 弹窗显示时间只接受 `0` 或正整数：
  - `0` 表示插件不主动关闭系统通知
  - 正整数表示在对应秒数后由插件调用 `Notification.close()`；Windows 原生审批通知由 helper 到点调用 `RemoveByTagAndGroupAsync` 移除（tag `dsh-approval`，group `dsh-notify-hao`）
- 当「启用弹窗通知」关闭时，弹窗显示时间输入框禁用并变灰
- 普通弹窗是通过浏览器 `Notification` API 发出的系统通知，不是 DSH 内的自绘弹窗
- Windows 的 `approval` 通知在原生 helper 可用且系统通知权限已授权时，改用 Windows App SDK 的交互式应用通知，带「拒绝」「允许一次」按钮。Host 路由 `/notify-hao/native-approval` 的 `POST {title, body, requestKey}` 启动 helper 并返回 `{id}`，`GET ?id=` 轮询状态；Client 收到 `allowed-once` 或 `rejected` 后调用当前 `pendingInteraction.answer(outcome)`。不另外做「取消」按钮；`cancelled` 仍来自 DSH 中止或外部审批通道
- 原生 helper 是 `native/win-x64/DshNotifyNativePrototype.exe`（也可放 `prototype/windows-approval-helper` 的 Release 构建输出，或用 `DSH_NOTIFY_NATIVE_HELPER` 指定）。它用 `--show` 从 stdin 读第一行 `{title, body, timeoutSeconds}`（可选 `choices`、`reply`、`hideControls`、`removeAfterActivation`），Host 不关闭 stdin，之后可再收到一行 `cancel`；取消时 helper 按 tag/group 移除通知并退出。stdout 输出 `RESULT allowed-once|rejected|expired|cancelled|opened`；任务完成回复另输出 `RESULT reply <base64 UTF-8>`。`choices` 非 null 进入只读提问预览（空数组也进入），`reply: true` 进入回复模式；两者与审批共用这一个 helper 和唯一 slot。`timeoutSeconds` 为 0 时不主动关闭；正整数时到点移除通知并输出 `RESULT expired`。同一时间只允许一个原生 helper 和通知槽：相同 `requestKey` 的重试复用 active job；审批（优先级 3）永不替换，等待审批或新通知优先级低于旧的非审批通知时返回 409 并由 Client 回退普通 `Notification`；旧的非审批通知（提问预览 2、完成回复 1）在优先级不低于它的新通知到来时会被取消，Host 等旧 helper 退出并 Unregister 后再启动新 helper（最多等 3 秒，再 kill 并等 0.5 秒）。`removeAfterActivation: true` 时 helper 在激活后移除该通知。Client 发现已尝试 native 的审批或提问从 pending 列表消失后，会 `POST {cancel:true, requestKey}`，Host 向 helper 的 stdin 写 `cancel\n`，helper 清理通知后退出并释放 slot，后续通知不会因为已解决的旧 helper 仍占 slot 而被 409 回退。`removeAfterActivation` 与 `cancelAll` 由 v1.5.0 引入。**改这段逻辑前先读 `prototype/windows-approval-helper/INCIDENT-2026-12-19.md`；AGENTS 只记当前约束，事故前因后果只在事故记录里。**
- 原生路径只在 helper 不可用、启动失败或 409 等情况下回退 `showSystemNotification`；`Notification.permission` 未授权时仍不弹。Windows 原生通知都使用当前模式的 `popupSeconds`（通过 `timeoutSeconds` 传给 helper）。helper 只用 `SHQueryUserNotificationState` 选择场景：`QUNS_ACCEPTS_NOTIFICATIONS`（5）用 `Reminder`，其它状态或查询失败用 `Urgent`（若支持）。B 站客户端真全屏时状态是 2，退出全屏后才变 5；**不要用等待 state 5 的方式测全屏，也不要用前台窗口矩形做全屏兜底。** 全屏时 Windows 可能在约 10 秒后把横幅收进通知中心。**不要把 Reminder 作为全屏时的场景**：全屏实测中 Reminder 只出提示音不弹横幅（2026-12-19）
- helper 的每次运行都会把 `START`、`TIMEOUT`、`REGISTERED`、`SETTING`、`FOCUS`、`STATE`、`SCENARIO`、`EXISTING before-show/after-show`、`SHOWN`、`ACTIVATION`、`CANCEL`、`RESULT`（含 `remaining` 数）追加到 `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log`；日志不写通知标题、正文和回复内容，超过 512KB 时轮换为 `.old`。`FOCUS` 用未公开的 WNF `WNF_SHEL_QUIETHOURS_ACTIVE_PROFILE_CHANGED` 查询专注配置状态（0=未开启），仅作诊断且异常被吞掉。排查“全屏有时没有横幅”时先看日志：没有对应时间的 `START` → helper 没被调起（先查是否因旧 helper 仍占 slot 被 409 回退）；有 `SCENARIO reminder` → 状态选择不对；`STATE 2 / SCENARIO urgent / SHOWN` 且 `SETTING Enabled`、`FOCUS 0`、`EXISTING after-show>=1` 但没有横幅 → Windows 的通知抑制或显示问题
- 全屏下 Windows 11 的 `Urgent` 通知会先走隐私视图：只显示「新的重要通知」和「查看通知」，不直接显示正文与「拒绝 / 允许一次」按钮；点「查看通知」后才显示完整通知。这是 Windows 行为，不能当作插件丢按钮。
- helper 用 `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)` 给未打包应用注册显示名和图标（`dsh-icon.ico` 随构建输出；缺失则退回无参 `Register()`）；不要再让通知显示 `DshNotifyNativePrototype`
- Windows 原生审批通知的两个按钮带白色 16×16 透明 PNG 图标：「拒绝」用 `dsh-reject.png`（✕）加 `AppNotificationButtonStyle.Critical`（红），「允许一次」用 `dsh-allow.png`（✓）加 `AppNotificationButtonStyle.Success`（绿）；样式调用前用 `IsButtonStyleSupported()` 判断。Windows 只要通知里任一按钮设了图标，就会把整排按钮变成「图标在上、文字在下」并要求所有按钮都有图标，所以 helper 只在两张 PNG 都存在时一起 `SetIcon`，缺失时退回纯文字按钮。两张 PNG 在 `prototype/windows-approval-helper/` 和 `native/win-x64` 各有一份
- 「弹窗内容丰富度」是原 `questionPreview` 字段的界面名称（默认 true = 丰富），用同一轨道上的「简约 / 丰富」分段按钮呈现，放在「弹窗」区域该行右侧；选「简约」时提问通知使用通用文字提示，选「丰富」时在 Windows 走原生提问预览。「启用弹窗个性化」开启时该行禁用并整行变淡，提问通知改由 `hideQuestionContent` / `hideQuestionControls` 独立控制。
- 「弹窗个性化」区域由 `complexityControl`（默认 false）总开关控制，下面四类通知（审批/提问/计划审阅/任务完成）各有 `hide{Type}Content`、`hide{Type}Controls` 两个按钮（默认 false，独立 `<button aria-pressed>`）。总开关关闭时四行整行变淡且按钮禁用；开启后：隐藏内容改用通用标题/提示（提问不发送选项），隐藏交互框隐藏通知内按钮/输入框/提问返回按钮（审批和完成回退到无按钮的普通系统通知，提问仍显示图片预览但不加返回按钮，点击通知仍回 DSH）。计划审阅当前没有通知内交互，`hidePlanReviewControls` 暂不改变显示。
- Windows 原生提问预览：Client 把第一个问题的前 20 个非空选项 label 通过 `choices` 交给 helper（空数组也进入预览模式）；helper 用 `System.Drawing.Common` 画带序号和圆角卡片的 PNG 并 `SetInlineImage`，每项最多两行、超出省略。正文按每行约 22 个汉字估算、最多四行，`FitBodyForToast` 手动截断并在第 4 行末加省略号；正文超过 4 行时图片只画第一张选项卡上半截。预览只读：点击通知或「返回 DSH 选择答案」只回 DSH，不在通知内作答。`hideControls: true` 时不加返回按钮；`hideQuestionContent` 时 Client 发 `choices: []` 并把标题/正文换为通用提示；在 DSH 提交/撤销问题后由 pending 列表差集 `releaseNativeQuestion` POST cancel，helper 清理并返回 `RESULT cancelled`。预览 PNG 写在 `%LOCALAPPDATA%\dsh-notify-hao\question-preview-<pid>.png`，历史文件目前不清理。
- Windows 任务完成回复：非子智能体且 `hideCompletionControls` 不为 true 时，Client 用 `reply: true` 启动原生 helper；helper 加输入框 `reply` 与「发送」按钮，非空文本以 `RESULT reply <base64 UTF-8>` 返回，Host 在 GET 响应中带回 `reply`，Client 通过 `ctx.sessions.scope(sessionId)` 的 conversation `send(reply)` 作为新用户消息发送（不聚焦、不调用 `answer`）。点击通知正文发 `RESULT opened` 回 DSH。helper 不可用、槽被占用、非 Windows 或权限未授权时回退普通系统通知（无输入框）。
- helper 打包：csproj 引用 `Microsoft.WindowsAppSDK.Foundation` 2.7.2（不引用完整 `Microsoft.WindowsAppSDK` 元包，避免多出未用的 WinUI/AI/ML/Search/Widgets）和 `System.Drawing.Common` 8.0.0；构建输出约 124.4 MiB / 268 个文件。完整 Release 构建输出放在仓库 `native/win-x64` 并列入 `package.json` 的 `files`；修改 Program/csproj/图标后要重新构建并整体替换该目录，不能只换 exe。`pnpm pack` 的 tarball 为 52,742,219 字节（约 50.30 MiB，低于 npm 约 100 MB 限制，最大单文件 23.73 MiB）
- 点击系统通知会调用 `ctx.uiWorkspace.openSession(sessionId)` 打开对应会话，并保留原有宿主唤窗请求；`uiWorkspace` 必须保留在 Client 的 `inject` 和 `package.json` 的 `dsh.client.inject` 中
- 系统通知标题在会话名前带类型图标：提问 `❓ `、需要审批/决策 `❗ `、任务完成 `✅ `；没有会话名时图标加在回退标题（「需要你的决策」/「任务完成」）前
- 不要重新加入“只在页面隐藏/失焦时才弹窗”的限制；当前行为是窗口在前台时也按设置弹窗
- 设置页导航入口与页面标题的中文名称为「通知」（英文为 `Notifications`）；三个触发提醒的「试听 / Preview」按钮必须保持对齐，选音下拉使用固定列宽，较长名称省略显示
- 三个选音下拉的「无」（英文 `None`）选项固定在最上方，其后才是预设音效与自定义音效
- 「通知」页面标题字号应大于正文与导航（当前 20px / 28px），标题下当前不显示页面简介
- 设置页按「仅在离开页面时提示」「弹窗」「弹窗个性化」「提示音」「其它」分成五个区域；「仅在离开页面时提示」不加边框，其说明文字使用正文色、分两行显示，并在左侧带一条主题色装饰竖线；「弹窗」「弹窗个性化」「提示音」「其它」是细边框卡片，边框、圆角与底色沿用 DSH 设置卡片令牌；提示音区域包含当前模式的「启用提示音」、音量、三种触发音效与自定义音效；弹窗区域包含当前模式的「启用弹窗通知」「弹窗显示时间」与「弹窗内容丰富度」；「弹窗个性化」区域包含「启用弹窗个性化」开关与四类通知各自的「隐藏内容」「隐藏交互框」按钮；「其它」区域包含图标角标提醒、预览窗口标题显示内容、历史通知从系统通知中心自动移除、子智能体提醒、重复提醒、静音时段与自动检查更新等
- 「启用弹窗通知」标题下不显示说明小字，仅保留权限状态提示；「启用提示音」、音量、三种触发音效标题下也不显示说明小字；自定义音效等其它说明保留
- 自定义音效限制：3 个槽位，单文件不超过 3MB，解码后时长 0.15–15 秒，峰值低于 0.001 的静音文件会被拒绝；格式支持 mp3 / wav / ogg / m4a / flac；界面说明必须体现这些限制
- 设置页各区域内的行内容统一左对齐，不加额外行缩进；“秒”单位样式属于已确认的 UI 约定，修改布局时不要意外破坏

## 插件详情页约定

以下仅适用于 DSH 插件管理器里的 `dsh-notify-hao` 详情页；通过插件仓库的 `locale`、`docs` 与 Client 实现，不修改 DSH 本体。

### 简介

- `locale/zh.json` / `locale/en.json` 的 `meta.description` 按 DSH 当前界面语言显示。
- 中文简介（也是 `package.json` 的 `description` 默认值）固定为：

  > 在DSH中实现像Codex、Grok那样的系统通知！
  >
  > 当决策或任务完成时，你的DSH会提醒你，通过提示音、弹窗（提示音的音效，弹窗显示时间......都由你自己决定！），当你正在别处操作时，DSH也能及时提醒你，点击屏幕右下角弹出的窗口即可迅速返回对话。

- 英文简介是 `locale/en.json` 的对应译文（与 README.en.md 开头一致）。
- DSH 的语言链末尾固定为 English：中文、英文界面分别显示两者的 `meta.description`，其它语言界面回退英文。

### 详细文档

- `locale/*.json` 的 `meta.detail` 分别指向 `docs/DETAIL.zh.md` / `docs/DETAIL.en.md`；它们是 DSH 详情页专用文档，与 GitHub README 独立。GitHub README 不要求展示详情页的「使用教程」或这三个跳转按钮，仍只保留最新一版更新日志。
- 详情文档顶部固定三个本地 SVG 徽章按钮（`docs/btn-*.svg`），按此顺序：
  1. 「查看GitHub主页」→ `https://github.com/Eiwamiao/dsh-notify-hao/tree/main`
  2. 「查看使用说明」→ 详情文档内的「使用教程」/「Usage guide」
  3. 「查看完整更新日志」→ 详情文档内的「更新日志」/「Changelog」
- 详情页不放设置页截图；截图仍只用在 README 顶部（`assets/notify-settings-screen-shot.png`）。
- 文档必须包含 `## 使用教程` / `## Usage guide` 与 `## 更新日志` / `## Changelog`。
- 更新日志展示**全部版本**（不是只最新一版，目前为 v1.5.0、v1.4.0、v1.3.1、v1.3.0、v1.1.0、v1.0.0），从完整的 `CHANGELOG.zh.md` / `CHANGELOG.md` 同步：版本与各分节标题各降一级（`### vX.Y.Z - 日期`、`#### …`）。但每版的「遇到的问题与解决」/「Problems encountered and how they were resolved」一节**不放进详情页**；完整 CHANGELOG 文件仍保留这一节。
- DSH 的 Markdown 只渲染绝对 HTTP(S) 链接，不把纯 `#` 相对链接渲染成链接。后两个按钮在 Markdown 中用绝对 GitHub URL 加片段 `#dsh-notify-hao-usage` / `#dsh-notify-hao-changelog`；`lib/client.js` 的 `installPluginDetailJumpLinks` 在自己的详情页里截获点击，按标题文字（中英文）滚到对应标题，使用 `scrollIntoView({ block: "start", behavior: "smooth" })`。标题找不到时回退到 GitHub 链接；带修饰键或非左键的点击不拦截。
- 点击插件卡片进入详情后要从顶部开始：`installPluginDetailScrollReset` 在下一帧把 `[data-plugin-body]` 的 `scrollTop` 置 0（仅点击 `data-plugin-package="dsh-notify-hao"` 后生效）。
- `locale` 与 `docs` 必须在 `package.json` 的 `files` 中随包分发。

## 沟通约定

- 不要把流程性状态当作每轮汇报的固定内容反复强调（例如当前分支名、改动是否已提交、`main` 是否动过、`package.json` 的版本是否改过、是否已推送）。这些只在状态发生变化或用户问起时说明。
- 只汇报实际结果和真正需要用户决定的事项；已经确认过的流程和安排不要再重复询问或复述。

## 修改流程

每次更新前，先从 `main` 创建测试分支（例如 `test/<简述>`），在测试分支上开发和验证。验证无误后，必须得到用户明确同意，才能合并到 `main`、提升版本号、打 tag 或发布；未经同意不要修改 `package.json` 的 `version`，也不要执行 `npm publish` 或创建 Release。

测试分支合并到 `main` 后，要及时删除对应的 `test/*` 分支：本地和 `origin` 都不保留，不要留在 GitHub 上。删除前确认它已完全合并（没有独有提交），且不是当前正在工作的分支。

1. 先读相关文件，确认现有实现，不要直接覆盖。
2. 只在本仓库里修改源码；不要修改 profile 的 `node_modules` 或安装目录副本。
3. 保持中英文文档、README 和 CHANGELOG 同步。
4. 修改后至少执行：

   ```sh
   node --check lib/index.js
   node --check lib/client.js
   pnpm pack
   ```

5. 检查打包内容，确认 `lib/index.js`、`lib/client.js`、`cordis.patch.yml`、`LICENSE`、`package.json`、`README.md`、`README.en.md`、`CHANGELOG.md`、`CHANGELOG.zh.md` 等文件按预期进入 tarball。
6. 不要把 `node_modules`、本地 tarball、临时文件、凭据或 token 提交进仓库。

当前仓库没有自动化测试套件；修改后至少做语法检查、`pnpm pack` 检查和必要的安装/设置页手工验证。

## 版本与发布流程

正式发布前必须先完成测试分支验证，并得到用户对“是否发布、发布哪个版本号”的明确同意。开发阶段保持 `package.json` 当前版本不变。

1. 版本迭代规则（本仓库约定）：
   - 普通小更新递增 patch 位：`1.0.0 → 1.0.1 → ... → 1.0.9`
   - patch 位到 `9` 后，下一次小更新升 minor：`1.0.9 → 1.1.0`
   - 之后依次类推：`1.1.0 → 1.1.1 → ... → 1.1.9 → 1.2.0`
   - 如果用户明确说明，可以直接将版本跳到指定版本，例如 `1.1.0` 或 `2.0.0`
   - 已发布版本不能覆盖；当前版本以 `package.json` 为准
2. 更新 `package.json` 的 `version`
3. 在 `README.md`（中文）和 `README.en.md`（英文）的更新日志章节最上方增加对应版本说明
4. 在 `CHANGELOG.md` 和 `CHANGELOG.zh.md` 顶部增加同一版本的说明
5. 搜索并更新 README 中所有硬编码的旧版本号，例如安装示例、CLI 命令、tarball 路径
6. 如果兼容的 DSH 版本范围变化，更新 `package.json` 的 `engines.dsh`
7. 提交并打 tag（本仓库一个仓库对应一个插件，`main` 是发布分支）：

   ```sh
   git add .
   git commit -m "Release vX.Y.Z"
   git tag vX.Y.Z
   git push origin main --tags
   ```

8. 在仓库根目录发布 npm：

   ```sh
   npm publish
   ```

9. 可选：在 GitHub Releases 页面用同一个 tag 发布 Release，说明与 changelog 保持一致

注意：

- `package.json` 的版本号必须与 Git tag 一致
- npm 已发布的版本不能覆盖，必须递增版本号
- 发布需要 npm 登录凭据，不要将凭据写入仓库

## README / CHANGELOG 维护约定

- README 顶部第一项为 `assets/notify-settings-screen-shot.png` 设置页截图；标题 `dsh-notify-hao`、顶部徽章、下一排的「修改来源」/「Modification source」徽章与语言切换行居中；修改来源徽章链接到 `#modification-source`
- README 开头的标语、简介与安装说明左侧以 `assets/readme-accent-line.svg` 作装饰竖线；正文保持正常文字颜色，不使用会灰字的 Markdown 引用块
- README 顶部的 Changelog 徽章跳转到 `#changelog` 章节
- README 的更新日志章节只保留最新一版；标题使用「更新日志（最新）」/「Changelog (Latest)」，右侧「查看全部更新日志」/「View full changelog」徽章链接到完整的 `CHANGELOG.zh.md` / `CHANGELOG.md`
- 两个 CHANGELOG 文件顶部互相提供语言切换链接
- 新增版本时，README 的 Changelog 条目与对应 CHANGELOG 文件的条目内容保持一致
- 每个版本的更新日志固定分成五节：`### 插件优化`、`### 排版优化`、`### bug修复`、`### github界面更新`、`### 遇到的问题与解决`（英文版对应 Plugin improvements / Layout improvements / Bug fixes / GitHub interface updates / Problems encountered and how they were resolved）；没有内容的节写 `- 无。`。`插件优化`写新增或修改的功能与行为；`排版优化`只写插件界面布局、控件移动/增删和文案变化，不展开用法；`bug修复`写清修复前的问题；`github界面更新`写 README、徽章、截图、Release 等 GitHub 页面变化；`遇到的问题与解决`写开发或发布中遇到的坑、误判、处理结果和仍未解决的问题（详细事故可链接到对应记录）。README 的「更新日志（最新）」也使用同样的五节，并与 `CHANGELOG.zh.md` / `CHANGELOG.md` 中同版本的内容保持一致。
- 从 v1.3.1 起，插件详情页相关改动在「插件优化」下另开一个小标题「插件详情页」/「Plugin detail page」，标题层级比节标题再低一级（CHANGELOG 用 `####`，README 用 `#####`）；只有 v1.3.1 的条目有小标题，不改其它版本
- 不要在 README 中重新加入原作者 1.9.x 的历史更新日志；如需查看上游历史，通过修改来源声明里的上游仓库链接查看

## 安全与边界

- 不要在仓库里写入 npm token、Git 凭据、账号密码或私钥
- 不要执行来源不明的脚本或安装不必要的依赖
- 不要在没有明确要求时更换包名、许可证、设置命名空间或路由路径
- 涉及设置默认值、配置迁移、删除历史记录、改变弹窗语义等用户可见行为时，先确认需求再修改
- 修改窗口/通知相关代码时，注意保留现有的错误吞噬和稳健性处理，不要引入未处理异常

## 快速检查清单

发布前逐项确认：

- [ ] `package.json` 版本号已更新
- [ ] 包名在三处核心位置一致：`package.json`、`cordis.patch.yml`、`lib/client.js` 的 `id`
- [ ] `lib/index.js` 的 `UPDATE_PACKAGE` 仍指向本包
- [ ] README 与 CHANGELOG 的中英文版本都已更新
- [ ] README 中硬编码的安装版本号已更新
- [ ] `node --check` 通过
- [ ] `pnpm pack` 成功且 tarball 内容完整
- [ ] `LICENSE` 与原作者版权声明保留
- [ ] 没有把真实 token 或凭据提交进去
