"""Pictures of our own that the game never had: content/native/pictures/<folder>/<Name>.png becomes the asset
Assets/HotRes/SglPic/<folder>/<Name>.png in a bundle of its own (as every SglPic picture), so config rows can name that path.

Two ways in, with the same result:
  tools/native_fast_update.py    makes the bundles without Unity (bundle(), add_to_index()): from an original single-picture bundle with the
                                 texture, the sprite's size and the names replaced. Any size; a changed picture is made anew.
  tools/native_import.py         puts them into the Unity project (install()) for the next full build
Alone it only brings the project up to date:   python -I tools/native_pictures.py
"""
import hashlib
import json
import re
import shutil
import struct
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / 'content' / 'native' / 'pictures'
SGLPIC = ROOT / 'native' / 'Assets' / 'hotres' / 'sglpic'
BUNDLE_MAP = ROOT / 'native' / 'BundleMap.json'
TEMPLATE = SGLPIC / 'sglpic_event' / 'SglPic_Event_Title0016_en.png.meta'  # a plain single sprite's import settings
TEMPLATE_BUNDLE = 'assets/hotres/sglpic/sglpic_event/sglpic_event_title0016_en.bundle'  # the same picture as built
RGB24, RGBA32, BC7 = 3, 4, 25


def pictures() -> dict:
    """{bundle name: png}"""
    return {f'assets/hotres/sglpic/{p.relative_to(SRC).with_suffix("").as_posix().lower()}.bundle': p for p in sorted(SRC.rglob('*.png'))}


def install(bundle_map: dict) -> None:
    for png in pictures().values():
        rel = png.relative_to(SRC)
        dst = SGLPIC / rel.parent.as_posix().lower() / rel.name
        dst.parent.mkdir(parents=True, exist_ok=True)
        if not dst.exists() or dst.read_bytes() != png.read_bytes():
            shutil.copy2(png, dst)
        guid = hashlib.md5(('revival-picture:' + rel.as_posix().lower()).encode()).hexdigest()
        meta = re.sub(r'guid: \w+', f'guid: {guid}', TEMPLATE.read_text(encoding='utf-8'), count=1)
        meta = meta.replace('spriteMode: 2', 'spriteMode: 1')  # the whole picture is the sprite, whatever its size
        mf = Path(str(dst) + '.meta')
        if not mf.exists() or mf.read_text(encoding='utf-8') != meta:
            mf.write_text(meta, encoding='utf-8', newline='\n')
        path = 'Assets/' + dst.relative_to(ROOT / 'native' / 'Assets').as_posix()
        bundle_map[path.lower()[:-len('.png')] + '.bundle'] = [path]
    print(f'pictures of our own: {len(pictures())} (content/native/pictures)')


def encode(img: Image.Image, windows: bool):
    """(texture format, data) as Unity picks and lays it out: BC7 on Windows when the sides divide by 4, else uncompressed, bottom row first."""
    if windows and img.width % 4 == 0 and img.height % 4 == 0:
        from UnityPy.export.Texture2DConverter import image_to_texture2d
        from UnityPy.enums import TextureFormat
        return BC7, image_to_texture2d(img, TextureFormat.BC7)[0]
    opaque = img.getchannel('A').getextrema()[0] == 255
    return (RGB24, img.convert('RGB').transpose(Image.FLIP_TOP_BOTTOM).tobytes()) if opaque else (RGBA32, img.transpose(Image.FLIP_TOP_BOTTOM).tobytes())


def bundle(content: Path, name: str, png: Path, windows: bool) -> bytes:
    """The bundle `name` with the picture, made from the original one of TEMPLATE_BUNDLE in the content folder."""
    import UnityPy
    env = UnityPy.load(str(content / TEMPLATE_BUNDLE))
    img = Image.open(png).convert('RGBA')
    w, h = img.size
    for o in env.objects:
        t = o.read_typetree()
        kind = o.type.name
        if kind == 'Texture2D':
            fmt, data = encode(img, windows)
            t.update({'m_Name': png.stem, 'm_Width': w, 'm_Height': h, 'm_CompleteImageSize': len(data), 'm_TextureFormat': fmt, 'm_MipCount': 1,
                      'm_IsAlphaChannelOptional': img.getchannel('A').getextrema()[0] == 255, 'image data': data,
                      'm_StreamData': {'offset': 0, 'size': 0, 'path': ''}})
        elif kind == 'Sprite':
            ppu = t['m_PixelsToUnits']
            x, y = w / 2 / ppu, h / 2 / ppu
            t['m_Name'] = png.stem
            t['m_Rect'].update(width=float(w), height=float(h))
            t['m_PhysicsShape'] = [[{'x': a, 'y': b} for a, b in ((-x, y), (-x, -y), (x, -y), (x, y))]]
            key = struct.unpack('<4I', hashlib.md5(('revival-sprite:' + name).encode()).digest())
            t['m_RenderDataKey'] = ({f'data[{i}]': v for i, v in enumerate(key)}, t['m_RenderDataKey'][1])
            rd = t['m_RD']
            rd['textureRect'].update(width=float(w), height=float(h))
            rd['uvTransform'] = {'x': ppu, 'y': w / 2, 'z': ppu, 'w': h / 2}
            verts = b''.join(struct.pack('<3f', a, b, 0) for a, b in ((-x, y), (x, y), (-x, -y), (x, -y)))
            old = bytes(rd['m_VertexData']['m_DataSize'])
            rd['m_VertexData']['m_DataSize'] = verts + old[len(verts):]
        elif kind == 'AssetBundle':
            asset = name[:-len('.bundle')] + '.png'
            t['m_Name'] = t['m_AssetBundleName'] = name
            t['m_Container'] = [(asset, v) for _, v in t['m_Container']]
        else:
            raise SystemExit(f'{TEMPLATE_BUNDLE}: unexpected {kind}')
        o.save_typetree(t)
    # the file inside needs a name of its own: Unity refuses a second loaded bundle "with the same files"
    (cab, inner), = [(k, v) for k, v in env.file.files.items() if not k.endswith('.resS')]
    env.file.files.clear()
    env.file.files['CAB-' + hashlib.md5(name.encode()).hexdigest()] = inner
    return env.file.save(packer='lz4')


def add_to_index(content: Path, names: list, files: dict | None = None, like: dict | None = None) -> dict:
    """{file: new content} of the bundle manifest ("Android") and assetmap.tsv with the bundles `names` listed.
    files: {bundle: its asset paths}, default the one picture it is named after; like: {bundle: the one whose dependencies it shares}."""
    import UnityPy
    out = {}
    lines = (content / 'assetmap.tsv').read_text(encoding='utf-8').splitlines()
    have = set(lines)
    files, like = files or {}, like or {}
    new = [l for l in (f'{a}\t{n}' for n in names for a in dict.fromkeys(files.get(n) or [n[:-len('.bundle')] + '.png'])) if l not in have]
    if new:
        out['assetmap.tsv'] = '\r\n'.join([*lines, *new, '']).encode('utf-8') if b'\r\n' in (content / 'assetmap.tsv').read_bytes()[:400] \
            else '\n'.join([*lines, *new, '']).encode('utf-8')
    env = UnityPy.load(str(content / 'Android'))
    obj = next(o for o in env.objects if o.type.name == 'AssetBundleManifest')
    t = obj.read_typetree()
    known = {n for _, n in t['AssetBundleNames']}
    add = [n for n in names if n not in known]
    if add:
        i = max(k for k, _ in t['AssetBundleNames']) + 1
        deps = {n: dict(t['AssetBundleInfos'])[k]['AssetBundleDependencies'] for k, n in t['AssetBundleNames'] if n in like.values()}
        for n in add:
            h = hashlib.md5(('revival-bundle:' + n).encode()).digest()
            t['AssetBundleNames'].append((i, n))
            t['AssetBundleInfos'].append((i, {'AssetBundleHash': {f'bytes[{k}]': b for k, b in enumerate(h)}, 'AssetBundleDependencies': list(deps[like[n]]) if n in like else []}))
            i += 1
        obj.save_typetree(t)
        out['Android'] = env.file.save(packer='lz4')
    return out


if __name__ == '__main__':
    bm = json.loads(BUNDLE_MAP.read_text(encoding='utf-8'))
    install(bm)
    BUNDLE_MAP.write_text(json.dumps(bm, indent=1), encoding='utf-8')
