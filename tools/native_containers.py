"""native/OriginalAssetPaths.json: the asset paths each original bundle lists (AssetBundle m_Container), per bundle.

The game loads assets by these paths ("assets/hotres/vocal/.../vocal_ja_h002_bound1.wav"). The rip exports some assets
in another format, so the port's file has another extension: audio .wav -> .ogg, atlas sprites .png -> a Sprite .asset,
video .mp4 -> .m4v. tools/native_import.py matches every port asset to its original path (same bundle, same folder and
name) and NativeBuild names it so in the bundle, so lookups by the original path work (before: voice lines not found
until their bundle happened to be open, sprites missing).

Bundles are taken from the sources in cdn/build.py's order (global 2.1, CN 2.1, CN 1.6, 2020), as the live CDN serves them.
Run with the main repo's venv (UnityPy):
  /e/Documents/Docs/MyTurnRevival/.venv/Scripts/python.exe -I tools/native_containers.py
"""
import json
from pathlib import Path

import UnityPy

ROOT = Path(__file__).resolve().parent.parent
MAIN = ROOT.parent / 'MyTurnRevival'
AB = Path('assets') / 'Assetbundles' / 'Android'
SOURCES = [MAIN / 'raw' / 'apk_2.1_unpacked' / AB, MAIN / 'raw' / 'apk_cn_2.1_unpacked' / AB,
           MAIN / 'raw' / 'apk_cn_1.6_unpacked' / AB, MAIN / 'raw' / 'apk_2020_salvaged' / AB]


def main():
    wanted = set(json.loads((ROOT / 'native' / 'BundleMap.json').read_text(encoding='utf-8')))
    extra = ROOT / 'lists' / 'live_extra_bundles.txt'
    if extra.exists():
        wanted |= {l.split('\t')[0] for l in extra.read_text(encoding='utf-8').splitlines() if l}
    out, missing = {}, []
    for b in sorted(wanted):
        src = next((s / b for s in SOURCES if (s / b).exists()), None)
        if src is None:
            missing.append(b)           # bundles of our own (scenes, English images)
            continue
        env = UnityPy.load(str(src))
        out[b] = sorted({k.lower() for k in env.container.keys()})
    f = ROOT / 'native' / 'OriginalAssetPaths.json'
    f.write_text(json.dumps(out, indent=0, sort_keys=True) + '\n', encoding='utf-8')
    print(f'{len(out)} bundles, {sum(map(len, out.values()))} original asset paths -> {f.relative_to(ROOT)}; '
          f'{len(missing)} bundles without an original (ours)')


if __name__ == '__main__':
    main()
