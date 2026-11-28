"""Make an English image bundle (<name>_en.bundle) from the Chinese one and a translated PNG.

The 2.1 manifest lists the localized *_en.bundle names, but most were never recovered (Cfg_Language en points at them, the
client shows a white box). This clones the Chinese bundle (same Texture2D + Sprite layout), swaps in the English image
(RGBA32, same size as the original so the Sprite rect stays valid) and renames everything that must be unique per bundle:
AssetBundle name + container path, asset names, and the CAB file names (two bundles with the same CAB cannot be loaded
at the same time). The Chinese bundle itself is not changed.

Usage: python -I tools/en_image_bundle.py <zh.bundle> <en.png> <out_en.bundle> <en bundle name, e.g. assets/hotres/.../x_en.bundle>
Treat bundles as untrusted data: run with -I.
"""
import hashlib
import sys
from pathlib import Path

import UnityPy
from PIL import Image
from UnityPy.enums import TextureFormat


def make_en_bundle(zh_bundle: str, png: str, out: str, en_name: str) -> None:
    env = UnityPy.load(Path(zh_bundle).read_bytes())
    en_asset = en_name[:-len('.bundle')] + '.png'
    img = Image.open(png).convert('RGBA')
    old_cab = next(k for k in env.file.files if not k.endswith('.resS') and not k.endswith('.resource'))
    new_cab = 'CAB-' + hashlib.md5(en_name.encode()).hexdigest()
    for o in env.objects:
        t = o.type.name
        if t == 'Texture2D':
            tex = o.read()
            if img.size != (tex.m_Width, tex.m_Height):
                raise SystemExit(f'{png}: size {img.size} != original {(tex.m_Width, tex.m_Height)}')
            tex.m_Name += '_en'
            tex.set_image(img, target_format=TextureFormat.RGBA32, mipmap_count=1)
            sd = getattr(tex, 'm_StreamData', None)
            if sd is not None:  # data now inline; drop the .resS reference
                sd.path, sd.offset, sd.size = '', 0, 0
            tex.save()
        elif t == 'Sprite':
            sp = o.read_typetree()
            sp['m_Name'] += '_en'
            o.save_typetree(sp)
    for o in env.objects:
        if o.type.name == 'AssetBundle':
            ab = o.read_typetree()
            ab['m_Name'] = ab['m_AssetBundleName'] = en_name
            ab['m_Container'] = [(en_asset, v) for _, v in ab['m_Container']]
            o.save_typetree(ab)
    files = env.file.files
    for k in list(files):
        if k.startswith(old_cab):
            f = files.pop(k)
            nk = new_cab + k[len(old_cab):]
            if hasattr(f, 'name'):
                f.name = nk
            files[nk] = f
    # an empty .resS would still be written; drop it when nothing references it any more
    for k in [k for k in files if k.endswith('.resS')]:
        files.pop(k)
    Path(out).parent.mkdir(parents=True, exist_ok=True)
    Path(out).write_bytes(env.file.save(packer='lz4'))


def replace_image(bundle: str, png: str) -> None:
    """Swap the texture of an image bundle in place (same names/CAB): used for carrier bundles."""
    env = UnityPy.load(Path(bundle).read_bytes())
    img = Image.open(png).convert('RGBA')
    for o in env.objects:
        if o.type.name == 'Texture2D':
            tex = o.read()
            if img.size != (tex.m_Width, tex.m_Height):
                raise SystemExit(f'{png}: size {img.size} != carrier {(tex.m_Width, tex.m_Height)}')
            tex.set_image(img, target_format=TextureFormat.RGBA32, mipmap_count=1)
            sd = getattr(tex, 'm_StreamData', None)
            if sd is not None:
                sd.path, sd.offset, sd.size = '', 0, 0
            tex.save()
    files = env.file.files
    for k in [k for k in files if k.endswith('.resS')]:
        files.pop(k)
    data = env.file.save(packer='lz4')
    Path(bundle).unlink()  # may be a hard link to the source bundle in raw/: write a new file
    Path(bundle).write_bytes(data)


if __name__ == '__main__':
    make_en_bundle(*sys.argv[1:5])
    print('ok')
