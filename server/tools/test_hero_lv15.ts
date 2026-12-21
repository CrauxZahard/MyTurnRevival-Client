// Heroes level up to 15 (2026-12-18: 2.1 stopped at 10; the stat bonus for 11-15 was unreachable). Each step costs the hero's copies
// and gold of its Cfg_HeroLvUp row; level 15 is the max (no level-up, spare copies convert to gold).
import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path';
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-lv15-'));
fs.cpSync(path.resolve('data'), tmp, { recursive: true, filter: (f) => !f.includes(`${path.sep}backups`) && !f.includes(`${path.sep}battles${path.sep}`) });
process.env.MT_DATA_DIR = tmp;
const { handlerForTest } = await import('../src/game.ts');
const { registerUpgrade, convertOverflow } = await import('../src/upgrade.ts');
const { loadPlayer, savePlayer, addItem } = await import('../src/players.ts');
const { table } = await import('../src/cfg.ts');
registerUpgrade();
let ok = true;
const check = (w: string, c: unknown) => { console.log(`${c ? 'ok  ' : 'FAIL'} ${w}`); ok &&= !!c; };
const uid = 1000015;
const sent: any[] = [];
const s = { userId: uid, id: uid, send: (cmd: number, body: any, hdr?: any) => sent.push({ cmd, body, hdr }) } as any;
const T = table('Cfg_HeroLvUp_Json');
for (const hero of [110001, 110002, 110006]) {
  const p = loadPlayer(uid)!;
  let role = p.roles.find((r) => r.rolecfgid === hero);
  if (!role) { role = { roleuid: `${uid}_${hero}`, rolecfgid: hero, rolelv: 10, skin: hero * 10, skins: [hero * 10] }; p.roles.push(role); }
  role.rolelv = 10;
  const row = (lv: number) => T[hero * 100 + lv];
  let copies = 0, gold = 0;
  for (let lv = 10; lv < 15; lv++) { copies += Number(row(lv).consumeNum1); gold += Number(row(lv).consumeNum2); }
  const cid = Number(row(10).consumeId1), gid = Number(row(10).consumeId2);
  const have = (q: any, id: number) => q.items.find((i: any) => i.itemid === id)?.itemnum ?? 0;
  addItem(p, cid, copies - have(p, cid) + 7); addItem(p, gid, gold - have(p, gid) + 1);
  savePlayer(p);
  for (let i = 0; i < 6; i++) handlerForTest(1301)!(s, { roleuid: role.roleuid }, { cmdid: 1301, uid: '1', errcode: 0 } as any);
  const q = loadPlayer(uid)!, r = q.roles.find((x) => x.rolecfgid === hero)!;
  const last = sent.slice(-6).map((m) => m.hdr?.errcode ?? 0);
  check(`${hero}: 10 -> ${r.rolelv} for ${copies} copies and ${gold} gold; left ${have(q, cid)} copies, ${have(q, gid)} gold; the 6th try refused (${last})`,
    r.rolelv === 15 && have(q, cid) === 7 && have(q, gid) === 1 && last.slice(0, 5).every((x) => !x) && last[5] === 1);
  const lv = T[hero * 100 + 15];
  check(`${hero} at 15: ${lv.hpMax} HP, ${lv.attack} attack (level 1: ${T[hero * 100 + 1].hpMax}, ${T[hero * 100 + 1].attack})`,
    lv.attack === T[hero * 100 + 1].attack + 3);
  const conv = convertOverflow(q, cid);
  check(`${hero}: spare copies convert at 15 (${JSON.stringify(conv?.toOriginAward?.bagitem)})`, !!conv);
}
{ // a hero at 10 may not convert any more
  const p = loadPlayer(uid)!, r = p.roles.find((x) => x.rolecfgid === 110001)!;
  r.rolelv = 10; addItem(p, Number(T[11000110].consumeId1), 5); savePlayer(p);
  check('no convert at level 10 any more', !convertOverflow(loadPlayer(uid)!, Number(T[11000110].consumeId1)));
}
console.log(ok ? 'OK' : 'FAILED');
fs.rmSync(tmp, { recursive: true, force: true });
process.exit(ok ? 0 : 1);
