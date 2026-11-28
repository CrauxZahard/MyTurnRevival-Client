"""Rebuild every derived folder of the repo from the sources it keeps, so a fresh clone gets back to the same state.

Sources (in git, large ones via LFS):
  original/                         the game APKs (global 2.1, truncated 2020, CN 1.6, CN 2.1)
  assets/*.zip, assets/*.pdf        community downloads (extracted/community/README.md says where each came from)
  discord_export/bulk-export.zip    the #ingame-materials Discord export
Derived (not in git, made here):
  raw/apk_2.1_unpacked, raw/apk_cn_2.1_unpacked, raw/apk_cn_1.6_unpacked   the APKs unzipped
  raw/apk_2020_salvaged                                                   complete entries of the truncated 2020 APK
  extracted/2.1, extracted/2020, extracted/cn_2.1, extracted/cn_1.6       assets dumped from those bundles (dump_unity_assets.py)
  extracted/community/<folder>                                            the community zips unpacked
  discord_export/ingame_materials_unpacked                                the Discord export unpacked
Then `python -I cdn/build.py` and `python -I client/build.py dev|release` build the CDN and the APK as usual.

Usage: python -I tools/rebuild.py [--root DIR] [stage ...]    stages: raw extracted community discord (default: all)
       python -I tools/rebuild.py --verify DIR                compare DIR (a rebuild) with this checkout, file by file
Needs the pinned tool versions (tools/requirements.txt): other UnityPy / Pillow versions write different PNG bytes.
"""
import hashlib
import os
import shutil
import subprocess
import sys
import zipfile

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

APKS = {
    'raw/apk_2.1_unpacked': 'original/MyTurn_2.1_com.zxhd.projectc2_APKPure.apk',
    'raw/apk_cn_2.1_unpacked': 'original/NiZhuanHuiHe_CN_2.1_29917.apk',
    'raw/apk_cn_1.6_unpacked': 'original/NiZhuanHuiHe_CN_1.6_oppojia_487652.apk',
}
TRUNCATED_2020 = 'original/MyTurn_2020-02_feiyu_oversea_350015_TRUNCATED-121of249MB.apk'
HOTRES = 'assets/Assetbundles/Android/assets/hotres'
# extracted/<ver>/<tag>/<Type>/<name>: which bundles were dumped (dump_unity_assets.py; a file's tag is its name)
DUMPS = {
    'extracted/2.1': [f'raw/apk_2.1_unpacked/{HOTRES}/cfg.bundle', f'raw/apk_2.1_unpacked/{HOTRES}/lua.bundle',
                      f'raw/apk_2.1_unpacked/{HOTRES}/ui/ui_maincommon.bundle', f'raw/apk_2.1_unpacked/{HOTRES}/fmod/master.bundle',
                      f'raw/apk_2.1_unpacked/{HOTRES}/fmod/master.strings.bundle', 'raw/apk_2.1_unpacked/assets/bin/Data/data.unity3d'],
    'extracted/cn_2.1': [f'raw/apk_cn_2.1_unpacked/{HOTRES}/cfg.bundle', f'raw/apk_cn_2.1_unpacked/{HOTRES}/lua.bundle'],
    'extracted/cn_1.6': [f'raw/apk_cn_1.6_unpacked/{HOTRES}/cfg.bundle', f'raw/apk_cn_1.6_unpacked/{HOTRES}/lua.bundle'],
}
DUMP_DIRS = {'extracted/2020': f'raw/apk_2020_salvaged/{HOTRES}'}  # a whole tree: tags keep the relative path
COMMUNITY = {
    'assets/MyTurnAudioClip.zip': 'audioclip_mediafire',
    'assets/Pics of MyTurn-20261125T203620Z-1-001.zip': 'pics_gdrive',
    'assets/MyTurnVideoClip.zip': 'videoclip_mediafire',
    'assets/Simply Illustrations.zip': 'illustrations_gdrive',
    'assets/Banner Background.zip': 'banner_background_gdrive',
    'assets/Portrait.zip': 'portrait_discord',
    'assets/(New 1).zip': 'new1_h038_discord',
    'assets/Material-20261125T210609Z-1-001.zip': 'material_bitly_gdrive',
}
COMMUNITY_FILES = {'assets/V2.0_.pdf': 'extracted/community/V2.0_.pdf'}
DISCORD = ('discord_export/bulk-export.zip', 'discord_export/ingame_materials_unpacked')


def unzip(src, dst):
    with zipfile.ZipFile(src) as z:
        for info in z.infolist():
            name = info.filename
            if info.flag_bits & 0x800 == 0:  # not marked UTF-8: zip tools wrote the local code page
                try:
                    name = name.encode('cp437').decode('utf-8')
                except UnicodeError:
                    pass
            target = os.path.normpath(os.path.join(dst, name))
            if not target.startswith(os.path.normpath(dst) + os.sep):
                raise SystemExit(f'{src}: unsafe path {name}')
            if name.endswith('/'):
                os.makedirs(target, exist_ok=True)
                continue
            os.makedirs(os.path.dirname(target), exist_ok=True)
            with z.open(info) as f, open(target, 'wb') as out:
                shutil.copyfileobj(f, out)


def run(*args):
    print('  $', ' '.join(args))
    subprocess.run([sys.executable, '-I', *args], check=True, cwd=REPO)


def stage_raw(root):
    for dst, apk in APKS.items():
        if not os.path.exists(os.path.join(REPO, apk)):
            print(f'{dst}: {apk} not present, skipped')
            continue
        print(f'{dst} <- {apk}')
        unzip(os.path.join(REPO, apk), os.path.join(root, dst))
    if not os.path.exists(os.path.join(REPO, TRUNCATED_2020)):
        print(f'raw/apk_2020_salvaged: {TRUNCATED_2020} not present, skipped')
        return
    print(f'raw/apk_2020_salvaged <- {TRUNCATED_2020}')
    run('tools/salvage_truncated_zip.py', os.path.join(REPO, TRUNCATED_2020), os.path.join(root, 'raw/apk_2020_salvaged'))


def stage_extracted(root):
    for out, files in DUMPS.items():
        files = [f for f in files if os.path.exists(os.path.join(root, f))]
        if not files:
            print(f'{out}: no source bundles (APK not present), skipped')
            continue
        print(f'{out} <- {len(files)} bundles')
        run('tools/dump_unity_assets.py', os.path.join(root, out), *[os.path.join(root, f) for f in files])
    for out, tree in DUMP_DIRS.items():
        if not os.path.isdir(os.path.join(root, tree)):
            print(f'{out}: {tree} not present, skipped')
            continue
        print(f'{out} <- {tree}')
        run('tools/dump_unity_assets.py', os.path.join(root, out), os.path.join(root, tree))


def stage_community(root):
    for src, folder in COMMUNITY.items():
        if not os.path.exists(os.path.join(REPO, src)):
            continue
        print(f'extracted/community/{folder} <- {src}')
        unzip(os.path.join(REPO, src), os.path.join(root, 'extracted/community', folder))
    for src, dst in COMMUNITY_FILES.items():
        if not os.path.exists(os.path.join(REPO, src)):
            continue
        os.makedirs(os.path.dirname(os.path.join(root, dst)), exist_ok=True)
        shutil.copyfile(os.path.join(REPO, src), os.path.join(root, dst))


def stage_discord(root):
    if not os.path.exists(os.path.join(REPO, DISCORD[0])):
        return
    print(f'{DISCORD[1]} <- {DISCORD[0]}')
    unzip(os.path.join(REPO, DISCORD[0]), os.path.join(root, DISCORD[1]))


STAGES = {'raw': stage_raw, 'extracted': stage_extracted, 'community': stage_community, 'discord': stage_discord}
DERIVED = ['raw', 'extracted/2.1', 'extracted/2020', 'extracted/cn_2.1', 'extracted/cn_1.6',
           *[f'extracted/community/{f}' for f in COMMUNITY.values()], 'extracted/community/V2.0_.pdf', DISCORD[1]]


def files_under(base, rel):
    top = os.path.join(base, rel)
    if os.path.isfile(top):
        yield rel
        return
    for r, _, fs in os.walk(top):
        for f in fs:
            yield os.path.relpath(os.path.join(r, f), base).replace(os.sep, '/')


def sha(path):
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        for b in iter(lambda: f.read(1 << 20), b''):
            h.update(b)
    return h.hexdigest()


def verify(other):
    """Every file of the derived folders, here and in `other`: same names, same bytes."""
    bad = 0
    for rel in DERIVED:
        a = set(files_under(REPO, rel))
        b = set(files_under(other, rel))
        only_a, only_b = sorted(a - b), sorted(b - a)
        diff = sorted(f for f in a & b if os.path.getsize(os.path.join(REPO, f)) != os.path.getsize(os.path.join(other, f))
                      or sha(os.path.join(REPO, f)) != sha(os.path.join(other, f)))
        ok = not (only_a or only_b or diff)
        bad += not ok
        print(f'{"ok  " if ok else "DIFF"} {rel}: {len(a)} files here, {len(b)} rebuilt; missing {len(only_a)}, extra {len(only_b)}, '
              f'different {len(diff)}')
        for label, items in (('missing', only_a), ('extra', only_b), ('different', diff)):
            for f in items[:5]:
                print(f'       {label}: {f}')
    return bad


def main():
    args = sys.argv[1:]
    if args[:1] == ['--verify']:
        sys.exit(1 if verify(os.path.abspath(args[1])) else 0)
    root = REPO
    if args[:1] == ['--root']:
        root, args = os.path.abspath(args[1]), args[2:]
    for name in args or list(STAGES):
        STAGES[name](root)
    print('done')


if __name__ == '__main__':
    main()
