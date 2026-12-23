// Sage Notes (gear 109920): at turn start the wearer gets state 109948 (LE13_0 -1 per stack, 2 stacks) and it is removed after
// the wearer's first skill card. The -2 is on the hero, so cardMp must count the owner hero's cost modifiers (the client does:
// it showed Ice Scroll at 0 while the server charged 2, and the hand then desynced into "can't be used right now").
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const a = new BTeam('A', false, 'A');
const mage = mk(a, 1, 110004), other = mk(a, 2, 110003);
a.cells.push(mage, other);
const b = new BTeam('B', true, 'B');
b.cells.push(mk(b, 1, 110001));
const e = new Engine('sn', [a, b], { seed: 1 });
e.start();
const ice = new BCard('ice', 100430, a, mage), multi = new BCard('multi', 100340, a, other);
const before = [e.cardMp(ice), e.cardMp(multi)];
e.addState(mage, 109948, 2);
const during = [e.cardMp(ice), e.cardMp(multi)];
console.log(`Ice Scroll / Multi-Shot cost: without the notes ${before}, with them ${during}`);
const ok = before[0] === 3 && during[0] === 1 && during[1] === before[1];
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
