# 维护交接（2026-12-19，v1.3.0 发布后）

新对话开始前，先完整阅读：

1. `AGENTS.md` — 不可破坏的约定、测试命令、发布流程
2. `HANDOFF.md` — 本文件，当前状态与上一轮留下的坑
3. `README.md` / `README.en.md`
4. `CHANGELOG.zh.md` / `CHANGELOG.md`
5. `package.json`
6. `prototype/windows-approval-helper/INCIDENT-2026-12-19.md` — Windows 原生审批通知的完整事故记录

## 当前状态

- 仓库：`D:\Deepseek\notify-plugin\dsh-plugin-task-completion-notifications`
- 分支：`main`，最新提交 `513cf55`，已与 `origin/main` 同步，工作区干净
- 最新发布：`dsh-notify-hao@1.3.0`，npm 的 `latest` 也是 `1.3.0`
- GitHub Release：https://github.com/Eiwamiao/dsh-notify-hao/releases/tag/v1.3.0
- `v1.3.0` tag 指向 `2a6eb66`（Release v1.3.0）；`main` 比 tag 多一个 `513cf55`，只是补充「跳过 1.2.x」的说明，没有功能改动
- 版本号是用户明确指定的 **1.3.0**；从 `v1.1.0` 直接跳到 `v1.3.0`，`v1.2.0` / `1.2.x` 没有发布，已在 CHANGELOG、README 最新日志和 GitHub Release 说明里标注
- 本机 profile `C:\Users\hxs\.dsh\profiles\desktop` 的依赖和已安装版本都已经是 `1.3.0`
- 发布包带完整 Windows helper：`package.json` 的 `files` 包含 `native/win-x64`；tarball 约 49.95 MB，解包约 124 MiB

## v1.3.0 已发布的主要内容

- Windows 原生审批通知：`approval` 请求显示带「拒绝」「允许一次」按钮的 Windows App SDK 交互通知，并把结果通过 `PendingApproval.answer` 回写 DSH。
- helper 根据 `SHQueryUserNotificationState` 选择场景：状态 5 用 `Reminder`；其他状态或查询失败用 `Urgent`（不支持 Urgent 时退回 Reminder）。真正全屏时状态 2，退出全屏才变 5。
- 两种模式的默认「弹窗显示时间」都是 60 秒；原生通知到点按 tag/group 移除。
- 通知显示名和图标已改为 `DeepSeek Harness` + DSH 图标；通知标题带类型图标 `❓` / `❗` / `✅`。
- 审批在 DSH 界面被回答后，Client 会让 Host 向旧 helper 发送 `cancel`；helper 清理通知并立即退出，释放唯一 native slot。这修复了连续审批 409 回退后全屏看不到横幅的 bug。
- 只引用 `Microsoft.WindowsAppSDK.Foundation` 2.7.2，构建输出 264 个文件、123.65 MiB；`native/win-x64` 整体已提交并随 npm 发布。**改 helper 后必须重建并整体替换该目录，不能只换 exe。**
- helper 日志：`%LOCALAPPDATA%\dsh-notify-hao\native-approval.log`（不记录标题/正文，512KB 轮转）

## 下一版更新流程

1. 先向用户确认要发布的版本号。不要自行改 `package.json` 的 version。
2. 从 `main` 新建测试分支，例如 `git switch -c test/<简述> main`。
3. 修改代码/文档。更新日志必须使用固定的五节：
   `### 插件优化`、`### 排版优化`、`### bug修复`、`### github界面更新`、`### 遇到的问题与解决`。
   没有内容的节写 `- 无。`。README 的「更新日志（最新）」也要同步最新版本。
4. 验证至少执行：

   ```powershell
   node --check lib/index.js
   node --check lib/client.js
   pnpm pack
   ```

   helper 改动后还要执行：

   ```powershell
   dotnet build .\prototype\windows-approval-helper\DshNotifyNativePrototype.csproj -c Release
   ```

   然后把 `prototype\windows-approval-helper\bin\Release\net10.0-windows10.0.19041.0\win-x64` 的完整输出复制到仓库 `native\win-x64`（整体替换）。`pnpm pack` 后检查 tarball 里有 `native/win-x64` 的 264 个文件。
5. 把测试分支合并到 `main`、修改版本号与 README/CHANGELOG、提交、打 tag、推送。**必须得到用户明确同意后才能合并 main、升版本、打 tag 或发布。**
6. **npm 登录和 `npm publish` 由用户手动执行**（用户已明确要求以后都这样）。不要运行 `npm login`，不要轮询 npm。用户执行完会主动告诉你。需要时把下面这样的命令发给用户即可：

   ```powershell
   cd "D:\Deepseek\notify-plugin\dsh-plugin-task-completion-notifications"
   npm login --auth-type=web --registry=https://registry.npmjs.org/
   npm publish --registry=https://registry.npmjs.org/ --access public
   npm view dsh-notify-hao@<版本> version --registry=https://registry.npmjs.org/ --prefer-online
   ```

   用户手动发布完成后，可以只读核验 npm；需要时可继续用已验证可用的 GitHub 登录状态创建/更新 Release（上一轮 `v1.3.0` Release 由 GitHub API 创建成功）。不要在输出中显示 token。
7. 不要主动把事故叙事塞进 AGENTS。AGENTS 只放当前约束和事故记录链接；详细复盘放 `INCIDENT-2026-12-19.md`。

## 关键实现位置

- Host：`lib/index.js` 的 `/notify-hao/native-approval`：
  - `POST {title, body, requestKey, timeoutSeconds}` 启动 helper 并返回 id；
  - 同一时间只允许一个 `activeJob`；相同 `requestKey` 复用，其它不同 key 返回 409；
  - `POST {cancel:true, requestKey}` 向匹配的 helper 的 stdin 写 `cancel`；
  - `GET ?id=` 返回 `pending|allowed-once|rejected|expired|cancelled|error`。
- Client：`lib/client.js` 的 `tryNativeApproval`、`nativeApprovalsTried`、`nativeApprovalKey`、`releaseNativeApproval`；每次 `sessionStatus` 快照会重算仍存在的 pending approval key，已不存在的 native key 会触发取消。
- helper：`prototype/windows-approval-helper/Program.cs`
  - `--show` 从 stdin 读第一行 JSON，Host 保持 stdin 打开；后续可读一行 `cancel`；
  - stdout 协议：`RESULT allowed-once|rejected|expired|cancelled`；
  - 通知 tag/group：`dsh-approval` / `dsh-notify-hao`。
- 图标：`prototype/windows-approval-helper/dsh-icon.ico`（来自 DSH exe，经 `Register("DeepSeek Harness", iconUri)` 注册）。
- `package.json` 的 `files` 里有 `native/win-x64`；helper 路径由 Host 首选 `../native/win-x64/DshNotifyNativePrototype.exe`。

## 已知未解决问题 / 容易踩的坑

- **仍未解释的一次异常**：`2026-12-19 16:24:23` 那次 helper 记录 `STATE 2 / SCENARIO urgent / SHOWN`，Windows 推送通知平台也显示收到并投递到 session 1，但用户没看到横幅，60 秒内没有 `ACTIVATION`。这不是已修复的 409 连续审批问题；原因未确认。日志已补充 `SETTING`、`FOCUS quietProfile`、`EXISTING before/after-show` 等，若再复现请先看日志（详见事故记录）。
- **全屏判断**：真正全屏（如 B 站客户端）`SHQueryUserNotificationState` 一直是 2，退出后才变 5。不要再等待 state 5 来测全屏，也不要用「前台窗口矩形覆盖整屏」当全屏兜底（曾经加过，后确认是窗口退出瞬间读数不同步造成的误读，已回退）。
- **测试时不要用 CUA 操作窗口**：B 站全屏时切会话、点输入框会破坏全屏；用只读状态检测/直接启动 helper，不要切窗回复“已全屏”。
- **直接启动 helper 测试不会播放插件提示音**：它绕过 Client 的 `playAlert`；`MuteAudio()` 只静音 Windows 通知音。别据此判断提示音坏了。
- **Windows 11 全屏隐私视图**：`Urgent` 全屏时可能先显示「新的重要通知 / 查看通知」，点开后才显示正文与按钮，不是插件丢按钮。
- **`Urgent` 可能约 10 秒后被收进通知中心**，但 helper 会保留到配置的弹窗时间再移除。
- **Host 与 helper 的 stdin 协议联动**：Host 写一行 JSON 后不关闭 stdin；旧 helper 的 `ReadToEnd()` 会等不到 EOF，必须一起更新。
- **`SHQueryUserNotificationState` 状态只决定场景**：状态 5 → Reminder，其它/查询失败 → Urgent；系统不支持 Urgent 时退回 Reminder。
- 全屏自动化测试较难；之前为了等到 state 5 反而等到用户退出全屏，别重复这个错误。

## 参考提交

- `0c77c55` — 取消协议修复连续审批 409 丢横幅
- `e69deac` — 回退错误的前台窗口全屏兜底，加日志
- `71ea97e` — 将 Foundation-only helper 纳入 npm 包
- `2a6eb66` — Release v1.3.0（tag `v1.3.0` 指向它）
- `513cf55` — 标注 1.2.x 被跳过（仅文档；`main` 最新提交）
