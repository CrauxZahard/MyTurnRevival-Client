"""What is still to port for a screen: the game classes on a prefab (and on the prefabs those load by name) that are still
stubs in native/Assets/Game/Generated, plus the still-stubbed classes their code reaches (tools/il2cpp_callgraph.py).

Usage: python -I -X utf8 tools/native_todo.py <prefab name>... [--depth 2]
  e.g. tools/native_todo.py UI_Lobby_Shop_Prefab        (needs the main repo venv for capstone: run with its python)
Prints per prefab the stub MonoBehaviours, then the union of stub classes reached from them, largest first.
"""
import argparse
import collections
import os
import re
import sys
from pathlib import Path

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
ROOT = Path(__file__).resolve().parent.parent
NATIVE = ROOT / 'native' / 'Assets'
MAIN = Path(r'E:\Documents\Docs\MyTurnRevival')
GUID_RE = re.compile(r'guid: ([0-9a-f]{32})')


def class_of(cs: Path):
    text = cs.read_text(encoding='utf-8', errors='replace')
    ns = re.search(r'^namespace ([\w.]+)', text, re.M)
    return (ns.group(1) + '.' if ns else '') + cs.stem


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('prefabs', nargs='+')
    ap.add_argument('--depth', type=int, default=2)
    a = ap.parse_args()
    stub_by_guid, ported, any_by_guid = {}, set(), {}
    for d, is_stub in ((NATIVE / 'Game' / 'Generated', True), (NATIVE / 'Game' / 'Ported', False)):
        for meta in d.rglob('*.cs.meta'):
            g = GUID_RE.search(meta.read_text(encoding='utf-8')).group(1)
            cs = Path(str(meta)[:-5])
            any_by_guid[g] = class_of(cs)
            if is_stub:
                stub_by_guid[g] = class_of(cs)
            else:
                ported.add(class_of(cs))
    stubs = set(stub_by_guid.values())
    all_prefabs = {p.stem.lower(): p for p in NATIVE.rglob('*.prefab')}
    roots = set()
    for name in a.prefabs:
        p = all_prefabs.get(name.lower())
        if p is None:
            print(f'{name}: no such prefab in the import')
            continue
        guids = set(GUID_RE.findall(p.read_text(encoding='utf-8', errors='replace')))
        found = sorted({stub_by_guid[g] for g in guids if g in stub_by_guid})
        print(f'{name}: {len(found)} stub scripts: ' + ' '.join(c.split('.')[-1] for c in found))
        roots |= {any_by_guid[g] for g in guids if g in any_by_guid}   # walk from every script, ported or not
    if not roots:
        return
    # call graph from those classes, keeping to classes that are still stubs
    from il2cpp_callgraph import main as _unused  # noqa: F401  (import check)
    import subprocess
    so = MAIN / 'raw' / 'apk_2.1_unpacked' / 'lib' / 'arm64-v8a' / 'libil2cpp.so'
    dump = MAIN / 'work' / 'il2cpp_2.1'
    keep = ','.join(sorted({c.split('.')[0] + '.' for c in stubs if '.' in c} | {'Game.', 'Tools.'}))
    out = subprocess.run([sys.executable, '-I', '-X', 'utf8', str(ROOT / 'tools' / 'il2cpp_callgraph.py'), str(so), str(dump),
                          *[c + '$$' for c in sorted(roots)], '--depth', str(a.depth), '--keep', keep],
                         capture_output=True, text=True, encoding='utf-8').stdout
    sizes = collections.Counter()
    for line in out.splitlines():
        m = re.match(r'^\s*\d+\s+(\d+)\s+(\S+?)\$\$', line)
        if m:
            cls = re.sub(r'\.<.*', '', m.group(2))
            sizes[cls] += int(m.group(1))
    todo = [(c, s) for c, s in sizes.most_common() if c in stubs and c not in ported]
    print(f'\nstill stubs reached (depth {a.depth}): {len(todo)} classes, {sum(s for _, s in todo) // 1024} KB arm64')
    for c, s in todo:
        print(f'{s:8} {c}')


if __name__ == '__main__':
    main()
