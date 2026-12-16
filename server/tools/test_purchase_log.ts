// Purchases go into the event log (type "purchase": what, cost {itemId: amount}, items). Shop purchases were not logged at all,
// so after the guild chest exploit (2026-12-14) nobody could tell what a player had bought themself.
// In-process against a throwaway copy of the local data:   npx tsx tools/test_purchase_log.ts [userId]
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-buylog-'));
fs.cpSync(path.resolve('data'), tmp, { recursive: true, filter: (f) => !f.includes(`${path.sep}backups`) && !f.includes(`${path.sep}battles${path.sep}`) && !f.includes(`${path.sep}events`) });
process.env.MT_DATA_DIR = tmp;
const { handlerForTest } = await import('../src/game.ts');
const { registerCollects } = await import('../src/collects.ts');
const { registerShop } = await import('../src/shop.ts');
const { registerActive } = await import('../src/active.ts');
const { registerProfile } = await import('../src/profile.ts');
const { registerUpgrade } = await import('../src/upgrade.ts');
const { loadPlayer, savePlayer, addItem } = await import('../src/players.ts');
for (const r of [registerCollects, registerShop, registerActive, registerProfile, registerUpgrade]) r();
const uid = Number(process.argv[2]) || 1000015;
const p0 = loadPlayer(uid)!;
for (const [id, n] of [[120601, 100000], [120600, 1000000], [120607, 100000]]) addItem(p0, id, n);
p0.items = p0.items.filter((i) => i.itemid !== 126001); // a Collection portrait to buy
(p0 as any).renames = 1; (p0 as any).renameDay = '2000-01-01';
savePlayer(p0);
const sent: { cmd: number; body: any; err: number }[] = [];
const sess = { userId: uid, id: 1, send: (cmd: number, body: any, o?: any) => sent.push({ cmd, body, err: o?.errcode ?? 0 }) } as any;
const call = (cmd: number, req: unknown) => handlerForTest(cmd)!(sess, req, { cmdid: cmd, uid: '1', errcode: 0 } as any);
call(1611, { itemId: 126001, consume: 1, itype: 6 });
call(1740, { index: 0 });
call(1743, {});
call(1602, { nickName: 'Buyer' + (Date.now() % 1000) });
const { table } = await import('../src/cfg.ts');
const p1 = loadPlayer(uid)!;
const role = p1.roles.find((r) => Number(table('Cfg_HeroLvUp_Json')[r.rolecfgid * 100 + r.rolelv]?.consumeNum1) > 0)!;
const row = table('Cfg_HeroLvUp_Json')[role.rolecfgid * 100 + role.rolelv];
addItem(p1, Number(row.consumeId1), Number(row.consumeNum1));
if (Number(row.consumeId2)) addItem(p1, Number(row.consumeId2), Number(row.consumeNum2));
savePlayer(p1);
call(1301, { roleuid: role.roleuid });
const evs = fs.readdirSync(path.join(tmp, 'events')).flatMap((f) => fs.readFileSync(path.join(tmp, 'events', f), 'utf8').trim().split('\n'))
  .map((l) => JSON.parse(l)).filter((e) => e.type === 'purchase' && e.u === uid);
const errs = sent.filter((x) => x.err).map((x) => `${x.cmd}:${x.err}`);
const has = (what: RegExp, check: (e: any) => boolean = () => true) => evs.some((e) => what.test(e.what) && check(e));
const checks: [string, boolean][] = [
  [`requests answered without error (${errs.join(',') || 'none'})`, !errs.length],
  ['Collection portrait: plumes paid, portrait in items', has(/^collection/, (e) => e.cost['120607'] === 500 && e.items?.[0]?.itemId === 126001)],
  ['gold for crystals', has(/^gold$/, (e) => e.cost['120601'] > 0 && e.items?.[0]?.itemId === 120600)],
  ['cheese for crystals', has(/^cheese$/, (e) => e.cost['120601'] > 0)],
  ['rename', has(/^rename$/, (e) => e.cost['120601'] > 0)],
  ['hero level-up', has(/^hero \d+ to level \d+$/, (e) => Object.keys(e.cost).length > 0)],
];
for (const e of evs) console.log('   ', JSON.stringify(e));
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
fs.rmSync(tmp, { recursive: true, force: true });
process.exit(checks.every((c) => c[1]) ? 0 : 1);
