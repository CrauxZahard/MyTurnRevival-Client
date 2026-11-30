"""Fill the native/ Unity project with what comes from the original game (all of it git-ignored there):

  native/Assets/Ripped/<path>          ripped assets: the given prefabs/scenes + everything they reference (by GUID)
  native/Assets/Ripped/Lua/*.lua.bytes the game's Lua (CN 2.1) + the revival's content/lua overrides
  native/Assets/Game/Generated/        the game's C# as stubs (Assembly-CSharp + firstpass), compiled into the hot-update
                                       assembly `Game`; tolua's own classes are left out (real tolua lives in native/Assets/ToLua)
  native/Assets/Plugins/Ripped/        third-party DLLs from the build (stubs), minus the ones replaced by real code

Then: TMP references -> ugui 2.0 (tools/rip_remap_dll.py) and the stub fixes (tools/rip_fix_stubs.py).
Re-running replaces those folders. Input is only read.

Usage: python -I tools/native_import.py [--rip work/rip/cn21/ExportedProject] [--lua extracted/cn_2.1/lua/TextAsset]
                                        [--unity <Unity editor dir>] [asset paths relative to the rip ...]
"""
import argparse
import re
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
NATIVE = ROOT / 'native'
DEFAULT_ASSETS = [
    'Assets/AssetBundles/assets/hotres/ui/ui_maincommon/hotres/ui/ui_maincommon/ui_maincommon_signin/UI_Login_LoginLayer_Prefab.prefab',
]
TMP_DLL_GUID = '67dfb1fdfb2b407222eda8e23ac8b724'   # Unity.TextMeshPro.dll in the rip
# DLLs from the rip that are not used: TMP is in ugui 2.0; CString/Debugger come with real tolua
DROP_DLLS = {'Unity.TextMeshPro.dll', 'CString.dll', 'Debugger.dll', 'System.Runtime.CompilerServices.Unsafe.dll'}
# stub files replaced by real tolua (native/Assets/ToLua) or by the shell
DROP_STUB_DIRS = {'LuaInterface', 'Properties'}   # Properties/AssemblyInfo.cs: two of them would clash in one assembly
DROP_STUB_FILES = {'LuaClient.cs', 'LuaResLoader.cs', 'LuaLooper.cs', 'LuaCoroutine.cs', 'LuaProfiler.cs', 'LuaConst.cs',
                   'DelegateFactory.cs', 'LuaBinder.cs'}
GUID_RE = re.compile(r'guid: ([0-9a-f]{32})')
YAML_EXT = {'.prefab', '.unity', '.asset', '.mat', '.anim', '.controller', '.overrideController', '.spriteatlas',
            '.playable', '.fontsettings', '.renderTexture', '.cubemap', '.mask'}


def closure(src_assets: Path, roots):
    guid_to_path = {}
    for meta in src_assets.rglob('*.meta'):
        m = GUID_RE.search(meta.read_text(encoding='utf-8', errors='replace'))
        if m:
            guid_to_path[m.group(1)] = meta.with_suffix('')
    want, todo = set(), list(roots)
    while todo:
        p = todo.pop()
        if p in want or not p.is_file():
            continue
        want.add(p)
        if p.suffix in YAML_EXT:
            for g in set(GUID_RE.findall(p.read_text(encoding='utf-8', errors='replace'))):
                t = guid_to_path.get(g)
                if t is not None and 'Scripts' not in t.relative_to(src_assets).parts[:1] \
                        and 'Plugins' not in t.relative_to(src_assets).parts[:1]:
                    todo.append(t)
    return want


def copy_with_meta(f: Path, dst: Path):
    dst.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(f, dst)
    meta = Path(str(f) + '.meta')
    if meta.exists():
        shutil.copy2(meta, Path(str(dst) + '.meta'))


def mark_as_dll(p: Path):
    """AssetRipper writes its stub assemblies without IMAGE_FILE_DLL (0x2000) in the PE header. Unity then treats them as
    executables (copies them as .exe) and IL2CPP fails looking for the entry assembly. Set the flag."""
    b = bytearray(p.read_bytes())
    pe = int.from_bytes(b[0x3c:0x40], 'little')
    off = pe + 4 + 18                       # COFF header Characteristics
    ch = int.from_bytes(b[off:off + 2], 'little')
    if not ch & 0x2000:
        b[off:off + 2] = (ch | 0x2000).to_bytes(2, 'little')
        p.write_bytes(bytes(b))


def fresh(d: Path):
    if d.exists():
        shutil.rmtree(d)
    meta = Path(str(d) + '.meta')
    if meta.exists():
        meta.unlink()
    d.mkdir(parents=True)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--rip', default=str(ROOT / 'work' / 'rip' / 'cn21' / 'ExportedProject'))
    ap.add_argument('--lua', default=str(ROOT / 'extracted' / 'cn_2.1' / 'lua' / 'TextAsset'))
    ap.add_argument('--unity', default=r'E:\Programs\Unity\Editors\6000.3.29f1\Editor')
    ap.add_argument('assets', nargs='*', default=DEFAULT_ASSETS)
    a = ap.parse_args()
    rip = Path(a.rip).resolve()
    src_assets = rip / 'Assets'

    # 1. assets
    ripped = NATIVE / 'Assets' / 'Ripped'
    fresh(ripped)
    files = closure(src_assets, [rip / p for p in a.assets])
    for f in files:
        copy_with_meta(f, ripped / f.relative_to(src_assets))
    print(f'assets: {len(files)} files')

    # 2. Lua (game + revival overrides), as .bytes TextAssets
    lua_dst = ripped / 'Lua'
    lua_dst.mkdir(parents=True, exist_ok=True)
    n = 0
    for src in [Path(a.lua), ROOT / 'content' / 'lua']:
        if not src.is_dir():
            print(f'  (no Lua at {src})')
            continue
        for f in src.rglob('*.lua'):
            shutil.copy2(f, lua_dst / (f.name + '.bytes'))
            n += 1
    print(f'lua: {n} files')

    # 3. C# stubs -> hot-update assembly
    gen = NATIVE / 'Assets' / 'Game' / 'Generated'
    fresh(gen)
    count = 0
    for sub, name in (('Scripts/Assembly-CSharp', 'Assembly-CSharp'), ('Plugins/Assembly-CSharp-firstpass', 'firstpass')):
        base = src_assets / sub
        for f in base.rglob('*.cs'):
            rel = f.relative_to(base)
            if rel.parts[0] in DROP_STUB_DIRS or f.name in DROP_STUB_FILES:
                continue
            copy_with_meta(f, gen / name / rel)
            count += 1
    print(f'stubs: {count} files')

    # 4. plugin DLLs
    plug = NATIVE / 'Assets' / 'Plugins' / 'Ripped'
    fresh(plug)
    for f in (src_assets / 'Plugins').glob('*.dll'):
        if f.name not in DROP_DLLS:
            copy_with_meta(f, plug / f.name)
            mark_as_dll(plug / f.name)

    # 5. fixes
    ugui_tmp = Path(a.unity) / 'Data' / 'Resources' / 'PackageManager' / 'BuiltInPackages' / 'com.unity.ugui' / 'Runtime' / 'TMP'
    py = [sys.executable, '-I']
    subprocess.run(py + [str(ROOT / 'tools' / 'rip_remap_dll.py'), str(NATIVE), TMP_DLL_GUID, str(ugui_tmp)], check=True)
    subprocess.run(py + [str(ROOT / 'tools' / 'rip_fix_stubs.py'), str(gen)], check=True)

    # 6a. TextMesh Pro essentials (settings, default font, TMP shaders) from Unity's own .unitypackage (tar.gz of
    #     <guid>/{asset, asset.meta, pathname}); unpacked here because ImportPackage is asynchronous in batch mode
    tmp_pkg = Path(a.unity) / 'Data' / 'Resources' / 'PackageManager' / 'BuiltInPackages' / 'com.unity.ugui' / \
        'Package Resources' / 'TMP Essential Resources.unitypackage'
    if not (NATIVE / 'Assets' / 'TextMesh Pro').exists() and tmp_pkg.exists():
        unpack_unitypackage(tmp_pkg, NATIVE)

    # 6. shaders: AssetRipper exports shaders as dummies (properties only). Replace them:
    #    - by our rewrite in native/ShaderOverrides/ (same `Shader "Name"`), keeping the file and its GUID, or
    #    - by the real shader in a Unity package (TMP in ugui): materials are pointed at the package shader's GUID.
    pkg_shaders = {}
    package_shaders = list((Path(a.unity) / 'Data' / 'Resources' / 'PackageManager' / 'BuiltInPackages').rglob('*.shader'))
    package_shaders += list((NATIVE / 'Assets' / 'TextMesh Pro').rglob('*.shader'))   # from NativeBuild.Setup (TMP essentials)
    for sh in package_shaders:
        name = shader_name(sh)
        meta = Path(str(sh) + '.meta')
        if name and meta.exists():
            g = GUID_RE.search(meta.read_text(encoding='utf-8', errors='replace'))
            if g:
                pkg_shaders.setdefault(name, g.group(1))
    overrides = {shader_name(p): p for p in (NATIVE / 'ShaderOverrides').glob('*.shader')}
    repoint = {}
    for sh in ripped.rglob('*.shader'):
        name = shader_name(sh)
        if name in overrides:
            shutil.copy2(overrides[name], sh)
            print(f'shader {name}: our rewrite')
        elif name in pkg_shaders:
            g = GUID_RE.search(Path(str(sh) + '.meta').read_text(encoding='utf-8')).group(1)
            repoint[g] = pkg_shaders[name]
            sh.unlink()
            Path(str(sh) + '.meta').unlink()
            print(f'shader {name}: package shader')
        else:
            print(f'shader {name}: still a dummy')
    if repoint:
        for mat in ripped.rglob('*.mat'):
            txt = mat.read_text(encoding='utf-8', errors='replace')
            new = txt
            for old, newg in repoint.items():
                new = new.replace(f'guid: {old}, type: 3', f'guid: {newg}, type: 3')
            if new != txt:
                mat.write_text(new, encoding='utf-8', newline='\n')


def unpack_unitypackage(pkg: Path, project: Path):
    import tarfile
    entries = {}
    with tarfile.open(pkg, 'r:gz') as tf:
        for m in tf.getmembers():
            if not m.isfile():
                continue
            guid, _, kind = m.name.lstrip('./').partition('/')
            entries.setdefault(guid, {})[kind] = tf.extractfile(m).read()
    n = 0
    for guid, e in entries.items():
        if 'pathname' not in e:
            continue
        rel = e['pathname'].decode('utf-8').splitlines()[0].strip()
        if not rel.startswith('Assets/') or '..' in rel:
            continue
        dst = project / rel
        dst.parent.mkdir(parents=True, exist_ok=True)
        if 'asset' in e:
            dst.write_bytes(e['asset'])
            n += 1
        if 'asset.meta' in e:
            Path(str(dst) + '.meta').write_bytes(e['asset.meta'])
    print(f'unpacked {pkg.name}: {n} files')


SHADER_NAME_RE = re.compile(r'^\s*Shader\s+"([^"]+)"', re.M)


def shader_name(p: Path):
    m = SHADER_NAME_RE.search(p.read_text(encoding='utf-8', errors='replace')[:4000])
    return m.group(1) if m else None


if __name__ == '__main__':
    main()
