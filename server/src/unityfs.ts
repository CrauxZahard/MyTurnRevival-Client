// Minimal UnityFS (asset bundle) reader/writer with LZ4, enough to re-date cfg.bundle on the server (live.ts): unpack the data of all
// blocks, change bytes in place (same length), and pack it again. Format (bundle versions 6/7, Unity 2018.4):
//   "UnityFS\0", u32 version, cstr unityVersion, cstr revision, i64 size, u32 compressedInfoSize, u32 infoSize, u32 flags
//   (v7: aligned to 16), then the blocks info (at the end of the file if flags & 0x80; compression = flags & 0x3f) and the blocks.
//   Blocks info: 16-byte hash, i32 count, per block {u32 size, u32 compressedSize, u16 flags}, i32 node count, per node
//   {i64 offset, i64 size, u32 flags, cstr path}. All big-endian. Block compression (flags & 0x3f): 0 none, 1 LZMA, 2/3 LZ4(HC).

export interface UnityFS {
  version: number;
  unityVersion: string;
  revision: string;
  flags: number;
  hash: Buffer;
  nodes: { offset: bigint; size: bigint; flags: number; path: string }[];
  /** All blocks, uncompressed, concatenated. */
  data: Buffer;
}

export function lz4Decompress(src: Buffer, size: number): Buffer {
  const out = Buffer.alloc(size);
  let s = 0;
  let d = 0;
  while (s < src.length) {
    const token = src[s++];
    let lit = token >> 4;
    if (lit === 15) for (let b = 255; b === 255 && s < src.length;) lit += (b = src[s++]);
    src.copy(out, d, s, s + lit);
    s += lit;
    d += lit;
    if (s >= src.length) break;
    const off = src[s] | (src[s + 1] << 8);
    s += 2;
    let len = token & 15;
    if (len === 15) for (let b = 255; b === 255;) len += (b = src[s++]);
    len += 4;
    for (let i = 0; i < len; i++, d++) out[d] = out[d - off];
  }
  if (d !== size) throw new Error(`lz4: ${d} bytes, expected ${size}`);
  return out;
}

/** LZ4 block format, greedy matcher with a 4-byte hash (good enough for JSON text; any LZ4 decoder reads it). */
export function lz4Compress(src: Buffer): Buffer {
  const n = src.length;
  const out = Buffer.alloc(n + Math.ceil(n / 255) + 16);
  const table = new Int32Array(1 << 16).fill(-1);
  const hash = (i: number) => (Math.imul(src.readUInt32LE(i), 2654435761) >>> 16) & 0xffff;
  let o = 0;
  let anchor = 0;
  let i = 0;
  const lastLiterals = n - 5; // the last 5 bytes are always literals, a match must end 12 bytes before the end
  const writeLen = (len: number) => {
    while (len >= 255) {
      out[o++] = 255;
      len -= 255;
    }
    out[o++] = len;
  };
  while (i + 12 < n) {
    const h = hash(i);
    const ref = table[h];
    table[h] = i;
    if (ref < 0 || i - ref > 65535 || src.readUInt32LE(ref) !== src.readUInt32LE(i)) {
      i++;
      continue;
    }
    let len = 4;
    while (i + len < lastLiterals && src[ref + len] === src[i + len]) len++;
    const lit = i - anchor;
    const tok = o++;
    out[tok] = (Math.min(lit, 15) << 4) | Math.min(len - 4, 15);
    if (lit >= 15) writeLen(lit - 15);
    src.copy(out, o, anchor, i);
    o += lit;
    out[o++] = (i - ref) & 255;
    out[o++] = (i - ref) >> 8;
    if (len - 4 >= 15) writeLen(len - 4 - 15);
    i += len;
    anchor = i;
  }
  const lit = n - anchor;
  out[o++] = Math.min(lit, 15) << 4;
  if (lit >= 15) writeLen(lit - 15);
  src.copy(out, o, anchor, n);
  o += lit;
  return out.subarray(0, o);
}

export function readUnityFS(buf: Buffer): UnityFS {
  let p = 0;
  const cstr = () => {
    const end = buf.indexOf(0, p);
    const s = buf.toString('utf8', p, end);
    p = end + 1;
    return s;
  };
  if (cstr() !== 'UnityFS') throw new Error('not a UnityFS bundle');
  const version = buf.readUInt32BE(p);
  p += 4;
  const unityVersion = cstr();
  const revision = cstr();
  p += 8; // total size
  const cInfo = buf.readUInt32BE(p);
  const uInfo = buf.readUInt32BE(p + 4);
  const flags = buf.readUInt32BE(p + 8);
  p += 12;
  if (version >= 7) p = (p + 15) & ~15;
  const infoAt = flags & 0x80 ? buf.length - cInfo : p;
  const rawInfo = buf.subarray(infoAt, infoAt + cInfo);
  const comp = flags & 0x3f;
  const info = comp === 0 ? rawInfo : comp === 2 || comp === 3 ? lz4Decompress(rawInfo, uInfo) : (() => { throw new Error(`blocks info compression ${comp}`); })();
  let q = 16;
  const hash = Buffer.from(info.subarray(0, 16));
  const count = info.readInt32BE(q);
  q += 4;
  const blocks: { u: number; c: number; f: number }[] = [];
  for (let k = 0; k < count; k++, q += 10) blocks.push({ u: info.readUInt32BE(q), c: info.readUInt32BE(q + 4), f: info.readUInt16BE(q + 8) });
  const nodeCount = info.readInt32BE(q);
  q += 4;
  const nodes: UnityFS['nodes'] = [];
  for (let k = 0; k < nodeCount; k++) {
    const offset = info.readBigInt64BE(q);
    const size = info.readBigInt64BE(q + 8);
    const nf = info.readUInt32BE(q + 16);
    q += 20;
    const end = info.indexOf(0, q);
    nodes.push({ offset, size, flags: nf, path: info.toString('utf8', q, end) });
    q = end + 1;
  }
  let d = flags & 0x80 ? p : infoAt + cInfo;
  const parts: Buffer[] = [];
  for (const b of blocks) {
    const raw = buf.subarray(d, d + b.c);
    const bc = b.f & 0x3f;
    parts.push(bc === 0 ? Buffer.from(raw) : bc === 2 || bc === 3 ? lz4Decompress(raw, b.u) : (() => { throw new Error(`block compression ${bc}`); })());
    d += b.c;
  }
  return { version, unityVersion, revision, flags, hash, nodes, data: Buffer.concat(parts) };
}

/** Pack a bundle: LZ4 blocks of 128 KiB, blocks info uncompressed right after the header. */
export function writeUnityFS(fs: UnityFS): Buffer {
  const BLOCK = 128 * 1024;
  const blocks: { u: number; c: Buffer }[] = [];
  for (let at = 0; at < fs.data.length; at += BLOCK) {
    const chunk = fs.data.subarray(at, Math.min(at + BLOCK, fs.data.length));
    blocks.push({ u: chunk.length, c: lz4Compress(chunk) });
  }
  const info: Buffer[] = [fs.hash, i32(blocks.length)];
  for (const b of blocks) {
    const e = Buffer.alloc(10);
    e.writeUInt32BE(b.u, 0);
    e.writeUInt32BE(b.c.length, 4);
    e.writeUInt16BE(2, 8); // LZ4
    info.push(e);
  }
  info.push(i32(fs.nodes.length));
  for (const nd of fs.nodes) {
    const e = Buffer.alloc(20);
    e.writeBigInt64BE(nd.offset, 0);
    e.writeBigInt64BE(nd.size, 8);
    e.writeUInt32BE(nd.flags, 16);
    info.push(e, Buffer.from(nd.path + '\0', 'utf8'));
  }
  const infoBuf = Buffer.concat(info);
  const flags = (fs.flags & ~0xbf) >>> 0; // blocks info uncompressed (0x3f = 0) and right after the header (no 0x80)
  const head = [Buffer.from('UnityFS\0'), u32(fs.version), Buffer.from(fs.unityVersion + '\0'), Buffer.from(fs.revision + '\0')];
  const headLen = head.reduce((s, b) => s + b.length, 0) + 8 + 12;
  const pad = fs.version >= 7 ? ((headLen + 15) & ~15) - headLen : 0;
  const total = headLen + pad + infoBuf.length + blocks.reduce((s, b) => s + b.c.length, 0);
  const sizes = Buffer.alloc(20);
  sizes.writeBigInt64BE(BigInt(total), 0);
  sizes.writeUInt32BE(infoBuf.length, 8);
  sizes.writeUInt32BE(infoBuf.length, 12);
  sizes.writeUInt32BE(flags, 16);
  return Buffer.concat([...head, sizes, Buffer.alloc(pad), infoBuf, ...blocks.map((b) => b.c)]);
}

const i32 = (v: number) => {
  const b = Buffer.alloc(4);
  b.writeInt32BE(v);
  return b;
};
const u32 = (v: number) => {
  const b = Buffer.alloc(4);
  b.writeUInt32BE(v);
  return b;
};
