"""Call graph of IL2CPP methods (arm64): which game methods a start method reaches, to scope a port.

Follows direct `bl`/`b` calls and `Method$...` metadata loads (delegates, generic and virtual call targets), from one or more
root methods, staying inside the namespaces given with --keep (default: the game's own code). Prints every reached method
with its code size, then per-class totals.

Usage: python -I tools/il2cpp_callgraph.py <libil2cpp.so> <il2cppdumper_out_dir> <root substring>... [--keep Game.,Tools.]
                                           [--stop Name1,Name2] [--depth N]
"""
import bisect
import collections
import re
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))   # -I drops the script dir
from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs

from il2cpp_disasm import load, va2off

DEFAULT_KEEP = ['Game.', 'Tools.', 'GameObjectExtensions', 'TransformExtensions', 'ComponentExtensions', 'ObjectPool']


def main():
    args = sys.argv[1:]
    opts = {}
    for k in ('--keep', '--stop', '--depth'):
        if k in args:
            i = args.index(k)
            opts[k] = args[i + 1]
            del args[i:i + 2]
    so, dump_dir, roots = args[0], args[1], args[2:]
    keep = opts['--keep'].split(',') if '--keep' in opts else DEFAULT_KEEP
    stop = set(opts.get('--stop', '').split(',')) - {''}
    max_depth = int(opts.get('--depth', 99))
    methods, names, meta, segs, data = load(so, dump_dir)
    starts = [a for a, _ in methods]
    by_name = collections.defaultdict(list)
    for a, n in methods:
        by_name[n].append(a)
    by_class = collections.defaultdict(set)
    for n in by_name:
        by_class[n.split('$$')[0]].add(n)
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)

    def kept(n):
        return any(n.startswith(k) for k in keep) and 'Wrap$$' not in n and not any(s in n for s in stop)

    def callees(start):
        i = bisect.bisect_right(starts, start)
        end = starts[i] if i < len(starts) else start + 4000
        off = va2off(segs, start)
        out, adrp = set(), {}
        for ins in md.disasm(data[off:off + (end - start)], start):
            ops = ins.op_str
            if ins.mnemonic in ('bl', 'b') and ops.startswith('#'):
                t = int(ops[1:], 16)
                if t in names and t != start:
                    out.add(names[t])
            elif ins.mnemonic == 'adrp':
                r, imm = ops.split(', #')
                adrp[r] = int(imm, 16)
            elif ins.mnemonic == 'ldr' and '#' in ops:
                parts = [p.strip() for p in ops.replace('[', '').replace(']', '').split(',')]
                if len(parts) > 2 and parts[1] in adrp:
                    try:
                        m = meta.get(adrp[parts[1]] + int(parts[-1].lstrip('#'), 16), '')
                    except ValueError:
                        m = ''
                    if m.startswith('METHOD Method$'):
                        # "Method$Ns.Class.Name()" or generic "Method$Ns.Class<T>.Name()": map to "Ns.Class$$Name"
                        raw = m[len('METHOD Method$'):]
                        if raw.endswith('()'):
                            raw = raw[:-2]
                        for s in (raw, re.sub(r'<[\w.,]*>(?=[.$]|$)', '', raw)):
                            cls, _, meth = s.rpartition('.')
                            if cls + '$$' + meth in by_name:
                                out.add(cls + '$$' + meth)
                                break
        return out, end - start

    seen, sizes, order = {}, {}, []
    queue = collections.deque()
    for r in roots:
        hits = [n for n in by_name if r in n]
        if not hits:
            sys.exit('no method matches ' + r)
        for n in hits:
            queue.append((n, 0))
            seen[n] = None
    while queue:
        n, d = queue.popleft()
        total, outs = 0, set()
        for a in by_name.get(n, []):
            o, sz = callees(a)
            outs |= o
            total += sz
        sizes[n] = total
        order.append((d, n))
        if d >= max_depth:
            continue
        # compiler-generated state machines / closures: MoveNext etc. are only called through interfaces
        cls = n.split('$$')[0]
        if '<' in cls:
            outs |= {m for m in by_class.get(cls, ())}
        for c in sorted(outs):
            if c not in seen and kept(c) and c in by_name:
                seen[c] = n
                queue.append((c, d + 1))
    for d, n in order:
        print(f'{d:2} {sizes[n]:6} {n}    <- {seen[n] or "root"}')
    per = collections.Counter()
    cnt = collections.Counter()
    for n, sz in sizes.items():
        per[n.split('$$')[0]] += sz
        cnt[n.split('$$')[0]] += 1
    print(f'\n== {len(sizes)} methods, {sum(sizes.values())} bytes, {len(per)} classes')
    for c, sz in per.most_common():
        print(f'{sz:7} {cnt[c]:4}  {c}')


if __name__ == '__main__':
    main()
