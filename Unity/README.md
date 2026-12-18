# 向西守望 · Unity Web

后续版只构建 Web。浏览器下载 Unity 生成的 WebAssembly 和资源，在玩家设备上运行 C# 玩法与 Unity 画面、声音。服务器只提供静态文件。本地测试不需要账号接口。未来接入 IGNG Games 时另行确定入口和数据边界，目前没有连接或上传。

本轮用「局外人（OUTSIDER）」团队[比赛原作](https://github.com/hxsx1016/dora-game)的长街与城门验证短局玩法。主题、章节和最终数值仍可调整。单局状态仅在内存中，刷新会重开，比赛版存档保持原样。

## 构建与试玩

从仓库根目录执行。使用 Python 3.10+ 和已获授权的 [Unity 6000.0.65f1](https://unity.com/releases/editor/whats-new/6000.0.65f1)，需要同版本 **Web Build Support**。脚本不安装编辑器、不登录或激活。默认查找 PATH 中的 Unity 或下方 Linux Hub 路径，可指定其他安装位置。

```sh
export UNITY_EDITOR="$HOME/Unity/Hub/Editor/6000.0.65f1/Editor/Unity"
python3 tools/unity-web/web.py build
python3 tools/unity-web/web.py serve --port 8080
```

打开 <http://127.0.0.1:8080/>。预览只监听本机，Ctrl+C 停止。构建成功时打印本次静态站点 `site/` 的绝对路径。`serve` 和 `smoke` 读取最近一次成功构建的路径，构建失败时注意区分旧产物。不能用 file 协议直接打开源码 HTML。

- 默认构建区为 `~/.build/westward-watch/unity-web/`。需要调整时把 `BUILD_SCRATCH_ROOT` 设为源码树外的本机盘路径。开始前检查可用空间至少 20 GiB。每次使用独立副本，Unity 日志为该副本旁的 `editor.log`。
- `python3 tools/unity-web/web.py stage` 可单独准备输入。脚本复制工程源码，按 [素材清单](../tools/unity-web/web.py) 从根目录原图集提取帧坐标、复制贴图和音频至副本的 Resources。无需在源码目录打开 Editor。场景及引用由脚本生成，不依赖手工拖拽或本机 GUID。
- [WebBuild.Build](Assets/Editor/WebBuild.cs) 在副本内创建唯一场景，挂载 [WatchPlayer](Assets/WatchPlayer.cs)，调用 WebGL 构建。构建完成后写入 [页面](../Web/index.html)、加载器路径、字体和署名。Editor 播放模式没有网页输入桥，验收用 HTTP 入口。

## 一局怎么玩

点击「开始护送」。靠近金色标记牵起小满，清掉两名追兵，到长街右端交互。到城门中央启动绞盘，坚持 45 秒后到门洞交互撤离。留意红色攻击预警，横移躲落火，纵移避开枪线，翻滚可以短暂无伤。右侧药包可回 35 体力并补满弹药，只能取一次。体力耗尽或成功出城后均可重开。

| 操作 | 键鼠 | 标准映射手柄 | 触屏 |
| --- | --- | --- | --- |
| 移动 | WASD 或方向键 | 左杆或方向键 | 左下摇杆 |
| 开火 | 左键对准目标，或按 F 自动选敌 | RT 或 X，右杆左右选向 | 按住开火 |
| 交互、确认 | E 或 Enter | Y 或 RB | 对应动作键或菜单按钮 |
| 翻滚 | 空格 | A | 翻滚 |
| 暂停或继续 | Esc | Start | 右上角暂停、继续守望 |

没有交互目标时按交互可提前装填，打空自动装填。连射优先最近目标。网页通过 [Pointer Events、键盘与 Gamepad API](../Web/watch.js) 同帧采样，按来源叠加移动并限制总速度。标准手柄可能需要先按键才对浏览器可见。提示随输入变化，触屏按钮始终可用。失焦暂停，手柄断开不影响其他来源，重连先松开按键并让摇杆回中。

## 本地验证

```sh
git diff --check
python3 tools/check-repo.py
python3 tools/audit-assets.py
python3 tools/unity-web/web.py test
python3 tools/unity-web/web.py browser
# 已成功构建后
python3 tools/unity-web/web.py smoke
```

- `test` 用 .NET 10 SDK 编译 [C# 核心](Assets/Core/GateRun.cs) 和[绘制指令](Assets/Core/Battlefield.cs)，跑胜负、重试、暂停、补给、装填、预警与素材引用。测试工程和二进制只存在于构建区。
- `browser` 和 `smoke` 需要 Node.js、Playwright 及 Chromium。使用已安装的环境，必要时将 `NODE_PATH` 指向含 playwright 的本机 node_modules，`CHROMIUM` 指向浏览器可执行文件。`browser` 先跑核心，再用本地 HTTP 加载网页、HUD、输入脚本和 [.jslib](Assets/Plugins/WebGL/Watch.jslib)。用测试加载器、模拟堆和 .NET 子进程代替 Unity WASM，模拟触点与标准手柄。截图使用静态背景，只验证布局。该测试驱动不会进入站点。
- `smoke` 使用实际构建和临时回环 HTTP 端口，检查 WASM 响应、开局、移动、牵手、清街及暂停。需要浏览器提供可用的 WebGL 2 环境。另需在实际设备检查图集方向、声音解锁、帧率和完整对局。
- 桌面 Windows 浏览器接实体手柄，iPad Safari 和 Android Chrome 各测横竖屏、地址栏收放、安全区、三指同时移动开火翻滚。按住触屏摇杆再用手柄交互，同时按键盘验证来源独立。持续移动开火时切走标签、锁屏、取消触点、拔出手柄再接回，确认没有残留和重复交互。记录设备、系统、浏览器、视口和结果。参考 [Unity 6 Web 浏览器兼容表](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/intro/browsercompatibility)，优先用最新浏览器，兼容表不代表本项目通过实测。

## 静态托管与许可

经单独授权后，托管整个 `site/`，保留大小写和目录结构，支持域名根目录或以斜杠结尾的子路径。使用 HTTPS，首页为 index.html。确保 .wasm 为 application/wasm，.js 为 text/javascript，.data 为 application/octet-stream，.ttf 为 font/ttf。缺失文件返回 404，避免回退成首页。当前构建关闭 Unity 预压缩和多线程，无需为原始文件添加 Content-Encoding。更新时整体替换同一构建的文件，首页、boot.js 和同名资源重新验证缓存。只给站点目录提供 HTTP 访问，隔离工程副本与日志。

保留[原团队署名与修改说明](../Web/credits.html)、[AGPL-3.0](../LICENSE)、[素材协议和第三方清单](../LICENSE-ASSETS.md)、两套字体 OFL 文件以及 Unity 生成的通知。公开分发前核对引擎条款、各项许可与对应源码提供方式，将页面中的开发仓链接核实或更新为实际构建对应的完整源码入口。当前分支尚未对外发布。
