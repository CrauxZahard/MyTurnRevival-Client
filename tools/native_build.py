"""Build the native client for every platform in one go: the same project and sources, one output set per platform.

  python -I tools/native_build.py --version 3.1.0-r1                 content (Game.dll, bundles, ...) for all platforms
  python -I tools/native_build.py --version 3.1.0-r1 --shell --dev   + the apps (exe/apk; only when the shell changed)
  python -I tools/native_build.py --import --version ...              re-import the rip + regenerate the Lua wraps first

Steps (each a Unity batch run, hidden, log in work/logs/unity_<step>_<platform>.log):
  --import   tools/native_import.py, then NativeBuild.GenLua (tolua wraps; needed after every import)
  --shell    NativeBuild.BuildShell per platform -> native/Build/shell/<Platform>/: HybridCLR's AOT strip, the content
             (as below, against this shell's AOT assemblies) and the app with a snapshot of it (the base bundles + code)
  content    NativeBuild.BuildContent per platform -> native/Build/cdn/native/<Platform>/ (without --shell): what the
             in-app updater (the original CheckDownloadMgr / DownloadMgr) downloads, Assetbundles/Android + updateFiles

Per-platform settings (the server address and dev CDN as each platform sees them) are in PLATFORMS below; --server/--cdn
override them for every platform (e.g. a release build pointing at the live server).
"""
import argparse
import re
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
UNITY = r'E:\Programs\Unity\Editors\6000.3.29f1\Editor\Unity.exe'
NO_WINDOW = getattr(subprocess, 'CREATE_NO_WINDOW', 0)
PLATFORMS = {
    # name: (Unity -buildTarget, game server for the content, CDN baked into the shell)
    'win64': ('Win64', 'http://127.0.0.1:10819', None),                                   # exe takes -cdn on its command line
    'android': ('Android', 'http://10.0.2.2:10819', 'http://10.0.2.2:10824/native/'),     # emulator: 10.0.2.2 = this PC
}


def unity(step, target, *args):
    log = ROOT / 'work' / 'logs' / f'unity_{step}_{target.lower()}.log'
    log.parent.mkdir(parents=True, exist_ok=True)
    cmd = [UNITY, '-batchmode', '-quit', '-nographics', '-projectPath', str(ROOT / 'native'), '-buildTarget', target,
           '-logFile', str(log), *args]
    t = time.time()
    r = subprocess.run(cmd, creationflags=NO_WINDOW, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL,
                       stderr=subprocess.DEVNULL)
    text = log.read_text(encoding='utf-8', errors='replace') if log.exists() else ''
    errors = sorted(set(re.findall(r'^.*error CS\d+.*$', text, re.M)))
    for line in [l for l in text.splitlines() if '[NativeBuild]' in l][-3:]:
        print('   ', line.strip())
    if r.returncode != 0 or errors:
        for e in errors[:20]:
            print('   ', e)
        sys.exit(f'{step} for {target} failed (exit {r.returncode}), see {log}')
    print(f'  {step} {target}: ok ({time.time() - t:.0f} s)')


ANDROID = Path(UNITY).parent / 'Data' / 'PlaybackEngines' / 'AndroidPlayer'
MAIN = ROOT.parent / 'MyTurnRevival'


def release_keystore():
    """The live APK's key, found as the live client build finds it (MyTurnRevival/client/build.py): MT_KEYSTORE, else the
    path in MyTurnRevival/client/keys/release_keystore.txt; password in <keystore>.password (MT_KEYSTORE_PASS_FILE)."""
    import os
    local = MAIN / 'client' / 'keys' / 'release_keystore.txt'
    ks = Path(os.environ.get('MT_KEYSTORE') or (local.read_text(encoding='utf-8').strip() if local.exists() else ''))
    pw = Path(os.environ.get('MT_KEYSTORE_PASS_FILE', str(ks) + '.password'))
    if not ks.is_file() or not pw.is_file():
        sys.exit(f'release keystore or its password file missing: {ks}')
    return ks, os.environ.get('MT_KEY_ALIAS', 'myturn'), pw


def sign_apk(apk):
    """Re-sign the APK Unity built (debug key) with the live APK's key, so it installs as an update of the live APK."""
    ks, alias, pw = release_keystore()
    tools = sorted((ANDROID / 'SDK' / 'build-tools').iterdir())[-1]
    java = ANDROID / 'OpenJDK' / 'bin' / 'java.exe'
    base = [str(java), '-jar', str(tools / 'lib' / 'apksigner.jar')]
    # the password is read from its file by apksigner: it never appears on a command line
    subprocess.run(base + ['sign', '--ks', str(ks), '--ks-key-alias', alias, '--ks-pass', f'file:{pw}', str(apk)],
                   check=True, creationflags=NO_WINDOW)
    out = subprocess.run(base + ['verify', '--print-certs', str(apk)], check=True, capture_output=True, text=True,
                         creationflags=NO_WINDOW).stdout
    print('   ', next((l for l in out.splitlines() if 'DN:' in l), 'signed'))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--version', required=True, help='content version, e.g. 3.1.0-r1')
    ap.add_argument('--platforms', default=','.join(PLATFORMS), help='comma list of ' + ', '.join(PLATFORMS))
    ap.add_argument('--import', dest='do_import', action='store_true', help='re-import the rip and regenerate Lua wraps')
    ap.add_argument('--shell', action='store_true', help='also build the apps (exe/apk)')
    ap.add_argument('--dev', action='store_true', help='development shells (log console, debuggable)')
    ap.add_argument('--server', help='usercenter URL for every platform (default: per platform, the local test server)')
    ap.add_argument('--cdn', help='CDN URL baked into every shell (default: per platform)')
    ap.add_argument('--package', help='app id (default com.eclip5e.myturn.port; com.eclip5e.myturn = the live APK id, '
                                      'then also --sign)')
    ap.add_argument('--sign', action='store_true', help='sign the APK with the live APK release key (an update of it)')
    a = ap.parse_args()
    sys.stdout.reconfigure(line_buffering=True)   # the log shows each step as it finishes, not at the end
    plats = [p.strip() for p in a.platforms.split(',') if p.strip()]
    for p in plats:
        if p not in PLATFORMS:
            sys.exit(f'unknown platform {p}')

    if a.do_import:
        print('import')
        # its output handles passed on explicitly: without a console (NO_WINDOW) the child otherwise gets no stdout at
        # all, and Python drops every print (the import's steps and timings never reached the build log)
        sys.stdout.flush()
        subprocess.run([sys.executable, '-I', str(ROOT / 'tools' / 'native_import.py')], check=True, creationflags=NO_WINDOW,
                       stdout=sys.stdout, stderr=sys.stderr)
        unity('genlua', PLATFORMS[plats[0]][0], '-executeMethod', 'NativeBuild.GenLua')
    for p in plats:
        target, server, cdn = PLATFORMS[p]
        print(p)
        if a.shell:
            # the shell build also builds the content it ships a snapshot of (against its own AOT assemblies)
            args = ['-executeMethod', 'NativeBuild.BuildShell', '-contentVersion', a.version, '-gameServer', a.server or server]
            if a.cdn or cdn:
                args += ['-cdn', a.cdn or cdn]
            if a.dev:
                args.append('-development')
            if a.package:
                args += ['-package', a.package]
            unity('shell', target, *args)
            if a.sign and target == 'Android':
                sign_apk(ROOT / 'native' / 'Build' / 'shell' / 'Android' / 'MyTurnRevival.apk')
        else:
            unity('content', target, '-executeMethod', 'NativeBuild.BuildContent', '-contentVersion', a.version,
                  '-gameServer', a.server or server)
    if (ROOT / 'content' / 'native' / 'maps').is_dir():
        # the battle maps of our own are made from the built originals (tools/native_maps.py), not by Unity
        subprocess.run([sys.executable, '-I', str(ROOT / 'tools' / 'native_fast_update.py'), '--version', a.version, '--platforms', ','.join(plats)], check=True,
                       creationflags=NO_WINDOW, stdout=sys.stdout, stderr=sys.stderr)
    print('done: native/Build/cdn/native/<Platform>/' + (' + native/Build/shell/<Platform>/' if a.shell else ''))


if __name__ == '__main__':
    main()
