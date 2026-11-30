"""Find the methods that reference an IL2CPP metadata item (METHOD/META/STR from script.json) or call an address.

Usage: python -I tools/il2cpp_xref.py <libil2cpp.so> <il2cppdumper_out_dir> <name substring | 0xADDR>
A name matches ScriptMetadataMethod / ScriptMetadata / ScriptString entries; their GOT slots are found through the
R_AARCH64_RELATIVE relocations, then every `adrp+ldr` pair that loads such a slot is reported. An 0xADDR reports `bl`/`b`
call sites of that address instead. Decodes raw arm64 words (no capstone), so a full scan takes ~1 minute.
"""
import bisect
import os
import struct
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))   # -I drops the script dir
from il2cpp_disasm import load


def main():
    so, dump_dir, target = sys.argv[1], sys.argv[2], sys.argv[3]
    methods, names, meta, segs, data = load(so, dump_dir)
    starts = [a for a, _ in methods]

    def owner(va):
        i = bisect.bisect_right(starts, va) - 1
        return f'{methods[i][1]}+{va - methods[i][0]:#x}' if i >= 0 else '?'

    # executable segment = the one containing the first method
    text = next((v, o, sz) for v, o, sz in segs if v <= starts[len(starts) // 2] < v + sz)
    tv, to, tsz = text
    words = struct.unpack_from(f'<{tsz // 4}I', data, to)
    hits = []
    if target.startswith('0x'):
        dst = int(target, 16)
        for i, w in enumerate(words):
            if (w & 0x7C000000) == 0x14000000:  # b / bl
                imm = w & 0x3FFFFFF
                if imm & 0x2000000:
                    imm -= 0x4000000
                va = tv + i * 4
                if va + imm * 4 == dst:
                    hits.append((va, 'bl' if w & 0x80000000 else 'b'))
    else:
        slots = {a: n for a, n in meta.items() if target in n}
        if not slots:
            sys.exit('no metadata matches')
        for a, n in list(slots.items())[:10]:
            print(f'# slot {a:#x} {n}')
        pages = {}
        for a in slots:
            pages.setdefault(a & ~0xFFF, []).append(a)
        for i, w in enumerate(words):
            if (w & 0x9F000000) != 0x90000000:  # adrp
                continue
            rd = w & 0x1F
            immlo = (w >> 29) & 3
            immhi = (w >> 5) & 0x7FFFF
            imm = (immhi << 2) | immlo
            if imm & (1 << 20):
                imm -= 1 << 21
            va = tv + i * 4
            page = (va & ~0xFFF) + (imm << 12)
            if page not in pages:
                continue
            for j in range(i + 1, min(i + 8, len(words))):
                w2 = words[j]
                if (w2 & 0xFFC00000) == 0xF9400000 and ((w2 >> 5) & 0x1F) == rd:  # ldr xT, [xN, #imm]
                    off = ((w2 >> 10) & 0xFFF) * 8
                    if page + off in slots:
                        hits.append((tv + j * 4, slots[page + off]))
                    break
    for va, what in hits:
        print(f'{va:#x}  {owner(va)}  {what}')
    print(f'{len(hits)} references')


if __name__ == '__main__':
    main()
