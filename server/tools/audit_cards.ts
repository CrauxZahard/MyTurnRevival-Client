// Card audit: play every card in a sandbox battle and compare what happens with what its text promises.
// For each card: a fresh battle (owner hero + 3 allies at 60% HP and full energy vs 4 enemies), the card is played (EX through
// the energy bar), then both turns end so "Delay / next turn" effects fire. Recorded: damage, healing, energy, Shield, statuses
// (by name), cards added to the hand, errors. A card is flagged when its text names something that never happened.
// Usage: npx tsx tools/audit_cards.ts [skillId ...]   (all cards by default; report -> ../work/card_audit.json + flagged list)
import fs from 'node:fs';
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

const n = (v: unknown) => Number(v) || 0;
const lang = table('Cfg_Language_Json');
const en = (k: unknown) => String(lang[String(k ?? '')]?.en ?? '').replace(/<[^>]+>/g, '').replace(/\s+/g, ' ').trim();
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const STATES = table('Cfg_SkillState_Json');
const stateName = (id: number) => en(STATES[id]?.name_language);
const KW = Object.fromEntries(Object.values(table('Cfg_KeyWord_Json')).map((r) => [n(r.keyWord_id), en(r.name_language)]));
// keywords that describe how a card is played, not a status it gives
const CARD_MECHANICS = new Set(['Chant', 'Hold', 'Delay', 'Pierce', 'Choose', 'Discover', 'Cosmic card', 'Attack card', 'Skill card', 'Counter',
  'Draw', 'Fatigue', 'Combo', 'Pre-cast', 'Instant']);

function mk(t: BTeam, pos: number, h: number) {
  const hp = Number(lv(h).hpMax) || 100;
  return new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, hp, hp, Number(lv(h).attack) || 10, 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
}

interface Res { id: number; name: string; type: number; owner: number; text: string; err?: string; reject?: number; dmg: number; heal: number;
  energy: number; shield: number; states: string[]; cards: number; replaced: number; choose: boolean; later: { dmg: number; heal: number; energy: number; cards: number; states: string[] }; flags: string[] }

function summarize(evs: { type: string; body: Record<string, unknown> }[], A: BTeam) {
  const mine = new Set(A.cells.map((c) => c.cellid));
  const s = { dmg: 0, heal: 0, energy: 0, shield: 0, states: new Set<string>(), cards: 0, replaced: 0, choose: false };
  for (const ev of evs) {
    const b = ev.body;
    if (ev.type === 'AttributeEvent') {
      const def = String(b.defcell ?? ''), show = n(b.fvalueshow), ty = n(b.ty);
      if (ty === 1 && !mine.has(def) && show < 0) s.dmg -= show;
      if (ty === 1 && mine.has(def) && show > 0) s.heal += show;
      if (ty === 3 && mine.has(def) && show > 0) s.energy += show;
    } else if (ev.type === 'StateEvent' && n(b.ty) !== 2) {
      const name = stateName(n(b.statecfgid));
      if (name) s.states.add(name);
      if (n(b.statecfgid) === 19) s.shield++;
    } else if (ev.type === 'CardGroupEvent') {
      for (const c of (b.cards as { ty: number }[]) ?? []) if (n(c.ty) === 1 && String(b.teamid) === A.teamid) s.cards++;
    } else if (ev.type === 'ReplaceCardEvent') s.replaced++;
    else if (ev.type === 'ShowChooseCardEvent') s.choose = true;
  }
  return s;
}

function play(skill: Record<string, unknown>): Res {
  const id = n(skill.skill_id), type = n(skill.skill_type);
  let owner = n(skill.owner);
  if (!table('Cfg_Hero_Json')[owner]) owner = 0;
  const text = en(skill.skillDesc_language);
  const res: Res = { id, name: en(skill.name_language), type, owner, text, dmg: 0, heal: 0, energy: 0, shield: 0, states: [], cards: 0, replaced: 0,
    choose: false, later: { dmg: 0, heal: 0, energy: 0, cards: 0, states: [] }, flags: [] };
  try {
    const A = new BTeam('A', false, 'A');
    const heroes = [owner || 110001, ...[110001, 110002, 110003, 110004].filter((h) => h !== owner)].slice(0, 4);
    heroes.forEach((h, i) => A.cells.push(mk(A, i + 1, h)));
    const B = new BTeam('B', true, 'B');
    [110001, 110003, 110004, 110002].forEach((h, i) => B.cells.push(mk(B, i + 1, h)));
    const e = new Engine(`audit${id}`, [A, B], { seed: 7 });
    e.start();
    e.startTurn(A);
    for (const c of A.cells) { c.hpNow = Math.ceil(e.hpMax(c) * 0.6); c.anger = 0; }
    if (type === 3) A.cells[0].anger = A.cells[0].angerMax;
    A.manaNow = 30;
    if (PREP) {
      // prepared board for conditional effects: a fallen ally, Block/Shield/Charge on the caster, a 1-HP enemy, enemy statuses
      const byName = (name: string) => n(Object.values(STATES).find((r) => en(r.name_language) === name)?.state_id);
      A.cells[3].hpNow = 0;
      e.addState(A.cells[0], 8, 2);
      e.addState(A.cells[0], 19, 1, [{ key: 'LE18', value: 30, perStack: false }]);
      if (byName('Charge')) e.addState(A.cells[0], byName('Charge'), 2);
      B.cells[0].hpNow = 1;
      for (const [i, name] of [[1, 'Frost'], [1, 'Burn'], [2, 'Vulnerable'], [2, 'Fatigue'], [3, 'Scarlet Mark'], [3, 'Taunt']] as [number, string][]) {
        const id = byName(name);
        if (id) e.addState(B.cells[i], id, 1, name === 'Burn' ? [{ key: 'LEX', value: 5, perStack: false }] : []);
      }
    }
    e.takeEvents();
    const ownerCell = owner ? A.cells[0] : null;
    const card = new BCard(`audit${id}`, id, A, ownerCell);
    const isEx = type === 3;
    if (isEx) A.bigskills = [card];
    else A.cardsNow = [card, ...A.cardsNow.slice(0, 4)];
    // damage cards aim at an enemy; only cards that do nothing but help aim at an ally
    const allyFirst = !/damage/i.test(text) && /\b(ally|allies|heal|Shield|yourself|Revive)\b/i.test(text) && !/\benem/i.test(text);
    const target = allyFirst ? A.cells[1].cellid : B.cells[0].cellid;
    const r = id ? e.useCard(A, card.uid, target) : 0;
    if (r) res.reject = r;
    if (e.pendingChoice) e.choose(A, []);
    const now = summarize(e.takeEvents(), A);
    Object.assign(res, { dmg: now.dmg, heal: now.heal, energy: now.energy, shield: now.shield, states: [...now.states], cards: now.cards,
      replaced: now.replaced, choose: now.choose });
    for (const c of A.cells) if (c.hpNow > 0) c.anger = 0; // so later energy gains show
    e.endTurn(A);
    if (!e.over) e.endTurn(B);
    const later = summarize(e.takeEvents(), A);
    res.later = { dmg: later.dmg, heal: later.heal, energy: later.energy, cards: later.cards, states: [...later.states] };
  } catch (err) {
    res.err = String((err as Error).stack ?? err).split('\n').slice(0, 3).join(' | ');
  }
  if (!id) return res;
  // expectations from the text ("later" = beyond what a turn change gives anyway, measured with no card played)
  const t = text;
  const any = (k: 'dmg' | 'heal' | 'energy' | 'cards') => res[k] > 0 || res.later[k] > (BASE?.later[k] ?? 0);
  if (res.err) res.flags.push('error');
  if (res.reject) res.flags.push(`refused ${res.reject}`);
  if (/damage/i.test(t) && !/take[s]? .*damage|damage taken|when .* damage/i.test(t) && !any('dmg')) res.flags.push('no damage');
  if (/\bheal/i.test(t) && !any('heal')) res.flags.push('no healing');
  if (/Shield/.test(t) && !res.shield && !res.states.includes('Shield') && !res.later.states.includes('Shield')) res.flags.push('no Shield');
  if (/(gain|give|grant)s? .*Energy|Energy to/i.test(t) && !any('energy')) res.flags.push('no Energy');
  if (/\b(draw|into your hand|gain \d+ .*cards?|put .* (cards?|copies))/i.test(t) && !any('cards') && !res.replaced && !res.choose) res.flags.push('no cards');
  const got = new Set([...res.states, ...res.later.states]);
  for (const k of ((skill.keyWords as number[]) ?? [])) {
    const name = KW[k];
    if (name && !CARD_MECHANICS.has(name) && STATES && !got.has(name) && new RegExp(`\\b${name}\\b`).test(t)) res.flags.push(`no ${name}`);
  }
  return res;
}

const PREP = process.env.AUDIT_PREP === '1';
let BASE: Res | null = null;
BASE = play({ skill_id: 0, skill_type: 2, owner: 0, name_language: '', skillDesc_language: '' });
const only = process.argv.slice(2).map(Number).filter(Boolean);
const skills = Object.values(table('Cfg_SkillDefine_Json')).filter((r) => (only.length ? only.includes(n(r.skill_id)) : en(r.skillDesc_language)));
const out = skills.map(play);
fs.writeFileSync(PREP ? '../build/work/card_audit_prep.json' : '../build/work/card_audit.json', JSON.stringify(out, null, 1));
const flagged = out.filter((r) => r.flags.length);
console.log(`${out.length} cards played, ${flagged.length} flagged`);
const byFlag: Record<string, number> = {};
for (const r of flagged) for (const f of r.flags) byFlag[f] = (byFlag[f] ?? 0) + 1;
console.log(byFlag);
if (only.length) for (const r of out) console.log(JSON.stringify(r));
process.exit(0);
