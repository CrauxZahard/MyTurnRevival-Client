// Battle persistence check: play AI-vs-AI battles through applyAct (with a mulligan and the AI's own choices), then rebuild each
// one from its seed + action log and compare the state digest after every action. Exit code 1 on any divergence.
import { table, globalInts, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, type BCard } from '../src/battle/engine.ts';
import { applyAct, digest, type Act, type InitState } from '../src/battle/replay.ts';

function team(id: string, heroes: number[], equips: number[]): BTeam {
  const t = new BTeam(id, true, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    const hero = table('Cfg_Hero_Json')[h] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0,
      Number(hero.max_anger) || 100, h * 10, `${id}_${h}`, equips[i] ? [equips[i]] : [], 0));
  });
  return t;
}
const lineups: [number[], number[]][] = [
  [globalInts('initTeam'), globalInts('EquipsDefaultValue')],
  [[110006, 110010, 110004, 110011], [109972, 109909, 109916, 109923]],
  [[110002, 110005, 110008, 110012], [109913, 109975, 109916, 109909]],
];

function setup(seed: number, la: number, lb: number) {
  const e = new Engine('replay', [team('A', ...lineups[la]), team('B', ...lineups[lb])], { seed });
  e.start();
  const st: InitState = { inits: new Map(e.teams.map((t) => [t, e.dealInit(t, 5)] as [BTeam, BCard[]])) };
  e.takeEvents();
  return { e, st };
}

let bad = 0;
for (let seed = 1; seed <= 12; seed++) {
  const la = seed % 3, lb = (seed + 1) % 3;
  const live = setup(seed, la, lb);
  const acts: Act[] = [];
  const marks: string[] = [];
  const act = (a: Act) => {
    a.rng = live.e.rngState;
    acts.push(a);
    const err = applyAct(live.e, live.st, a);
    live.e.takeEvents();
    marks.push(digest(live.e));
    return err;
  };
  // mulligan: A swaps its first two cards, B keeps
  act({ op: 'finishInit', t: 0, discard: live.st.inits!.get(live.e.teams[0])!.slice(0, 2).map((c) => c.uid) });
  act({ op: 'finishInit', t: 1, discard: [] });
  live.st.inits = undefined;
  act({ op: 'startFight' });
  for (let turns = 0; !live.e.over && turns < 40; turns++) {
    const t = live.e.turnTeam;
    const ti = live.e.teams.indexOf(t);
    for (let i = 0; i < 12 && !live.e.over; i++) {
      if (live.e.pendingChoice?.team === t) act({ op: 'choose', t: ti, uids: [] });
      const p = live.e.aiPick(t); // the AI may consume RNG here; replay restores rng per action
      if (!p) break;
      if (act({ op: 'useCard', t: ti, uid: p.card.uid, target: p.target?.cellid ?? '' })) break;
    }
    if (!live.e.over) act({ op: 'endTurn', t: ti });
  }
  // round-trip through JSON like the stored file
  const stored: Act[] = JSON.parse(JSON.stringify(acts));
  const re = setup(seed, la, lb);
  let first = -1;
  stored.forEach((a, i) => {
    if (a.op === 'startFight') re.st.inits = undefined;
    re.e.rngState = a.rng!;
    applyAct(re.e, re.st, a);
    re.e.takeEvents();
    if (first < 0 && digest(re.e) !== marks[i]) first = i;
  });
  // finishInit for B happens after A's, then inits are dropped: mirror that ordering exactly
  const ok = first < 0;
  if (!ok) bad++;
  console.log(`seed ${seed}: ${acts.length} actions, winner ${live.e.over?.teamid ?? '-'}, replay ${ok ? 'identical' : `DIVERGES at action ${first} (${stored[first].op})`}`);
}
console.log(bad ? `${bad} battle(s) diverged` : 'all battles replay identically');
process.exit(bad ? 1 : 0);
