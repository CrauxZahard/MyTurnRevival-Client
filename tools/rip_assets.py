"""Export the original game (assets + script stubs) as a Unity project with AssetRipper, for the Unity rebuild.

Downloads the pinned AssetRipper release into tools/bin/ (checked by SHA-256), runs it headless (no window, local port only),
loads the unpacked APK folder (bundles + bin/Data + lib/arm64-v8a/libil2cpp.so + global-metadata.dat, so Cpp2IL can recover
the script classes) and exports a Unity project. Read-only on the input. See docs/ASSET_RIP.md.

Usage: python -I tools/rip_assets.py [--input raw/apk_cn_2.1_unpacked] [--output work/rip/cn21] [--port 8765]
"""
import argparse
import hashlib
import io
import os
import socket
import subprocess
import sys
import time
import urllib.parse
import urllib.request
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
VERSION = '2.0.0'
URL = f'https://github.com/AssetRipper/AssetRipper/releases/download/{VERSION}/AssetRipper_win_x64.zip'
SHA256 = '9a7ef0e7c5c3ea5b90b4e6d855e2d98d5f7ec8c3f9e26fccbc194c6a7b01baf7'
TOOL_DIR = ROOT / 'tools' / 'bin' / f'AssetRipper-{VERSION}'
EXE = TOOL_DIR / 'AssetRipper.GUI.Free.exe'

# Export settings (AssetRipper's /Settings/Update form). Checkboxes: present = on.
SETTINGS = {
    'BundledAssetsExportMode': 'GroupByBundleName',  # keep one folder per original bundle: makes rebuilding the same names easy
    'ScriptContentLevel': 'Level2',                  # classes + serialized fields + method stubs (bodies are not recoverable)
    'AudioExportFormat': 'Default',
    'ImageExportFormat': 'Png',
    'LightmapTextureExportFormat': 'Yaml',
    'SpriteExportMode': 'Yaml',
    'ShaderExportMode': 'Dummy',                     # shaders are rewritten by hand; dummies keep material references
    'TextExportMode': 'Parse',
    'ScriptLanguageVersion': 'AutoSafe',
    'ScriptExportMode': 'Hybrid',
    'DefaultVersion': '0.0.0a0',
    'TargetVersion': '0.0.0a0',
    'PreferOriginalTextureExtension': 'on',
}


def ensure_tool():
    if EXE.exists():
        return
    print(f'downloading AssetRipper {VERSION} ...')
    data = urllib.request.urlopen(URL, timeout=300).read()
    got = hashlib.sha256(data).hexdigest()
    if got != SHA256:
        raise SystemExit(f'AssetRipper download: SHA-256 {got} != {SHA256}')
    TOOL_DIR.mkdir(parents=True, exist_ok=True)
    zipfile.ZipFile(io.BytesIO(data)).extractall(TOOL_DIR)


def post(base, path, fields, timeout):
    body = urllib.parse.urlencode(fields).encode()
    req = urllib.request.Request(base + path, data=body, method='POST',
                                 headers={'Content-Type': 'application/x-www-form-urlencoded'})
    with urllib.request.urlopen(req, timeout=timeout) as r:
        return r.status


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--input', default=str(ROOT / 'raw' / 'apk_cn_2.1_unpacked'))
    ap.add_argument('--output', default=str(ROOT / 'work' / 'rip' / 'cn21'))
    ap.add_argument('--port', type=int, default=8765)
    a = ap.parse_args()
    src, out = Path(a.input).resolve(), Path(a.output).resolve()
    if not (src / 'assets').is_dir():
        raise SystemExit(f'{src} is not an unpacked APK (run tools/rebuild.py raw first)')
    if out.exists() and any(out.iterdir()):
        raise SystemExit(f'{out} is not empty')
    ensure_tool()
    logs = ROOT / 'work' / 'logs'
    logs.mkdir(parents=True, exist_ok=True)
    with socket.socket() as s:
        if s.connect_ex(('127.0.0.1', a.port)) == 0:
            raise SystemExit(f'port {a.port} is in use (another AssetRipper?)')
    flags = getattr(subprocess, 'CREATE_NO_WINDOW', 0)
    proc = subprocess.Popen([str(EXE), '--headless', '--port', str(a.port), '--log-path', str(logs / 'assetripper.log')],
                            stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, creationflags=flags)
    base = f'http://127.0.0.1:{a.port}'
    try:
        for _ in range(60):
            try:
                urllib.request.urlopen(base + '/', timeout=2)
                break
            except OSError:
                time.sleep(0.5)
        post(base, '/Settings/Update', SETTINGS, 60)
        t = time.time()
        post(base, '/LoadFolder', {'Path': str(src)}, 3600)
        print(f'loaded {src} in {time.time() - t:.0f} s')
        t = time.time()
        post(base, '/Export/UnityProject', {'Path': str(out)}, 4 * 3600)
        print(f'exported to {out} in {time.time() - t:.0f} s (log: {logs / "assetripper.log"})')
    finally:
        proc.terminate()


if __name__ == '__main__':
    main()
