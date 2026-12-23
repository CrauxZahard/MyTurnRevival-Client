// The draw pile as the client shows it (number and "Cards left in the draw pile" list) against the real library, after every action of
// many random AI battles. Live report 2026-12-16: 0 shown with 3 cards left. Two causes: scripts that change the library themselves
// (War Stomp, Guru Scroll, Tactical Pack, revives ...) sent no CardLibEvent (engine.ts syncLib), and the client took every new card
// off a number that was already the one after the draw (PvpNCardController.RefreshLeftCardNum, code p1-112).
//   npx tsx tools/test_draw_pile.ts [battles=150] [seed=5]
import { table, globalStr } from '../src/cfg.ts';
import { log } from '../src/log.ts';
import { Engine, BTeam, BCell, BCard, type Ev } from '../src/battle/engine.ts';
import { applyAct, type Act, type InitState } from '../src/battle/replay.ts';
log.warn = () => {}; log.game = () => {};
const N = Number(process.argv[2]) || 150;
let rng = Number(process.argv[3]) || 5;
const rand = (n: number) => { rng = (rng * 1103515245 + 12345) % 2147483648; return rng % n; };
const pick = <T,>(a: T[], k: number) => { const c = [...a], o: T[] = []; while (o.length < k && c.length) o.push(c.splice(rand(c.length), 1)[0]); return o; };
const cards = Object.values(table('Cfg_Item_Json')).filter((r) => Number(r.beginDate || 0) <= Date.now() / 1000);
const of = (ty: number, t: string) => cards.filter((r) => Number(r.itemType) === ty).map((r) => Number(r.para1)).filter((x) => table(t)[x]);
const heroes = of(3, 'Cfg_Hero_Json'), gear = of(5, 'Cfg_SkillDefine_Json'), items = of(6, 'Cfg_SkillDefine_Json');
function team(id: string): BTeam {
  const t = new BTeam(id, true, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  pick(heroes, 4).forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    const c = new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, pick(gear, 1), 0);
    t.cells.push(c);
    const ex = String(table('Cfg_Hero_Json')[h].skills).split(';').map(Number).find((x) => Number(table('Cfg_SkillDefine_Json')[x]?.skill_type) === 3);
    if (ex) t.bigskills.push(new BCard(`skillex${c.cellid}`, ex, t, c));
  });
  t.initItems = pick(items, 2);
  return t;
}
const key = (l: { uid: string }[]) => l.map((c) => c.uid).sort().join();
const view = new Map<string, { num: number; lib: number; list: string }>();
let checks = 0, number = 0, list = 0;
function look(e: Engine, evs: Ev[]) {
  for (const { type, body } of evs as { type: string; body: any }[]) {
    const v = view.get(body.teamid);
    if (!v) continue;
    if (type === 'TurnEvent') v.num = v.lib = body.cardnum;
    if (type === 'CardLibEvent') { v.num = v.lib = body.num; v.list = key(body.cards); } // ty 0
    if (type === 'CardGroupEvent') for (const c of body.cards) if (c.ty === 1) v.num = Math.max(v.lib, v.num - 1);
  }
  for (const t of e.teams) { const v = view.get(t.teamid)!; checks++; if (v.num !== t.cardsLib.length) number++; if (v.list !== key(t.cardsLib)) list++; }
}
for (let b = 0; b < N; b++) {
  const e = new Engine(`pile${b}`, [team('A'), team('B')], { seed: 1000 + b, aiEase: 0 });
  e.start();
  const st: InitState = { inits: new Map(e.teams.map((t) => [t, e.dealInit(t, 5)] as [BTeam, BCard[]])) };
  e.takeEvents();
  const act = (a: Act) => { const r = applyAct(e, st, a); const evs = e.takeEvents(); if (a.op !== 'finishInit' && !e.over) look(e, evs); return r; };
  act({ op: 'finishInit', t: 0, discard: [] });
  act({ op: 'finishInit', t: 1, discard: [] });
  st.inits = undefined;
  for (const t of e.teams) view.set(t.teamid, { num: 0, lib: 0, list: '' });
  act({ op: 'startFight' });
  for (let n = 0; !e.over && n < 60; n++) {
    const t = e.turnTeam, ti = e.teams.indexOf(t);
    for (let i = 0; i < 15 && !e.over; i++) { const p = e.aiPick(t); if (!p || act({ op: 'useCard', t: ti, uid: p.card.uid, target: p.target?.cellid ?? '' })) break; }
    if (!e.over) act({ op: 'endTurn', t: ti });
  }
}
console.log(`${number ? 'FAIL' : 'ok  '} the number is right after every action (${number} of ${checks} wrong)`);
console.log(`${list ? 'FAIL' : 'ok  '} the list is right after every action (${list} of ${checks} wrong)`);
process.exit(number || list ? 1 : 0);
