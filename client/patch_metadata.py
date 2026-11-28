"""Patch string literals in an IL2CPP global-metadata.dat (metadata v24, Unity 2018.4).

String literal table: header.stringLiteralOffset -> entries {uint32 length, uint32 dataIndex}; bytes live at
header.stringLiteralDataOffset + dataIndex (UTF-8, not NUL terminated). The runtime does not bounds-check dataIndex against
the data section, so a literal that grows is written to the end of the file and its entry re-pointed there.

Usage: python -I client/patch_metadata.py <in.dat> <out.dat> OLD=NEW [OLD=NEW ...]
Every literal exactly equal to OLD is replaced. Fails if an OLD literal is not found.
"""
import struct
import sys

SANITY = 0xFAB11BAF


def patch(data: bytes, repl: dict[str, str]) -> tuple[bytes, dict[str, int]]:
    sanity, version, lit_off, lit_size, data_off, data_size = struct.unpack_from('<IiIIII', data, 0)
    if sanity != SANITY:
        raise SystemExit('not an IL2CPP global-metadata.dat')
    if version != 24:
        print(f'warning: metadata version {version}, tool was written for 24', file=sys.stderr)
    out = bytearray(data)
    hits = {k: 0 for k in repl}
    enc = {k.encode('utf-8'): v.encode('utf-8') for k, v in repl.items()}
    for i in range(lit_size // 8):
        e = lit_off + i * 8
        length, idx = struct.unpack_from('<II', out, e)
        s = bytes(out[data_off + idx: data_off + idx + length])
        if s not in enc:
            continue
        new = enc[s]
        if len(new) <= length:
            out[data_off + idx: data_off + idx + len(new)] = new
            struct.pack_into('<I', out, e, len(new))
        else:
            while len(out) % 4:
                out.append(0)
            new_idx = len(out) - data_off
            out += new
            struct.pack_into('<II', out, e, len(new), new_idx)
        hits[s.decode('utf-8')] += 1
    return bytes(out), hits


def main():
    src, dst, *pairs = sys.argv[1:]
    repl = dict(p.split('=', 1) for p in pairs)
    data = open(src, 'rb').read()
    out, hits = patch(data, repl)
    missing = [k for k, n in hits.items() if n == 0]
    for k, n in hits.items():
        print(f'{k!r} -> {repl[k]!r}: {n} literal(s)')
    if missing:
        raise SystemExit(f'not found: {missing}')
    open(dst, 'wb').write(out)


if __name__ == '__main__':
    main()
