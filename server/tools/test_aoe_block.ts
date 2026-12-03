// Area damage (Lightning Scroll 100450, damageCal kind 1) hits Block and Shield like single-target damage: a target with Block
// (state 8) takes no damage and loses the Block; a target with a Shield loses Shield first.
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const a = new BTeam('A', false, 'A');
const mage = mk(a, 1, 110004);
a.cells.push(mage);
const b = new BTeam('B', true, 'B');
const blocked = mk(b, 1, 110001), open = mk(b, 2, 110003);
b.cells.push(blocked, open);
const e = new Engine('aoe', [a, b], { seed: 1 });
e.start();
e.addState(blocked, 8, 1);
const hp = [blocked.hpNow, open.hpNow];
const card = new BCard('lightning', 100450, a, mage);
e.withCtx({ atkTeam: a, atkCell: mage, nowSkill: card, skillTarget: null, nowState: null, effRow: 0 }, () => e.runEffect(100450));
const hasBlock = blocked.states.some((s) => Number(s.cfg.state_id) === 8);
console.log(`blocked: hp ${hp[0]} -> ${blocked.hpNow}, Block left: ${hasBlock}; open: hp ${hp[1]} -> ${open.hpNow}`);
const ok = blocked.hpNow === hp[0] && !hasBlock && open.hpNow < hp[1];
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
