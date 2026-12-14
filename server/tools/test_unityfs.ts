// unityfs.ts: cfg.bundle unpacks, packs again, and the repacked bundle unpacks to the same bytes (the client reads it like the original).
// Usage: npx tsx tools/test_unityfs.ts [bundle]   (default: the native content build's cfg.bundle)
import fs from 'node:fs';
import { readUnityFS, writeUnityFS, lz4Compress, lz4Decompress } from '../src/unityfs.ts';
const src = fs.readFileSync(process.argv[2] ?? new URL('../../build/native/cdn/Android/Assetbundles/Android/assets/hotres/cfg.bundle', import.meta.url));
const a = readUnityFS(src);
const packed = writeUnityFS(a);
const b = readUnityFS(packed);
const rnd = Buffer.from(Array.from({ length: 300000 }, (_, i) => (i * 7919) % 251 ^ (i >> 9)));
const ok = a.data.equals(b.data) && lz4Decompress(lz4Compress(rnd), rnd.length).equals(rnd);
console.log(`v${a.version} ${a.unityVersion} flags 0x${a.flags.toString(16)} nodes ${a.nodes.map((n) => n.path).join(',')}; data ${a.data.length} B; `
  + `file ${src.length} -> ${packed.length} B; roundtrip ${ok ? 'OK' : 'FAIL'}`);
fs.writeFileSync(process.argv[3] ?? 'C:/Users/ultim/AppData/Local/Temp/claude/b489dbe1fefc4404/f876483d-6c65-4780-bcc8-3593f09584c3/scratchpad/repacked.bundle', packed);
process.exit(ok ? 0 : 1);
