"""Rip the pictures the live CDN serves from the older APKs, which the CN 2.1 rip (work/rip/cn21) does not have.

The live CDN build (cdn/build.py) takes every bundle from the first of: global 2.1, CN 2.1, CN 1.6, the salvaged 2020
APK. 612 bundles exist only in CN 1.6 / 2020. 565 are sglpic pictures the 2.1 client still loads, e.g. the English
rule pages (sglpic_rule/gamerules_en_0N: their names are built in code, so no config lists them) and backgrounds such
as sglpic_bg/ui_lobby_signin_bg. The other 47 (char/char_hNNN, hero/hero_com) are the 2020 hero layout that 2.1 never
loads (it uses char_hNNN_sN), so they are left out.

  python -I tools/native_rip_extra.py            stage the bundles in work/rip_input/live_extra, list them in
                                                 lists/live_extra_bundles.txt, rip them to work/rip/live_extra
tools/native_import.py step 1b copies them like the CN 2.1 bundles.
"""
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
MAIN = ROOT.parent / 'MyTurnRevival'
AB = Path('assets') / 'Assetbundles' / 'Android'
SOURCES = [   # cdn/build.py's order
    ('2.1', MAIN / 'raw' / 'apk_2.1_unpacked' / AB),
    ('cn2.1', MAIN / 'raw' / 'apk_cn_2.1_unpacked' / AB),
    ('cn1.6', MAIN / 'raw' / 'apk_cn_1.6_unpacked' / AB),
    ('2020', MAIN / 'raw' / 'apk_2020_salvaged' / AB),
]
STAGE = ROOT / 'work' / 'rip_input' / 'live_extra'
OUT = ROOT / 'work' / 'rip' / 'live_extra'
LIST = ROOT / 'lists' / 'live_extra_bundles.txt'


def main():
    chosen = {}
    for name, root in SOURCES:
        for p in root.rglob('*.bundle'):
            chosen.setdefault(p.relative_to(root).as_posix().lower(), (name, p))
    extra = sorted((rel, src) for rel, src in chosen.items()
                   if src[0] in ('cn1.6', '2020') and rel.startswith('assets/hotres/sglpic/'))
    if STAGE.exists():
        shutil.rmtree(STAGE)
    for rel, (name, p) in extra:
        dst = STAGE / AB / rel
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(p, dst)
    LIST.write_text(''.join(f'{rel}\t{name}\n' for rel, (name, _) in extra), encoding='utf-8')
    print(f'{len(extra)} bundles staged ({sum(1 for _, (n, _) in extra if n == "2020")} from 2020, '
          f'{sum(1 for _, (n, _) in extra if n == "cn1.6")} from CN 1.6) -> {LIST.relative_to(ROOT)}')
    if '--stage-only' in sys.argv:
        return
    subprocess.run([sys.executable, '-I', str(ROOT / 'tools' / 'rip_assets.py'), '--input', str(STAGE),
                    '--output', str(OUT)], check=True)


if __name__ == '__main__':
    main()
