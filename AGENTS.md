# 向西守望（Westward Watch）项目规范

Collaboration: solo
Default branch: main
Baseline: main
Integration: user-authorized PR only
Release: manual-on-explicit-request
Validation: `git diff --check`、`python3 tools/check-repo.py`、`python3 tools/audit-assets.py`、`python3 tools/unity-web/web.py test`，按改动运行浏览器和 Unity Web 回归
Worktree: `~/dev/.wt/westward-watch/<slug>`

## 项目与边界

这是《向西守望》的公开的后续开发 fork `IGNGserver/westward-watch`。比赛原版来自「局外人（OUTSIDER）」团队的 [hxsx1016/dora-game](https://github.com/hxsx1016/dora-game)，派生基线为 `dbd2a705104366bbdef67d3e4e52d4876e35c5f4`。比赛原仓只作来源与历史参考，不推回，不改其发布或协作配置。后续计划接入 IGNG Games（用户自有游戏中心）；现阶段仅记录集成意向，不接接口、不配置凭据、不部署。

- 后续开发使用 Unity 6 与 C#，只交付浏览器运行的 Web 构建。服务器托管静态文件。入口、构建、预览与设备验收见 [Unity Web 开发指南](Unity/README.md)。游戏入口为 `Unity/Assets/WatchPlayer.cs`，网页入口为 `Web/index.html`。输入保持键鼠、触屏、实体手柄同时可用。构建和测试产物留在本地 scratch。
- `init.ts`、`init.lua`、`Script/watch/`、[比赛版说明与美术设定](docs/README.md)保留作历史、玩法和授权参考。旧待办不自动成为后续需求。保留原素材、许可与存档，涉及旧存档的变更需写迁移与回归验证。只有改比赛版 TS 时才用对应 Dora SSR 重建同名 Lua 并回归。

## 工作区与交付

- arch-dev、ubuntu-dev 的 `~/dev/westward-watch` 是本地 `_anchor`，不在这里切分支、改代码或提交。核对 `origin` 是本项目公开 fork、`upstream` 是比赛原仓，从最新 `origin/main` 用 `wt new westward-watch <slug>` 开独立工作区；只读可用 `wt view westward-watch`。设备通用规则以 `~/.qoder/coder-rules/global-rules.md` 为准。
- 开工前检查状态、worktree 和相关远端分支。发现同模块并行改动先确认交集，不覆盖、重置或清理其他任务。使用短的 ASCII slug 与 Conventional Commits；结束时说明范围、提交、验证和未测项。
- 提交、推任务分支、开 PR、合并、打标签与发布按用户授权分别执行；没有授权不自动做。禁止强推、直推已有主线、删除他人分支、绕过检查。主目录锚点不推远端。
- 不提交凭据、签名密钥、真实用户数据、缓存或安装包。所有发布由用户明确授权；比赛仓的 Actions 和组包脚本仅保留作参考，本 fork 的 Actions 暂停。启用前确认发布目标、账号、包标识和密钥隔离，不使用比赛部署环境。

## 验证与许可

- 文档改动至少查 `git diff --check` 和本地链接；游戏改动跑仓库检查和受影响的引擎回归。触及输入、渲染、存档或组包时验证实际入口和受影响的平台，不以静态检查冒充实机测试。
- 保留原团队署名、[AGPL-3.0 代码许可](LICENSE)、[CC BY 4.0 素材许可](LICENSE-ASSETS.md)及第三方许可。后续分发或对外提供联网版本前核对源码提供义务、署名、修改标注和素材授权；公开源码不替代分发时的许可与署名义务。
