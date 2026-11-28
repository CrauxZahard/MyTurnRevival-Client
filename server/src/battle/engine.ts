// Battle engine: the runtime model the config scripts (script.ts) operate on, plus turn flow and client events.
//
// Almost all game rules are config scripts: deck building (effect 1001 via state 1 "createCardsLib"), mana growth (1018),
// state durations (1037/1038), shields (1030), deaths (1010), card effects (Cfg_SkillDefine.inst_effect -> Cfg_SkillEffect
// rows). The engine provides: objects (team/cell/card/state), the ~80 builtins, state stacking, trigger dispatch, the damage
// pipeline and the turn loop. Semantics reconstructed from how the scripts use them and from the client; see
// docs/BATTLE_ENGINE.md for what is known, guessed and missing.
import { table, globalStr } from '../cfg.ts';
import { log } from '../log.ts';
import { Scope, exec, num, symName, isSym, truthy, ScriptAbort, type Builtin, type Value } from './script.ts';

// ------------------------------------------------------------------------------------------------ model
export interface StateEntry {
  key: string;
  value: number;
  perStack: boolean;
}
/** Cfg_KeyWord 150007 Frost: cards with it deal Frost damage (doubled once by the Frost state's LE113). */
const KEYWORD_FROST = 150007;

export class BState {
  readonly kind = 4;
  temps = new Map<string, Value>();
  seq: StateEntry[] = [];
  disable = 0;
  constructor(
    public uid: string,
    public cfgId: number,
    public cfg: Record<string, any>,
    public owner: Obj,
    public installer: string,
    public nowStack: number,
    public nowDuration: number,
  ) {}
}
export class BCard {
  readonly kind = 3;
  states: BState[] = [];
  temps = new Map<string, Value>();
  level = 1;
  constructor(public uid: string, public skillId: number, public team: BTeam, public ownerCell: BCell | null) {}
  get cfg(): Record<string, any> {
    return table('Cfg_SkillDefine_Json')[this.skillId] ?? {};
  }
}
export class BCell {
  readonly kind = 2;
  states: BState[] = [];
  temps = new Map<string, Value>();
  usedItems: number[] = [];
  lastDamage = 0;
  hurt = 0;
  /** Battle statistics for the result screen (BattleShowLog dam/heal/obs). */
  stats = { dam: 0, heal: 0, obs: 0 };
  /** Level of the hero's gear (Cfg_EquipLvUp id = equipId * 100 + level). */
  equipLv = 1;
  /** Flash card (card frame) the owner put on this hero (BRole.flashCard). */
  flashCard = 0;
  constructor(
    public team: BTeam,
    public cellid: string,
    public pos: number,
    public heroId: number,
    public lv: number,
    public hpBase: number,
    public hpNow: number,
    public atkBase: number,
    public anger: number,
    public angerMax: number,
    public skin: number,
    public roleuid: string,
    public initItems: number[],
    public talent: number,
  ) {}
}
export class BTeam {
  readonly kind = 1;
  states: BState[] = [];
  temps = new Map<string, Value>();
  cells: BCell[] = [];
  cardsLib: BCard[] = [];
  cardsNow: BCard[] = [];
  usedCards: BCard[][] = [[]];
  bigskills: BCard[] = [];
  initItems: number[] = [];
  usedItems: number[] = [];
  /** Damage/heal/shield with no hero as source (battle items): the result screen's last show-log entry per team. */
  itemStats = { dam: 0, heal: 0, obs: 0 };
  /** Cards drawn at turn start; unset = Cfg_GlobalConfig drawCardNumPerTurn (tutorial levels: Cfg_NewerLevel *HandNumInit). */
  drawPerTurn?: number;
  manaBase = 3;
  manaNow = 3;
  /** Mana spent on cards this battle (event tasks). */
  manaSpent = 0;
  createCount = 0;
  selectLib1: BCard[] = [];
  selectLib2: BCard[] = [];
  lastCardsGot: BCard[] = [];
  constructor(public teamid: string, public isNPC: boolean, public nickname: string, public triggerevent = 0) {}
}
export type Obj = BTeam | BCell | BCard | BState;

const isTeam = (v: Value): v is BTeam => v instanceof BTeam;
const isCell = (v: Value): v is BCell => v instanceof BCell;
const isCard = (v: Value): v is BCard => v instanceof BCard;
const isState = (v: Value): v is BState => v instanceof BState;
const seq = (v: Value): Value[] => (Array.isArray(v) ? v : v === undefined || v === null || isSym(v) ? [] : [v]);
const live = (c: BCell) => c.hpNow > 0;

// ------------------------------------------------------------------------------------------------ events
/** One server event (google.protobuf.Any payload as a plain object; encoded in battle.ts). */
export interface Ev {
  type: string;
  body: Record<string, unknown>;
}

interface Ctx {
  atkTeam: BTeam;
  atkCell: BCell | null;
  nowSkill: BCard | null;
  nowState: BState | null;
  skillTarget: BCell | null;
  effRow: number; // current Cfg_SkillEffect row id (client looks up hitFx etc. by it)
}

const SKILLTYPE_ATTACK = 1;

/** Revival rule: a battle still running after this many rounds (both sides had their turn) ends with no winner, and both
 *  players get a loss. The 2.1 game had no cap (only fatigue from `tiredRound`), so stalled battles never ended. */
export const ROUND_CAP = Number(process.env.MT_ROUND_CAP) || 50;
/** `Engine.over` for a battle that ended without a winner (round cap): every team lost. */
export const NO_WINNER = new BTeam('', true, '');

export class Engine {
  teams: BTeam[];
  roundIdx = 0;
  turnTeam: BTeam;
  over: BTeam | null = null; // winner (NO_WINNER: ended at the round cap, everyone lost)
  events: Ev[] = [];
  private uidSeq = 1;
  private pkgSeq = 1;
  private ctx: Ctx;
  private midDamage = 0;
  private depth = 0;
  readonly builtins: Record<string, Builtin>;

  /** Seeded RNG (mulberry32) so a battle can be rebuilt by replaying its actions (battle/replay.ts). */
  rngState: number;
  random(): number {
    let t = (this.rngState = (this.rngState + 0x6d2b79f5) | 0);
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  }

  constructor(public battleId: string, teams: BTeam[], public opts: { levelId?: number; btlModel?: string; seed?: number; roundTime?: number; protect?: string } = {}) {
    this.rngState = opts.seed ?? Math.floor(Math.random() * 0x7fffffff);
    this.teams = teams;
    this.turnTeam = teams[0];
    this.ctx = { atkTeam: teams[0], atkCell: null, nowSkill: null, nowState: null, skillTarget: null, effRow: 0 };
    this.builtins = this.makeBuiltins();
  }

  uid(prefix: string) {
    return `${prefix}${this.uidSeq++}`;
  }
  other(t: BTeam) {
    return this.teams[0] === t ? this.teams[1] : this.teams[0];
  }
  teamOf(o: Obj): BTeam {
    if (isTeam(o)) return o;
    if (isCell(o)) return o.team;
    if (isCard(o)) return o.team;
    return this.teamOf(o.owner);
  }
  emit(type: string, body: Record<string, unknown>) {
    this.events.push({ type, body });
  }
  takeEvents(): Ev[] {
    const e = this.events;
    this.events = [];
    return e;
  }

  // ---------------------------------------------------------------------------------------------- derived attributes
  /** Sum of a modifier key over an object's enabled states (+ its team's states for cells, as the client does). */
  stateSum(o: Obj, key: string): number {
    let s = 0;
    const lists: BState[][] = [this.statesOf(o)];
    if (isCell(o)) lists.push(o.team.states);
    for (const list of lists)
      for (const st of list) {
        if (st.disable) continue;
        for (const e of st.seq) if (e.key === key) s += e.perStack ? e.value * st.nowStack : e.value;
      }
    return s;
  }
  stateMulti(o: Obj, key: string): number {
    let m = 1;
    for (const st of this.statesOf(o)) {
      if (st.disable) continue;
      for (const e of st.seq) if (e.key === key) m *= 1 + (e.perStack ? e.value * st.nowStack : e.value);
    }
    return m;
  }
  atkNow(c: BCell) {
    return Math.max(0, Math.floor(c.atkBase + this.stateSum(c, 'LE1') + this.stateSum(c, 'LE2')));
  }
  hpMax(c: BCell) {
    return Math.max(1, Math.floor(c.hpBase + this.stateSum(c, 'LE4')));
  }
  manaMax(t: BTeam) {
    const lim = num(globalStr('manaMaxLimit')) || 10;
    return Math.max(0, Math.min(lim, t.manaBase + Math.round(this.stateSum(t, 'LE30'))));
  }
  handLimit(t: BTeam) {
    return (num(globalStr('cardsNowMaxNum')) || 10) + Math.round(this.stateSum(t, 'LE33'));
  }
  cardMp(c: BCard) {
    const base = num(c.cfg.mp);
    const fatigue = this.stateSum(c.team, 'LE14_0') + this.stateSum(c, 'LE14_0');
    // LE13_<n>: cost change for cards of skill_type n (0 = every card; 1066 uses _2/_4, 905 _8). It sits on the card (Chant 23),
    // on its hero (Sage Notes 109948: -2 on the wearer's cards until its first skill card) or on the team; the client counts all.
    const st = num(c.cfg.skill_type);
    const holders: Obj[] = [c, c.ownerCell ?? c.team]; // a cell's stateSum includes its team's states
    let mod = 0;
    for (const o of holders) mod += this.stateSum(o, 'LE13_0') + (st ? this.stateSum(o, `LE13_${st}`) : 0);
    return Math.max(0, Math.round(base + mod + fatigue));
  }
  statesOf(o: Obj): BState[] {
    return isState(o) ? [] : o.states;
  }
  setStates(o: Obj, list: BState[]) {
    if (isState(o)) return;
    const before = new Set(o.states);
    const after = new Set(list);
    for (const st of before) if (!after.has(st)) this.emitState(2, st);
    for (const st of after) if (!before.has(st)) this.emitState(1, st);
    o.states = list.filter(isState);
  }

  // ---------------------------------------------------------------------------------------------- client views
  bCard(c: BCard, ty: number) {
    return {
      cardid: c.skillId,
      mp: this.cardMp(c),
      uid: c.uid,
      ty,
      cellid: c.ownerCell?.cellid ?? '',
      level: c.level,
      revol: 0,
      states: c.states.map((s) => this.bStateMsg(s)),
    };
  }
  bStateMsg(s: BState) {
    return {
      uid: s.uid,
      installer: s.installer,
      owner: this.ownerId(s.owner),
      statecfgid: s.cfgId,
      nowstack: s.nowStack,
      nowDuration: s.nowDuration,
      disable: s.disable,
      seqtype: s.seq.map((e) => e.key),
      seqvalue: s.seq.map((e) => e.value), // raw per-stack value: the client multiplies by the stack itself
    };
  }
  ownerId(o: Obj): string {
    if (isTeam(o)) return o.teamid;
    if (isCell(o)) return o.cellid;
    if (isCard(o)) return o.uid;
    return o.uid;
  }
  emitState(ty: 1 | 2 | 3, s: BState) {
    const c = this.ctx;
    this.emit('StateEvent', {
      ty,
      stateUid: s.uid,
      installid: s.installer,
      ownerid: this.ownerId(s.owner),
      statecfgid: s.cfgId,
      stacknum: s.nowStack,
      skillid: c.nowSkill?.uid ?? '',
      skcfgid: c.nowSkill?.skillId ?? 0,
      duration: s.nowDuration,
      skeffcfgid: this.pkgEffRow(),
      disable: s.disable,
      seqtype: s.seq.map((e) => e.key),
      seqvalue: s.seq.map((e) => e.value), // raw per-stack value: the client multiplies by the stack itself
    });
  }
  /** Effect row ids of the open show packages (ShowPkgStart..End), innermost last. */
  openPkgs: number[] = [];
  /** skeffcfgid for State/Attribute events: the client's SkillEffectPerform (one per open package) warns "EffectCfgId not
   *  matched" when an event names another row, e.g. a trigger effect firing inside the package; it applies the event anyway. */
  pkgEffRow(): number {
    return this.openPkgs.at(-1) ?? this.ctx.effRow;
  }
  /** AttributeEvent: ty 0-5 (client maps it through a 6-entry table to FrameEvent: 1 HP, 2 MP, 3 Rage, 4 Shield); fvalue = new value, fvalueshow = delta shown. */
  emitAttr(ty: number, def: BCell | null, fvalue: number, show: number, extra: Record<string, unknown> = {}) {
    const c = this.ctx;
    this.emit('AttributeEvent', {
      ty,
      skillid: c.nowSkill?.uid ?? '',
      skcfgid: c.nowSkill?.skillId ?? 0,
      skeffcfgid: this.pkgEffRow(),
      atkcell: c.atkCell?.cellid ?? '',
      defcell: def?.cellid ?? '',
      crit: 0,
      fvalue,
      fvalueshow: show,
      showtype: 0,
      subsequence: 0,
      zhengdong: 0,
      strshowtype: '',
      showInstaller: '',
      ...extra,
    });
  }
  emitMp(t: BTeam) {
    this.emit('ResumeMPEvent', { teamid: t.teamid, mp: t.manaNow });
  }
  emitLib(t: BTeam) {
    this.emit('CardLibEvent', { teamid: t.teamid, num: t.cardsLib.length, ty: 0, cards: [] });
  }
  /** Hand changes: CardGroupEvent with BCard.ty = CardEventType (1 NewCard, 2 RemoveCard, 9 CardOverflow ...). */
  emitCards(t: BTeam, cards: BCard[], ty: number) {
    if (!cards.length) return;
    this.emit('CardGroupEvent', { teamid: t.teamid, skuid: this.ctx.nowSkill?.uid ?? '', cards: cards.map((c) => this.bCard(c, ty)) });
  }
  setHand(t: BTeam, list: BCard[]) {
    // A card id the client does not know NREs in PvpCardModel.ParseCardData (scripts sometimes createCard() with an unset
    // variable = 0): never put such cards in a hand.
    const bad = list.filter((c) => !table('Cfg_SkillDefine_Json')[c.skillId]);
    if (bad.length) {
      log.warn(`battle ${this.battleId}: dropping unknown card ids ${bad.map((c) => c.skillId).join(',')} (effect row ${this.ctx.effRow})`);
      list = list.filter((c) => !bad.includes(c));
    }
    const before = new Set(t.cardsNow);
    // Hand limit (cardsNowMaxNum 10 + LE33) for every way into the hand, not only draws: cards that scripts create or return
    // to a full hand burn like overflowing draws (CardOverflow). Cards already in the hand are never removed by this.
    const over = list.length - Math.max(this.handLimit(t), t.cardsNow.filter((c) => list.includes(c)).length);
    let burned: BCard[] = [];
    if (over > 0) {
      burned = list.filter((c) => !before.has(c)).slice(-over);
      list = list.filter((c) => !burned.includes(c));
    }
    const after = new Set(list);
    const removed = t.cardsNow.filter((c) => !after.has(c));
    const added = list.filter((c) => !before.has(c));
    t.cardsNow = [...list];
    this.emitCards(t, removed, 2);
    this.emitCards(t, added, 1);
    this.emitCards(t, burned, 9);
    if (added.length) {
      t.lastCardsGot = added;
      this.fire('getCard', [t]);
    }
  }

  // ---------------------------------------------------------------------------------------------- scripts
  private withCtx<T>(patch: Partial<Ctx>, f: () => T): T {
    const saved = this.ctx;
    this.ctx = { ...saved, ...patch };
    try {
      return f();
    } finally {
      this.ctx = saved;
    }
  }

  /** Run all Cfg_SkillEffect rows of an effect id in one shared scope. */
  runEffect(effectId: number, patch: Partial<Ctx> = {}, vars: Record<string, Value> = {}): Scope | null {
    if (!effectId) return null;
    const rows = effectRows(effectId);
    if (!rows.length) return null;
    if (this.depth > 40) throw new ScriptAbort(`effect nesting too deep at ${effectId}`);
    const scope = new Scope(this.builtins);
    for (const [k, v] of Object.entries(vars)) scope.set(k, v);
    this.depth++;
    try {
      this.withCtx(patch, () => {
        for (const r of rows) {
          this.ctx.effRow = r.id;
          try {
            exec(r.para2, scope);
            exec(r.para1, scope);
            exec(r.para3, scope);
          } catch (e) {
            if (e instanceof ScriptAbort) throw e;
            log.warn(`battle ${this.battleId}: effect row ${r.id}: ${(e as Error).message}`);
          }
          if (this.over) break;
        }
      });
    } finally {
      this.depth--;
    }
    return scope;
  }

  /** Evaluate a standalone script (AI weight/target) for a card. */
  evalFor(src: string, card: BCard): Value {
    const scope = new Scope(this.builtins);
    return this.withCtx({ atkTeam: card.team, atkCell: card.ownerCell, nowSkill: card, nowState: null, effRow: 0 }, () => {
      try {
        exec(src, scope);
      } catch (e) {
        log.warn(`battle ${this.battleId}: AI script for ${card.skillId}: ${(e as Error).message}`);
      }
      return scope.get('result');
    });
  }

  // ---------------------------------------------------------------------------------------------- states & triggers
  addState(owner: Obj, cfgId: number, stacks: number, entries: StateEntry[] = []): BState | null {
    const cfg = table('Cfg_SkillState_Json')[cfgId];
    if (!cfg || isState(owner)) return null;
    if (isCell(owner) && !live(owner) && cfgId !== 9 && cfgId !== 4) {
      // dead heroes only keep system states
    }
    const limit = num(cfg.stack_limit);
    const existing = owner.states.find((s) => s.cfgId === cfgId);
    const installer = this.ctx.atkCell?.cellid ?? this.ctx.atkTeam.teamid;
    // A replacing state (stack_effet 3) whose values are all 0 is no state: Fire carries the damage the hit dealt
    // (addState(t, 15, 1, LEX, last(damage))), and a fully shielded hit must neither leave "Fire 0" behind nor touch the Fire the
    // target already has (it used to clear it).
    if (num(cfg.stack_effet) === 3 && entries.length && entries.every((e) => e.value <= 0)) return existing ?? null;
    // stack_effet 3 (Burn, Shield, Delayed Energy, Counters, ... 35 states) ADDS the new values to the existing state: Burn
    // stacks, and the shield scripts (903) cap what they add by "limit - current shield", i.e. they expect the sum.
    if (existing && num(cfg.stack_effet) === 3 && entries.length) {
      for (const e of entries) {
        const old = existing.seq.find((x) => x.key === e.key && x.perStack === e.perStack);
        if (old) old.value += e.value;
        else existing.seq.push(e);
      }
      existing.nowDuration = Math.max(existing.nowDuration, num(cfg.duration));
      const shield = entries.find((e) => e.key === 'LE18');
      if (shield) (this.ctx.atkCell?.stats ?? this.ctx.atkTeam.itemStats).obs += Math.max(0, shield.value);
      this.emitState(3, existing);
      return existing;
    }
    if (existing && num(cfg.stack_effet) !== 3) {
      const before = existing.nowStack;
      existing.nowStack = limit > 0 ? Math.min(limit, existing.nowStack + stacks) : existing.nowStack + stacks;
      if (existing.nowStack <= 0 && before > 0) { // stacks taken away down to none: the state ends
        this.setStates(owner, owner.states.filter((x) => x !== existing));
        return null;
      }
      existing.nowDuration = Math.max(existing.nowDuration, num(cfg.duration));
      for (const e of entries) {
        const old = existing.seq.find((x) => x.key === e.key && !x.perStack);
        if (old) old.value = e.value;
        else existing.seq.push(e);
      }
      if (existing.nowStack !== before || entries.length) this.emitState(3, existing);
      return existing;
    }
    if (existing) owner.states = owner.states.filter((s) => s !== existing);
    const st = new BState(this.uid('s'), cfgId, cfg, owner, installer, limit > 0 ? Math.min(limit, stacks) : stacks, num(cfg.duration));
    st.seq.push(...entries);
    const shield = entries.find((e) => e.key === 'LE18');
    if (shield) (this.ctx.atkCell?.stats ?? this.ctx.atkTeam.itemStats).obs += Math.max(0, shield.value);
    st.temps.set('trigLeft', num(cfg.trig_times));
    owner.states = [...owner.states, st].sort((a, b) => num(a.cfg.priority) - num(b.cfg.priority));
    // dur_effect registers the state's lasting modifiers (lastingEffect(...)) when it is installed.
    if (num(cfg.dur_effect)) this.runEffect(num(cfg.dur_effect), { nowState: st, atkTeam: this.teamOf(owner), atkCell: isCell(owner) ? owner : this.ctx.atkCell });
    if (existing) this.emitState(2, existing);
    this.emitState(1, st);
    return st;
  }

  /** Fire a trigger on the states of the given objects (and, for teams, their cells and hand cards when deep). */
  /** `by` (skill-use triggers): the hero whose card is being played. A state worn by a hero (gear, buffs) reacts only to that
   *  hero's own cards (Reflux Glove: energy when *its* hero uses an EX); team and card states react to every card. */
  fire(trigger: string, objs: Obj[], opts: { deep?: boolean; skillType?: number; by?: BCell | null } = {}) {
    const found: BState[] = [];
    for (const o of objs) {
      if (isState(o)) continue;
      found.push(...o.states);
      if (opts.deep && isTeam(o)) {
        for (const c of o.cells) found.push(...c.states);
        for (const c of o.cardsNow) found.push(...c.states);
      }
    }
    found.sort((a, b) => num(a.cfg.priority) - num(b.cfg.priority));
    for (const st of found) {
      if (this.over) return;
      if (st.disable) continue;
      const owner = st.owner;
      if (!isState(owner) && !owner.states.includes(st)) continue; // removed meanwhile
      if ('by' in opts && isCell(owner) && owner !== opts.by) continue;
      const trig = String(st.cfg.trigger ?? '');
      const match = trig.split(';').some((t) => {
        const [name, param = '0'] = t.split(':');
        if (name !== trigger) return false;
        if (opts.skillType !== undefined && param !== '0') return param.split('_').map(Number).includes(opts.skillType);
        return true;
      });
      if (!match) continue;
      const eff = num(st.cfg.trig_effect);
      if (!eff) continue;
      const team = this.teamOf(st);
      this.emit('TriggerStartFragment', { trigger });
      this.runEffect(eff, { nowState: st, atkTeam: team, atkCell: isCell(owner) ? owner : this.ctx.atkCell });
      this.emit('TriggerEndFragment', { trigger });
    }
  }

  // ---------------------------------------------------------------------------------------------- damage / heal
  private stageSet(flags: string): number[] {
    const f = flags.trim();
    if (!f || f === 'all') return [0, 1, 2, 3, 4, 5, 6, 7, 8];
    return [...f].map((ch) => ch.charCodeAt(0) - 65).filter((n) => n >= 0 && n <= 8);
  }
  /**
   * damageCal(kind, target, value, atkFlags, stageFlags). Modifier stages n (letters A..I = suffix _0.._8) of LE5_n (damage
   * dealt, attacker), LE7_n (damage taken, target) and, for attack cards, LE34_n (attack card damage) multiply the value.
   * Then the target's "shield" and "immune" triggers adjust the mid damage (scripts 1030/1031), HP drops, and
   * getDamage / dealDamage / getDeadlyHurt / die fire. Returns [damage].
   */
  damage(kind: number, target: BCell, value: number, atkFlags: string, stageFlags: string): number[] {
    if (!isCell(target) || !live(target)) return [0];
    const atk = this.ctx.atkCell;
    let v = value;
    const stages = this.stageSet(stageFlags);
    if (atk && atkFlags.includes('A')) {
      let m = 1;
      for (const n of stages) m *= Math.max(0, 1 + this.stateSum(atk, `LE5_${n}`));
      if (num(this.ctx.nowSkill?.cfg.skill_type) === SKILLTYPE_ATTACK)
        for (const n of stages) m *= Math.max(0, 1 + this.stateSum(atk, `LE34_${n}`));
      v *= m;
    }
    let m2 = 1;
    for (const n of stages) m2 *= Math.max(0, 1 + this.stateSum(target, `LE7_${n}`));
    v = Math.max(0, Math.ceil(v * m2));
    // Frost (state 11, LE113): "the next Frost damage taken is doubled". A Frost hit is one from a card with the Frost keyword
    // (150007); the doubling is used up (LE113 leaves the state, the client's FxRmLE113), the attack-card lock (LE23) stays.
    if (v > 0 && this.stateSum(target, 'LE113') > 0 && seq(this.ctx.nowSkill?.cfg.keyWords).map(num).includes(KEYWORD_FROST)) {
      v *= 2;
      for (const st of target.states) {
        if (!st.seq.some((e) => e.key === 'LE113')) continue;
        st.seq = st.seq.filter((e) => e.key !== 'LE113');
        this.emitState(3, st);
      }
    }
    this.midDamage = v;
    // Block ("blocks the next direct damage", script 1031 on the "immune" trigger) and Shield take every damageCal hit: area
    // cards (Lightning Scroll, Multi-Shot) use kind 1, which once skipped both, so AoE ignored Block and Shield.
    void kind;
    this.fire('immune', [target]);
    if (this.midDamage > 0) this.fire('shield', [target]);
    const dmg = Math.max(0, Math.ceil(this.midDamage));
    if (atk) {
      atk.lastDamage = dmg;
      if (atk.team !== target.team) atk.stats.dam += dmg;
    } else if (this.ctx.atkTeam !== this.teamOf(target)) this.ctx.atkTeam.itemStats.dam += dmg;
    const before = target.hpNow;
    target.hpNow = Math.max(this.floorHp(target), target.hpNow - dmg);
    target.hurt += dmg;
    this.emitAttr(1, target, target.hpNow, -dmg);
    this.hitEnergy(target, before - target.hpNow);
    if (dmg > 0) {
      this.fire('getDamage', [target]);
      if (atk) this.fire('dealDamage', [atk]);
    }
    if (before > 0 && target.hpNow <= 0) this.onDeadly(target);
    return [dmg];
  }
  /** Lowest HP a hit can leave: 1 for the protected team (tutorial levels can only be won: opts.protect), else 0. */
  private floorHp(c: BCell): number {
    return this.opts.protect && c.team.teamid === this.opts.protect ? 1 : 0;
  }
  private onDeadly(c: BCell) {
    if (this.floorHp(c)) { // any other way to 0 HP (scripts setting hp): back to 1
      c.hpNow = 1;
      this.emitAttr(1, c, 1, 1);
      return;
    }
    this.fire('getDeadlyHurt', [c]);
    if (c.hpNow > 0) return; // saved (revive/immortal)
    this.fire('die', [c]);
    if (c.hpNow > 0) return;
    // dead_clear states go away with the hero
    const keep = c.states.filter((s) => !num(s.cfg.dead_clear));
    this.setStates(c, keep);
    // a fallen hero's energy is gone: tell the client too (it kept showing the old energy, which then seemed to come back with a revive)
    if (c.anger) this.emitAttr(3, c, 0, -c.anger);
    c.anger = 0;
    this.dropDeadCards(c);
    this.checkEnd();
  }
  heal(kind: number, target: BCell, value: number, flags = 'all'): number[] {
    if (!isCell(target)) return [0];
    if (!live(target) && kind !== 2) return [0];
    const atk = this.ctx.atkCell;
    let v = value;
    const stages = this.stageSet(flags);
    if (atk) for (const n of stages) v *= Math.max(0, 1 + this.stateSum(atk, `LE9_${n}`));
    for (const n of stages) v *= Math.max(0, 1 + this.stateSum(target, `LE11_${n}`));
    const max = this.hpMax(target);
    const amount = Math.max(0, Math.min(max - target.hpNow, Math.ceil(v)));
    target.hpNow += amount;
    (atk?.stats ?? this.ctx.atkTeam.itemStats).heal += amount;
    this.emitAttr(1, target, target.hpNow, amount);
    return [amount];
  }
  /** A fallen hero's cards leave the library. The hand is the scripts' job (effect 1010002 turns them into Tears, skill 1000)
   *  and so is revive (1044004 shuffles a full set back in); no script empties the library, but revive refilling it and the
   *  deck rebuild (1001) only using live heroes show the original server did. */
  private dropDeadCards(c: BCell) {
    const t = c.team;
    const n = t.cardsLib.length;
    t.cardsLib = t.cardsLib.filter((k) => k.ownerCell !== c);
    if (t.cardsLib.length !== n) this.emitLib(t);
  }
  revive(c: BCell) {
    if (!isCell(c) || live(c)) return;
    c.hpNow = 1;
    this.emitAttr(1, c, c.hpNow, 1);
    this.fire('revive', [c]);
  }
  /** Energy for taking damage ("the harder you're hit, the more Energy you get", loading tip 17): 1 Energy per 2% of max HP
   *  lost (players' account of the original). Not in any 2.1 script: the original server did it natively. Fractions carry over
   *  between hits, so small hits add up. */
  private hitEnergyRest = new Map<BCell, number>();
  hitEnergy(c: BCell, hpLost: number) {
    const max = this.hpMax(c);
    if (hpLost <= 0 || max <= 0 || c.hpNow <= 0) return;
    const total = (this.hitEnergyRest.get(c) ?? 0) + (hpLost * 50) / max;
    const gain = Math.floor(total + 1e-9);
    this.hitEnergyRest.set(c, total - gain);
    if (gain > 0) this.addAnger(c, gain);
  }

  addAnger(c: BCell, d: number) {
    if (!isCell(c) || !live(c)) return;
    if (d > 0 && this.stateSum(c, 'LE15') > 0) return; // Hollow: can't gain energy
    const v = Math.max(0, Math.min(c.angerMax, c.anger + d));
    const delta = v - c.anger;
    c.anger = v;
    this.emitAttr(3, c, v, delta);
  }

  // ---------------------------------------------------------------------------------------------- cards
  createCard(owner: Value, skillId: number): BCard {
    const cell = isCell(owner) ? owner : null;
    const team = isCell(owner) ? owner.team : isTeam(owner) ? owner : this.ctx.atkTeam;
    return new BCard(this.uid('skill'), skillId, team, cell); // uid must start with 'skill': the client types state owners by id (skill* = card, *_* = hero, else team)
  }
  /** The hero's card kit: the talent's `skill` list when a talent is in use (talents can swap cards), else Cfg_Hero.skills. */
  heroSkills(c: BCell): number[] {
    const fromTalent = c.talent ? String(table('Cfg_HeroTalent_Json')[c.talent]?.skill ?? '') : '';
    const list = fromTalent || String(table('Cfg_Hero_Json')[c.heroId]?.skills ?? '');
    return list.split(';').map(Number).filter(Boolean);
  }
  draw(t: BTeam, n: number) {
    const got: BCard[] = [];
    const burned: BCard[] = [];
    this.fire('beforeDrawing', [t]);
    for (let i = 0; i < n; i++) {
      if (!t.cardsLib.length) {
        this.fire('createCardsLib', [t]); // library resets when empty
        this.emitLib(t);
        if (!t.cardsLib.length) break;
      }
      const c = t.cardsLib.shift()!;
      if (t.cardsNow.length + got.length >= this.handLimit(t)) burned.push(c);
      else got.push(c);
    }
    this.emitLib(t);
    if (got.length) this.setHand(t, [...t.cardsNow, ...got]);
    // Hand full: the card burns (CardGroupEvent ty 9 CardOverflow). Earlier NREs here came from item ids that are not card ids
    // (fixed in battle.ts itemSkills), so only known cards are shown.
    const shown = burned.filter((c) => table('Cfg_SkillDefine_Json')[c.skillId]);
    if (shown.length) this.emitCards(t, shown, 9);
    this.fire('afterDrawing', [t]);
  }

  // ---------------------------------------------------------------------------------------------- flow
  /** Battle start: system states (1029), deck (createCardsLib), second-player coin (sequenceLast). */
  start() {
    for (const t of this.teams) this.runEffect(1029, { atkTeam: t, atkCell: null });
    for (const t of this.teams) {
      t.manaNow = this.manaMax(t);
      this.withCtx({ atkTeam: t, atkCell: null }, () => this.fire('createCardsLib', [t]));
      this.emitLib(t);
    }
    // The second player's coin (state 21 sequenceLast) is handed out after the mulligan (giveCoin, from the startFight action):
    // a NewCard for a team before StartFightEvent stalls the client's card queue.
  }

  /** A pending "choose a card" (selectCard) for a human team. */
  pendingChoice: { team: BTeam; num: number; ctx: Ctx; after: number } | null = null;

  requestChoice(ty: number, n: number) {
    const t = this.ctx.atkTeam;
    const after = num(this.ctx.nowSkill?.cfg.afterChooseEffect);
    const offer = t.selectLib1.filter((c) => table('Cfg_SkillDefine_Json')[c.skillId]);
    if (!offer.length) return;
    const pending = { team: t, num: Math.min(n, offer.length), ctx: { ...this.ctx }, after };
    if (t.isNPC) {
      this.pendingChoice = pending;
      this.choose(t, []); // AI: random pick
      return;
    }
    this.pendingChoice = pending;
    this.emit('ShowChooseCardEvent', { teamid: t.teamid, ty, num: pending.num, cards: offer.map((c) => this.bCard(c, 0)) });
  }

  /** ChooseCardEvent (or a timeout/AI with no uids = random pick). */
  choose(t: BTeam, uids: string[]) {
    const p = this.pendingChoice;
    if (!p || p.team !== t) return;
    this.pendingChoice = null;
    let picked = t.selectLib1.filter((c) => uids.includes(c.uid)).slice(0, p.num);
    if (picked.length < p.num) {
      const rest = t.selectLib1.filter((c) => !picked.includes(c));
      for (let i = rest.length - 1; i > 0; i--) {
        const j = Math.floor(this.random() * (i + 1));
        [rest[i], rest[j]] = [rest[j], rest[i]];
      }
      picked = [...picked, ...rest.slice(0, p.num - picked.length)];
    }
    t.selectLib2 = picked;
    if (p.after) this.withCtx(p.ctx, () => this.runEffect(p.after));
    this.checkEnd();
  }

  /** Mulligan exchanges to announce after StartFightEvent. */
  initSwaps: { team: BTeam; removed: BCard[]; added: BCard[] }[] = [];

  emitInitSwaps() {
    for (const sw of this.initSwaps) {
      this.emitCards(sw.team, sw.removed, 2);
      this.emitCards(sw.team, sw.added, 1);
    }
    this.initSwaps = [];
  }

  /** Teams whose next turn does not draw (their first hand came from the mulligan). */
  skipDraw = new Set<BTeam>();

  /** Mulligan: take the opening hand off the library (shown in the exchange dialog, BTeam.initskills). */
  dealInit(t: BTeam, n: number): BCard[] {
    const cards = t.cardsLib.splice(0, n);
    return cards;
  }

  /** Mulligan result: discarded cards go back into the library (shuffled), replacements are drawn; the hand is set without
   *  NewCard events (the client gets the final hand as CardGroupEvent ty 5 InitCardFinish). */
  finishInit(t: BTeam, init: BCard[], discardUids: string[]): BCard[] {
    const keep = init.filter((c) => !discardUids.includes(c.uid));
    const back = init.filter((c) => discardUids.includes(c.uid));
    const repl = t.cardsLib.splice(0, back.length);
    t.cardsLib.push(...back);
    for (let i = t.cardsLib.length - 1; i > 0; i--) {
      const j = Math.floor(this.random() * (i + 1));
      [t.cardsLib[i], t.cardsLib[j]] = [t.cardsLib[j], t.cardsLib[i]];
    }
    t.cardsNow = [...keep, ...repl];
    this.skipDraw.add(t);
    // The exchange as card events (the client does not apply StartFightEvent's final hand to the offered cards):
    // RemoveCard for the discarded ones, NewCard for their replacements. battle.ts sends them right after StartFightEvent.
    this.initSwaps.push({ team: t, removed: back, added: repl });
    return t.cardsNow;
  }

  /** Leah's Coin (state 21 sequenceLast) for the second player: handed out right after the mulligan, with the opening hands
   *  (before the first TurnEvent; the mulligan swaps' NewCards go out at the same point). It used to come at the start of the
   *  second player's first turn, where a hand filled by the opponent's first turn (Pirate Queen) burned it. */
  giveCoin() {
    const t = this.teams[1];
    if (!t || t.temps.get('coinGiven')) return;
    t.temps.set('coinGiven', 1);
    this.withCtx({ atkTeam: t, atkCell: null, nowSkill: null }, () => this.fire('sequenceLast', [t]));
  }

  startTurn(t: BTeam) {
    this.turnTeam = t;
    t.usedCards.push([]);
    this.withCtx({ atkTeam: t, atkCell: null, nowSkill: null }, () => {
      this.emit('NormalStartFragment', {});
      // "Delay: ... at the start of your next turn" states (Seventh Chant 103551, Delayed Energy 53, Delayed Draw 104451, ... 15 in
      // all) last 1 turn and expire at turn start (durationPoint 1): their turnStart trigger must run before the duration tick
      // (script 1037) removes them, or they never pay out.
      this.fire('turnStart', [t], { deep: true });
      this.fire('turnStartStateDuration', [t]);
      t.manaNow = this.manaMax(t);
      this.emitMp(t);
      if (this.skipDraw.has(t)) this.skipDraw.delete(t);
      else this.draw(t, t.drawPerTurn ?? (num(globalStr('drawCardNumPerTurn')) || 5));
      this.emit('NormalEndFragment', {});
    });
    const roundTime = this.opts.roundTime ?? (num(globalStr('pvpRoundTimeLimit')) || 45);
    this.emit('TurnEvent', { teamid: t.teamid, mp: t.manaNow, cardnum: t.cardsLib.length, roundtime: roundTime }); // cardnum = library size (client Team.CardNum, the deck counter)
  }

  endTurn(t: BTeam) {
    if (this.turnTeam !== t || this.over) return;
    if (this.pendingChoice?.team === t) this.choose(t, []);
    this.withCtx({ atkTeam: t, atkCell: null, nowSkill: null }, () => {
      this.emit('NormalStartFragment', {});
      this.fire('beforeTurnEnd', [t], { deep: true });
      this.fire('turnEnd', [t], { deep: true });
      this.fire('turnEndStateDuration', [t]);
      this.emit('NormalEndFragment', {});
    });
    this.emit('EndRoundEvent', { teamid: t.teamid });
    if (this.over) return;
    const next = this.other(t);
    if (next === this.teams[0]) this.roundIdx++;
    if (this.roundIdx >= ROUND_CAP) {
      this.over = NO_WINNER;
      return;
    }
    this.startTurn(next);
  }

  /**
   * Whether the owner may use this card now: dead heroes can't act; LE23 (Stun/Frost) blocks attack cards, LE24 (Stun) skill
   * cards, LE25 (Stun) EX skills. Returns a FightErrorCode or 0.
   */
  canUse(card: BCard, isEx: boolean): number {
    const cell = card.ownerCell;
    if (!cell) return 0;
    if (cell.hpNow <= 0) return 7;
    const st = num(card.cfg.skill_type);
    if (isEx) return this.stateSum(cell, 'LE25') > 0 ? 8 : 0;
    if (st === SKILLTYPE_ATTACK && this.stateSum(cell, 'LE23') > 0) return 8;
    if ((st === 2 || st === 4) && this.stateSum(cell, 'LE24') > 0) return 8;
    return 0;
  }

  /** Validate and play a card. Returns a rejection reason (logged; the client always gets ErrEvent ty 6, see battle.ts) or 0. */
  useCard(t: BTeam, cardUid: string, targetCellId: string): number {
    if (this.over) return 1;
    if (this.turnTeam !== t) return 2;
    if (this.pendingChoice) return 6;
    let card = t.cardsNow.find((c) => c.uid === cardUid);
    let isEx = false;
    if (!card) {
      card = t.bigskills.find((c) => c.uid === cardUid);
      isEx = !!card;
    }
    if (!card) return 3;
    const cost = isEx ? 0 : this.cardMp(card);
    if (cost > t.manaNow) return 4;
    if (isEx && (!card.ownerCell || card.ownerCell.anger < card.ownerCell.angerMax)) return 5;
    const blocked = this.canUse(card, isEx);
    if (blocked) return blocked;
    const target = this.teams.flatMap((x) => x.cells).find((c) => c.cellid === targetCellId) ?? null;
    const st = num(card.cfg.skill_type);
    this.withCtx({ atkTeam: t, atkCell: card.ownerCell, nowSkill: card, skillTarget: target, nowState: null, effRow: 0 }, () => {
      if (cost) {
        t.manaNow -= cost;
        t.manaSpent += cost;
        this.emitMp(t);
      }
      if (isEx) {
        const cell = card!.ownerCell!;
        cell.anger = 0;
        this.emitAttr(3, cell, 0, -cell.angerMax);
      } else this.setHand(t, t.cardsNow.filter((c) => c !== card));
      this.fire('trigUseSkillType', [t], { deep: true, skillType: st, by: card!.ownerCell });
      this.emit('NormalStartFragment', {});
      this.emit('SkillStartFragment', { skcfgid: card!.skillId, skuid: card!.uid, atkcell: card!.ownerCell?.cellid ?? '' });
      this.runEffect(num(card!.cfg.inst_effect), { effRow: 0 }, { target: target ?? undefined });
      this.emit('SkillEndFragment', { skcfgid: card!.skillId, skuid: card!.uid, atkcell: card!.ownerCell?.cellid ?? '' });
      this.emit('NormalEndFragment', {});
      t.usedCards[t.usedCards.length - 1].push(card!);
      if (!this.over) this.fire('trigAfterSkillType', [t], { deep: true, skillType: st, by: card!.ownerCell });
    });
    this.checkEnd();
    return 0;
  }

  checkEnd() {
    if (this.over) return;
    for (const t of this.teams) {
      if (t.cells.every((c) => !live(c))) {
        this.over = this.other(t); // no BattleResultEvent: the client's queue rejects it; 1444 ends the battle
        return;
      }
    }
  }

  // ---------------------------------------------------------------------------------------------- AI
  /** One AI decision: the playable card with the highest AIWeight (>0) and its AITarget, or null = end turn. */
  aiPick(t: BTeam): { card: BCard; target: BCell | null } | null {
    let best: { card: BCard; target: BCell | null; w: number } | null = null;
    const candidates = [...t.cardsNow, ...t.bigskills.filter((c) => c.ownerCell && live(c.ownerCell) && c.ownerCell.anger >= c.ownerCell.angerMax)];
    for (const card of candidates) {
      if (card.ownerCell && !live(card.ownerCell)) continue;
      const isEx = t.bigskills.includes(card);
      if (!isEx && this.cardMp(card) > t.manaNow) continue;
      if (this.canUse(card, isEx)) continue;
      const w = num(this.evalFor(String(card.cfg.AIWeight ?? ''), card) ?? 0);
      if (w <= 0) continue;
      if (!best || w > best.w) {
        const tv = this.evalFor(String(card.cfg.AITarget ?? ''), card);
        const target = isCell(tv) ? tv : Array.isArray(tv) && isCell(tv[0]) ? tv[0] : null;
        best = { card, target, w };
      }
    }
    return best;
  }

  // ---------------------------------------------------------------------------------------------- builtins
  private makeBuiltins(): Record<string, Builtin> {
    const E = this;
    const cmp = (a: Value, op: string, b: Value) => {
      const o = symName(op);
      if (o === 'EQ') return a === b || (typeof a !== 'object' && num(a) === num(b) && !(isSym(a) || isSym(b)));
      if (o === 'NE' || o === 'NEQ') return !(a === b || num(a) === num(b));
      if (o === 'GT') return num(a) > num(b);
      if (o === 'GTE' || o === 'GE') return num(a) >= num(b);
      if (o === 'LT') return num(a) < num(b);
      if (o === 'LTE' || o === 'LE') return num(a) <= num(b);
      return false;
    };
    const getAttr = (o: Value, attr: string): Value => {
      if (isCell(o)) return cellAttr(o, attr);
      if (isTeam(o)) return teamAttr(o, attr);
      if (isCard(o)) return cardAttr(o, attr);
      if (isState(o)) return stateAttr(o, attr);
      return 0;
    };
    const cellAttr = (c: BCell, a: string): Value => {
      switch (a) {
        case 'states':
          return [...c.states];
        case 'hpNow':
          return c.hpNow;
        case 'hpMax':
        case 'hpmax':
          return E.hpMax(c);
        case 'atkNow':
          return E.atkNow(c);
        case 'anger':
          return c.anger;
        case 'heroId':
          return c.heroId;
        case 'lastDamage':
          return c.lastDamage;
        case 'hurt':
          return c.hurt;
        case 'cellUid':
          return c.cellid;
        case 'talent':
          return c.talent;
        case 'talenteffect':
          return num(table('Cfg_HeroTalent_Json')[c.talent]?.effectId ?? 0);
        case 'usedItems':
          return [...c.usedItems];
        case 'initItems':
          return [...c.initItems];
        case 'roleSkills': // the hero's kit as cards: the scripts filter it by skillType and read ownerCell/skillId
          return E.heroSkills(c).map((id) => E.createCard(c, id));
        case 'skin':
          return c.skin;
        case 'pos':
          return c.pos;
        case 'selectable':
          return live(c) ? 1 : 0;
        case 'r':
          return c.pos;
        default:
          return c.temps.get(a) ?? 0;
      }
    };
    const teamAttr = (t: BTeam, a: string): Value => {
      switch (a) {
        case 'cardsNow':
          return [...t.cardsNow];
        case 'cardsLib':
          return [...t.cardsLib];
        case 'manaNow':
          return t.manaNow;
        case 'manaMax':
          return E.manaMax(t);
        case 'states':
          return [...t.states];
        case 'cells':
          return [...t.cells];
        case 'usedCards':
          return t.usedCards.map((x) => [...x]);
        case 'playerLv':
          return 1;
        case 'isNPC':
          return t.isNPC;
        case 'lastCardsGot':
          return [...t.lastCardsGot];
        case 'initItems':
          return [...t.initItems];
        case 'usedItems':
          return [...t.usedItems];
        case 'createCount':
          return t.createCount;
        case 'selectLib1':
          return [...t.selectLib1];
        case 'selectLib2':
          return [...t.selectLib2];
        case 'triggerevent':
          return t.triggerevent;
        default:
          return t.temps.get(a) ?? 0;
      }
    };
    const cardAttr = (c: BCard, a: string): Value => {
      switch (a) {
        case 'ownerCell':
          return c.ownerCell ?? c.team;
        case 'owner': // Cfg_SkillDefine.owner: the hero the skill belongs to (compared with heroId; effect 3233102)
          return num(c.cfg.owner);
        case 'skillId':
          return c.skillId;
        case 'cardMP':
          return E.cardMp(c);
        case 'cardCfgMp':
          return num(c.cfg.mp);
        case 'states':
          return [...c.states];
        case 'skillType':
          return num(c.cfg.skill_type);
        default:
          return c.temps.get(a) ?? 0;
      }
    };
    const stateAttr = (s: BState, a: string): Value => {
      switch (a) {
        case 'seqValue':
          return s.seq.map((e) => (e.perStack ? e.value * s.nowStack : e.value));
        case 'seqType':
          return s.seq.map((e) => e.key);
        case 'disable':
          return s.disable;
        case 'nowStack':
          return s.nowStack;
        case 'nowDuration':
          return s.nowDuration;
        case 'stateId':
          return s.cfgId;
        case 'mark':
        case 'positive':
        case 'remove':
        case 'durationPoint':
          return num(s.cfg[a]);
        default:
          return s.temps.get(a) ?? 0;
      }
    };
    const setAttr = (o: Value, a: string, v: Value) => {
      if (isCell(o)) {
        switch (a) {
          case 'states':
            return E.setStates(o, seq(v).filter(isState));
          case 'hpNow': {
            const before = o.hpNow;
            o.hpNow = Math.max(0, Math.min(E.hpMax(o), Math.round(num(v))));
            if (o.hpNow !== before) E.emitAttr(1, o, o.hpNow, o.hpNow - before);
            if (before > 0 && o.hpNow <= 0) E.onDeadly(o);
            return;
          }
          case 'usedItems':
            o.usedItems = seq(v).map(num);
            return;
          case 'initItems':
            o.initItems = seq(v).map(num);
            return;
          case 'hurt':
            o.hurt = num(v);
            return;
          default:
            o.temps.set(a, v);
            return;
        }
      }
      if (isTeam(o)) {
        switch (a) {
          case 'cardsNow':
            return E.setHand(o, seq(v).filter(isCard));
          case 'cardsLib':
            o.cardsLib = seq(v).filter(isCard);
            return;
          case 'states':
            return E.setStates(o, seq(v).filter(isState));
          case 'selectLib1':
            o.selectLib1 = seq(v).filter(isCard);
            return;
          case 'selectLib2':
            o.selectLib2 = seq(v).filter(isCard);
            return;
          case 'createCount':
            o.createCount = num(v);
            return;
          case 'usedItems':
            o.usedItems = seq(v).map(num);
            return;
          default:
            o.temps.set(a, v);
            return;
        }
      }
      if (isCard(o)) {
        if (a === 'states') {
          o.states = seq(v).filter(isState);
          return;
        }
        o.temps.set(a, v);
        return;
      }
      if (isState(o)) {
        switch (a) {
          case 'disable':
            o.disable = num(v);
            break;
          case 'nowDuration':
            o.nowDuration = num(v);
            break;
          case 'nowStack': {
            const before = o.nowStack;
            o.nowStack = num(v);
            if (o.nowStack <= 0 && before > 0 && !isState(o.owner)) { // no stacks left: the state ends
              E.setStates(o.owner, E.statesOf(o.owner).filter((x) => x !== o));
              return;
            }
            break;
          }
          case 'seqValue': {
            const vals = seq(v).map(num);
            o.seq = vals.map((x, i) => ({ key: o.seq[i]?.key ?? `V${i}`, value: x, perStack: false }));
            break;
          }
          default:
            o.temps.set(a, v);
            return;
        }
        E.emitState(3, o);
      }
    };
    const filter = (list: Value, attr: Value, op: Value, val: Value, not = false) =>
      seq(list).filter((x) => cmp(getAttr(x, symName(attr)), symName(op), isSym(val) ? val : val) !== not);
    const sortBy = (list: Value, attr: Value, dir: Value) => {
      const a = symName(attr);
      const d = symName(dir) === 'DESC' ? -1 : 1;
      return [...seq(list)].map((x, i) => ({ x, i, k: num(getAttr(x, a)) })).sort((p, q) => (p.k - q.k) * d || p.i - q.i).map((p) => p.x);
    };
    const cellsOf = (t: BTeam, liveOnly: boolean) => [...t.cells].sort((a, b) => a.pos - b.pos).filter((c) => !liveOnly || live(c));
    const entriesFrom = (args: Value[], from: number): StateEntry[] => {
      const out: StateEntry[] = [];
      for (let i = from; i + 1 < args.length; i += 2) out.push({ key: symName(args[i]), value: num(args[i + 1]), perStack: false });
      return out;
    };

    return {
      // --- context
      theAtkTeam: () => E.ctx.atkTeam,
      theDefTeam: () => E.other(E.ctx.atkTeam),
      theAtkCell: () => E.ctx.atkCell ?? E.ctx.atkTeam,
      theDefCell: () => E.ctx.skillTarget,
      liveAtkCells: () => cellsOf(E.ctx.atkTeam, true),
      liveDefCells: () => cellsOf(E.other(E.ctx.atkTeam), true),
      allAtkCells: () => cellsOf(E.ctx.atkTeam, false),
      allDefCells: () => cellsOf(E.other(E.ctx.atkTeam), false),
      getNowSkill: () => E.ctx.nowSkill,
      getNowState: () => E.ctx.nowState,
      skillTarget: () => E.ctx.skillTarget ?? cellsOf(E.other(E.ctx.atkTeam), true)[0],
      stateOwner: ([s]) => (isState(s) ? s.owner : undefined),
      classOf: ([o]) => (isTeam(o) ? 1 : isCell(o) ? 2 : isCard(o) ? 3 : isState(o) ? 4 : 0),
      getBattleAttr: ([a]) => {
        switch (symName(a)) {
          case 'roundIdx':
            return E.roundIdx;
          case 'levelId':
            return E.opts.levelId ?? 0;
          case 'btlModel':
            return E.opts.btlModel ?? 'Normal';
          case 'isGuide':
            return false;
          case 'sequence':
            return E.teams.indexOf(E.ctx.atkTeam);
          case 'seqIndex':
            return E.teams.indexOf(E.ctx.atkTeam);
          default:
            return 0;
        }
      },
      getGlobalConfig: ([k]) => num(globalStr(symName(k))),
      getConfigValue: ([t, id, f]) => num(table(symName(t))[num(id)]?.[symName(f)]),
      // --- attributes
      getCellAttr: ([o, a]) => (isCell(o) ? cellAttr(o, symName(a)) : getAttr(o, symName(a))),
      getTeamAttr: ([o, a]) => (isTeam(o) ? teamAttr(o, symName(a)) : getAttr(o, symName(a))),
      getCardAttr: ([o, a]) => (isCard(o) ? cardAttr(o, symName(a)) : 0),
      getStateAttr: ([o, a]) => (isState(o) ? stateAttr(o, symName(a)) : 0),
      getEquipAttr: ([c, a]) => {
        const card = isCard(c) ? c : undefined;
        const lv = card?.ownerCell?.equipLv ?? 1;
        return num(table('Cfg_EquipLvUp_Json')[(card?.skillId ?? 0) * 100 + num(lv)]?.[symName(a)] ?? 0);
      },
      setCellAttr: ([o, a, v]) => setAttr(o, symName(a), v),
      setTeamAttr: ([o, a, v]) => setAttr(o, symName(a), v),
      setCardAttr: ([o, a, v]) => setAttr(o, symName(a), v),
      setStateAttr: ([o, a, v]) => setAttr(o, symName(a), v),
      // --- states
      addState: (args) => {
        const [o, id, n] = args;
        if (!o || isSym(o) || isState(o)) return undefined;
        return E.addState(o as Obj, num(id), Math.max(1, num(n) || 1), entriesFrom(args, 3));
      },
      lastingEffect: ([s, key, v]) => {
        if (!isState(s)) return;
        const k = symName(key);
        const e = s.seq.find((x) => x.key === k && x.perStack);
        if (e) e.value = num(v);
        else s.seq.push({ key: k, value: num(v), perStack: true });
      },
      getStateSum: ([o, key]) => (o && !isSym(o) ? E.stateSum(o as Obj, symName(key)) : 0),
      getStateMulti: ([o, key]) => (o && !isSym(o) ? E.stateMulti(o as Obj, symName(key)) : 1),
      stateFilter: ([l, a, op, v]) => filter(l, a, op, v),
      stateFilterNot: ([l, a, op, v]) => filter(l, a, op, v, true),
      // --- cards
      createCard: ([o, id]) => E.createCard(o, num(id)),
      createCardsByCellAndSkillType: ([c, ty]) => {
        if (!isCell(c)) return [];
        return E.heroSkills(c).filter((id) => num(table('Cfg_SkillDefine_Json')[id]?.skill_type) === num(ty)).map((id) => E.createCard(c, id));
      },
      cardFilter: ([l, a, op, v]) => filter(l, a, op, v),
      cardFilterNot: ([l, a, op, v]) => filter(l, a, op, v, true),
      cardSort: ([l, a, d]) => sortBy(l, a, d),
      drawCard: ([t, n]) => (isTeam(t) ? E.draw(t, num(n)) : undefined),
      replaceCard: ([t, oldC, newC]) => {
        if (!isTeam(t) || !isCard(oldC) || !isCard(newC) || oldC === newC) return;
        const i = t.cardsNow.indexOf(oldC);
        if (i < 0) return;
        newC.uid = oldC.uid;
        t.cardsNow[i] = newC;
        E.emit('ReplaceCardEvent', { newcard: E.bCard(newC, 3), teamid: t.teamid });
      },
      useCard: ([t, c]) => {
        if (!isTeam(t) || !isCard(c)) return;
        E.withCtx({ atkTeam: t, atkCell: c.ownerCell, nowSkill: c }, () => E.runEffect(num(c.cfg.inst_effect)));
      },
      // selectCard(n, kind): offer the team's selectLib1; n picks go to selectLib2 and the skill's afterChooseEffect runs. Every
      // script calls (1,1) "look at 3, take 1" or (1,2) "Choose: A or B" -- all pick ONE (the arguments were read the other way
      // round, so Choose cards did both and Cosmic Summon gave 6 cards). The dialog keeps ty 1, the type the client is known to
      // show; what kind 2 changes in the client is not confirmed.
      selectCard: ([n]) => E.requestChoice(1, Math.max(1, num(n) || 1)),
      showCardsInLib: ([ty, t, cards]) => {
        if (isTeam(t)) E.emit('ShowCardInLibEvent', { ty: num(ty), teamid: t.teamid, cards: seq(cards).filter(isCard).map((c) => E.bCard(c, 8)) });
      },
      showCardDeath: ([t, cards]) => {
        if (isTeam(t)) E.emit('ShowCardDeadEvent', { teamid: t.teamid, cards: seq(cards).filter(isCard).map((c) => E.bCard(c, 6)) });
      },
      // replaceEXskill(cell, skillId): the cell's EX card becomes another skill (talent 110023003's skill 102331 copies an enemy
      // hero's EX). Same uid, so the client swaps it in place (ReplaceCardEvent -> PvpNCardController.AddCard2Cache).
      replaceEXskill: ([c, id]) => {
        const skill = num(id);
        if (!isCell(c) || !table('Cfg_SkillDefine_Json')[skill]) return;
        const t = c.team;
        const i = t.bigskills.findIndex((k) => k.ownerCell === c);
        const card = new BCard(i >= 0 ? t.bigskills[i].uid : `skillex${c.cellid.replace(/_/g, 'x')}`, skill, t, c);
        if (i >= 0) t.bigskills[i] = card;
        else t.bigskills.push(card);
        E.emit('ReplaceCardEvent', { newcard: E.bCard(card, 3), teamid: t.teamid });
      },
      // --- cells
      cellSort: ([l, a, d]) => sortBy(l, a, d),
      cellFilter: ([l, a, op, v]) => filter(l, a, op, v),
      taunt: ([l]) => {
        const cells = seq(l).filter(isCell);
        const t = cells.filter((c) => c.states.some((s) => !s.disable && num(s.cfg.mark) === 4));
        return t.length ? t : cells;
      },
      damageCal: ([k, t, v, af, df]) => (isCell(t) ? E.damage(num(k), t, num(v), symName(af), symName(df)) : [0]),
      healCal: ([k, t, v, f]) => (isCell(t) ? E.heal(num(k), t, num(v), f === undefined ? 'all' : symName(f)) : [0]),
      judgeHeal: ([t, v]) => (isCell(t) ? Math.max(0, Math.min(num(v), E.hpMax(t) - t.hpNow)) : 0),
      revive: ([c]) => (isCell(c) ? E.revive(c) : undefined),
      addCellAnger: ([c, d]) => (isCell(c) ? E.addAnger(c, num(d)) : undefined),
      changeCurAnger: ([c, d]) => (isCell(c) ? E.addAnger(c, num(d)) : undefined),
      changeCurMP: ([t, d]) => {
        if (!isTeam(t)) return;
        const lim = num(globalStr('manaNowLimit')) || 10;
        t.manaNow = Math.max(0, Math.min(lim, t.manaNow + Math.round(num(d))));
        E.emitMp(t);
      },
      getMidDamage: () => E.midDamage,
      setMidDamage: ([v]) => {
        E.midDamage = num(v);
      },
      // useEffect(id, cell): the shared effect runs FOR that cell. Its scripts read the cell as theAtkCell() / theAtkTeam() (single
      // Frost 5047: `target=theAtkCell();`, and Frostbite discards from theAtkTeam()'s hand the attack cards that cell owns), so the
      // cell becomes the context's atk cell and team. Passing only `target` put Frost on the attacker instead of the target.
      useEffect: ([id, target]) => {
        if (isCell(target)) E.runEffect(num(id), { atkCell: target, atkTeam: E.teamOf(target) }, { target });
        else E.runEffect(num(id), {}, target === undefined ? {} : { target });
      },
      // --- show
      showPkgId: () => E.pkgSeq++,
      showPkgStart: ([id]) => {
        E.emit('ShowPkgStartFragment', { uid: num(id), skeffcfgid: E.ctx.effRow, skillid: E.ctx.nowSkill?.uid ?? '' });
        E.openPkgs.push(E.ctx.effRow);
      },
      showPkgEnd: ([id]) => {
        E.openPkgs.pop();
        E.emit('ShowPkgEndFragment', { uid: num(id), skeffcfgid: E.ctx.effRow, skillid: E.ctx.nowSkill?.uid ?? '' });
      },
      showHitFx: ([t]) => {
        for (const c of seq(t).filter(isCell)) E.emitAttr(0, c, 0, 0); // net ty indexes SkillEffectPerform.netAttribTypeToLocalAttribEvent (6 entries): only 0-5 are valid
      },
      log: ([v]) => {
        log.game(`battle ${E.battleId} script log: ${isSym(v) ? v.sym : JSON.stringify(v, (_k, x) => (x instanceof BCell ? x.cellid : x instanceof BCard ? x.uid : x instanceof BState ? x.uid : x instanceof BTeam ? x.teamid : x))}`);
      },
      // --- sequences
      emptySeq: () => [],
      size: ([l]) => seq(l).length,
      head: ([l]) => seq(l)[0],
      last: ([l]) => {
        const s = seq(l);
        return s[s.length - 1];
      },
      take: ([l, n]) => seq(l).slice(0, Math.max(0, num(n))),
      takeRight: ([l, n]) => (num(n) > 0 ? seq(l).slice(-num(n)) : []),
      dropRight: ([l, n]) => seq(l).slice(0, Math.max(0, seq(l).length - num(n))),
      rightAppend: ([l, x]) => [...seq(l), x],
      link: ([a, b]) => [...seq(a), ...seq(b)],
      union: ([a, b]) => [...seq(a), ...seq(b)],
      diff: ([a, b]) => {
        const rm = seq(b);
        const out: Value[] = [];
        const used = new Set<number>();
        for (const x of seq(a)) {
          const j = rm.findIndex((y, k) => !used.has(k) && (y === x || (typeof x !== 'object' && num(x) === num(y))));
          if (j >= 0) used.add(j);
          else out.push(x);
        }
        return out;
      },
      flatten: ([l]) => seq(l).flatMap((x) => seq(x)),
      indexOf: ([l, i]) => seq(l)[num(i)],
      indexWhere: ([l, x]) => seq(l).indexOf(x),
      shuffle: ([l]) => {
        const a = [...seq(l)];
        for (let i = a.length - 1; i > 0; i--) {
          const j = Math.floor(this.random() * (i + 1));
          [a[i], a[j]] = [a[j], a[i]];
        }
        return a;
      },
      // --- math
      toInt: ([v]) => Math.trunc(num(v)),
      toCeil: ([v]) => Math.ceil(num(v) - 1e-9),
      max: ([a, b]) => Math.max(num(a), num(b)),
      rand: ([a, b]) => {
        const lo = num(a);
        const hi = num(b);
        return lo + Math.floor(this.random() * (hi - lo + 1));
      },
      if: () => undefined,
    };
  }
}

// ------------------------------------------------------------------------------------------------ effect rows
interface EffRow {
  id: number;
  para1: string;
  para2: string;
  para3: string;
}
let byEffect: Map<number, EffRow[]> | null = null;
export function effectRows(effectId: number): EffRow[] {
  if (!byEffect) {
    byEffect = new Map();
    for (const r of Object.values(table('Cfg_SkillEffect_Json'))) {
      const e = num(r.effect_id);
      const list = byEffect.get(e) ?? [];
      list.push({ id: num(r.id), para1: String(r.para1 ?? ''), para2: String(r.para2 ?? ''), para3: String(r.para3 ?? '') });
      byEffect.set(e, list);
    }
    for (const l of byEffect.values()) l.sort((a, b) => a.id - b.id);
  }
  return byEffect.get(effectId) ?? [];
}

export { truthy };
