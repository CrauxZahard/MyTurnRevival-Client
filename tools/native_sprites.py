"""Read every sprite of the original 2.1 Android bundles into native/SpriteSheets.json, for tools/native_import.py.

The rip's sprite exports (<Sprite>.asset) carry the tight-mesh bounds as m_Rect, not the sprite's rect (portrait cut-outs
come out as a zoomed part of the figure), and the game picks sprites of a picture by index (LoadAllAssets<Sprite>()[i],
"path.png|i" in the configs), so the order matters too. This takes both from the original bundles: per picture
(container path, lowercased), its sprites in container order with name, rect, pivot (normalized), border, pixelsPerUnit.

Usage: <main repo venv python> -I -X utf8 tools/native_sprites.py [bundle dir ...]   (needs UnityPy)
Default: the CN 2.1 bundles, then the live-only pictures staged by tools/native_rip_extra.py (work/rip_input/live_extra);
a picture found in an earlier folder wins.
"""
import json
import sys
from pathlib import Path

import UnityPy

ROOT = Path(__file__).resolve().parent.parent
SRCS = [Path(a) for a in sys.argv[1:]] or [
    Path(r'E:/Documents/Docs/MyTurnRevival/raw/apk_cn_2.1_unpacked/assets/Assetbundles/Android'),
    ROOT / 'work' / 'rip_input' / 'live_extra' / 'assets' / 'Assetbundles' / 'Android']
OUT = ROOT / 'native' / 'SpriteSheets.json'


def main():
    sheets = {}
    bundles = [b for src in SRCS if src.exists() for b in sorted(src.rglob('*.bundle'))]
    done = set()
    for n, b in enumerate(bundles):
        try:
            env = UnityPy.load(str(b))
        except Exception as e:  # noqa: BLE001
            print(f'{b}: {e}', file=sys.stderr)
            continue
        seen_here = set()
        for path, obj in env.container.items():
            if obj.type.name != 'Sprite' or path in done:
                continue
            seen_here.add(path)
            try:
                s = obj.read()
            except Exception as e:  # noqa: BLE001
                print(f'{path}: {e}', file=sys.stderr)
                continue
            r, p, bd = s.m_Rect, s.m_Pivot, s.m_Border
            sheets.setdefault(path, []).append({
                'name': s.m_Name, 'rect': [r.x, r.y, r.width, r.height], 'pivot': [p.x, p.y],
                'border': [bd.x, bd.y, bd.z, bd.w], 'ppu': s.m_PixelsToUnits})
        done |= seen_here
        if n % 200 == 0:
            print(f'{n}/{len(bundles)}', file=sys.stderr)
    OUT.write_text(json.dumps(sheets, indent=0, sort_keys=True), encoding='utf-8')
    print(f'{sum(len(v) for v in sheets.values())} sprites in {len(sheets)} pictures -> {OUT}')


if __name__ == '__main__':
    main()
