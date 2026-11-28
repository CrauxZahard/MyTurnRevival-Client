"""Recover entries from a truncated zip by walking local file headers.
usage: salvage_zip.py <zip> <out_dir>"""
import sys, os, struct, zlib

src, out = sys.argv[1], sys.argv[2]
data = open(src, 'rb').read()
pos, ok, bad = 0, 0, []
while True:
    i = data.find(b'PK\x03\x04', pos)
    if i < 0:
        break
    try:
        (ver, flag, method, mt, md, crc, csize, usize, nlen, xlen) = struct.unpack('<HHHHHIIIHH', data[i+4:i+30])
    except struct.error:
        break
    name = data[i+30:i+30+nlen].decode('utf-8', 'replace')
    start = i + 30 + nlen + xlen
    if flag & 0x08 and csize == 0:
        # sizes in data descriptor: inflate until stream end
        d = zlib.decompressobj(-15)
        try:
            raw = d.decompress(data[start:])
            end = start + len(data[start:]) - len(d.unused_data)
            complete = d.eof
        except zlib.error:
            raw, complete, end = b'', False, start + 1
    else:
        end = start + csize
        comp = data[start:end]
        complete = end <= len(data)
        raw = b''
        if complete:
            try:
                raw = comp if method == 0 else zlib.decompress(comp, -15)
            except zlib.error:
                complete = False
    if complete and not name.endswith('/'):
        p = os.path.join(out, name.replace('..', '_'))
        os.makedirs(os.path.dirname(p) or out, exist_ok=True)
        open(p, 'wb').write(raw)
        ok += 1
    elif not complete:
        bad.append((name, usize))
    pos = max(end, i + 4)
print(f"recovered {ok} files")
for n, s in bad:
    print(f"INCOMPLETE: {n} ({s} bytes)")
