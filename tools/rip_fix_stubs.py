"""Make AssetRipper's IL2CPP C# stubs compile in a current Unity (6000.x). Mechanical fixes only; the stubs have no method
bodies anyway (the port writes them).

- `[In][IsReadOnly] ref T x`         -> `in T x`            (CS8335: compiler-reserved attribute)
- `[IsReadOnly]` elsewhere            -> removed             (readonly structs/members: semantics not needed in stubs)
- `[SerializeField]` before a type    -> removed             (CS0592: Il2Cpp metadata quirk)
- explicit `IList.get_Item`/`set_Item` (and IDictionary) accessor methods -> explicit indexers (CS0683/CS0535)
- `BlendWeights` (removed engine enum) -> `SkinWeights` (CS0619)

Usage: python -I tools/rip_fix_stubs.py <project or folder of .cs files>
"""
import re
import sys
from pathlib import Path

RULES = [
    (re.compile(r'\[In\]\s*\[IsReadOnly\]\s*ref\s+'), 'in '),
    (re.compile(r'\[IsReadOnly\]\s*'), ''),
    (re.compile(r'\[SerializeField\]\s*(?=(?:public|internal|private|protected)?\s*(?:sealed\s+|abstract\s+|static\s+)*(?:enum|class|struct|interface)\b)'), ''),
    (re.compile(r'\bUnityEngine\.BlendWeights\b'), 'UnityEngine.SkinWeights'),
    (re.compile(r'(?<![\w.])BlendWeights(?=\W)(?!Wrap)'), 'SkinWeights'),
]
ACCESSOR = re.compile(
    r'^(\s*)(\w[\w<>\[\], ]*?)\s+(I\w+(?:<[^>]*>)?)\.(get|set)_Item\(([^)]*)\)\s*\{.*?^\1\}\s*\n', re.M | re.S)


def fix_accessors(txt):
    found = {}
    order = []

    def grab(m):
        indent, ret, iface, kind, params = m.groups()
        if kind == 'get':
            key, typ = (iface, params.strip()), ret
        else:
            ps = [p.strip() for p in params.split(',')]
            key, typ = (iface, ', '.join(ps[:-1])), ps[-1].rsplit(' ', 1)[0]
        if key not in found:
            found[key] = {'indent': indent, 'type': typ, 'kinds': set()}
            order.append(key)
        found[key]['kinds'].add(kind)
        return f'\0IDX{order.index(key)}\0' if len(found[key]['kinds']) == 1 else ''
    txt = ACCESSOR.sub(grab, txt)
    for i, key in enumerate(order):
        f = found[key]
        parts = []
        if 'get' in f['kinds']:
            parts.append('get { return default; }')
        if 'set' in f['kinds']:
            parts.append('set { }')
        line = f"{f['indent']}{f['type']} {key[0]}.this[{key[1]}] {{ {' '.join(parts)} }}\n"
        txt = txt.replace(f'\0IDX{i}\0', line)
    return txt


def main():
    root = Path(sys.argv[1])
    if (root / 'Assets').is_dir():
        root = root / 'Assets'
    n = 0
    for cs in root.rglob('*.cs'):
        if 'PackageCache' in cs.parts:
            continue
        txt = cs.read_text(encoding='utf-8', errors='replace')
        new = txt
        for rx, rep in RULES:
            new = rx.sub(rep, new)
        if '_Item(' in new:
            new = fix_accessors(new)
        if new != txt:
            cs.write_text(new, encoding='utf-8', newline='\n')
            n += 1
    print(f'{n} files fixed')


if __name__ == '__main__':
    main()
