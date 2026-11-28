// Interpreter for the battle script language in Cfg_SkillEffect (para1-3) and Cfg_SkillDefine (AITarget/AIWeight...).
//
// The language (reconstructed from the 5,428 scripts in the 2.1 configs):
//   stmt   := ident '=' expr ';' | expr ';' | 'if' '(' expr ')' block ('elseif' '(' expr ')' block)*
//           | 'for' '(' ident ':' expr ')' block
//   block  := '{' stmt* '}'
//   expr   := || && (== !=) (< > <= >=) (+ -) (* / %) unary(- !) call | ident | number | "string" | '[' list ']' | '(' expr ')'
// No else (scripts write `elseif(TRUE)`), no while/return. `//` comments. The value of a script is the value of its last
// expression statement (AI scripts end with `result;`). An identifier that was never assigned evaluates to its own name as a
// symbol: that is how attribute names (hpNow, cardsNow), operators (EQ, ASC) and modifier keys (LE5_0, AF) are passed.
// Division is floating point (scripts wrap ratios in toInt/toCeil). Function semantics live in the engine (builtins table).

export type Value = unknown;

type Node =
  | { k: 'num'; v: number }
  | { k: 'str'; v: string }
  | { k: 'id'; name: string }
  | { k: 'list'; items: Node[] }
  | { k: 'call'; name: string; args: Node[] }
  | { k: 'un'; op: string; e: Node }
  | { k: 'bin'; op: string; a: Node; b: Node };

type Stmt =
  | { k: 'set'; name: string; e: Node }
  | { k: 'expr'; e: Node }
  | { k: 'if'; arms: { cond: Node; body: Stmt[] }[] }
  | { k: 'for'; v: string; e: Node; body: Stmt[] };

interface Tok {
  t: 'num' | 'str' | 'id' | 'op' | 'eof';
  v: string;
  pos: number;
}

function lex(src: string): Tok[] {
  // A few scripts have comment lines without '//' (Chinese text); drop lines with CJK text and no code punctuation.
  src = src.replace(/\/\/[^\n]*/g, '').replace(/^[^\n;={}]*[　-鿿＀-￯][^\n;={}]*$/gm, '');
  const out: Tok[] = [];
  let i = 0;
  const n = src.length;
  while (i < n) {
    const c = src[i];
    if (c === '/' && src[i + 1] === '/') {
      while (i < n && src[i] !== '\n') i++;
      continue;
    }
    if (/\s/.test(c)) {
      i++;
      continue;
    }
    if (/[0-9]/.test(c) || (c === '.' && /[0-9]/.test(src[i + 1] ?? ''))) {
      const m = /^[0-9]*\.?[0-9]+(?:[eE][-+]?[0-9]+)?|^[0-9]+/.exec(src.slice(i))!;
      out.push({ t: 'num', v: m[0], pos: i });
      i += m[0].length;
      continue;
    }
    if (/[A-Za-z_]/.test(c)) {
      const m = /^[A-Za-z_][A-Za-z0-9_]*/.exec(src.slice(i))!;
      out.push({ t: 'id', v: m[0], pos: i });
      i += m[0].length;
      continue;
    }
    if (c === '"') {
      const j = src.indexOf('"', i + 1);
      out.push({ t: 'str', v: src.slice(i + 1, j < 0 ? n : j), pos: i });
      i = j < 0 ? n : j + 1;
      continue;
    }
    const two = src.slice(i, i + 2);
    if (['==', '!=', '<=', '>=', '&&', '||'].includes(two)) {
      out.push({ t: 'op', v: two, pos: i });
      i += 2;
      continue;
    }
    if ('+-*/%<>=!(){}[];:,'.includes(c)) {
      out.push({ t: 'op', v: c, pos: i });
      i++;
      continue;
    }
    // Stray characters (one script has `}.`): skip them like the original parser evidently did.
    i++;
  }
  out.push({ t: 'eof', v: '', pos: n });
  return out;
}

class Parser {
  private p = 0;
  constructor(private toks: Tok[], private src: string) {}
  private peek(o = 0) {
    return this.toks[this.p + o];
  }
  private next() {
    return this.toks[this.p++];
  }
  private is(v: string) {
    const t = this.peek();
    return t.t === 'op' && t.v === v;
  }
  private eat(v: string) {
    const t = this.next();
    if (t.t !== 'op' || t.v !== v) throw new Error(`expected '${v}' at ${t.pos}, got '${t.v}': ${this.src.slice(Math.max(0, t.pos - 40), t.pos + 20)}`);
  }
  program(): Stmt[] {
    const out: Stmt[] = [];
    while (this.peek().t !== 'eof') {
      if (this.is(';') || this.is('}') || this.is(')')) {
        this.next(); // tolerate empty statements and stray closing brackets
        continue;
      }
      out.push(this.stmt());
    }
    return out;
  }
  private block(): Stmt[] {
    this.eat('{');
    const out: Stmt[] = [];
    while (!this.is('}')) {
      if (this.peek().t === 'eof') throw new Error('unterminated block');
      if (this.is(';') || this.is(')')) {
        this.next();
        continue;
      }
      out.push(this.stmt());
    }
    this.eat('}');
    return out;
  }
  private stmt(): Stmt {
    const t = this.peek();
    if (t.t === 'id' && t.v === 'if') {
      this.next();
      const arms: { cond: Node; body: Stmt[] }[] = [];
      this.eat('(');
      const cond = this.expr();
      this.eat(')');
      arms.push({ cond, body: this.block() });
      while (this.peek().t === 'id' && this.peek().v === 'elseif') {
        this.next();
        this.eat('(');
        const c2 = this.expr();
        this.eat(')');
        arms.push({ cond: c2, body: this.block() });
      }
      return { k: 'if', arms };
    }
    if (t.t === 'id' && t.v === 'for') {
      this.next();
      this.eat('(');
      const v = this.next();
      if (v.t !== 'id') throw new Error(`for: expected variable at ${v.pos}`);
      this.eat(':');
      const e = this.expr();
      this.eat(')');
      return { k: 'for', v: v.v, e, body: this.block() };
    }
    if (t.t === 'id' && this.peek(1).t === 'op' && this.peek(1).v === '=') {
      this.next();
      this.next();
      const e = this.expr();
      this.endStmt();
      return { k: 'set', name: t.v, e };
    }
    const e = this.expr();
    this.endStmt();
    return { k: 'expr', e };
  }
  private endStmt() {
    if (this.is(';')) this.next();
    // a missing ';' before '}' or EOF is tolerated
  }
  private expr(): Node {
    return this.binary(0);
  }
  private static levels = [['||'], ['&&'], ['==', '!='], ['<', '>', '<=', '>='], ['+', '-'], ['*', '/', '%']];
  private binary(level: number): Node {
    if (level >= Parser.levels.length) return this.unary();
    let a = this.binary(level + 1);
    for (;;) {
      const t = this.peek();
      if (t.t === 'op' && Parser.levels[level].includes(t.v)) {
        this.next();
        const b = this.binary(level + 1);
        a = { k: 'bin', op: t.v, a, b };
      } else return a;
    }
  }
  private unary(): Node {
    if (this.is('-') || this.is('!')) {
      const op = this.next().v;
      return { k: 'un', op, e: this.unary() };
    }
    if (this.is('+')) {
      this.next();
      return this.unary();
    }
    return this.primary();
  }
  private primary(): Node {
    const t = this.next();
    if (t.t === 'num') return { k: 'num', v: Number(t.v) };
    if (t.t === 'str') return { k: 'str', v: t.v };
    if (t.t === 'op' && t.v === '(') {
      const e = this.expr();
      this.eat(')');
      return e;
    }
    if (t.t === 'op' && t.v === '[') {
      const items: Node[] = [];
      while (!this.is(']')) {
        items.push(this.expr());
        if (this.is(',')) this.next();
        else break;
      }
      this.eat(']');
      return { k: 'list', items };
    }
    if (t.t === 'id') {
      if (this.is('(')) {
        this.next();
        const args: Node[] = [];
        while (!this.is(')')) {
          args.push(this.expr());
          if (this.is(',')) this.next();
          else break;
        }
        this.eat(')');
        return { k: 'call', name: t.v, args };
      }
      return { k: 'id', name: t.v };
    }
    throw new Error(`unexpected '${t.v}' at ${t.pos}: ${this.src.slice(Math.max(0, t.pos - 40), t.pos + 20)}`);
  }
}

const cache = new Map<string, Stmt[]>();

export function compile(src: string): Stmt[] {
  let prog = cache.get(src);
  if (!prog) {
    prog = new Parser(lex(src), src).program();
    cache.set(src, prog);
  }
  return prog;
}

/** Thrown by a builtin to abort the current script (e.g. too many nested effects). */
export class ScriptAbort extends Error {}

export type Builtin = (args: Value[], ctx: Scope) => Value;

export class Scope {
  vars = new Map<string, Value>();
  constructor(public builtins: Record<string, Builtin>, public parent?: Scope) {}
  get(name: string): Value {
    if (this.vars.has(name)) return this.vars.get(name);
    if (this.parent) return this.parent.get(name);
    if (name === 'TRUE') return true;
    if (name === 'FALSE') return false;
    return { sym: name } satisfies Sym;
  }
  set(name: string, v: Value) {
    this.vars.set(name, v);
  }
}

/** An unassigned identifier: attribute names, operators, modifier keys. */
export interface Sym {
  sym: string;
}
export const isSym = (v: Value): v is Sym => typeof v === 'object' && v !== null && 'sym' in (v as object);
/** Symbol name, or a string value as-is. */
export const symName = (v: Value): string => (isSym(v) ? v.sym : String(v));

export function truthy(v: Value): boolean {
  if (Array.isArray(v)) return v.length > 0;
  if (isSym(v)) return false;
  return !!v;
}

export function num(v: Value): number {
  if (typeof v === 'number') return v;
  if (typeof v === 'boolean') return v ? 1 : 0;
  if (typeof v === 'string') return Number(v) || 0;
  return 0;
}

function eq(a: Value, b: Value): boolean {
  if (isSym(a) && isSym(b)) return a.sym === b.sym;
  if (isSym(a) || isSym(b)) return false; // an unset variable never equals a value
  if (typeof a === 'boolean' || typeof b === 'boolean') return num(a) === num(b);
  if (typeof a === 'number' || typeof b === 'number') return num(a) === num(b);
  return a === b;
}

function evalNode(n: Node, s: Scope): Value {
  switch (n.k) {
    case 'num':
      return n.v;
    case 'str':
      return n.v;
    case 'id':
      return s.get(n.name);
    case 'list':
      return n.items.map((x) => evalNode(x, s));
    case 'un': {
      const v = evalNode(n.e, s);
      return n.op === '-' ? -num(v) : !truthy(v);
    }
    case 'bin': {
      if (n.op === '&&') return truthy(evalNode(n.a, s)) && truthy(evalNode(n.b, s));
      if (n.op === '||') return truthy(evalNode(n.a, s)) || truthy(evalNode(n.b, s));
      const a = evalNode(n.a, s);
      const b = evalNode(n.b, s);
      switch (n.op) {
        case '==':
          return eq(a, b);
        case '!=':
          return !eq(a, b);
        case '<':
          return num(a) < num(b);
        case '>':
          return num(a) > num(b);
        case '<=':
          return num(a) <= num(b);
        case '>=':
          return num(a) >= num(b);
        case '+':
          return num(a) + num(b);
        case '-':
          return num(a) - num(b);
        case '*':
          return num(a) * num(b);
        case '/':
          return num(b) === 0 ? 0 : num(a) / num(b);
        case '%':
          return num(b) === 0 ? 0 : num(a) % num(b);
      }
      return 0;
    }
    case 'call': {
      const f = s.builtins[n.name];
      const names = NAME_ARGS[n.name];
      const args = n.args.map((x, i) =>
        x.k === 'id' && names && (names.includes(i) || (names.includes(-1) && i >= 3 && i % 2 === 1)) ? { sym: x.name } : evalNode(x, s));
      if (!f) throw new Error(`unknown function ${n.name}`);
      return f(args, s);
    }
  }
}

/**
 * Argument positions that take a *name* (attribute, filter field/operator, modifier key, damage flags). A bare identifier there
 * is passed as its name even if a variable of that name exists: scripts routinely write `hpMax=getCellAttr(c,hpMax);` in loops,
 * which only works if the second argument is read literally. -1 = addState's key positions (3, 5, 7, ...).
 */
const NAME_ARGS: Record<string, number[]> = {
  getCellAttr: [1], getTeamAttr: [1], getCardAttr: [1], getStateAttr: [1], getEquipAttr: [1],
  setCellAttr: [1], setTeamAttr: [1], setCardAttr: [1], setStateAttr: [1],
  getBattleAttr: [0], getGlobalConfig: [0], getConfigValue: [0, 2],
  stateFilter: [1, 2], stateFilterNot: [1, 2], cardFilter: [1, 2], cardFilterNot: [1, 2], cellFilter: [1, 2],
  cellSort: [1, 2], cardSort: [1, 2],
  getStateSum: [1], getStateMulti: [1], lastingEffect: [1],
  damageCal: [3, 4], healCal: [3],
  addState: [-1],
};

const MAX_LOOP = 10_000;

function run(stmts: Stmt[], s: Scope): Value {
  let last: Value = undefined;
  for (const st of stmts) {
    switch (st.k) {
      case 'set':
        s.set(st.name, evalNode(st.e, s));
        break;
      case 'expr':
        last = evalNode(st.e, s);
        break;
      case 'if':
        for (const arm of st.arms) {
          if (truthy(evalNode(arm.cond, s))) {
            const v = run(arm.body, s);
            if (v !== undefined) last = v;
            break;
          }
        }
        break;
      case 'for': {
        const seq = evalNode(st.e, s);
        const items = Array.isArray(seq) ? [...seq] : seq === undefined || isSym(seq) ? [] : [seq];
        let i = 0;
        for (const it of items) {
          if (++i > MAX_LOOP) throw new ScriptAbort('loop limit');
          s.set(st.v, it);
          const v = run(st.body, s);
          if (v !== undefined) last = v;
        }
        break;
      }
    }
  }
  return last;
}

/** Run a script in scope s (variables persist in s). Returns the last expression statement's value. */
export function exec(src: string, s: Scope): Value {
  if (!src || !src.trim()) return undefined;
  return run(compile(src), s);
}
