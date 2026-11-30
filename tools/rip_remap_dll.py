"""Point script references that target a precompiled DLL (guid of the .dll + per-class fileID) at source scripts instead.

Unity references a MonoBehaviour class inside a DLL as {fileID: X, guid: <dll guid>}, where X = first 4 bytes (little endian,
signed) of MD4("s\\0\\0\\0" + namespace + class name). Classes in .cs files are {fileID: 11500000, guid: <.cs.meta guid>}.
This tool hashes every class found in the given source folders (namespace + class from the .cs text; one public class per file,
named like the file, as Unity requires for MonoBehaviours) and rewrites matching references in all YAML assets.

Used for: Unity.TextMeshPro.dll -> TMP inside com.unity.ugui 2.0 (Unity 6), and UnityEngine.UI.dll (2018 built-in, guid
f5f67c52d1564df4a8936ccd202a3bd8) -> com.unity.ugui if the editor does not remap it by itself.

Usage: python -I tools/rip_remap_dll.py <project> <dll guid> <source dir> [<source dir> ...] [--dry-run]
"""
import re
import struct
import sys
from pathlib import Path

YAML_EXT = {'.prefab', '.unity', '.asset', '.mat', '.anim', '.controller', '.overrideController', '.playable'}


def md4(data: bytes) -> bytes:
    def lrot(x, n):
        x &= 0xFFFFFFFF
        return ((x << n) | (x >> (32 - n))) & 0xFFFFFFFF
    msg = bytearray(data)
    ml = len(data) * 8
    msg.append(0x80)
    while len(msg) % 64 != 56:
        msg.append(0)
    msg += struct.pack('<Q', ml)
    a, b, c, d = 0x67452301, 0xEFCDAB89, 0x98BADCFE, 0x10325476
    for off in range(0, len(msg), 64):
        X = struct.unpack('<16I', msg[off:off + 64])
        aa, bb, cc, dd = a, b, c, d
        F = lambda x, y, z: (x & y) | (~x & z)
        G = lambda x, y, z: (x & y) | (x & z) | (y & z)
        H = lambda x, y, z: x ^ y ^ z
        for i in (0, 4, 8, 12):
            a = lrot(a + F(b, c, d) + X[i], 3); d = lrot(d + F(a, b, c) + X[i + 1], 7)
            c = lrot(c + F(d, a, b) + X[i + 2], 11); b = lrot(b + F(c, d, a) + X[i + 3], 19)
        for i in (0, 1, 2, 3):
            a = lrot(a + G(b, c, d) + X[i] + 0x5A827999, 3); d = lrot(d + G(a, b, c) + X[i + 4] + 0x5A827999, 5)
            c = lrot(c + G(d, a, b) + X[i + 8] + 0x5A827999, 9); b = lrot(b + G(c, d, a) + X[i + 12] + 0x5A827999, 13)
        for i in (0, 2, 1, 3):
            a = lrot(a + H(b, c, d) + X[i] + 0x6ED9EBA1, 3); d = lrot(d + H(a, b, c) + X[i + 8] + 0x6ED9EBA1, 9)
            c = lrot(c + H(d, a, b) + X[i + 4] + 0x6ED9EBA1, 11); b = lrot(b + H(c, d, a) + X[i + 12] + 0x6ED9EBA1, 15)
        a, b, c, d = (a + aa) & 0xFFFFFFFF, (b + bb) & 0xFFFFFFFF, (c + cc) & 0xFFFFFFFF, (d + dd) & 0xFFFFFFFF
    return struct.pack('<4I', a, b, c, d)


def file_id(namespace: str, name: str) -> int:
    return struct.unpack('<i', md4(b's\0\0\0' + (namespace + name).encode('utf-8'))[:4])[0]


NS_RE = re.compile(r'^\s*namespace\s+([\w.]+)', re.M)
GUID_RE = re.compile(r'guid: ([0-9a-f]{32})')


def main():
    args = [a for a in sys.argv[1:] if not a.startswith('--')]
    dry = '--dry-run' in sys.argv
    project, dll_guid, srcs = Path(args[0]), args[1], [Path(s) for s in args[2:]]
    table = {}
    for src in srcs:
        for cs in src.rglob('*.cs'):
            meta = Path(str(cs) + '.meta')
            if not meta.exists():
                continue
            g = GUID_RE.search(meta.read_text(encoding='utf-8', errors='replace'))
            m = NS_RE.search(cs.read_text(encoding='utf-8', errors='replace'))
            if g:
                table[file_id(m.group(1) if m else '', cs.stem)] = (g.group(1), f'{m.group(1) + "." if m else ""}{cs.stem}')
    ref = re.compile(r'\{fileID: (-?\d+), guid: ' + dll_guid + r', type: 3\}')
    changed = missing = 0
    unknown = {}
    for p in (project / 'Assets').rglob('*'):
        if p.suffix not in YAML_EXT or not p.is_file():
            continue
        txt = p.read_text(encoding='utf-8', errors='replace')
        if dll_guid not in txt:
            continue

        def rep(m):
            nonlocal missing
            fid = int(m.group(1))
            if fid in table:
                return '{fileID: 11500000, guid: %s, type: 3}' % table[fid][0]
            missing += 1
            unknown[fid] = p
            return m.group(0)
        new = ref.sub(rep, txt)
        if new != txt:
            changed += 1
            if not dry:
                p.write_text(new, encoding='utf-8', newline='\n')
    print(f'{len(table)} classes hashed; {changed} files rewritten; {missing} refs without a match')
    for fid, p in list(unknown.items())[:10]:
        print('  no match for fileID', fid, 'e.g. in', p)


if __name__ == '__main__':
    main()
