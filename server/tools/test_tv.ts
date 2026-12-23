// Battle TV (request1140): a battle record replays into an opening 1111 plus the event stream, which must encode.
// Usage: npx tsx tools/test_tv.ts [battle record json]   (default: the newest saved TV record in <dataDir>/battles/tv)
import fs from 'node:fs';
import path from 'node:path';
import { config } from '../src/config.ts';
import { tvReplay } from '../src/battle.ts';
const tvDir = path.join(config.dataDir, 'battles', 'tv');
const newest = () => fs.readdirSync(tvDir).filter((f) => f.endsWith('.json') && !f.startsWith('tvtest'))
  .map((f) => path.join(tvDir, f)).sort((a, b) => fs.statSync(b).mtimeMs - fs.statSync(a).mtimeMs)[0];
const src = process.argv[2] ?? newest();
if (!src) { console.log('SKIP no battle record to replay'); process.exit(0); }
const rec = JSON.parse(fs.readFileSync(src, 'utf-8'));
rec.battleId = 'tvtest_1';
const file = path.join(config.dataDir, 'battles', 'tv', 'tvtest_1.json');
fs.writeFileSync(file, JSON.stringify(rec));
const tv = tvReplay('tvtest_1');
fs.rmSync(file);
const ok = !!tv && tv.srvevents.length > 0 && tv.rsp1111.teams.length === 2 && tv.showlogs.length > 0;
console.log(ok ? 'ok  ' : 'FAIL', `${rec.actions.length} actions -> ${tv?.srvevents.length} events, winner ${tv?.winTeamid}`);
process.exit(ok ? 0 : 1);
