"""Disassemble one IL2CPP method (arm64) with call targets and string literals resolved by name.

Needs: capstone, pyelftools (in .venv) and an Il2CppDumper output dir (script.json).
Usage: python -I tools/il2cpp_disasm.py <libil2cpp.so> <il2cppdumper_out_dir> <MethodName substring or 0xRVA> [max_insns] [--all]
  --all: every method whose name contains the substring (e.g. a whole class: "Game.Manager.PBNetMgr$$"), not just the first
"""
import json
import os
import sys

from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs
from elftools.elf.elffile import ELFFile


def load(so_path, dump_dir):
    sj = json.load(open(os.path.join(dump_dir, 'script.json'), encoding='utf-8'))
    methods = sorted((m['Address'], m['Name']) for m in sj['ScriptMethod'])
    names = {a: n for a, n in methods}
    meta = {}
    for s in sj.get('ScriptString', []):
        meta[s['Address']] = 'STR ' + repr(s['Value'][:80])
    for s in sj.get('ScriptMetadata', []):
        meta[s['Address']] = 'META ' + s['Name']
    for s in sj.get('ScriptMetadataMethod', []):
        meta[s['Address']] = 'METHOD ' + s['Name']
    f = open(so_path, 'rb')
    elf = ELFFile(f)
    segs = [(s['p_vaddr'], s['p_offset'], s['p_filesz']) for s in elf.iter_segments() if s['p_type'] == 'PT_LOAD']
    data = open(so_path, 'rb').read()
    # GOT slots are filled by R_AARCH64_RELATIVE (1027) relocations: slot -> target address
    rel = {}
    for sec in elf.iter_sections():
        if sec['sh_type'] == 'SHT_RELA':
            for r in sec.iter_relocations():
                if r['r_info_type'] == 1027:
                    rel[r['r_offset']] = r['r_addend']
    for got, tgt in rel.items():
        if tgt in meta and got not in meta:
            meta[got] = meta[tgt]
    return methods, names, meta, segs, data


def va2off(segs, va):
    for v, o, sz in segs:
        if v <= va < v + sz:
            return va - v + o
    return None


def main():
    argv = [a for a in sys.argv[1:] if a != '--all']
    every = len(argv) != len(sys.argv) - 1
    so, dump_dir, target = argv[0], argv[1], argv[2]
    max_n = int(argv[3]) if len(argv) > 3 else None   # default: the whole method (to the next method's start)
    methods, names, meta, segs, data = load(so, dump_dir)
    if target.startswith('0x'):
        starts = [int(target, 16)]
    else:
        hits = [(a, n) for a, n in methods if target in n]
        if not hits:
            sys.exit('no method matches')
        for a, n in hits[:20 if not every else len(hits)]:
            print(f'# {a:#x} {n}')
        starts = [a for a, _ in hits] if every else [hits[0][0]]
    for start in dict.fromkeys(starts):
        print()
        disasm(start, max_n, methods, names, meta, segs, data)


def disasm(start, max_n, methods, names, meta, segs, data):
    idx = [a for a, _ in methods]
    import bisect
    i = bisect.bisect_right(idx, start)
    full_end = idx[i] if i < len(idx) else start + 4 * (max_n or 4000)
    end = full_end if max_n is None else min(full_end, start + 4 * max_n)
    off = va2off(segs, start)
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    adrp = {}
    print(f'== {names.get(start, hex(start))}  [{start:#x}-{end:#x}]')
    if end < full_end:
        print(f'# CUT SHORT at {max_n} instructions: the method runs to {full_end:#x}')
    for ins in md.disasm(data[off:off + (end - start)], start):
        note = ''
        ops = ins.op_str
        if ins.mnemonic in ('bl', 'b') and ops.startswith('#'):
            t = int(ops[1:], 16)
            note = names.get(t, '')
        elif ins.mnemonic == 'adrp':
            r, imm = ops.split(', #')
            adrp[r] = int(imm, 16)
        elif ins.mnemonic in ('ldr', 'add') and ('#' in ops or ins.mnemonic == 'ldr'):
            parts = [p.strip() for p in ops.replace('[', '').replace(']', '').split(',')]
            # "ldr x8, [x8]": a slot at the page start (offset 0) has no immediate
            base = parts[1] if len(parts) > 2 else (parts[1] if len(parts) == 2 and ins.mnemonic == 'ldr' else None)
            if base in adrp:
                try:
                    addr = adrp[base] + (int(parts[-1].lstrip('#'), 16) if len(parts) > 2 else 0)
                    if addr in meta:
                        note = meta[addr]
                except ValueError:
                    pass
        print(f'{ins.address:#x}: {ins.mnemonic:6} {ops:40} {("; " + note) if note else ""}')
        dst = ops.split(',')[0].strip()
        if ins.mnemonic != 'adrp' and not ins.mnemonic.startswith(('st', 'cmp', 'cb', 'tb', 'b')) and dst in adrp:
            del adrp[dst]


if __name__ == '__main__':
    main()
