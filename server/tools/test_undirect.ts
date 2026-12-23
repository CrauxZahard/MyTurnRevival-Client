// unDirectUse cards (Vault Key 109971, "Hold: turns into a random Gear card") can't be played (their effect does nothing) and the
// AI never picks them. Live report 2026-12-01: playing one was refused and the card stayed invisible in the hand (battle.ts now
// deals a refused card back to the client).
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

function team(id: string, heroes: number[], npc = true): BTeam {
  const t = new BTeam(id, npc, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0));
  });
  return t;
}
const a = team('A', [110010, 110001, 110003, 110004]);
const b = team('B', [110006, 110002, 110004, 110011]);
const e = new Engine('undirect', [a, b], { seed: 3 });
e.start();
e.startTurn(a);
a.cardsNow = [];
const key = e.createCard(a.cells[0], 109971) as BCard;
a.cardsNow.push(key);
a.manaNow = 10;
const checks: [string, boolean][] = [];
checks.push(['the AI does not pick the Vault Key', e.aiPick(a)?.card !== key]);
checks.push(['playing it is refused', e.useCard(a, key.uid, '') !== 0]);
checks.push(['it stays in the hand, mana kept', a.cardsNow.includes(key) && a.manaNow === 10]);
// The transformed key: the client computes the cost from BCard.mp (its base, Card.ServerPower) plus the card's cost states; that
// must equal what the server charges. mp used to be the reduced cost, so the -1 counted twice.
type Ev = { type: string; body: Record<string, any> };
let agree = 0, tried = 0;
for (let seed = 1; seed <= 40; seed++) {
  const a2 = team('A', [110010, 110001, 110003, 110004]);
  const e2 = new Engine('undirect2', [a2, team('B', [110006, 110002, 110004, 110011])], { seed });
  e2.start();
  e2.startTurn(a2);
  a2.cardsNow = [];
  const k = e2.createCard(a2.cells[0], 109971) as BCard;
  const atk = e2.createCard(a2.cells[0], 100110) as BCard;
  a2.cardsNow.push(k, atk);
  a2.manaNow = 10;
  e2.takeEvents();
  e2.useCard(a2, atk.uid, e2.teams[1].cells[0].cellid);
  const rep = (e2.takeEvents() as Ev[]).find((x) => x.type === 'ReplaceCardEvent');
  if (!rep) continue;
  tried++;
  const nc = rep.body.newcard;
  const states = (nc.states as { seqtype: string[]; seqvalue: number[]; nowstack: number }[]);
  const mod = states.reduce((sum, st) => sum + st.seqtype.reduce((x, key, i) => x + (key === 'LE13_0' || key === `LE13_8` ? st.seqvalue[i] * (st.nowstack || 1) : 0), 0), 0);
  const server = e2.cardMp(a2.cardsNow.find((c) => c.uid === k.uid)!);
  if (Math.max(0, nc.mp + mod) === server) agree++;
  else console.log(`  seed ${seed}: card ${nc.cardid} mp ${nc.mp} + states ${mod} != server ${server}`);
}
checks.push([`transformed Vault Key: client cost = server cost (${agree}/${tried})`, tried > 0 && agree === tried]);
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
