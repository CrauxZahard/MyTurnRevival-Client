"""[EventMethod("Event.Name", ...)] attributes: the rip's stubs (and Il2CppDumper's dump.cs) show the attribute without its
arguments, but the event names are what wires a method to MessageCenter events (LayerManager/UIView scan them). They are
string literals in each attribute's generator function (the RVA dump.cs prints after `[EventMethodAttribute]`).

  extract: dump.cs + libil2cpp.so -> native/EventMethods.json  {"Namespace.Class": {"Method": ["Event", ...]}}
  apply:   add the attribute to methods in .cs files under a folder that have none yet (stubs and ported classes)

Usage: python -I -X utf8 tools/native_eventmethods.py extract <libil2cpp.so> <il2cppdumper dir>   (needs capstone)
       python -I tools/native_eventmethods.py apply <folder> [...]
"""
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / 'native' / 'EventMethods.json'
OUT_VIEWS = ROOT / 'native' / 'UIViewPaths.json'   # {"Namespace.Class": "prefab url"}: class attribute of the UIView<T>s


def extract(so, dump_dir):
    import bisect
    import os
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs
    from il2cpp_disasm import load, va2off
    methods, names, meta, segs, data = load(so, dump_dir)
    starts = [a for a, _ in methods]
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)

    def strings_at(addr):
        i = bisect.bisect_right(starts, addr)
        end = starts[i] if i < len(starts) else addr + 2000
        off = va2off(segs, addr)
        out, adrp, x0 = [], {}, None
        for ins in md.disasm(data[off:off + min(end - addr, 4000)], addr):
            ops = ins.op_str
            if ins.mnemonic == 'b':                 # tail call into EventMethodAttribute..ctor: generator done
                break
            if ins.mnemonic == 'adrp':
                r, imm = ops.split(', #')
                adrp[r] = int(imm, 16)
            elif ins.mnemonic == 'add' and ops.startswith('x0, x0, #') and 'x0' in adrp:
                x0 = adrp['x0'] + int(ops.split('#')[1], 16)   # address of a UTF-8 C string in .rodata
            elif ins.mnemonic == 'bl' and x0 is not None:
                # il2cpp_string_new(x0): the attribute's string arguments are built from C strings
                o = va2off(segs, x0)
                if o is not None:
                    out.append(data[o:data.index(b'\0', o)].decode('utf-8', 'replace'))
                x0 = None
            elif ins.mnemonic in ('ldr', 'add') and '#' in ops:
                parts = [p.strip() for p in ops.replace('[', '').replace(']', '').split(',')]
                if len(parts) > 2 and parts[1] in adrp:
                    try:
                        m = meta.get(adrp[parts[1]] + int(parts[-1].lstrip('#'), 16), '')
                    except ValueError:
                        m = ''
                    if m.startswith('STR '):
                        out.append(eval(m[4:]))   # repr() of the literal, as il2cpp_disasm writes it
            if ins.mnemonic == 'ret':
                break
        return out

    # full literals: il2cpp_disasm truncates to 80 chars; event names are short, but use script.json's values when present
    result, ns, views = {}, '', {}
    lines = (Path(dump_dir) / 'dump.cs').read_text(encoding='utf-8', errors='replace').splitlines()
    cls = None
    for i, line in enumerate(lines):
        if line.startswith('// Namespace: '):
            ns = line[len('// Namespace: '):].strip()
            continue
        m = re.match(r'^\[UIViewPathAttribute\] // RVA: (0x[0-9A-Fa-f]+)', line)
        if m:
            for j in range(i + 1, min(i + 4, len(lines))):
                mm = re.match(r'^(?:public|internal|private|protected)[\w ]* class ([\w.]+)', lines[j])
                if mm:
                    vals = strings_at(int(m.group(1), 16))
                    views[(ns + '.' if ns else '') + mm.group(1)] = vals[0] if vals else ''
                    break
            continue
        m = re.match(r'^(?:public|internal|private|protected)[\w ]* (?:class|struct) ([\w.<>`,]+)', line)
        if m:
            name = re.sub(r'<.*', '', m.group(1))
            cls = (ns + '.' if ns else '') + name if '.' not in name or ns else name
            continue
        m = re.match(r'^\s*\[EventMethodAttribute\] // RVA: (0x[0-9A-Fa-f]+)', line)
        if m and cls:
            for j in range(i + 1, min(i + 5, len(lines))):
                mm = re.match(r'^\s*(?:public|private|protected|internal)[\w <>,\[\]]* (\w+)\(', lines[j])
                if mm:
                    result.setdefault(cls, {})[mm.group(1)] = strings_at(int(m.group(1), 16))
                    break
    OUT.write_text(json.dumps(result, indent=1, ensure_ascii=False, sort_keys=True), encoding='utf-8')
    print(f'{sum(len(v) for v in result.values())} event methods in {len(result)} classes -> {OUT}')
    OUT_VIEWS.write_text(json.dumps(views, indent=1, ensure_ascii=False, sort_keys=True), encoding='utf-8')
    print(f'{len(views)} UIViewPath classes -> {OUT_VIEWS}')


def apply(folders):
    data = json.loads(OUT.read_text(encoding='utf-8'))
    view_short = {k.split('.')[-1]: v for k, v in json.loads(OUT_VIEWS.read_text(encoding='utf-8')).items()} \
        if OUT_VIEWS.exists() else {}
    # nested classes are listed as Outer.Inner without namespace; match by the last class name in a file
    by_short = {}
    for cls, ms in data.items():
        by_short.setdefault(cls.split('.')[-1], {}).update(ms)
    n_files = n_attr = 0
    for folder in folders:
        for f in Path(folder).rglob('*.cs'):
            text = f.read_text(encoding='utf-8-sig')
            classes = set(re.findall(r'\b(?:class|struct) (\w+)', text))
            want = {}
            for c in classes:
                want.update(by_short.get(c, {}))
            if not want and not (classes & set(view_short)):
                continue
            lines = text.split('\n')
            changed = False
            for idx in range(len(lines) - 1, -1, -1):
                m = re.match(r'^(\s*)(?:public|internal)[\w ]* class (\w+)\b', lines[idx])
                if m and m.group(2) in view_short and not any('UIViewPath' in l for l in lines[max(0, idx - 3):idx]):
                    lines.insert(idx, f'{m.group(1)}[UIViewPath({json.dumps(view_short[m.group(2)], ensure_ascii=False)})]')
                    changed = True
                    n_attr += 1
            for idx, line in enumerate(lines):
                m = re.match(r'^(\s*)(?:public|private|protected|internal)[\w <>,\[\]]* (\w+)\((?:params )?object\[\] \w+\)', line)
                if not m or m.group(2) not in want:
                    continue
                k = idx - 1
                while k >= 0 and lines[k].strip().startswith('['):
                    k -= 1
                if any('EventMethod' in l for l in lines[k + 1:idx]):
                    continue
                args = ', '.join(json.dumps(s, ensure_ascii=False) for s in want[m.group(2)])
                lines.insert(idx, f'{m.group(1)}[EventMethod({args})]')
                changed = True
                n_attr += 1
            if changed:
                new = '\n'.join(lines)
                if 'EventMethod(' in new and 'using Tools;' not in new and 'namespace Tools' not in new:
                    new = 'using Tools;\n' + new
                if 'UIViewPath(' in new and 'using Game.UI.Logic;' not in new and 'namespace Game.UI.Logic' not in new:
                    new = 'using Game.UI.Logic;\n' + new
                f.write_text(new, encoding='utf-8', newline='\n')
                n_files += 1
    print(f'[EventMethod]/[UIViewPath] added: {n_attr} in {n_files} files')


if __name__ == '__main__':
    if sys.argv[1] == 'extract':
        extract(sys.argv[2], sys.argv[3])
    else:
        apply(sys.argv[2:])
