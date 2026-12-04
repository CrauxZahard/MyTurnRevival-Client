"""Original shader code for the rewrites in native/ShaderOverrides.

The 2.1 client's shaders survive only compiled, but the Android build stores GLES3 GLSL text per keyword variant.
For each shader named in native/ShaderOverrides/*.shader this writes work/shader_src/<Name>/:
  state.txt        properties, then per pass: tags and render state (blend, cull, zwrite/ztest, color mask, stencil;
                   "[_Prop]" where the original takes the value from a property)
  <keywords>.glsl  the gles3 tier01 program (vertex + fragment) of: the variant with no keywords, each single-keyword
                   variant, and every keyword set used by a material under native/Assets
These are what a rewrite has to match (math, channel use, keyword behaviour).

Run with the main repo's venv (UnityPy):
  /e/Documents/Docs/MyTurnRevival/.venv/Scripts/python.exe -I tools/shader_source.py [shader name ...]
"""
import re
import sys
from pathlib import Path

import UnityPy
from UnityPy.export import ShaderConverter

ROOT = Path(__file__).resolve().parent.parent
MAIN = ROOT.parent / 'MyTurnRevival'
SOURCES = [   # the live client runs global 2.1's shaders.bundle (the CN copy is the same size); the CN one as a fallback
    MAIN / 'raw/apk_2.1_unpacked/assets/Assetbundles/Android/assets/hotres/shaders.bundle',
    MAIN / 'raw/apk_cn_2.1_unpacked/assets/Assetbundles/Android/assets/hotres/shaders.bundle',
    MAIN / 'raw/apk_2.1_unpacked/assets/bin/Data/data.unity3d',
]
OUT = ROOT / 'work' / 'shader_src'
BLEND = ['Zero', 'One', 'DstColor', 'SrcColor', 'OneMinusDstColor', 'SrcAlpha', 'OneMinusSrcColor', 'DstAlpha',
         'OneMinusDstAlpha', 'SrcAlphaSaturate', 'OneMinusSrcAlpha']
CMP = ['Disabled', 'Never', 'Less', 'Equal', 'LEqual', 'Greater', 'NotEqual', 'GEqual', 'Always']
CULL = ['Off', 'Front', 'Back']
STENCIL_OP = ['Keep', 'Zero', 'Replace', 'IncrSat', 'DecrSat', 'Invert', 'IncrWrap', 'DecrWrap']


def wanted_names():
    names = []
    for f in sorted((ROOT / 'native' / 'ShaderOverrides').glob('*.shader')):
        m = re.search(r'^Shader "([^"]+)"', f.read_text(encoding='utf-8'), re.M)
        if m:
            names.append(m.group(1))
    return names


def material_keywords():
    """shader name -> set of keyword tuples used by materials in the project"""
    assets = ROOT / 'native' / 'Assets'
    shader_by_guid = {}
    for meta in assets.rglob('*.shader.meta'):
        g = re.search(r'guid: (\w+)', meta.read_text(encoding='utf-8'))
        m = re.search(r'^Shader "([^"]+)"', Path(str(meta)[:-5]).read_text(encoding='utf-8', errors='replace'), re.M)
        if g and m:
            shader_by_guid[g.group(1)] = m.group(1)
    used = {}
    for mat in assets.rglob('*.mat'):
        t = mat.read_text(encoding='utf-8', errors='replace')
        g = re.search(r'm_Shader: \{fileID: \d+, guid: (\w+)', t)
        if not g or g.group(1) not in shader_by_guid:
            continue
        # the rip's m_ShaderKeywords, or Unity 6's m_ValidKeywords / m_InvalidKeywords once re-saved (NativeBuild)
        kw = re.search(r'm_ShaderKeywords: ?(.*)', t)
        found = set(kw.group(1).split()) if kw else set()
        for lst in re.findall(r'
  m_(?:Valid|Invalid)Keywords:((?:
  - [^
]+)*)', t):
            found |= set(re.findall(r'
  - ([^
]+)', lst))
        kws = tuple(sorted(k.strip() for k in found))
        used.setdefault(shader_by_guid[g.group(1)], set()).add(kws)
    return used


def val(v):
    name = v.get('name', '<noninit>')
    return None if name == '<noninit>' else name


def fmt(v, table=None):
    if not isinstance(v, dict):
        return str(v)
    n = val(v)
    if n:
        return f'[{n}]'
    x = int(v['val'])
    return table[x] if table and 0 <= x < len(table) else str(v['val'])


def state_text(form):
    lines = ['Properties:']
    for p in form['m_PropInfo']['m_Props']:
        attrs = ''.join(f'[{a}] ' for a in p.get('m_Attributes', []))
        dv = ','.join(str(p.get(f'm_DefValue[{i}]', '')) for i in range(4))
        lines.append(f'  {attrs}{p["m_Name"]} "{p["m_Description"]}" type={p["m_Type"]} default=({dv}) '
                     f'tex={p.get("m_DefTexture", {}).get("m_DefaultName", "")}')
    for si, sub in enumerate(form['m_SubShaders']):
        lines.append(f'SubShader {si} LOD {sub.get("m_LOD")} tags {sub["m_Tags"]["tags"]}')
        for pi, p in enumerate(sub['m_Passes']):
            st = p['m_State']
            b = st['rtBlend0']
            mask = int(b['colMask']['val'])
            cm = ''.join(c for i, c in zip((8, 4, 2, 1), 'RGBA') if mask & i) or '0'
            lines.append(f'  Pass {pi} name="{p.get("m_Name") or st.get("m_Name", "")}" type={p["m_Type"]} '
                         f'tags {st["m_Tags"]["tags"]}')
            lines.append(f'    Blend {fmt(b["srcBlend"], BLEND)} {fmt(b["destBlend"], BLEND)}, '
                         f'{fmt(b["srcBlendAlpha"], BLEND)} {fmt(b["destBlendAlpha"], BLEND)}  BlendOp {fmt(b["blendOp"])}'
                         f'  ColorMask {cm if not val(b["colMask"]) else fmt(b["colMask"])}')
            lines.append(f'    Cull {fmt(st["culling"], CULL)}  ZWrite {fmt(st["zWrite"])}  ZTest {fmt(st["zTest"], CMP)}  '
                         f'Offset {fmt(st["offsetFactor"])},{fmt(st["offsetUnits"])}  AlphaToMask {fmt(st["alphaToMask"])}')
            sop = st['stencilOp']
            lines.append(f'    Stencil Ref {fmt(st["stencilRef"])} ReadMask {fmt(st["stencilReadMask"])} '
                         f'WriteMask {fmt(st["stencilWriteMask"])} Comp {fmt(sop["comp"], CMP)} Pass {fmt(sop["pass"], STENCIL_OP)} '
                         f'Fail {fmt(sop["fail"], STENCIL_OP)} ZFail {fmt(sop["zFail"], STENCIL_OP)}')
            lines.append(f'    Fog mode {fmt(st["fogMode"])}  Lighting {st.get("lighting")}')
    return '\n'.join(lines) + '\n'


def variants(text):
    """(pass index, keywords tuple) -> program text, from the exported shader (gles3, tier01 preferred)"""
    out = {}
    pass_i = -1
    for block in re.split(r'(?m)^ ?Pass \{', text)[1:]:
        pass_i += 1
        vp = block.split('Program "fp"')[0]
        for m in re.finditer(r'SubProgram "gles3 hw_tier0([01]) " \{\n(?:Keywords \{ ([^}]*)\}\n)?"(.*?)"\n\}', vp, re.S):
            tier, kws, prog = m.group(1), m.group(2) or '', m.group(3)
            key = (pass_i, tuple(sorted(re.findall(r'"([^"]+)"', kws))))
            if tier == '1' or key not in out:
                out[key] = prog
    return out


def main():
    names = sys.argv[1:] or wanted_names()
    used = material_keywords()
    found = {}
    for src in SOURCES:
        env = UnityPy.load(str(src))
        for o in env.objects:
            if o.type.name != 'Shader':
                continue
            tree = o.read_typetree()
            n = tree['m_ParsedForm']['m_Name']
            if n in names and n not in found:
                found[n] = (tree, o.read())
    for n in names:
        if n not in found:
            print(f'{n}: not in the original bundles')
            continue
        tree, shader = found[n]
        d = OUT / re.sub(r'[^A-Za-z0-9_.-]+', '_', n)
        d.mkdir(parents=True, exist_ok=True)
        for f in d.glob('*.glsl'):
            f.unlink()
        (d / 'state.txt').write_text(state_text(tree['m_ParsedForm']), encoding='utf-8')
        progs = variants(ShaderConverter.export_shader(shader))
        all_kws = sorted({k for (_, kws) in progs for k in kws})
        keep = {()} | {(k,) for k in all_kws} | used.get(n, set())
        n_written = 0
        for (pi, kws), prog in sorted(progs.items()):
            if kws in keep:
                name = f'p{pi}_' + ('+'.join(kws) or 'base') + '.glsl'
                (d / name).write_text(prog.replace('\\n', '\n'), encoding='utf-8')
                n_written += 1
        (d / 'keywords.txt').write_text('all: ' + ' '.join(all_kws) + '\nused by materials:\n' +
                                        ''.join('  ' + (' '.join(k) or '(none)') + '\n' for k in sorted(used.get(n, set()))),
                                        encoding='utf-8')
        print(f'{n}: {len(progs)} variants, {n_written} written, keywords {len(all_kws)}')


if __name__ == '__main__':
    main()
