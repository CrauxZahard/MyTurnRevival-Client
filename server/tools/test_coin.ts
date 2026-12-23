// Leah's Coin (card 1002) goes to the second player right after the mulligan (startFight action), before the first TurnEvent,
// so the first player's turn can no longer fill the hand and burn it.
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';
import { applyAct, type InitState } from '../src/battle/replay.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const team = (id: string) => { const t = new BTeam(id, true, id); t.manaBase = Number(globalStr('initMana')) || 3; [110001, 110003, 110004, 110002].forEach((h, i) => t.cells.push(mk(t, i + 1, h))); return t; };
const e = new Engine('coin', [team('A'), team('B')], { seed: 5 });
e.start();
const st: InitState = { inits: new Map(e.teams.map((t) => [t, e.dealInit(t, 5)])) };
e.takeEvents();
applyAct(e, st as any, { op: 'finishInit', t: 0, discard: [] });
applyAct(e, st as any, { op: 'finishInit', t: 1, discard: [] });
e.takeEvents();
applyAct(e, st as any, { op: 'startFight' });
const evs = e.takeEvents();
const coinAt = evs.findIndex((v) => v.type === 'CardGroupEvent' && (v.body.cards as any[]).some((c) => c.cardid === 1002));
const turnAt = evs.findIndex((v) => v.type === 'TurnEvent');
const b = e.teams[1];
console.log(`B hand after start: ${b.cardsNow.map((c) => c.skillId).join(',')}; coin event #${coinAt}, first TurnEvent #${turnAt}`);
const ok = b.cardsNow.some((c) => c.skillId === 1002) && coinAt >= 0 && coinAt < turnAt;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
