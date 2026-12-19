<p align="center">
  <img src="assets/notify-settings-screen-shot.png" alt="DSH 通知设置界面" width="720">
</p>

<h1 align="center">dsh-notify-hao</h1>

<p align="center">
  <a href="https://github.com/deepseek-ai/deepseek-harness"><img src="https://img.shields.io/badge/dsh-plugin-8b5cf6.svg" alt="DeepSeek Harness plugin"></a>
  <a href="https://www.npmjs.com/package/dsh-notify-hao"><img src="https://img.shields.io/npm/v/dsh-notify-hao.svg" alt="npm version"></a>
  <a href="https://www.npmjs.com/package/dsh-notify-hao"><img src="https://img.shields.io/npm/dm/dsh-notify-hao.svg" alt="npm downloads"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="license: MIT"></a>
  <a href="#changelog"><img src="https://img.shields.io/badge/%E6%9B%B4%E6%96%B0%E6%97%A5%E5%BF%97-6b7280" alt="更新日志"></a>
</p>

<p align="center">
  <a href="#modification-source"><img src="https://img.shields.io/badge/%E4%BF%AE%E6%94%B9%E6%9D%A5%E6%BA%90-6b7280" alt="修改来源"></a>
</p>

<p align="center">中文 | <a href="README.en.md">English</a></p>

<img align="left" width="4" height="232" src="assets/readme-accent-line.svg" alt="">**在DSH中实现像Codex、Grok那样的系统通知！**

当决策或任务完成时，你的DSH会提醒你，通过提示音、弹窗（提示音的音效，弹窗显示时间......都由你自己决定！），当你正在别处操作时，DSH也能及时提醒你，点击屏幕右下角弹出的窗口即可迅速返回对话。

**安装**：DSH → 左侧栏「插件」→ 添加插件，粘贴下面这行，点「安装」：

（带上版本号，否则发布不满 24 小时的版本会被 pnpm 的 `minimumReleaseAge` 解析回上一版）

```
dsh-notify-hao@1.3.0
```

---

## 🎨 与 DSH 界面风格统一

设置面板中的每一处视觉细节都取自 DSH 自身的设计体系：行几何、分隔线、字号与间距沿用官方设计令牌，音效选择器使用官方 `Menu` 组件，图标来自官方图标族，排布沿用「文字左 / 控件右」的原生行式。安装后不会在设置中出现风格割裂的第三方区块。

## ✨ 它能做什么

| 提醒什么 | 效果 |
|---|---|
| **需要你决策** | 智能体发起审批、计划确认、提问时提示音；审批与提问可分别设音效 |
| **任务完成** | 会话由运行转为空闲时提示音 |
| **弹窗提醒** | 需要决策或任务完成时都会弹系统通知（正文就是审批理由或提问原文，点击回到窗口并打开对应对话）；通知标题在会话名前带类型图标：提问 `❓`、需要审批/决策 `❗`、任务完成 `✅`。最小化、被遮挡或没在用它时也能收到。Windows 上审批请求在原生 helper 可用时会改用带「拒绝」「允许一次」按钮的原生交互通知，点击按钮直接处理这次审批。窗口标题显示「待处理 / 已完成」（Windows 在任务栏；macOS 在「窗口」菜单、Mission Control 与 Dock 的窗口列表） |
| **没看到会再提醒** | 未处理决策按 1/5/15/30 分钟重复提醒 |
| **只提醒你关心的** | 子智能体（后台任务）默认完全静默，只提醒主对话，可开关 |
| **该安静时安静** | 静音时段（如 22:00–08:00，可跨午夜）、仅离开页面时提示（不可见或失焦）、分别关闭提示音或弹窗，或直接在插件页停用整个插件 |
| **声音随你** | 九种内置音效（彼此响度已对齐）；**最多 3 个自己的音频**，可改名、指派给任意提醒（mp3 / wav / ogg / m4a / flac，每个 ≤15 秒、≤3MB，至少 0.15 秒且不能静音）；音量调节；每项独立开关 |
| **检测更新** | 设置里同时查询 npm 官方源与国内镜像的新版本，并按你的 DSH 版本给出最短的升级路径：**0.2.2 及以上在左侧栏「插件」点一下「更新」**即可就地升级；0.2.1 及更早给出卸载重装的步骤；web profile 给出命令行。检查失败时会列出两个源各自的答复，若当前安装未被 lockfile 记录，也会在行内提示 |

## 💡 为什么需要它

DSH 的状态提示只有视觉——状态点、侧栏标记。你一切到别的窗口，就既看不到也听不到，智能体却可能正卡在那里等你一句话。

这个插件把「在等你」和「干完了」变成声音。配合系统通知与标题标记，人走开也知道发生了什么；而你回来处理过之后它就安静——重复提醒也只针对你**从没看过**的决策。

## 🔔 声音

双音铃 · 风铃 · 单音叮 · 水滴 · 脉冲 · 上行琶音 · 金币 · 达成 · 敲门 —— 九种内置音效全部由 Web Audio 现场合成，不含任何音频文件、不发一次网络请求。

也可以换上你自己的音频（mp3 / wav / ogg / m4a / flac，每个 ≤15 秒、3MB，至少 0.15 秒且不能静音，自动校验并做响度归一化），或者干脆选「无」只留通知。三种触发（审批 / 提问 / 完成）各选各的音效，设置里随时试听。

## ⚙️ 设置

设置 → **通知**（位于「通用设置」与「模型」之间），每项功能都有独立开关，界面与 DSH 原生设置完全一致：

音量 · 三种触发各自的音效（含试听）· 子智能体提醒 · 窗口标题提醒 · 重复提醒间隔 · 静音时段 · 仅离开页面提示 · 最多 3 个可改名的自定义音频 · 自动检查更新（升级在「插件」页完成）

设置页分成四个区域：「仅在离开页面时提示」不加边框，说明文字使用正文色并分两行显示；「弹窗」「提示音」「其它」是带细边框的卡片。第一个区域放模式开关；「弹窗」区域放当前模式的「启用弹窗通知」与「弹窗显示时间」；「提示音」区域放当前模式的「启用提示音」、音量、触发音效与自定义音效。离开模式与始终模式各存一套。新装默认：离开模式（开启）声音开、弹窗关、60 秒；始终模式（关闭）声音开、弹窗开、60 秒。弹窗显示时间只接受 0 或正整数，0 表示插件不主动关闭通知。Windows 审批的原生交互通知也使用当前模式的「弹窗显示时间」，到点由 helper 移除通知。helper 会先查询 Windows 的通知状态：普通桌面下用 Reminder 让横幅保持到处理或到点移除；检测到全屏/演示等可能抑制通知的状态时用 Urgent，全屏下也能弹出，但 Windows 可能在约 10 秒后把横幅收进通知中心。设置页不再提供整体总开关：不想启用通知时，直接在 DSH 插件页停用本插件；只想关掉某一类提醒时，使用对应的功能开关。打开当前模式的「启用弹窗通知」时会申请系统通知权限，权限状态显示在该行下方；权限被拒绝或不可用时，只是不弹系统通知，提示音与标题提醒等功能不受影响。

改动即时生效，无需重启。

## 📦 安装

### 🖱️ 最简单：在 DSH 里点两下（推荐）

1. 打开 DSH → **左侧栏「插件」**，点**添加插件**；
2. 在输入框粘贴包名**和版本号**（本插件已发布在 [npm](https://www.npmjs.com/package/dsh-notify-hao)）：

   ```
   dsh-notify-hao@1.3.0
   ```

   版本号不要省：pnpm 的 `minimumReleaseAge` 策略会把刚发布不到 24 小时的版本挡在外面，只写包名会解析回上一个版本。想看最新版本号可到 [npm](https://www.npmjs.com/package/dsh-notify-hao?activeTab=versions) 查。
   （本地目录路径也可以安装，但那样不带版本锁定）
3. 点**安装**，装完**重启 DSH** 一次。

输入框上方的「安装源」是下载源，默认中国大陆镜像源，国内一般不用改。DSH 会提示「插件以你的权限运行」——本插件只读会话状态、在本地发声。对外的网络请求只发生在升级检查时：同时向 npm 官方源与国内镜像查询版本（每天最多一次真实检查，可在设置里关掉）。点击系统通知时请求的是**本机 DSH** 唤窗并打开对应对话，不向外部发送任何数据。

### ⬆️ 升级

**升级由包管理器安装**，这样 profile 的 lockfile 会跟着一起更新——DSH 插件无法自己持久地更新自己（管理器拒绝已声明的包，而它的「先移除再安装」会先卸载掉正要完成安装的代码）。所以插件只负责**检查**，并告诉你从哪里装：

- **0.2.2 及以上**：**左侧栏「插件」** → 本插件那一行会显示版本状态，直接点更新（不用再卸载重装）。
- **0.2.1 及更早**：**左侧栏「插件」** → 在「已安装插件」里卸载本插件 → **添加插件** → 粘贴 `dsh-notify-hao@<版本>` → 安装 → 重启 DSH。（务必带版本号：pnpm 的 `minimumReleaseAge` 会让刚发布不到 24 小时的版本不参与自动解析，只写包名会装回上一个版本。）

卸载不会丢东西：偏好和自定义音频都存在 profile 里（`cordis.patch.yml` 与 `notify-hao/sounds/`），重装后自动恢复——包括升级到 1.9.0 时由旧版内嵌音频自动迁移过来的那份。
- **`web` profile**：`dsh plugin --profile <你的 profile> add dsh-notify-hao@<版本>`。

更新行还会提示「当前版本与 lockfile 记录不一致」——那是 1.8.0 之前的自更新留下的状态，按上面方式重装一次即可永久修好。

### 🛠️ 其他安装方式

**命令行** —— 对你实际使用的 profile 一条命令：

```sh
dsh plugin --profile <你的 profile> add dsh-notify-hao@1.3.0
```

**本地 tarball** —— 在包目录运行 `pnpm pack` 生成 `.tgz`，用它**在磁盘上的路径**安装：

```sh
dsh plugin --profile <你的 profile> add ./dsh-notify-hao-1.1.0.tgz
```

（`dsh plugin add` 把参数原样交给包管理器，所以要给本地文件路径，不能填下载地址。）

**本地目录** —— 开发或试用未发布的改动：

```sh
dsh plugin --profile <你的 profile> add ./dsh-notify-hao
```

**手工编辑** —— 在 profile 的 `package.json` 的 `dependencies` 加 `"dsh-notify-hao": "1.1.0"`，在 `dsh.profile.bundles` 追加 `"dsh-notify-hao"`，然后在 profile 目录跑一次包安装（如 `pnpm install`）把依赖装进 `node_modules`。

命令行方式会自动写入 `dsh.profile.bundles` 并装好依赖，无需手工编辑。包内直接带预构建产物、不声明任何生命周期脚本，安装过程不执行构建脚本。安装后**重启 DSH**（日常升级仅客户端改动时，可热更生效）。

## ⚠️ 已知边界

- **自定义音频存在哪**：音频按内容哈希存成 `profiles/<profile>/notify-hao/sounds/<sha256>.<ext>`，配置里只留文件名。**备份或换机要拷整个 profile 目录**——只拷 `cordis.patch.yml` 不会带上音频。卸载插件后最多留下最后一个文件（几百 KB）。
- **手改配置**：偏好写在 profile 的 `cordis.patch.yml`，值必须符合 schema（音量 0–100、音效为预设之一、时间 `HH:MM`）；写错会让插件不加载，改回即可。设置界面只会写入合法值。
- **升级由包管理器安装，不再由插件自己完成**：1.8.0 移除了自安装器（原地写文件从不会更新 profile 的 lockfile，于是下一次插件安装会静默把旧版本装回来）。更新行仍会同时检查 npm 官方源与国内镜像、报告新版，然后按版本给最短路径：**0.2.2 及以上在左侧栏「插件」里点「更新」就地完成**；0.2.1 及更早需要卸载重装；web profile 用 `dsh plugin add`。
- **1.7.0 及更早版本**可以通过它们自带的自更新到达 1.8.0（1.8.0 保持同样的七个文件名），但这次到达不会被 pnpm 登记：按上面的方式用包管理器重装一次，此后所有升级都会留下。1.6.9 及更早无法安装「新增了文件」的版本——固定白名单会安全拒绝；同样的一次性重装即可解决。
- **多窗口**：提示音、系统通知和重复提醒由同一个 GUI 的所有页面选出一个「发声页」来发（1.7.0 起），所以同一个事件只响一次；窗口标题标记仍是每个窗口各自一份，因为它们各自有标题。发声页关闭或崩溃后几秒内由其他页面接管。
- **macOS 的标题标记显示在哪儿**：桌面端按系统风格隐藏了标题栏文字（`titleBarStyle: "hiddenInset"`），所以标记不会画在标题栏上。但它改的仍是窗口的真实标题：会出现在「窗口」菜单、Mission Control / App Exposé 的窗口标签，以及 Dock 图标右键的窗口列表里（形如「待处理 会话名 — DeepSeek Harness」）。开关照常可用，设置行里也写明了要去哪儿看；「已完成」仍是未读语义，回到页面就清除。
- **点击通知回到窗口**：Windows 完整实现并实测；macOS / Linux 走系统深链，未验证。应用内的对话跳转由 Client 完成，不依赖这条系统唤窗路径。
- **关闭到后台后点通知会慢一点**：这种情况走系统深链、由 Electron 自己把窗口 `show` 回来（否则画面会停在最后一帧），窗口出现比平时慢约 0.5–1.5 秒；停在欢迎页时深链可能不生效。
- **第三方封装的桌面客户端**（如 DSH NEXT）：唤窗依赖官方壳的 Win32 能力与 `dsh://` 协议注册，封装版没有这两样，点击通知不会回到窗口——那是宿主侧缺的，插件无法补。
- **唤窗按窗口标题定位主窗口**：刻意不读取其他进程信息（那会触发杀软主动防御）。若将来 DSH 改变标题格式，唤窗会静默失效——提示音与通知本身不受影响。
- **导航小图标**：0.2.2 起走官方 `settings.section.icon` 插槽；0.2.1 及更早靠替换设置面板里的图标节点，那一代再改版可能回落为官方齿轮（仅影响外观）。
- **通知权限**：桌面端放行；受限环境（某些浏览器策略）下被拒时，行内会引导手动允许，其余功能不受影响。
- **macOS 的系统通知**：桌面外壳对权限请求一律放行，所以设置里恒显示「已授权」；**实际是否弹横幅由 macOS 决定**（系统设置 → 通知 → DeepSeek Harness），未签名的开发版可能静默失败——「显示已授权却没通知」多半不是插件的问题。
- **弹窗显示时间**：数值是插件调用 `Notification.close()` 前的等待秒数（0 表示插件不主动关闭）；Windows 原生审批通知由 helper 到点移除通知，使用同一个设置。helper 根据 Windows 通知状态选择场景：普通桌面用 Reminder（横幅保持到处理或到期），全屏等会抑制通知时用 Urgent（可弹出，但 Windows 可能在约 10 秒后收进通知中心）。
- **Windows 原生审批按钮**：Windows 上的 `approval` 请求在原生 helper 可用时改用 Windows App SDK 交互通知，带「拒绝」「允许一次」按钮，点击后直接回写 DSH 的同一个待审批请求。如果审批在 DSH 界面被回答，Client 会让旧 helper 清除它的通知并退出，释放唯一 native slot，后续申请仍可走原生。helper 缺失、不是 Windows 或确有另一个审批同时在等待时回退普通系统通知。自 v1.3.0 起，Foundation-only 自包含 helper 的完整 `native/win-x64` 已列入 `package.json` 的 `files`（`pnpm pack` 约 49.95 MB），并从实际 tarball 解包运行验证。
- **全屏时的「查看通知」**：Windows 11 在全屏应用中使用 `Urgent` 时会先显示隐私视图「新的重要通知」+「查看通知」，不直接展示正文和「拒绝 / 允许一次」按钮；点「查看通知」后才是完整审批通知。这是 Windows 的系统行为。
- **通知中的应用名与图标**：helper 通过 `AppNotificationManager.Register("DeepSeek Harness", dsh-icon.ico)` 给未打包应用注册显示名和图标，不再显示 `DshNotifyNativePrototype`。
- **Windows 原生审批通知日志**：helper 每次运行把 `START`、`TIMEOUT`、`REGISTERED`、`SETTING`、`FOCUS`、`STATE`、`SCENARIO`、`EXISTING before-show/after-show`、`SHOWN`、`CANCEL`、`RESULT` 写入 `%LOCALAPPDATA%\dsh-notify-hao\native-approval.log`（不记录标题和正文），超过 512KB 时轮换为 `.old`。`FOCUS` 是尽力而为的 WNF 专注状态诊断，`0` 表示未开启，查询失败也会记录。下次全屏下没看到横幅时，先看日志里有没有对应时间的 `START`，再看 `STATE`、`SCENARIO`、`SETTING` 和 `FOCUS`。
- **连续审批丢失横幅事故记录**：2026-12-19 的真实时间线、根因、取消协议修复、验证日志，以及此前把“退出全屏瞬间”误读成“全屏时 state 变 5”的全屏判断错误和其它排查教训，见 [事故记录](prototype/windows-approval-helper/INCIDENT-2026-12-19.md)。它记录了一个与 Windows 随机抑制不同的确定性 409 回退问题；两者不要混淆。

## 🧩 设计与实现

给想改代码的人看的要点（实现细节以源码注释为准）：

- **触发不碰事件瀑布**：审批/提问的请求是 waterfall 事件，UI 应答后晚注册的监听器收不到。本插件改读 `uiSession.sessionStatus`（DSH 自己聚合的 pending/running 事实，与侧栏状态点同源），纯观察、零侵入。
- **重复提醒的节拍**：15 秒粒度检查未处理决策；**看过即除名**（决策出现时你正在窗口、或之后回到窗口，都算看过），切走不重新武装；新问题替换旧问题会重置计时。免打扰期间的提醒直接作废，不会顺延到时段结束补发。
- **通知点击回到窗口并打开对话**：渲染进程唤不起 OS 窗口，点击时 POST 到宿主半边的 `/notify-hao/focus`（带 connection 围栏），由宿主唤起；同一个点击还会调用 Client 的 `uiWorkspace.openSession(sessionId)`，直接切到该提醒所属的会话。Windows 用 DSH 自带的 `koffi` 直接调 `user32.dll`（不引新依赖、只操作窗口、不启动 PowerShell——那会触发杀软主动防御并归因到 DSH）；桌面端/浏览器端按 `Origin` 头自动区分，浏览器端不误唤桌面窗口。
- **通知折叠**：不把 `tag` 交给平台（平台替换旧通知时会吞掉指向它的点击），由插件自己关旧发新，并持有每一代通知对象的引用，避免点击回调被回收成死按钮。
- **Windows 原生审批按钮**：Host 的 `/notify-hao/native-approval` 收到 `POST {title, body, requestKey}` 后启动 helper 并返回 job id；Client 轮询 `GET ?id=`，收到 `allowed-once` / `rejected` 后调用当前 `PendingApproval.answer(outcome)`，与 DSH 自己的审批卡共用同一个待处理对象。同一审批的重试复用 active job，最多一个原生审批同时等待；Client 发现某个已尝试 native 的审批从待审批列表消失（包括在 DSH 界面已允许/拒绝）时，会 `POST {cancel:true, requestKey}`，Host 向 helper 的 stdin 写入 `cancel` 行，helper 清理自己的 tag/group 通知并退出，因此不会占着 slot 让后续申请被 409 回退。helper 按当前模式的「弹窗显示时间」移除通知（0 表示不主动关闭）。
- **按状态选通知场景**：helper 调用 `SHQueryUserNotificationState`；状态 5（`QUNS_ACCEPTS_NOTIFICATIONS`）用 `Reminder`，全屏/演示等其他状态或查询失败用 `Urgent`。实测 B 站客户端真正全屏时状态是 2，退出全屏后才变回 5，所以不要用等待 state 5 的方式测试全屏。`Urgent` 的按钮在 Windows 11 全屏隐私视图里需要先点「查看通知」才能看到。
- **标题标记**：只做前缀加/删，与 DSH 自身的标题管理互不干扰；前缀按实际写入的文字记录，语言切换不叠加、不残留。「已完成」是未读消息——离开期间发生的完成才标记，回到页面即清除——不是常驻的「空闲」状态，看过的完成不会在每次切走时重新出现。macOS 桌面端按系统风格不画标题栏文字，同一份标记改由「窗口」菜单、Mission Control 和 Dock 窗口列表读出（见「已知边界」），所以那里的开关照常可用，只是行内文案说明去哪儿看。
- **免打扰即遗忘**：静音时段内发生的决策与完成不记账——不响、不通知、不打标题标记，时段结束也不补发；本该在时段内发出的重复提醒直接作废。
- **冷却与健壮性**：同一会话的同类触发 2 秒内不重复响（另一个会话的决策照常响）；音量经 `Number.isFinite` 防护（手改 YAML 的非法值回落默认）；写入被拒时控件回弹到已接受值并显示错误行；开关写入中禁用，防双击竞写。
- **音量滑杆**：非受控输入，拖动只写 CSS 自定义属性，松手才提交一次，不卡顿、不回弹。
- **主题与排版**：全部使用 `--dsw-alias-*` 令牌，分区与行几何复刻官方设置页；音效选择用官方 `Menu` 下拉，不会撑出横向滚动。

<a id="changelog"></a>

## 📜 更新日志（最新） [![查看全部更新日志](https://img.shields.io/badge/%E6%9F%A5%E7%9C%8B%E5%85%A8%E9%83%A8%E6%9B%B4%E6%96%B0%E6%97%A5%E5%BF%97-6b7280)](CHANGELOG.zh.md)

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
- **连续审批 409**：确认过时间线：在 DSH 界面点「允许一次」不会通知 helper，旧 helper 继续占 slot，新审批因此回退成普通通知。修复后用日志验证了 `CANCEL → RESULT cancelled`，随后新 helper 正常 `STATE 2 → urgent → SHOWN`。完整过程见 [事故记录](prototype/windows-approval-helper/INCIDENT-2026-12-19.md)。
- **Windows 11 全屏隐私视图**：全屏下 `Urgent` 可能先显示「新的重要通知 / 查看通知」，点开后才有正文和按钮；这不是插件丢按钮。
- **仍未定位的一次异常**：`16:24:23` 那次 helper 记录了 `STATE 2 / SCENARIO urgent / SHOWN`，Windows 通知平台也收到并投递了，但用户没有看到横幅，60 秒内也没有任何点击。这次与连续审批 409 不同，原因尚未确认；后续已增加 `SETTING`、`FOCUS`、`EXISTING` 等日志供再次复现时对比。
- **helper 打包体积**：直接引用完整 `Microsoft.WindowsAppSDK` 元包会带入未使用的 WinUI / AI / ML / Search / Widgets，自包含输出约 232 MiB（520 个文件）；改为只引用 `Microsoft.WindowsAppSDK.Foundation` 后降到约 124 MiB（264 个文件），实际 `pnpm pack` tarball 为 49.95 MB，低于 npm 约 100 MB 的发布限制。已从生成的 tarball 解包并运行 helper，验证两种场景都正常。

<a id="modification-source"></a>

## 修改来源

> 本包是 [dsh-plugin-notify-sounds](https://github.com/BillCx330/dsh-plugin-notify-sounds) 的修改版（基于上游 v1.9.8；修改版仓库：[Eiwamiao/dsh-notify-hao](https://github.com/Eiwamiao/dsh-notify-hao)），原作者 **`BillCx330`**，按 MIT 许可证分发；原版权与许可声明见 [LICENSE](LICENSE)。安装本修改版前请先卸载或停用原版 `dsh-plugin-notify-sounds`，不要同时启用两者。

> **改名说明**：本包此前名为 `dsh-plugin-task-completion-notifications`。安装 `dsh-notify-hao` 前请先卸载旧包，不要同时启用两者。
