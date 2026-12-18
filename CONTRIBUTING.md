# 《向西守望》开发与提交指南

## 检出与运行

当前开发仓是公开的 GitHub fork [IGNGserver/westward-watch](https://github.com/IGNGserver/westward-watch)，默认分支为 `main`。它由「局外人（OUTSIDER）」团队的[比赛原仓](https://github.com/hxsx1016/dora-game)主线派生；原仓和公开试玩不在本仓维护。

两台开发机用 `wt new westward-watch <slug>` 从 `origin/main` 创建独立工作区，不在主目录锚点开发；提交、合并和发布规则见 [AGENTS.md](AGENTS.md)。

仓库已含可运行的 Lua。在 Dora SSR 中打开含 `init.lua` 的项目根目录，即可从该文件启动。开发环境使用 Dora SSR 1.10.2.6；以下命令需先启动引擎并连接本机 Web IDE，将 `Dora` 换成本机可执行文件。首次编辑 TypeScript 时安装类型声明，修改后构建，再运行正式入口。

```sh
Dora cli ts install -p .
Dora cli build -p . --lang ts
Dora cli run -p . --entry init.lua
```

## 源码与资源

| 位置 | 职责 |
| --- | --- |
| `init.ts` / `init.lua` | 设置资源路径、创建根节点，以 `splash` 启动。片头结束后进入标题页。 |
| `Script/watch/` | `app.ts` 调度菜单、开局与续读，`save.ts` 管理进度；`rooms.ts` 配置房间，`play.ts` 处理移动、碰撞和交互，`run.ts` 维护本局状态。 |
| `Script/watch/input/`、`Script/watch/targets/` | 键鼠、触屏、手柄驱动，以及 Windows、Android 通用（触屏+手柄）、掌机横屏、Web 各端的输入组合。 |
| `Script/watch/fe/` | 菜单、HUD、镜头、演出与音频。小满独行线的 `outside`、`village`、`forest`、`tower` 四房由 `scenes/xiaoman3d.ts` 加载场景、角色与道具，玩法判定仍在 `play.ts`。 |
| `assets/`、`art-source/` | 运行时分别从 `assets/art/`、`assets/audio/`、`assets/font/`、`assets/xiaoman3d/` 读取贴图、声音、字体与 GLB。分层源稿、品牌母图与素材来源在 `art-source/`。 |
| `tools/`、`.github/workflows/` | 本地审计、引擎回归、平台引导与组包脚本，以及持续集成和发行工作流。 |
| `docs/` | [文档索引](docs/README.md)：区分比赛期历史资料与仍可查阅的技术、试玩和素材说明。历史资料不决定个人版的方向、主题或开发待办。 |

## 存档与回归

标题页「继续游戏」读取**最近一次**存档（自动档或三个手动槽中 `savedAt` 最新者）。「开始游戏」固定从序章重开，覆盖自动档，保留手动槽与已解锁内容（通关记录、时间穿梭器、博物馆）。章节预览使用独立的 `chapter` 来源。测试存档时使用隔离文件，覆盖正式局保存、重启续读及预览后原档可读三种情况。

三端使用同一套相对布局（物理落点由引擎决定）：

| 平台 | 存档根目录 | 文件 |
| --- | --- | --- |
| Windows 便携包 | 游戏根目录 `saves/`（只读时回退 `%APPDATA%\IppClub\DoraGame-<id>\saves\`） | `profile.sav` / `autosave.sav` / `slots/slot_1..3.sav` / `settings.ini` / `backups/` |
| Android / 掌机 | 应用私有存储（`Content.writablePath`，卸载即清） | 同上 |
| Web | 浏览器 IndexedDB 的 `/user`（离线包与解压目录绑定） | 同上 |

自动档每次写入会滚动 `backups/autosave.sav.1..3` 历史代；覆盖/删除前会隔离到 `backups/*.prev` 或 `*.reset`。旧版 `watch-save/` 布局（`archive.txt` / `session.txt` / `slots/` / `controls.txt`）由存档模块在启动时自动迁移并保留读取回退；Windows 引导仍会额外迁移 `save/` 与 `%APPDATA%` 下的更旧存档。迁移与兼容规则见 [存档模块](Script/watch/save.ts)。

存档相关回归：`dofile("tools/verify-session-save.lua")`（局中档/槽位/坏档）、`verify-windows-portable.lua`（便携布局/设置）、`verify-save-layout.lua`（三端布局迁移与写权限探针）、`verify-save-compat.lua`（版本迁移与清除全部存档）。

1. 在仓库根目录运行 `python3 tools/check-repo.py` 与 `python3 tools/audit-assets.py`，检查 TS/Lua 配对、Markdown 相对链接、素材、图集与字库。
2. 改 TypeScript 后，核对并提交本次构建产生差异的同名 Lua。在干净检出中重建后，以 `git diff --exit-code -- init.lua Script/watch/` 检查产物一致性。
3. 按改动在引擎项目上下文用 `dofile("tools/verify-session-save.lua")` 等脚本回归。片头用 `verify-brand-splash.lua`，正式局续读用 `verify-session-save.lua`，Windows 存档布局用 `verify-windows-portable.lua`，红布车用 `verify-p1-gameplay.lua`，低模四房用 `verify-xiaoman3d.lua`，原生后处理朝向用 `verify-postfx-orientation.lua`，各端输入隔离用 `verify-target-isolation.lua`。
4. 改输入、渲染或打包时记录设备、系统、分辨率和实际启动结果。提交前执行 `git diff --cached --check` 和 `git diff --cached --stat`，提交信息沿用 `类型(范围): 变更摘要`。

## 比赛版发行流程（历史参考）

以下为比赛仓原有三端组包方式，不是当前 fork 的发布指令。此仓暂不发布或部署，也不沿用比赛仓的发布凭据。首发前需单独确认版本、目标、运行环境、签名和许可，用户批准后才启用适用工作流。

- **Windows 通用便携包**使用 [Windows 发行工作流](.github/workflows/release-windows.yml)。`v*` 标签触发 `windows-x64.zip` 组装，并在 Windows 上检查包体结构、PE 元数据、便携启动及只读回退。本地组包入口为 `tools/make-windows-pack.sh`（源码包可用 `tools/make-dora-source-pack.sh` 本地按需打包）；Windows 包需要 Dora SSR v1.10.2 引擎及 Win32 启动器。
- **Android 通用包**由 [Android 发行工作流](.github/workflows/release-android.yml) 构建 `android-universal.apk`（兼容 `arm64-v8a` / `armeabi-v7a`，支持触屏与手柄、横竖屏自适应）。上传至公开发行页需要正式签名。
- **Web 网页离线包**由 [Web 工作流](.github/workflows/deploy-web.yml) 随版本标签构建并上传 `web-html.zip` 到同版 Release。完整解压后打开 `WestwardWatch-Web/WestwardWatch.html`（运行时、资源分片、品牌图标与引擎许可统一收拢在 `runtime/`）。部署 GitHub Pages 是单独的可选步骤。

原比赛版安装包仍在[比赛版 Releases](https://github.com/hxsx1016/dora-game/releases)，不代表本仓已发布。

## 包体优化与素材重制

三端发行包共用同一套 `assets/` 运行时素材，体积主要由音频、PNG 与引擎运行时决定。发布预算（release workflows 超限会失败）：Windows x64 ZIP ≤ 76 MB、Web 离线 HTML ZIP ≤ 70 MB、Android universal APK ≤ 138 MB（2026-12 基线下实测约 71 MB / 65 MB / 131 MB）。

素材重制工具（需要本机相应工具，结果直接提交；CI 不依赖这些工具）：

- 音频：`python3 tools/optimize-audio.py --ffmpeg <ffmpeg>`。全部运行时音效/人声为 OGG Vorbis 48 kHz 立体声（`-q 6`），脚本同时改写 TS/Lua、`tools/` 与 CI 中的引用；新增音频请直接放 `.ogg` 或跑该脚本。
- 图片：`python3 tools/optimize-images.py`。全部 PNG 走 oxipng 无损压缩，不透明背景/CG/品牌图额外做 256 色量化（PSNR ≥ 40 dB 才采用）。
- 字体：`python3 tools/build-font-subset.py`。按 `init.ts` 与 `Script/watch/**/*.ts` 字符串字面量字符集子集化两套 OFL 字库；新增文案后重跑，`tools/audit-assets.py` 会以 0 缺字作硬门禁。

打包裁剪：

- Windows：`tools/make-windows-pack.sh` 只复制引擎 `Shader`/`LICENSES` 与 `lualib_bundle.lua`，剔除引擎 `Font`/`Image`/`Agent`/`Dora` 及 `assets/xiaoman3d/manifest.json`。
- Android：`tools/patch-android-apk.py` 白名单剔除模板 APK 的引擎 `Font`/`Image`/`Script` 运行时资源，只保留 `assets/Script/Lib/lualib_bundle.lua` 与游戏脚本。
- Web：`tools/export-html.mjs` 裁剪 Web Player 内置的引擎默认字体（`/builtin/Font/*`），并将引擎 wasm 预 gzip（离线 loader 用 `DecompressionStream` 解压）。

验证顺序：`python3 tools/check-repo.py`、`python3 tools/audit-assets.py`、`python3 tools/audit-audio.py`，随后按平台组包并核对包体预算。
