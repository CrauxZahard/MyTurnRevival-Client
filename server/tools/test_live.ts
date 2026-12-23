// live.ts: a month later the schedule differs from the build, so the server writes a re-dated cfg.bundle overlay whose tables carry
// the new dates and the new version (checked by unpacking it again). Uses a temp data dir.
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
process.env.MT_DATA_DIR = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-live-'));
const { refreshLive, liveRoot } = await import('../src/live.ts');
const { readUnityFS } = await import('../src/unityfs.ts');
const { config } = await import('../src/config.ts');
const now = Math.floor(Date.now() / 1000);
const v0 = refreshLive(now);
const v1 = refreshLive(now + 31 * 86400);
console.log('versions', v0, v1);
const file = path.join(liveRoot(), 'Assetbundles', 'Android', 'assets', 'hotres', 'cfg.bundle');
const data = readUnityFS(fs.readFileSync(file)).data.toString('utf8');
const list = fs.readFileSync(path.join(liveRoot(), 'Assetbundles', 'Android', 'updateFiles'), 'utf8').split('\n');
const ok = v0 !== v1 && config.resVersion === v1 && data.includes(`"value":"${v1}"`) && list[0] === v1 && list.some((l) => l.startsWith('assets/hotres/cfg.bundle|'));
console.log(`built ${v0} -> a month later ${v1}; overlay ${fs.statSync(file).size} B; version inside: ${data.includes(`"value":"${v1}"`)}; ${ok ? 'OK' : 'FAIL'}`);
// Back to today: today's version again. Today's dates only equal the build's on the day the CDN was built (then the overlay goes);
// any later day has its own overlay, which must carry today's version (this used to expect "removed" always and failed after
// the build day).
const back = refreshLive(now);
const inside = fs.existsSync(file) && readUnityFS(fs.readFileSync(file)).data.toString('utf8').includes(`"value":"${back}"`);
const backOk = back === v0 && (fs.existsSync(file) ? inside : true);
console.log(`back to now: ${back}, overlay ${fs.existsSync(file) ? `kept, version inside: ${inside}` : 'removed'}; ${backOk ? 'OK' : 'FAIL'}`);
process.exit(ok && backOk ? 0 : 1);
