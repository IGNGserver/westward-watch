"""Stage a clean Unity snapshot, build locally or serve only a completed static site."""
import argparse
import functools
import http.server
import os
from pathlib import Path
import shutil
import struct
import subprocess
import tempfile
import threading
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]
SCRATCH = Path(os.environ.get("BUILD_SCRATCH_ROOT") or Path.home() / ".build").resolve() / "westward-watch/unity-web"
VERSION = (ROOT / "Unity/ProjectSettings/ProjectVersion.txt").read_text().split()[1]
SHEETS = {
    "actors-hd": "soldier_idle soldier_fire soldier_hit soldier_run soldier_step soldier_roll child_idle child_run child_step",
    "actors_enemies_anim": "en_gun_ en_brk_",
    "scene_dark_pixel": "dp_shadow_contact",
    "props_ming": "pickup_ammo",
    "sprites": "cover_wood winch",
    "vfx_ming_fx": "muzzle_0 hit_spark_0 flame_ debris_0",
}
SOUNDS = (
    "combat/shot", "combat/actor_hit", "combat/gate_winch_start", "combat/reload_solved",
    "combat/enemy_warn", "combat/prop_break", "combat/campaign_failed", "gate/gate_slam", "ui/segment_clear"
)
FILES = {"LOADER": "*.loader.js", "FRAMEWORK": "*.framework.js", "DATA": "*.data", "WASM": "*.wasm"}


def workspace(label):
    if ROOT == SCRATCH or ROOT in SCRATCH.parents:
        raise SystemExit("Set BUILD_SCRATCH_ROOT outside the repository")
    SCRATCH.mkdir(parents=True, exist_ok=True)
    if shutil.disk_usage(SCRATCH).free < 20 * 1024**3:
        raise SystemExit(f"Less than 20 GiB free on {SCRATCH}")
    return Path(tempfile.mkdtemp(prefix=label + "-", dir=SCRATCH))


def stage(folder):
    project = folder / "Unity"
    for name in ("Packages", "ProjectSettings", "Assets"):
        shutil.copytree(ROOT / "Unity" / name, project / name)
    resources = project / "Assets/Resources"
    resources.mkdir()
    frames = []
    for sheet in ["street", "gate", *SHEETS]:
        png = ROOT / f"assets/art/{sheet}.png"
        shutil.copy(png, resources)
        width, height = struct.unpack(">II", png.read_bytes()[16:24])
        if max(width, height) > 2048:
            raise ValueError(f"{sheet} would be resized by Unity")
        if sheet not in SHEETS:
            frames.append(f"{sheet} {sheet} 0 0 {width} {height}")
            continue
        for clip in ET.parse(png.with_suffix(".clip")).getroot():
            key = clip.attrib["A"]
            if not any(key == item or (item.endswith("_") and key.startswith(item))
                       for item in SHEETS[sheet].split()):
                continue
            x, y, w, h = map(int, clip.attrib["B"].split(","))
            if x + w > width or y + h > height:
                raise ValueError(f"Outside texture: {key}")
            frames.append(f"{sheet} {key} {x} {y} {w} {h}")
    (resources / "frames.txt").write_text("\n".join(frames) + "\n", encoding="ascii")
    (resources / "Combat").mkdir()
    for sound in SOUNDS:
        shutil.copy(ROOT / f"assets/audio/{sound}.ogg", resources / "Combat")
    shutil.copy(ROOT / "assets/audio/bgm/gate_siege_45s.ogg", resources)
    return project


def overlay(site):
    shutil.copytree(ROOT / "Web", site, dirs_exist_ok=True)
    shutil.copy(ROOT / "assets/art/gate.png", site)
    for name in ("OFL-LXGW-NeoZhiSong.txt", "OFL-LongCang.txt", "lxgw-neo-zhisong.ttf", "longcang-brush.ttf"):
        shutil.copy(ROOT / "assets/font" / name, site)
    shutil.copy(ROOT / "LICENSE", site / "LICENSE.txt")
    shutil.copy(ROOT / "LICENSE-ASSETS.md", site)


def payload(site):
    names = {}
    for key, pattern in FILES.items():
        matches = list((site / "Build").glob(pattern))
        if len(matches) != 1 or not matches[0].stat().st_size:
            raise SystemExit(f"Expected one uncompressed Build/{pattern} in {site}")
        names[key] = matches[0].name
    return names


def build():
    editor = os.environ.get("UNITY_EDITOR") or shutil.which("Unity") or str(
        Path.home() / "Unity/Hub/Editor" / VERSION / "Editor/Unity")
    if not Path(editor).is_file() or not os.access(editor, os.X_OK):
        raise SystemExit(f"Set UNITY_EDITOR to licensed Unity {VERSION} with Web Build Support")
    folder = workspace("build")
    project = stage(folder)
    site = folder / "site"
    log = folder / "editor.log"
    print(f"Unity log: {log}", flush=True)
    subprocess.run([editor, "-batchmode", "-nographics", "-quit", "-projectPath", str(project),
                    "-buildTarget", "WebGL", "-executeMethod", "Westward.WebBuild.Build",
                    "-logFile", str(log)], env=dict(os.environ, WATCH_OUTPUT=str(site)), check=True)
    names = payload(site)
    prepare_site(site, names)
    (SCRATCH / "last-build.txt").write_text(str(site))
    print(f"Web root: {site}")


def prepare_site(site, names):
    overlay(site)
    boot = site / "boot.js"
    script = boot.read_text()
    for token, name in names.items():
        script = script.replace("{{" + token + "}}", name)
    boot.write_text(script)


class Handler(http.server.SimpleHTTPRequestHandler):
    extensions_map = {**http.server.SimpleHTTPRequestHandler.extensions_map,
                      ".wasm": "application/wasm", ".js": "text/javascript", ".data": "application/octet-stream"}

    def end_headers(self):
        self.send_header("Cache-Control", "no-store")
        super().end_headers()


def serve(port, smoke=False):
    record = SCRATCH / "last-build.txt"
    if not record.is_file():
        raise SystemExit("No completed build. Run web.py build first.")
    site = Path(record.read_text()).resolve()
    if SCRATCH not in site.parents or site.name != "site":
        raise SystemExit("Invalid Web root")
    payload(site)
    with http.server.ThreadingHTTPServer(("127.0.0.1", port), functools.partial(Handler, directory=site)) as server:
        print(f"http://127.0.0.1:{server.server_port}/  ({site})", flush=True)
        if smoke:
            threading.Thread(target=server.serve_forever, daemon=True).start()
            try:
                subprocess.run(["node", str(Path(__file__).with_name("smoke.cjs")),
                                f"http://127.0.0.1:{server.server_port}/"], check=True)
            finally:
                server.shutdown()
        else:
            server.serve_forever()


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("command", choices=["stage", "build", "serve", "test", "browser", "smoke"])
    parser.add_argument("--port", type=int, default=8080)
    args = parser.parse_args()
    if args.command == "stage":
        print(stage(workspace("stage")))
    elif args.command == "build":
        build()
    elif args.command == "smoke":
        serve(0, smoke=True)
    elif args.command == "serve":
        serve(args.port)
    else:
        folder = workspace("test")
        project = stage(folder)
        test = folder / "checks"
        shutil.copytree(project / "Assets/Core", test)
        shutil.copy(Path(__file__).with_name("RunChecks.cs"), test)
        (test / "Checks.csproj").write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework>'
            '<OutputType>Exe</OutputType><LangVersion>9.0</LangVersion></PropertyGroup></Project>')
        subprocess.run(["dotnet", "run", "--project", str(test), "--", str(project / "Assets/Resources")],
                       cwd=folder, check=True, env=dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT="1"))
        print(f"Test files: {folder}", flush=True)
        if args.command == "browser":
            site = folder / "fixture"
            prepare_site(site, {key: "test" + pattern[1:] for key, pattern in FILES.items()})
            with http.server.ThreadingHTTPServer(("127.0.0.1", 0), functools.partial(Handler, directory=site)) as http:
                threading.Thread(target=http.serve_forever, daemon=True).start()
                try:
                    subprocess.run(["node", str(Path(__file__).with_name("browser.cjs")),
                                    f"http://127.0.0.1:{http.server_port}/", str(folder)], check=True)
                finally:
                    http.shutdown()
