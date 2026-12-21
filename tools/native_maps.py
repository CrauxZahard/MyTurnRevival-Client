"""Battle maps of our own: an original map repainted, without Unity.

content/native/maps/<Name>/ holds items.png, stage.png, table.png, curtain.png (each 1024 x 1024) and map.json:
  {"base": "Christmas",                          the original map whose 3D scene it uses (Basic or Christmas)
   "objects": {"Red1": {"hide": true}, "Yellow1": {"position": [x, y, z], "rotation": [x, y, z], "scale": s}}}    changes to props, optional
It becomes the bundle assets/hotres/battleground/battleground_<name>.bundle with the assets
  Assets/HotRes/Battleground/Battleground_<Name>/Battleground_<Name>.prefab and .../Curtain/Battleground_<Name>Curtain.prefab
for a Cfg_BattleScene row. tools/native_fast_update.py calls this (new and changed maps). Painting: the main repo's tools/mapkit.py.

A map with a 3D scene of its own has only {"board": "<Name>"} in map.json and its bundles, one per platform, built from content/native/boards/<Name>
by tools/native_board.py; they are shipped as they are.

How (repainted maps): the base's bundle with the four textures re-encoded, its names replaced, props changed, the curtain's three sprites opened to
their whole rectangles (the originals are cut to their own art), and a file name of its own inside.
"""
import hashlib
import json
import math
import struct
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / 'content' / 'native' / 'maps'
PARTS = ('items', 'stage', 'table', 'curtain')


def maps() -> dict:
    """{bundle name: source folder}"""
    return {bundle_name(p.parent.name): p.parent for p in sorted(SRC.glob('*/map.json'))}


def bundle_name(name: str) -> str:
    return f'assets/hotres/battleground/battleground_{name.lower()}.bundle'


def source_hash(src: Path) -> str:
    h = hashlib.md5(Path(__file__).read_bytes().replace(b'\r\n', b'\n'))  # a change of this tool makes the maps anew, too
    for f in ('map.json', *(f'{p}.png' for p in PARTS)):
        h.update((src / f).read_bytes().replace(b'\r\n', b'\n') if f.endswith('json') else (src / f).read_bytes())
    return h.hexdigest()


def spec_of(src: Path) -> dict:
    return json.loads((src / 'map.json').read_text(encoding='utf-8'))


def outdated(content: Path, name: str, src: Path) -> bool:
    """Whether the bundle `name` in the content folder is missing or not made from `src` as it is now."""
    path = content / name
    if not path.exists():
        return True
    return path.read_bytes() != bundle(content, src) if 'board' in spec_of(src) else built_from(path) != source_hash(src)


def like(src: Path) -> dict:
    """{its bundle: the original one whose dependencies it shares}; a board stands alone."""
    spec = spec_of(src)
    return {} if 'board' in spec else {bundle_name(src.name): bundle_name(spec['base'])}


def built_from(path: Path) -> str:
    """The source_hash a built map bundle carries (the name of the file inside it)."""
    import UnityPy
    return next(k for k in UnityPy.load(str(path)).file.files if not k.endswith('.resS')).removeprefix('CAB-')


def euler(x, y, z):
    hx, hy, hz = (math.radians(v) / 2 for v in (x, y, z))  # Unity: z, then x, then y
    cx, sx, cy, sy, cz, sz = math.cos(hx), math.sin(hx), math.cos(hy), math.sin(hy), math.cos(hz), math.sin(hz)
    return {'x': sx * cy * cz + cx * sy * sz, 'y': cx * sy * cz - sx * cy * sz, 'z': cx * cy * sz - sx * sy * cz, 'w': cx * cy * cz + sx * sy * sz}


def bundle(content: Path, src: Path) -> bytes:
    import UnityPy
    spec = spec_of(src)
    if 'board' in spec:
        return (src / f'{content.parent.parent.name}.bundle').read_bytes()  # content = <platform>/Assetbundles/Android
    base, name = spec['base'], src.name
    rename = lambda s: s.replace(base, name).replace(base.lower(), name.lower())
    env = UnityPy.load(str(content / bundle_name(base)))
    by = {o.path_id: o for o in env.objects}
    edits = dict(spec.get('objects', {}))
    seen = set()
    for o in env.objects:
        kind = o.type.name
        if kind == 'Texture2D':
            d = o.read()
            part = 'curtain' if 'Curtain' in d.m_Name else d.m_Name.split('_')[-1].lower()
            img = Image.open(src / f'{part}.png').convert('RGBA')
            if img.size != (d.m_Width, d.m_Height):
                raise SystemExit(f'{src.name}/{part}.png: {img.size}, not {(d.m_Width, d.m_Height)}')
            d.set_image(img, target_format=d.m_TextureFormat, mipmap_count=d.m_MipCount)
            d.m_Name = rename(d.m_Name)
            d.m_StreamData.path, d.m_StreamData.offset, d.m_StreamData.size = '', 0, 0
            d.save()
        elif kind == 'GameObject':
            t = o.read_typetree()
            e = edits.get(t['m_Name'])
            if e is not None:
                seen.add(t['m_Name'])
                if e.get('hide'): t['m_IsActive'] = False
                for c in t['m_Component']:
                    q = by[c['component']['m_PathID']]
                    if q.type.name == 'Transform' and len(e.keys() - {'hide'}):
                        tr = q.read_typetree()
                        if 'position' in e: tr['m_LocalPosition'] = dict(zip('xyz', map(float, e['position'])))
                        if 'rotation' in e: tr['m_LocalRotation'] = euler(*e['rotation'])
                        if 'scale' in e: tr['m_LocalScale'] = dict(zip('xyz', map(float, e['scale'] if isinstance(e['scale'], list) else [e['scale']] * 3)))
                        q.save_typetree(tr)
            t['m_Name'] = rename(t['m_Name'])
            o.save_typetree(t)
        elif kind == 'Sprite':
            t = o.read_typetree()
            t['m_Name'] = rename(t['m_Name'])
            r, p, u, rd = t['m_Rect'], t['m_Pivot'], t['m_PixelsToUnits'], t['m_RD']
            x0, y0 = -p['x'] * r['width'] / u, -p['y'] * r['height'] / u
            x1, y1 = x0 + r['width'] / u, y0 + r['height'] / u
            vert = b''.join(struct.pack('<3f', a, b, 0) for a, b in ((x0, y1), (x1, y1), (x0, y0), (x1, y0)))
            rd['m_VertexData'].update(m_VertexCount=4, m_DataSize=vert + bytes(32))  # texture coordinates are worked out when it loads
            rd['m_IndexBuffer'] = list(struct.pack('<6H', 0, 1, 2, 2, 1, 3))
            rd['m_SubMeshes'] = [{**rd['m_SubMeshes'][0], 'firstByte': 0, 'indexCount': 6, 'firstVertex': 0, 'vertexCount': 4}]
            rd['textureRect'] = dict(r)
            rd['textureRectOffset'] = {'x': 0.0, 'y': 0.0}
            t['m_PhysicsShape'] = []
            key = struct.unpack('<4I', hashlib.md5(f'revival-map:{name}:{t["m_Name"]}:{o.path_id}'.encode()).digest())
            t['m_RenderDataKey'] = ({f'data[{i}]': v for i, v in enumerate(key)}, t['m_RenderDataKey'][1])
            o.save_typetree(t)
        elif kind == 'Material':
            t = o.read_typetree()
            t['m_Name'] = rename(t['m_Name'])
            o.save_typetree(t)
        elif kind == 'AssetBundle':
            t = o.read_typetree()
            t['m_Name'] = t['m_AssetBundleName'] = bundle_name(name)
            t['m_Container'] = [(rename(k), v) for k, v in t['m_Container']]
            o.save_typetree(t)
    missing = edits.keys() - seen
    if missing:
        raise SystemExit(f'{src.name}/map.json: no object {", ".join(sorted(missing))} in {base}')
    (_, inner), = [(k, v) for k, v in env.file.files.items() if not k.endswith('.resS')]
    env.file.files.clear()
    env.file.files['CAB-' + source_hash(src)] = inner
    return env.file.save(packer='lz4')


def assets(data: bytes) -> list:
    import UnityPy
    t = next(o.read_typetree() for o in UnityPy.load(data).objects if o.type.name == 'AssetBundle')
    return [k for k, _ in t['m_Container']]
