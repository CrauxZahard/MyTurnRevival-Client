// Burn on a shielded hero: Burn "takes the same damage" as the hit dealt (keyword 150006), and a hit that lands on a Shield still
// deals that damage (to the Shield). damageCal returns the hit after Block, Shield included, so Kanaz Rune (104030, Rune
// Whisper: damage + Burn = last(damage)) burns a fully shielded hero for the full hit. A blocked hit deals nothing but still
// burns for the hit (footage of the original: Volcanic Hammer on a Blocking hero applied Burn; tools/test_block_burn.ts).
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 500, 500, Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const a = new BTeam('A', false, 'A'), b = new BTeam('B', true, 'B');
const rune = mk(a, 1, 110040);
a.cells.push(rune);
const shielded = mk(b, 1, 110001), blocked = mk(b, 2, 110003), open = mk(b, 3, 110004);
b.cells.push(shielded, blocked, open);
const e = new Engine('bsh', [a, b], { seed: 1 });
e.start();
const burn = (c: BCell) => c.states.filter((s) => s.cfgId === 15).map((s) => s.seq.find((x) => x.key === 'LEX')?.value ?? 0)[0] ?? 0;
const shield = (c: BCell) => c.states.filter((s) => s.cfgId === 19).map((s) => s.seq.find((x) => x.key === 'LE18')?.value ?? 0)[0] ?? 0;
const play = (target: BCell) => {
  const card = new BCard(`kanaz_${target.cellid}`, 104030, a, rune);
  e.withCtx({ atkTeam: a, atkCell: rune, nowSkill: card, skillTarget: target, nowState: null, effRow: 0 }, () => e.runEffect(104030, {}, { target }));
};
let ok = true;
const check = (name: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${name}`); ok &&= cond; };

play(open);
const hit = 500 - open.hpNow;
check(`unshielded: hit ${hit}, Burn ${burn(open)}`, hit > 0 && burn(open) === hit);

e.addState(shielded, 19, 1, [{ key: 'LE18', value: 999, perStack: false }]);
const s0 = shield(shielded);
play(shielded);
check(`fully shielded: hp ${shielded.hpNow}, Shield ${s0} -> ${shield(shielded)}, Burn ${burn(shielded)} (= the hit ${hit})`,
  shielded.hpNow === 500 && s0 - shield(shielded) === hit && burn(shielded) === hit);

// a single blocked direct hit, as the card scripts do it: damage1=damageCal(0,t,v,AF,all); addState(t,15,1,LEX,last(damage1))
// (Kanaz Rune itself hits more than once, and Block only stops the next hit)
e.addState(blocked, 8, 1);
const hp0 = blocked.hpNow, burn0 = burn(blocked); // Kanaz Rune's second target may have hit this hero already
const r = e.withCtx({ atkTeam: a, atkCell: rune, nowSkill: null, skillTarget: blocked, nowState: null, effRow: 0 }, () => e.damage(0, blocked, 8, 'AF', 'all'));
e.addState(blocked, 15, 1, [{ key: 'LEX', value: r[0], perStack: false }]);
check(`blocked: hp ${hp0} -> ${blocked.hpNow}, damageCal ${r[0]}, Burn ${burn0} -> ${burn(blocked)}`, blocked.hpNow === hp0 && r[0] === 8 && burn(blocked) === burn0 + 8);

console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
