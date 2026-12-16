"""Pictures of our own that the game never had: content/native/pictures/<folder>/<Name>.png becomes the asset
Assets/HotRes/SglPic/<folder>/<Name>.png in a bundle of its own (as every SglPic picture), so config rows can name that path.

Part of the import (tools/native_import.py). Alone it brings the project up to date without a full import:
  python -I tools/native_pictures.py            then a content build (tools/native_build.py)
"""
import hashlib
import json
import re
import shutil
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / 'content' / 'native' / 'pictures'
SGLPIC = ROOT / 'native' / 'Assets' / 'hotres' / 'sglpic'
BUNDLE_MAP = ROOT / 'native' / 'BundleMap.json'
TEMPLATE = SGLPIC / 'sglpic_event' / 'SglPic_Event_Title0016_en.png.meta'  # a plain single sprite's import settings


def install(bundle_map: dict) -> None:
    n = 0
    for png in sorted(SRC.rglob('*.png')):
        rel = png.relative_to(SRC)
        dst = SGLPIC / rel.parent.as_posix().lower() / rel.name
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(png, dst)
        guid = hashlib.md5(('revival-picture:' + rel.as_posix().lower()).encode()).hexdigest()
        meta = re.sub(r'guid: \w+', f'guid: {guid}', TEMPLATE.read_text(encoding='utf-8'), count=1)
        meta = meta.replace('spriteMode: 2', 'spriteMode: 1')  # the whole picture is the sprite, whatever its size
        Path(str(dst) + '.meta').write_text(meta, encoding='utf-8', newline='\n')
        path = 'Assets/' + dst.relative_to(ROOT / 'native' / 'Assets').as_posix()
        bundle_map[path.lower()[:-len('.png')] + '.bundle'] = [path]
        n += 1
    print(f'pictures of our own: {n} (content/native/pictures)')


if __name__ == '__main__':
    bm = json.loads(BUNDLE_MAP.read_text(encoding='utf-8'))
    install(bm)
    BUNDLE_MAP.write_text(json.dumps(bm, indent=1), encoding='utf-8')
