// Battle maps through the real requests: equipping (1613), and one real battle whose both start messages, reconnect, record rebuilt after a
// restart and spectator-style state all name the same map.   npx tsx tools/test_map_battle.ts
import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path';
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-map-'));
fs.cpSync(path.resolve('data'), tmp, { recursive: true, filter: (f) => !f.includes(`${path.sep}backups`) && !f.includes(`${path.sep}battles${path.sep}`) });
process.env.MT_DATA_DIR = tmp;
process.env.MT_LIVE_OFFSET = String(Date.UTC(2027, 6, 1) / 1000 - Math.floor(Date.now() / 1000)); // July: no season
const { handlerForTest } = await import('../src/game.ts');
const { registerBattle, startBattle, rebuild, tvReplay } = await import('../src/battle.ts');
const { registerCollects } = await import('../src/collects.ts');
const { loadPlayer, savePlayer } = await import('../src/players.ts');
const { root } = await import('../src/proto.ts');
registerBattle(); registerCollects();
let ok = true;
const check = (what: string, c: unknown) => { console.log(`${c ? 'ok  ' : 'FAIL'} ${what}`); ok &&= !!c; };
const ids = fs.readdirSync(path.join(tmp, 'players')).map((f) => Number(f.replace('.json', ''))).filter((id) => id && loadPlayer(id)?.lineups?.length).slice(0, 2);
const got = new Map<number, any[]>();
const sess = (userId: number) => ({ userId, id: userId, send: (cmd: number, body: any, hdr: any) => {
  if (cmd === 1111) { const t = root.lookupType('Protocol.response1111'); const e = t.verify(body); if (e) check(`1111 encodes: ${e}`, false); }
  (got.get(cmd) ?? got.set(cmd, []).get(cmd)!).push({ userId, body, err: hdr?.errcode ?? 0 }); } }) as any;
const [a, b] = ids.map(sess);
const equip = (s: any, list: number[]) => { handlerForTest(1613)!(s, { myCollects: list }, { cmdid: 1613, uid: '1', errcode: 0 } as any); return got.get(1613)!.at(-1); };
const XMAS = 128002, DEF = 128001;
for (const id of ids) { const p = loadPlayer(id)!; p.items = p.items.filter((i) => i.itemid !== XMAS); savePlayer(p); }
check('a map that is not owned is refused', equip(a, [121000, 121100, XMAS]).err === 1);
check('"Default" is everyone\'s', equip(a, [121000, 121100, DEF]).err === 0 && equip(b, [121000, 121100, DEF]).err === 0);
const pa = loadPlayer(ids[0])!; pa.items.push({ itemid: XMAS, itemnum: 1 }); savePlayer(pa);
check('two maps at once are refused', equip(a, [121000, 121100, DEF, XMAS]).err === 1);
check('an owned map can be equipped', equip(a, [121000, 121100, XMAS]).err === 0);
startBattle([a, b], 5);
const maps = (teams: any[]) => teams.map((t) => t.myCollects.filter((i: number) => i === XMAS || i === DEF).join());
const starts = got.get(1111)!;
check('both players get the one equipped map, once per team', starts.length === 2 && starts.every((m) => maps(m.body.teams).every((x: string) => x === String(XMAS))));
check('the other cosmetics stay', starts[0].body.teams.every((t: any) => t.myCollects.includes(121000) && t.myCollects.includes(121100)));
const file = path.join(tmp, 'battles', `${starts[0].body.battleId}.json`);
const rec = JSON.parse(fs.readFileSync(file, 'utf8'));
check('the battle keeps its map', rec.map === XMAS && rebuild(rec).rec.map === XMAS);
equip(a, [121000, 121100, DEF]); // changing it during the battle
fs.mkdirSync(path.join(tmp, 'battles', 'tv'), { recursive: true });
fs.copyFileSync(file, path.join(tmp, 'battles', 'tv', path.basename(file)));
check('the replay shows it too', maps(tvReplay(rec.battleId)!.rsp1111.teams).every((x) => x === String(XMAS)));
delete rec.map;
fs.writeFileSync(path.join(tmp, 'battles', 'tv', path.basename(file)), JSON.stringify(rec));
check('a replay from before maps names none (the default map)', maps(tvReplay(rec.battleId)!.rsp1111.teams).every((x) => x === ''));
// the shop: a map now and then among the daily cosmetics; a limited-time offer only in its season
const { registerShop, generalShopsMsg } = await import('../src/shop.ts');
registerShop();
const BEACH = 128003, OFFER = 9001, PLUMES = 120607, price = 5000;
const set = (have: boolean) => {
  const p = loadPlayer(ids[1])! as any;
  p.items = p.items.filter((i: any) => i.itemid !== BEACH && i.itemid !== PLUMES);
  if (have) p.items.push({ itemid: BEACH, itemnum: 1 });
  p.items.push({ itemid: PLUMES, itemnum: price * 2 - 1 });
  if (p.shop) { p.shop.general = {}; p.shop.limited = {}; }
  savePlayer(p);
};
const owns = (id: number) => loadPlayer(ids[1])!.items.find((i) => i.itemid === id)?.itemnum ?? 0;
const realNow = Date.now;
const clock = (iso: string) => { const d = Date.parse(iso) - realNow(); Date.now = () => realNow() + d; };
const offered = () => (generalShopsMsg(loadPlayer(ids[1])!) as any).limitTimeShop.some((x: any) => x.shopId === OFFER);
const ask = (cmd: number, req: object) => { handlerForTest(cmd)!(b, req, { cmdid: cmd, uid: '1', errcode: 0 } as any); return got.get(cmd)!.at(-1); };
const day = (p: any) => { if (p.shop) p.shop.general = {}; return (generalShopsMsg(p) as any).collectionShops as any[]; };
/** 3000 days of cosmetics: how often slot 14 has a map, and whether anything else is odd. */
const rolls = () => {
  let maps = 0, odd = 0;
  const p = loadPlayer(ids[1])!;
  for (let i = 0; i < 3000; i++) {
    const m = day(p), isMap = (x: any) => x.bagItem.itemid >= 128001 && x.bagItem.itemid < 129000;
    if (m.length !== 4 || m.some((x) => isMap(x) && (x.shopId !== 14 || x.bagItem.itemid !== BEACH || x.index !== 1))) odd++;
    if (m.some(isMap)) maps++;
  }
  return { maps, odd };
};
clock('2027-02-10T12:00:00Z');
set(false);
let r = rolls();
check(`winter: a map about every fifth day (${r.maps} of 3000), only the beach, all four slots filled`, r.maps > 480 && r.maps < 720 && !r.odd);
check('winter: no limited-time offer, and it cannot be bought as one', !offered() && ask(1715, { shopId: OFFER }).err !== 0 && owns(BEACH) === 0);
set(true);
r = rolls();
check(`with the map already owned it does not come up (${r.maps})`, r.maps === 0 && !r.odd);
set(false);
for (let i = 0; i < 400; i++) { const p = loadPlayer(ids[1])!, m = day(p); (p as any).shop.general['2'].until = 4e9; savePlayer(p); /* (nextMidnight does not follow the test's clock) */ if (m.some((y) => y.bagItem.itemid === BEACH)) break; }
check('buying it there costs 5,000 Plumes', ask(1742, { shopId: 14 }).err === 0 && owns(BEACH) === 1 && owns(PLUMES) === price - 1);
check('it can be equipped', equip(b, [121000, 121100, BEACH]).err === 0);
clock('2027-07-10T12:00:00Z');
set(false);
r = rolls();
check(`summer: a limited-time offer instead of the daily rotation (${r.maps})`, offered() && r.maps === 0 && !r.odd);
check('summer: bought once, then gone', ask(1715, { shopId: OFFER }).err === 0 && owns(BEACH) === 1 && owns(PLUMES) === price - 1 && !offered()
  && ask(1715, { shopId: OFFER }).err !== 0 && owns(BEACH) === 1);
// Christmas (2026): offered from 15 December to 5 January only, never in the daily rotation (rolls() above counts it as odd)
const SNOW = 128004, SNOW_OFFER = 9002;
const snow = () => (generalShopsMsg(loadPlayer(ids[1])!) as any).limitTimeShop.some((x: any) => x.shopId === SNOW_OFFER);
const at = (iso: string) => { Date.now = realNow; clock(iso); set(true); return snow(); };
check('Christmas (2026) is offered in its season only', !at('2026-12-14T23:00:00Z') && at('2026-12-15T01:00:00Z') && at('2027-01-05T23:00:00Z') && !at('2027-01-06T01:00:00Z')
  && !at('2027-07-10T12:00:00Z') && at('2027-12-20T12:00:00Z'));
at('2026-12-22T12:00:00Z');
check('bought once for 5,000 Plumes, then gone, and it can be equipped', ask(1715, { shopId: SNOW_OFFER }).err === 0 && owns(SNOW) === 1 && owns(PLUMES) === price - 1 && !snow()
  && ask(1715, { shopId: SNOW_OFFER }).err !== 0 && equip(b, [121000, 121100, SNOW]).err === 0);
Date.now = realNow;
console.log(ok ? 'OK' : 'FAILED');
fs.rmSync(tmp, { recursive: true, force: true });
process.exit(ok ? 0 : 1);
