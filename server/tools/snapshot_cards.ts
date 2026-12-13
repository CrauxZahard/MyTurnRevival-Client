// Regression snapshot: plays every card (heroes' cards, EX, talents' cards, items, gear) in a sandbox battle under several modifier
// setups and records the full end state (HP, energy, Shield, statuses with their values, hand, mana, result-screen stats), right
// after the card and after both turns end ("Delay / next turn" effects). Compare two runs to see exactly which cards a change moved.
//   npx tsx tools/snapshot_cards.ts out.json            write a snapshot
//   npx tsx tools/snapshot_cards.ts --diff a.json b.json   list what differs, per setup
// Setups: base (plain board), prep (statuses, Shield, a 1-HP enemy, a fallen ally), emblem (Crusader Emblem's state 46 on the card),
// general (caster +50% damage / healing / Shield at stage 0), kind (caster +100% at every card-kind stage 1..8), receiver (enemies
// take +50% damage, allies receive -50% healing and Shield, +100% energy rate).
import fs from 'node:fs';
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard, BState } from '../src/battle/engine.ts';

const n = (v: unknown) => Number(v) || 0;
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const STATES = table('Cfg_SkillState_Json');
const lang = table('Cfg_Language_Json');
const en = (k: unknown) => String(lang[String(k ?? '')]?.en ?? '').replace(/<[^>]+>/g, '').replace(/\s+/g, ' ').trim();

function mk(t: BTeam, pos: number, h: number) {
  const hp = Number(lv(h).hpMax) || 100;
  return new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, hp, hp, Number(lv(h).attack) || 10, 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
}
/** A bare carrier state (no config, no behaviour) holding modifier entries: the engine only sums its values. */
let carrier = 0;
function bonus(o: BCell, entries: [string, number][]) {
  const s = new BState(`probe${++carrier}`, 999900, {}, o, o.cellid, 1, 0);
  s.seq = entries.map(([key, value]) => ({ key, value, perStack: false }));
  o.states.push(s);
}
const FAM_CASTER = ['LE5', 'LE34', 'LE9', 'LE31'];

function fingerprint(e: Engine, A: BTeam, B: BTeam): string {
  const cell = (c: BCell) => {
    const st = c.states.filter((s) => s.cfgId !== 999900).map((s) => `${s.cfgId}x${s.nowStack}d${s.nowDuration}${s.disable ? 'z' : ''}[${s.seq.map((q) => `${q.key}=${Math.round(q.value * 1000) / 1000}`).join(',')}]`).sort();
    return `${c.cellid} hp${c.hpNow}/${e.hpMax(c)} en${c.anger} dam${c.stats.dam} heal${c.stats.heal} obs${c.stats.obs} ${st.join(' ')}`;
  };
  const team = (t: BTeam) => `${t.teamid} mana${t.manaNow} hand${t.cardsNow.length} lib${t.cardsLib.length} items${JSON.stringify(t.itemStats)} ${t.states.map((s) => `${s.cfgId}x${s.nowStack}`).sort().join(' ')}`;
  return [team(A), ...A.cells.map(cell), team(B), ...B.cells.map(cell)].join('\n');
}

const SETUPS = ['base', 'prep', 'emblem', 'general', 'kind', 'receiver'] as const;
type Setup = (typeof SETUPS)[number];

function play(skill: Record<string, unknown>, setup: Setup): { now: string; later: string; err?: string } {
  const id = n(skill.skill_id), type = n(skill.skill_type);
  let owner = n(skill.owner);
  if (!table('Cfg_Hero_Json')[owner]) owner = 0;
  const text = en(skill.skillDesc_language);
  try {
    const A = new BTeam('A', false, 'A');
    const heroes = [owner || 110001, ...[110001, 110002, 110003, 110004].filter((h) => h !== owner)].slice(0, 4);
    heroes.forEach((h, i) => A.cells.push(mk(A, i + 1, h)));
    const B = new BTeam('B', true, 'B');
    [110001, 110003, 110004, 110002].forEach((h, i) => B.cells.push(mk(B, i + 1, h)));
    const e = new Engine(`snap${id}${setup}`, [A, B], { seed: 7 });
    e.start();
    e.startTurn(A);
    for (const c of A.cells) { c.hpNow = Math.ceil(e.hpMax(c) * 0.6); c.anger = 0; }
    if (type === 3) A.cells[0].anger = A.cells[0].angerMax;
    A.manaNow = 30;
    if (setup === 'prep') {
      const byName = (name: string) => n(Object.values(STATES).find((r) => en(r.name_language) === name)?.state_id);
      A.cells[3].hpNow = 0;
      e.addState(A.cells[0], 8, 2);
      e.addState(A.cells[0], 19, 1, [{ key: 'LE18', value: 30, perStack: false }]);
      if (byName('Charge')) e.addState(A.cells[0], byName('Charge'), 2);
      B.cells[0].hpNow = 1;
      for (const [i, name] of [[1, 'Frost'], [1, 'Burn'], [2, 'Vulnerable'], [2, 'Fatigue'], [3, 'Scarlet Mark'], [3, 'Taunt']] as [number, string][]) {
        const sid = byName(name);
        if (sid) e.addState(B.cells[i], sid, 1, name === 'Burn' ? [{ key: 'LEX', value: 5, perStack: false }] : []);
      }
    }
    if (setup === 'general') for (const c of A.cells) bonus(c, FAM_CASTER.map((f) => [`${f}_0`, 0.5]));
    if (setup === 'kind') for (const c of A.cells) bonus(c, FAM_CASTER.flatMap((f) => [1, 2, 3, 4, 5, 6, 7, 8].map((k) => [`${f}_${k}`, 1] as [string, number])));
    if (setup === 'receiver') {
      for (const c of B.cells) bonus(c, [0, 1, 2, 3, 4, 5, 6, 7, 8].map((k) => [`LE7_${k}`, 0.5]));
      for (const c of A.cells) bonus(c, [['LE11_0', -0.5], ['LE32_0', -0.5], ['LE15', 1]]);
    }
    e.takeEvents();
    const ownerCell = owner ? A.cells[0] : null;
    const card = new BCard(`snap${id}`, id, A, ownerCell);
    if (type === 3) A.bigskills = [card];
    else A.cardsNow = [card, ...A.cardsNow.slice(0, 4)];
    if (setup === 'emblem') e.addState(card, 46, 1);
    const allyFirst = !/damage/i.test(text) && /\b(ally|allies|heal|Shield|yourself|Revive)\b/i.test(text) && !/\benem/i.test(text);
    const target = allyFirst ? A.cells[1].cellid : B.cells[0].cellid;
    e.useCard(A, card.uid, target);
    if (e.pendingChoice) e.choose(A, []);
    const now = fingerprint(e, A, B);
    e.endTurn(A);
    if (!e.over) e.endTurn(B);
    return { now, later: fingerprint(e, A, B) };
  } catch (err) {
    return { now: '', later: '', err: String((err as Error).message ?? err) };
  }
}

const args = process.argv.slice(2);
if (args[0] === '--diff') {
  const a = JSON.parse(fs.readFileSync(args[1], 'utf8')), b = JSON.parse(fs.readFileSync(args[2], 'utf8'));
  const names = Object.fromEntries(Object.values(table('Cfg_SkillDefine_Json')).map((r) => [String(r.skill_id), en(r.name_language)]));
  const by: Record<string, string[]> = {};
  for (const k of new Set([...Object.keys(a), ...Object.keys(b)])) {
    if (JSON.stringify(a[k]) === JSON.stringify(b[k])) continue;
    const [id, setup] = k.split('|');
    (by[setup] ??= []).push(`${id} ${names[id] ?? ''}`);
  }
  for (const s of SETUPS) console.log(`${s}: ${(by[s] ?? []).length} changed${by[s]?.length ? '\n  ' + by[s].join('\n  ') : ''}`);
  if (args[3]) { const k = args[3]; console.log('--- before\n' + JSON.stringify(a[k], null, 1) + '\n--- after\n' + JSON.stringify(b[k], null, 1)); }
  process.exit(0);
}
const only = (process.env.SNAP_ONLY ?? '').split(',').filter(Boolean);
const skills = Object.values(table('Cfg_SkillDefine_Json')).filter((r) => en(r.skillDesc_language) && (!only.length || only.includes(String(r.skill_id))));
const out: Record<string, unknown> = {};
for (const s of skills) for (const setup of SETUPS) out[`${s.skill_id}|${setup}`] = play(s, setup);
fs.writeFileSync(args[0] ?? '../work/snapshot.json', JSON.stringify(out));
console.log(`${skills.length} cards x ${SETUPS.length} setups -> ${args[0] ?? '../work/snapshot.json'}`);
process.exit(0);
