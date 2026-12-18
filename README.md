# 向西守望 · Westward Watch

> 本仓是比赛结束后独立维护的公开 fork，继承「局外人（OUTSIDER）」团队的[比赛原版](https://github.com/hxsx1016/dora-game)。下列试玩包与说明对应比赛原版，本仓尚未发布自己的版本。下面的主题与玩法是比赛版记录，不代表个人版接下来的方向；旧计划见[文档索引](docs/README.md)。

明初温州宁村所遇袭。你先扮演戍卒周戍，护送八岁的妹妹小满穿过街市，在城门断后。守点结束时，周戍若还剩至少八成生命，就能背起妹妹，走过五段山道；否则由小满独自潜行，循灯去找北塔。

**[下载比赛原版的公开试玩包](https://github.com/hxsx1016/dora-game/releases/latest)**

| 设备 | 下载与启动 |
| --- | --- |
| Windows 10/11 x64 · 键鼠 | 下载 `windows-x64.zip` 结尾的通用便携包，完整解压后双击根目录的 `WestwardWatch.exe`。 |
| Android / KTR 掌机 · 触屏或手柄 | 下载 `android-universal.apk` 结尾的通用安装包（兼容 64/32 位 ARM、手机/平板与安卓掌机，支持横竖屏与手柄）。掌机默认触屏，**按下手柄任意键即切到手柄并隐藏触控浮钮**；画面默认铺满全屏（20:9 等长屏也不再两侧留黑边），可在设置「画面比例」切回「标准 16:9」。 |
| 浏览器 · 键鼠、触屏或手柄 | 下载文件名以 `-web-html.zip` 结尾的网页离线包，完整解压后用浏览器打开 `WestwardWatch-Web/WestwardWatch.html`。 |
| Dora SSR（v1.10）源码运行 | 在 Dora SSR（含掌机端 Dora Go）中打开项目根目录并运行 `init.lua`（横屏 Android / 掌机端自动启用触屏与手柄双模）。 |

## 操作说明

| 项目 | 说明 |
| --- | --- |
| 启动方式 | Windows 解压后双击 `WestwardWatch.exe`；Android 安装 APK 后点图标；Web 解压后打开 `WestwardWatch-Web/WestwardWatch.html`；Dora SSR 源码运行打开根目录并运行 `init.lua`。 |
| 退出方式 | Windows 局内单击窗口关闭按钮会存档并暂停，或暂停菜单「退出游戏」；Android 标题页 2 秒内连按两次系统返回键退出，或暂停菜单「退出游戏」；Web 关闭标签页；掌机 HOME/返回由系统接管。 |
| 通用键位 | 键鼠 `WASD` 移动、鼠标瞄准左键开火、`E` 交互、`Shift` 掩体、`Space` 翻滚、`Esc` 暂停、长按 `R` 重试；手柄左摇杆移动、右摇杆瞄准、`RT/X` 开火、`Y/RB` 交互、`LT/LB` 掩体、`A` 翻滚、`Start` 暂停、长按 `Back` 1.2 秒重试；触屏按屏幕浮钮与右下动作台。完整分端键位见[各平台键位](docs/掌机与KTR赛道适配说明.md)。 |
| 画面比例 | Android 默认「铺满全屏」；Windows / 掌机目标默认「标准 16:9」，均可随时切换，设置自动保存。 |

**第一次玩**，跳过或看完开机片头，在标题页选「开始游戏」，从序章「叫醒」进入故事。「操作说明」列出当前设备的按键。正式游玩会自动保存，下次在标题页选「继续游戏」读取**最近一次**存档（自动档或手动槽位）；想自己留档，在暂停菜单选「存取档案」，可用三个手动槽位。标题页的「读取存档」可以选档，「选择章节」可单独试玩，正式进度另存。

**存档位置**（三端布局一致：`profile.sav` / `autosave.sav` / `slots/slot_1..3.sav` / `settings.ini` / `backups/`）：Windows 便携包在游戏目录的 `saves/`（只读时自动回退用户目录），整包复制即可换机；Android 在应用私有目录，卸载即清；网页版在浏览器 IndexedDB 中，与解压路径绑定，清理站点数据或移动文件夹会视为新档。旧版 `watch-save/` 存档会在首次启动时自动迁移，不会丢档。标题页「游戏设置」提供「清除全部存档」（先隔离备份到 `backups/` 再清空）。

**城外的红布车**出现在小满的独行线。城外、空村、密林和北塔使用低模 3D 场景，小满可以左右和前后移动。用键鼠时，在台面上走到车的**右柄**，对齐车辙，按住 `E` 和 `D` 向右拉到车轮落窝。拱下铁栓收起后，回左侧下石阶，按住 `Ctrl` 蹲过矮拱。

## 两条北上路

- **周戍护送**。城门前庭要守满 45 秒。兄妹同行后，背负小满穿过五段山道，用 3×3 连线慢时换弹，从三项本领中择一，在工台用沿途材料改制火铳。倒下后可以「重整再赴」，从护送第一段再出发。
- **小满独行**。数到二十后迈步出城，穿过空村和森林。在低拱前蹲伏，用桌下或草丛藏身，也能投瓶制造声响，引开拾荒者。两条路在北塔各有结局，双通关后可探索后院深井。

详细操作见[各平台键位](docs/掌机与KTR赛道适配说明.md)，比赛版剧情与场景设定见[剧本](docs/向西守望-剧情与剧本.md)和[明朝美术设定](docs/守望-明朝全局美术设定.md)，开发与发版协作见[开发与提交指南](CONTRIBUTING.md)。

![《向西守望》宣传封面 · 局外人出品](art-source/brand/promo_banner_16x9.png)

## 开源许可

「局外人（OUTSIDER）」团队使用 Dora SSR（v1.10.2）与 TypeScript 制作，参加 2026 开源游戏开发大赛。本项目代码与团队原创非代码资产分别标注授权范围：

| 范围 | 许可证 | 说明 |
| --- | --- | --- |
| 项目代码（`init.ts`、`init.lua`、`Script/`、`tools/` 等） | **AGPL-3.0** | 完整源代码遵循 GNU Affero General Public License v3.0，详见 [LICENSE](LICENSE) |
| 团队原创非代码资产（美术、3D 模型、原创音乐、音效、界面与剧本等） | **CC BY 4.0** | 允许署名后的商业使用、修改与再分发，须提供许可证链接（<https://creativecommons.org/licenses/by/4.0/>）并标明修改，不限 Dora 用途，详见 [LICENSE-ASSETS.md](LICENSE-ASSETS.md) |

## 第三方素材与组件声明

本项目第三方内容均保留原许可证，未使用来源不明、禁止再分发、非商业性（NC）或禁止演绎（ND）的素材。游戏运行时使用的第三方视听素材仅包含以下 2 枚开源字体（第三方素材占比极低，远低于 50%），完整逐目录素材清册见 [docs/AI使用与素材声明.md](docs/AI使用与素材声明.md)：

| 名称 | 来源与作者 | 许可证 | 使用范围 |
| --- | --- | --- | --- |
| 霞鹜新致宋（LXGW Neo ZhiSong） | [lxgw/LxgwNeoZhiSong](https://github.com/lxgw/LxgwNeoZhiSong)（lxgw） | SIL OFL 1.1（[OFL-LXGW-NeoZhiSong.txt](assets/font/OFL-LXGW-NeoZhiSong.txt)） | `assets/font/lxgw-neo-zhisong.ttf`，游戏正文、对话与菜单文字渲染 |
| 龙藏体（Long Cang） | [Google Fonts Long Cang](https://github.com/google/fonts/tree/main/ofl/longcang)（Google Fonts） | SIL OFL 1.1（[OFL-LongCang.txt](assets/font/OFL-LongCang.txt)） | `assets/font/longcang-brush.ttf`，游戏主标、章节标题与印章渲染 |
| Dora SSR（v1.10.2） | [IppClub/Dora-SSR](https://github.com/IppClub/Dora-SSR)（开放原子开源基金会 / IppClub） | MIT License（<https://github.com/IppClub/Dora-SSR/blob/main/LICENSE>） | 开源游戏引擎及 Windows / Android / Web 运行时 |
| TypeScriptToLua | 随 Dora SSR v1.10.2 内置 | MIT License | 将 `init.ts` 与 `Script/watch/**/*.ts` 编译为 Lua |
| MuseScore General SoundFont（v0.2） | [MuseScore General](https://ftp.osuosl.org/pub/musescore/soundfont/MuseScore_General/)（MuseScore） | MIT License | 仅开发期配合 FluidSynth（LGPL-2.1）与 vorbis-tools 离线渲染原创配乐分轨，不随游戏包分发 |
| Kokoro-82M-v1.1-zh | [hexgrad/Kokoro-82M-v1.1-zh](https://huggingface.co/hexgrad/Kokoro-82M-v1.1-zh)（hexgrad / LongMaoData 授权中文人声） | Apache-2.0 | 仅开发期离线合成小满（21 轨）与周戍（4 轨）中文语音，模型权重不随游戏包分发 |
| Qwen3-TTS-12Hz-0.6B-CustomVoice | [Qwen/Qwen3-TTS-12Hz-0.6B-CustomVoice](https://huggingface.co/Qwen/Qwen3-TTS-12Hz-0.6B-CustomVoice)（Qwen） | Apache-2.0 | 仅开发期离线合成序章老卒父亲（1 轨）中文语音，模型权重不随游戏包分发 |

## AIGC 声明（AI 使用声明）

本项目在 16 天线上集中开发期（2026-11-21 至 2026-12-06）内采用「人类团队主导创意、架构、剧本与验收，AI 工具辅助提效」模式，如实披露如下（完整逐项说明见 [docs/AI使用与素材声明.md](docs/AI使用与素材声明.md)）：

- **世界观、剧本与玩法设计**：由六人团队「局外人」原创策划与定稿（明初温州宁村所海防背景、双线对称叙事、80% 血量分流、3×3 慢时连线换弹、双通关深井与纪念展厅），AI 仅用于文字润色与文档整理。
- **程序代码与测试脚本**：使用 Codex / Claude / Gemini 编码智能体辅助编写与重构 TypeScript / Lua 游戏模块、自动化验证脚本与多端打包流水线；架构拆单、接口契约、分支合并与全量引擎回归验证均由人类成员审核把关。
- **美术与品牌资产**：部分场景底图、像素精灵与分镜底稿使用图像生成工具辅助绘制初稿，全部经离线像素限色降采样、透明抠底、脚底基线校准、分层重修及人工逐帧质检后入库；水墨 UI 与 3D 体素角色/道具由项目脚本与人工整理生成。
- **音频资产**：16 首原创配乐、8 轨环境循环与 146 份拟音音效均为项目原创编曲与物理建模离线合成；全部 26 份中文人声轨采用 **Apache-2.0 开源权重 TTS** 离线合成（小满 21 轨与周戍 4 轨使用 `Kokoro-82M-v1.1-zh`，序章父亲 1 轨使用 `Qwen3-TTS-12Hz-0.6B-CustomVoice`）并经人工音素校音与分场景卷积混响母带精修，无专有接口或 NC/ND 限制，且保留同名 WAV 路径支持随时零代码替换为真人录音。
