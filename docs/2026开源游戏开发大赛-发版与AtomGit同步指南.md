> **历史归档**：比赛期历史资料，仅用于回顾原版；不是个人仓库的现行设定、开发要求或待办。

# 《向西守望》2026 开源游戏开发大赛 · 发版与 AtomGit 同步指南

首个公开试玩使用 **`v0.1.0`**。同步到 AtomGit 时应使用与 GitHub Release 相同的 tag、构建提交和附件。

## 1. 玩家下载哪一个包

GitHub Release 仅发布 **3 个通用产物**（文件名均带前缀 `WestwardWatch-<版本>-`），Release 文案最开头即提供三端直链，文件校验值直接查看 GitHub Release 资产自带的 `sha256` 摘要（不再额外上传 `SHA256SUMS*.txt`）。

| 文件名后半段 | 内容与启动方法 |
| --- | --- |
| `windows-x64.zip` | Windows 10/11 x64 通用便携包（Direct3D 12）。完整解压后双击 `WestwardWatch/WestwardWatch.exe`。 |
| `android-universal.apk` | Android 通用安装包，同时包含 `arm64-v8a` 与 `armeabi-v7a`，支持触屏与手柄、横竖屏自适应（兼容手机、平板及安卓掌机）。 |
| `web-html.zip` | 离线网页文件包。完整解压后双击 `WestwardWatch-Web/WestwardWatch.html`，保留同级 `runtime/` 目录即可离线游玩（支持键鼠、触屏与手柄）。 |

Actions 的 `westward-watch-web-bundles` 保留 14 天，内含 **`WestwardWatch-<版本>-web-html.zip`、`WestwardWatch-<版本>-web-server.zip` 和 `SHA256SUMS-web.txt`**。`web-server.zip` 供 HTTP 静态托管，Pages 部署使用同一次导出的 `web-server/`。如需本地调试 OpenGL 版、锁定横屏掌机版或 Dora 源码包，仍可分别调用 `tools/make-windows-pack.sh --backend opengl`、`tools/make-android-pack.sh --profile handheld`、`tools/make-dora-source-pack.sh` 手工组装。

项目代码许可（AGPL-3.0）、原创非代码资产许可（CC BY 4.0）、AI 使用与素材署名可在同 tag 仓库中查阅。Windows、Web 与手工组装的 Dora 源码包根目录含 `LICENSE` 与 `LICENSE-ASSETS.md`，Android APK 内为 `assets/LICENSE` 与 `assets/LICENSE-ASSETS.md`。[代码许可](../LICENSE) · [资产许可](../LICENSE-ASSETS.md) · [AI 使用与素材声明](AI使用与素材声明.md)

## 2. 从验收提交发出首个公开试玩

1. 将发行修正与游戏内容整合到要发布的提交。记录验收通过的 **40 位提交 SHA**，确认该提交含三个平台的 tag 工作流和 `.github/workflows/publish-assets.yml`。本轮核对基线为 `55826e793a38d4b27907c4d4204734c6fcb76091`，修正也必须随 tag 进入版本。
2. 需要候选包时，可在 Actions 手动运行 Windows、Android，保留 `publish_release=false`。Web 手动运行可关闭 `deploy_pages`。分支上留空版本会生成 `dev-<短SHA>`（Windows/Android）或 `web-<短SHA>`。Android 公开发布要求正式签名，仓库 Secrets 为 `ANDROID_KEYSTORE_B64`、`ANDROID_KEYSTORE_PASSWORD`、`ANDROID_KEY_ALIAS`、`ANDROID_KEY_PASSWORD`。
3. 用有推送权的账号执行以下 Bash 命令。让这次 tag push 触发三个工作流，Release 页由 CI 创建。直接用 Releases API 创建公开版本会绕过草稿组装；若从另一个 Actions 工作流推 tag，默认 `GITHUB_TOKEN` 的 push 通常不会触发下游工作流。

```bash
set -eu
repo=hxsx1016/dora-game
tag=v0.1.0
: "${RELEASE_SHA:?请先将 RELEASE_SHA 设为已验收的完整提交 SHA}"
test "$(git rev-parse "$RELEASE_SHA^{commit}")" = "$RELEASE_SHA"
git merge-base --is-ancestor 55826e793a38d4b27907c4d4204734c6fcb76091 "$RELEASE_SHA"
git tag -a "$tag" "$RELEASE_SHA" -m "《向西守望》首个公开试玩 $tag"
git push origin "refs/tags/$tag"
test "$(gh api "repos/$repo/commits/refs/tags/$tag" --jq .sha)" = "$RELEASE_SHA"
```

4. 在 Actions 查看该 tag 的 Windows、Android、Web 三次运行。Windows 校验 `windows-x64.zip` 结构、裁剪与 PE 元数据，并在原生 runner 做中文空格路径启动、便携存档、只读回退及窗口关闭拦截测试。Android 检查通用 APK 清单、签名、16 KB ZIP 对齐、双 ABI 与触屏+手柄模块完整性。Web 校验白名单、资源预算、两种目录和离线加载脚本。
5. 三端独立构建，发布 job 按版本排队。各自核对远端 tag 解引用后的 commit 和本端构建校验值，然后仅将主包上传到同一草稿，并立即用 GitHub 返回的资产 `digest` 逐字复核。最后一个 job 确认三个主包均已上传且摘要有效后公开。普通版本标签（如 `v0.3.0`）为正式 Release，含连字符的版本（如 `v0.3.0-rc1`）标记为预发行。草稿文案以三端直链表格开头，末尾附隐藏标记 `<!-- build-commit: <SHA> -->` 供并发重试核对，编辑草稿时保留该标记即可。已公开版本的重跑只核对附件；内容修订使用新 tag。

**Pages 与离线试玩独立。** Web 的 `v*` tag 只构建并参与 Release。匹配路径的 PR 和两个监听分支（`main`、`exp/multi-device-adapt`）均可产出 Actions ZIP。仅 `main` push 或勾选 `deploy_pages` 的手动运行会查询仓库的 `has_pages`。为 false 时保留 ZIP 并跳过部署。要开放在线入口，由管理员在 Settings → Pages 配置 GitHub Actions 后再部署，以成功部署给出的地址为准。

## 3. 下载核验并同步 AtomGit

先从已公开的 GitHub Release 下载 **3 个通用包** 到空目录，并用 GitHub Release 记录的 `digest` 核对下载文件的 SHA-256。以下示例适用 Bash 和 GNU coreutils，macOS 可将 `sha256sum -c` 换成 `shasum -a 256 -c`。

```bash
set -eu
repo=hxsx1016/dora-game
tag=v0.3.0
: "${RELEASE_SHA:?请使用已验收的完整提交 SHA}"
test "$(gh api "repos/$repo/commits/refs/tags/$tag" --jq .sha)" = "$RELEASE_SHA"
out=$(mktemp -d)
gh release download "$tag" --repo "$repo" --dir "$out"
gh release view "$tag" --repo "$repo" --json assets \
  --jq '.assets[] | "\(.digest | ltrimstr("sha256:"))  \(.name)"' \
  | (cd "$out" && sha256sum -c -)
echo "已校验的 AtomGit 附件目录：$out"
```

在 AtomGit 建立公开仓库，首次添加远端时将下例 URL 换成实际地址。将已验收提交推至 AtomGit 的 main，并推送同一个本地附注 tag。如目标 main 已前进且推送遭拒，先核对两端历史。以下命令不会强推。

```bash
git remote add atomgit 'https://atomgit.com/<命名空间>/<仓库名>.git'
test "$(git rev-parse "refs/tags/$tag^{commit}")" = "$RELEASE_SHA"
git push atomgit "$RELEASE_SHA:refs/heads/main" "refs/tags/$tag"
test "$(git ls-remote atomgit "refs/tags/$tag^{}" | cut -f1)" = "$RELEASE_SHA"
```

在 AtomGit 为该 tag 创建 Release，原样上传下载目录中的 3 个通用包，并在文案最开头附上下载直链。从 AtomGit 下载附件复核 SHA-256 后，将公开仓库、tag 和可运行发行页链接填入大赛个人中心。

## 4. 参赛提交核对

- [ ] 核对开源许可及 AI/素材声明，按最终包确认 26 份人声的实际来源；如替换真人录音，同步更新署名。
- [ ] 真机验收 Windows 标准版与兼容版、Android 手机与 KTR 掌机，并在浏览器离线打开 Web 包；按平台核对输入、音频、存档与退出。
- [ ] 至少 3 位首次试玩者用默认设置盲测，记录时长、反馈及调整。
- [ ] 准备 5 分钟以内的实机演示，覆盖双线、风台数到二十、慢时连线换弹与片尾，发布至 B 站并附赛事话题。
- [ ] 整理至少 3 篇不重复的开发者日志，可从 `docs/dev-log-2026-11-26` 分支的 `docs/dev-log/` 选稿。
- [ ] 大赛个人中心在 11 月 28 日 00:00 开放提交，集中开发截止 12 月 6 日 23:59。申报 Dora 开源社区奖还需将兼容版本上架原子派社区，按赛事要求在 12 月 27 日 23:59 前核对 ≥ 20 个点赞和审核状态。
