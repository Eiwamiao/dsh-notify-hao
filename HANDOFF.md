# 维护交接（2026-12-21，v1.4.0 已发布）

新对话开始前，先完整阅读：

1. `AGENTS.md` — 不可破坏的约定、测试命令、发布流程、插件详情页约定
2. `HANDOFF.md` — 本文件，当前状态与上一轮留下的坑
3. `README.md` / `README.en.md`
4. `CHANGELOG.zh.md` / `CHANGELOG.md`
5. `package.json`
6. `prototype/windows-approval-helper/INCIDENT-2026-12-19.md` — Windows 原生审批通知的完整事故记录

## 当前状态（2026-12-21，v1.4.0 已发布）

- 仓库：`D:\Deepseek\notify-plugin\dsh-plugin-task-completion-notifications`
- `main` 已到 v1.4.0（`5ac9769`，annotated tag `v1.4.0` 指向它），并已推送到 origin；上一版 v1.3.1 的 tag 仍指向 `3317f83`。npm 的 `latest` 为 `1.4.0`（2026-12-21T05:54:18Z 发布，gitHead `c2ceb1d`），GitHub Release 已创建：https://github.com/Eiwamiao/dsh-notify-hao/releases/tag/v1.4.0 。用户明确要求**先不要录入插件市场**（尚未提交，也不要自动提交）。
- 测试分支 `test/v1.4.0-prep` 已完全合并且本地已删除，远端没有 test 分支；准备提交 `64d3bdf` 与发布提交 `5ac9769` 都在 main 历史里。本次发布同步了新功能源码、helper 源码、`native/win-x64`（268 个文件）、v1.4.0 的中英文 CHANGELOG / README / 详情页 / 维护文档，并修复了 Host 未转发 `hideControls` 的发布前缺陷。
- 打包验证（v1.4.0）：289 entries、52,727,724 字节（约 50.29 MiB）；原生目录 268 个文件、130,429,300 字节（约 124.4 MiB）。
- 本机 desktop profile 的安装副本是手工同步的实验版，`lib/index.js` 仍缺 `hideControls` 转发；1.4.0 已发布，可在插件页更新到正式包，不要以 node_modules 作为发布源码。
- 发布已完成：用户手动 `npm publish`（首次因本地未登录返回 401/404，`npm login` 后重试成功），npm 上 `latest` 为 `1.4.0`；GitHub Release 已用同 tag 创建，正文取 `CHANGELOG.zh.md` 的 v1.4.0 条目（去掉版本标题）。**本轮不录入插件市场。**

## v1.3.1 已发布的主要内容

- Windows 原生审批通知按钮带白色 16×16 透明 PNG 图标；支持按钮样式时「拒绝」用红色 Critical，「允许一次」用绿色 Success；缺任意图标回退纯文字。
- 插件详情页：按 DSH 界面语言显示中英文简介；独立 `docs/DETAIL.zh.md` / `DETAIL.en.md` 含使用教程和全部版本更新日志（详情页不展示「遇到的问题与解决」）；顶部三个 SVG 按钮（GitHub 主页、详情内使用教程、详情内更新日志）；不再显示设置页截图；点击本插件卡片进入详情后从顶部开始。
- 相关规范写在 AGENTS.md 的「插件详情页约定」；实现函数在 `lib/client.js` 的 `installPluginDetailScrollReset` 与 `installPluginDetailJumpLinks`。
- README 的过时升级说明已修正（当前流程：左侧栏「插件」→ 点击本插件 → 「更新到 <版本>」），安装示例统一到 1.3.1；README/CHANGELOG 的 v1.3.0 条目补了「1.2.x 跳过」说明。
- 交付物：`locale/zh.json`、`locale/en.json`、`docs/DETAIL.*.md`、`docs/btn-*.svg`、`native/win-x64/dsh-{reject,allow}.png`；`package.json` 的 `files` 已含 `locale`、`docs`。

## v1.4.0 发布内容

- 详见 `CHANGELOG.zh.md` 的 v1.4.0 条目：弹窗内容丰富度（简约 / 丰富）、弹窗个性化（四类通知 × 隐藏内容 / 隐藏交互框）、Windows 原生提问选项图片预览与取消、Windows 任务完成回复输入框、helper 新增 `System.Drawing.Common` 与 268 文件构建。
- 发布前修复：Host 需要把 `hideControls` 写入 helper 输入；`lib/index.js` 已加 `const hideControls = input?.hideControls === true` 与 `if (hideControls) helperInput.hideControls = true`。
- helper 源码新增 `prototype/windows-approval-helper/OptionPreviewImage.cs`；`DshNotifyNativePrototype.csproj` 增加 `System.Drawing.Common` 8.0.0。
- README / DETAIL 的教程已同步「弹窗内容丰富度」「弹窗个性化」与 Windows 原生通知的说明；设置页截图仍为 v1.3.1 的旧图（见「已知坑」）。

## 下一版更新流程

1. 先向用户确认要发布的版本号。不要自行改 `package.json` 的 version。
2. 从 `main` 新建测试分支，例如 `git switch -c test/<简述> main`；合并到 main 后按 AGENTS 要求删除本地和 origin 的 test 分支。
3. 修改代码/文档。更新日志固定五节：`### 插件优化`、`### 排版优化`、`### bug修复`、`### github界面更新`、`### 遇到的问题与解决`，没有内容的节写 `- 无。`。README 的「更新日志（最新）」同步最新版本；`docs/DETAIL.zh.md` / `DETAIL.en.md` 同步全部版本更新日志（版本、分节标题各降一级）、不放入「遇到的问题与解决」一节。插件详情页相关改动放在「插件优化」下的「插件详情页」/「Plugin detail page」小标题里（从 v1.3.1 起）。
4. 验证至少执行 `node --check lib/index.js`、`node --check lib/client.js`、`pnpm pack`；helper 改动需重新 `dotnet build` 并整体替换 `native/win-x64`；确认 tarball 里含 `locale`、`docs`、`native/win-x64`。
5. 得到用户明确同意后才合并 main、改版本、打 tag、发布。**npm 登录和 `npm publish` 始终由用户手动执行**，不要运行 `npm login` 或轮询 npm。发布命令：

   ```powershell
   cd "D:\Deepseek\notify-plugin\dsh-plugin-task-completion-notifications"
   npm publish --registry=https://registry.npmjs.org/ --access public
   npm view dsh-notify-hao@<版本> version --registry=https://registry.npmjs.org/ --prefer-online
   ```

6. npm 发布后核验 `npm view dsh-notify-hao@<版本> version` 与 `dist-tags`，再用同 tag 的 GitHub API 创建 Release（正文取 `CHANGELOG.zh.md` 对应版本去掉版本标题；上一轮 `v1.3.1` Release 用 git credential 的 GitHub token 调 API 创建成功）。

## 已知坑 / 注意

- DSH 插件管理器会缓存组合包展示 meta，直到一次管理操作结束、新的 runtime resolution 或 Host 重载；直接改安装副本后的 locale/README 可能要刷新或重载 Host 才显示。
- DSH 详情页 Markdown：原始 HTML 会被省略（README 顶部截图、徽章、h1 不显示）；纯 `#` 相对链接不会变成可点击链接。所以详情页内跳转用绝对 GitHub URL + `#dsh-notify-hao-usage` / `#dsh-notify-hao-changelog`，由 Client 捕获点击并用 `scrollIntoView` 滚动。
- DSH 0.3.0 的插件管理器列表与详情共用一个滚动容器且不归零；Client 的 `installPluginDetailScrollReset` 是本地 workaround，不改 DSH 本体，DSH 修复后可删。
- 改本机已安装副本时注意 pnpm 硬链接：先删目标文件再复制，避免原地写改到 pnpm store 的文件。
- Windows 全屏审批仍有未定位的一次异常；详见事故记录与 README「遇到的问题与解决」。全屏实测状态是 2，`Urgent` 可能先进入「新的重要通知 / 查看通知」隐私视图，约 10 秒后收进通知中心。
- 测试全屏时不要用 CUA 操作窗口；直接启动 helper 不会播放插件提示音。
- helper 构建引用 `Microsoft.WindowsAppSDK.Foundation` 2.7.2 和 `System.Drawing.Common` 8.0.0；改 helper 必须 `dotnet build` 后整体替换 `native/win-x64`（现 268 个文件），不能只换 exe。
- v1.4.0 的 `hideControls` 必须由 Host 转发给 helper；`hidePlanReviewControls` 目前没有通知内交互可隐藏，暂不改变显示。
- 提问预览 PNG 写在 `%LOCALAPPDATA%\dsh-notify-hao\question-preview-<pid>.png`，历史文件目前不清理。
- README 顶部设置页截图仍是 v1.3.1 的旧图，待有空重拍；文字说明与 v1.4.0 功能已同步。

## 参考提交

- `5ac9769` — Release v1.4.0（tag `v1.4.0`）
- `64d3bdf` — Prepare v1.3.2 notification personalization release（最终按用户要求发布为 v1.4.0）
- `4420df6` — Add approval button icons and detail scroll reset
- `148e240` — Add localized plugin details and dedicated detail docs
- `c773e1c` — Expand plugin detail docs with usage guide and changelog
- `0e9ba14` — Replace detail screenshot with three jump buttons
- `3315c81` — Show all changelog versions in plugin detail docs
- `1b41ecb` — Omit problem-solving sections from plugin detail changelog
- `c0554e9` — Document plugin detail page requirements in AGENTS
- `3317f83` — Release v1.3.1（tag `v1.3.1`）

- 早期 `0c77c55` — 取消协议修复连续审批 409 丢横幅
- `e69deac` — 回退错误的前台窗口全屏兜底，加日志
- `71ea97e` — 将 Foundation-only helper 纳入 npm 包
- `2a6eb66` — Release v1.3.0（tag `v1.3.0`）
