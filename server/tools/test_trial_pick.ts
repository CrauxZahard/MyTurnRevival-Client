// Training menu, gear and items: the picked card goes to the hand and the battle goes on; the one it replaces is gone wherever it was
// (worn, in the hand, in the library). It used to restart the battle (player wish 2026-12-21). A restarted server rebuilds the same battle.
import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path';
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-pick-'));
fs.cpSync(path.resolve('data'), tmp, { recursive: true, filter: (f) => !f.includes(`${path.sep}backups`) && !f.includes(`${path.sep}battles${path.sep}`) });
process.env.MT_DATA_DIR = tmp; process.env.MT_FAST = '1';
const { handlerForTest } = await import('../src/game.ts');
const { registerBattle, abandonBattle, rebuild } = await import('../src/battle.ts');
const { applyAct } = await import('../src/battle/replay.ts');
const { loadPlayer, savePlayer } = await import('../src/players.ts');
const { table } = await import('../src/cfg.ts');
registerBattle();
let ok = true;
const check = (w: string, c: unknown) => { console.log(`${c ? 'ok  ' : 'FAIL'} ${w}`); ok &&= !!c; };
const uid = fs.readdirSync(path.join(tmp, 'players')).map((f) => Number(f.replace('.json', ''))).find((id) => id && loadPlayer(id)?.lineups.find((l) => l.used === 1 && l.itype === 1)?.members.length === 4)!;
const GEAR = Object.values(table('Cfg_Item_Json')).filter((r) => Number(r.itemType) === 5).map((r) => Number(r.para1)).filter((id) => table('Cfg_SkillDefine_Json')[id]);
const ITEMS = Object.values(table('Cfg_Item_Json')).filter((r) => Number(r.itemType) === 6).map((r) => ({ id: Number(r.itemId), skill: Number(r.para1) })).filter((x) => table('Cfg_SkillDefine_Json')[x.skill]);
const p = loadPlayer(uid)!, l = p.lineups.find((x) => x.used === 1 && x.itype === 1)!;
l.members.forEach((m, i) => { m.equipId = GEAR[i + 1]; if (!p.equips.some((e) => e.equipId === m.equipId)) p.equips.push({ equipId: m.equipId, equipLv: 10 }); }); // every hero has gear
savePlayer(p);
const sent: { cmd: number; body: any; err: number }[] = [];
const s = { userId: uid, id: 1, send: (cmd: number, body: any, h: any) => sent.push({ cmd, body, err: h?.errcode ?? 0 }) } as any;
const call = (cmd: number, req: object) => handlerForTest(cmd)!(s, req, { cmdid: cmd, uid: '1', errcode: 0 } as any);
const dir = path.join(tmp, 'battles');
/** The battle as a restarted server has it: rebuilt from its file. */
const now = () => {
  const rec = JSON.parse(fs.readFileSync(path.join(dir, fs.readdirSync(dir).find((f) => f.endsWith('.json'))!), 'utf8'));
  const b = rebuild(rec);
  for (const a of rec.actions) { b.engine.rngState = a.rng ?? b.engine.rngState; applyAct(b.engine, b, a); }
  return { rec, e: b.engine, me: b.engine.teams.find((t) => !t.isNPC)! };
};
const starts = () => sent.filter((x) => x.cmd === 1111).length;
const open = (map = 128003) => { abandonBattle(uid); call(1501, { ty: 9, cfgid: map, skinId: 0 }); call(1504, {}); }; // the reset starts at once
const where = (me: any, id: number) => `hand ${me.cardsNow.filter((c: any) => c.skillId === id).length}, library ${me.cardsLib.filter((c: any) => c.skillId === id).length}, worn ${me.cells.filter((c: any) => c.states.some((x: any) => x.cfgId === id)).length}`;

open();
let x = now();
const others = GEAR.slice(2, 5), before = starts(), mana = x.me.manaNow, handBefore = x.me.cardsNow.map((c) => c.uid);
call(1505, { itemId: 109913 });
x = now();
check('gear: in the hand, no restart, the same turn and Mana', where(x.me, 109913) === 'hand 1, library 0, worn 0' && starts() === before && x.me.manaNow === mana);
check(`the hero's old gear (${GEAR[1]}) is nowhere`, where(x.me, GEAR[1]) === 'hand 0, library 0, worn 0');
check('the other cards in the hand and the other heroes\' gear stay', x.me.cardsNow.length >= handBefore.length && x.me.cardsNow.every((c) => c.skillId === 109913 || handBefore.includes(c.uid)) && others.every((g) => /hand 1|library 1/.test(where(x.me, g))));
check('the client is told: answer, the card in, no error', sent.filter((m) => m.cmd === 1505).at(-1)!.body.equipId === 109913 && sent.filter((m) => m.cmd === 1505).at(-1)!.err === 0 && sent.some((m) => m.cmd === 1112));
call(1505, { itemId: 109913 });
check('the same gear again: still one', where(now().me, 109913) === 'hand 1, library 0, worn 0');

// items
const have = () => now().me.initItems.slice();
let old = have();
const pick = ITEMS.filter((i) => !old.includes(i.skill));
call(1505, { itemId: pick[0].id });
x = now();
check(`item: in the hand (${where(x.me, pick[0].skill)}), one of two slots (${x.me.initItems})`, x.me.cardsNow.some((c) => c.skillId === pick[0].skill) && x.me.initItems.length === 2 && x.me.initItems[0] === pick[0].skill);
const gone = old.find((i) => !x.me.initItems.includes(i))!;
check(`the replaced item (${gone}) is nowhere`, where(x.me, gone) === 'hand 0, library 0, worn 0');
call(1505, { itemId: pick[1].id });
x = now();
check('two picks in a row: both stay', x.me.initItems.includes(pick[0].skill) && x.me.initItems.includes(pick[1].skill) && starts() === before);

// reset keeps the picks
const kept = now().me.initItems.slice().sort().join();
call(1504, {});
x = now();
check('Reset restarts with the picks', starts() === before + 1 && x.me.initItems.slice().sort().join() === kept && x.me.cells[0].initItems[0] === 109913);

// every gear and item, one after the other, in one engine: never two, never an error
open();
const live = now();
let bad = '';
const CLAY = 109801; // Artisan Clay turns into a copy of a gear instead of being worn
for (const g of GEAR) {
  live.e.trialPick(live.me, g, live.me.cells[0].cellid, 10);
  const c = live.me.cardsNow.find((k) => k.skillId === g && k.ownerCell === live.me.cells[0]);
  live.me.manaNow = 10;
  if (!c) { bad += ` ${g}: not in the hand`; continue; }
  if (Number(c.cfg.unDirectUse)) continue;
  const err = live.e.useCard(live.me, c.uid, live.me.cells[0].cellid);
  if (live.e.pendingChoice) live.e.choose(live.me, []);
  const worn = live.me.cells[0].states.filter((q) => Number(q.cfg.mark) === 5).map((q) => q.cfgId);
  if (err || worn.some((w) => w % 100000 !== g % 100000) || (g !== CLAY && !worn.includes(g))) bad += ` ${g}: err ${err}, worn ${worn}`;
  live.e.takeEvents();
}
check(`all ${GEAR.length} gears one after the other: worn alone, the one before is off${bad}`, !bad);
live.e.trialPick(live.me, 109901, live.me.cells[0].cellid, 10);
check('gear off again: no trace of it on the hero', !live.me.cells[0].states.some((q) => [5, 6].includes(Number(q.cfg.mark))) && live.me.cells[0].hpNow <= live.e.hpMax(live.me.cells[0]));
// full hand
while (live.me.cardsNow.length < live.e.handLimit(live.me)) live.e.setHand(live.me, [...live.me.cardsNow, live.e.createCard(live.me.cells[1], 100110)]);
live.e.trialPick(live.me, pick[2].skill, '', 1, live.me.initItems[1]);
const inHand = live.me.cardsNow.some((c) => c.skillId === pick[2].skill);
check(`full hand (${live.me.cardsNow.length}): the item is ${inHand ? 'in the hand' : 'the next card drawn'}, nothing burned`, inHand || live.me.cardsLib[0].skillId === pick[2].skill);
abandonBattle(uid);
console.log(ok ? 'OK' : 'FAILED');
fs.rmSync(tmp, { recursive: true, force: true });
process.exit(ok ? 0 : 1);
