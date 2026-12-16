// Cards played while a "Choose" is still open are refused and given back, with the Mana: the client takes each one's cost off its own
// count when it is dropped and only a Mana event corrects that ("Not enough Mana!" at 9/10, live report 2026-12-16).
// A skin trial of the Alchemist through the real handlers, against a throwaway data dir:   npx tsx tools/test_choice_refused.ts
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-refused-'));
fs.cpSync(path.resolve('data'), tmp, { recursive: true, filter: (f) => !f.includes(`${path.sep}backups`) && !f.includes(`${path.sep}battles${path.sep}`) });
process.env.MT_DATA_DIR = tmp;
process.env.MT_FAST = '1';
const { handlerForTest } = await import('../src/game.ts');
const { registerBattle, abandonBattle } = await import('../src/battle.ts');
const { root } = await import('../src/proto.ts');
registerBattle();
const uid = Number(process.argv[2]) || 1000015, me = String(uid);
type Card = { uid: string; cardid: number; mp: number };
let hand: Card[] = [], offer: Card[] = [], mana = 0, client = 0, errs = 0;
const onEvents = (evs: { type_url: string; value: Uint8Array }[]) => {
  for (const ev of evs) {
    const name = ev.type_url.split('.').pop()!, t = root.lookupType(`Protocol.${name}`), b = t.toObject(t.decode(ev.value), { defaults: true, arrays: true }) as any;
    if (b.teamid !== undefined && b.teamid !== me && name !== 'ErrEvent') continue;
    if (name === 'CardGroupEvent') for (const c of b.cards as (Card & { ty: number })[]) { hand = hand.filter((x) => x.uid !== c.uid); if (c.ty === 1) hand.push(c); }
    if (name === 'ResumeMPEvent' || name === 'TurnEvent') mana = client = b.mp; // FightController: both counters
    if (name === 'ShowChooseCardEvent') offer = b.cards;
    if (name === 'ErrEvent') errs++;
  }
};
const s = { userId: uid, id: 1, send: (cmd: number, body: any) => {
  if (cmd === 1112) onEvents(body.srvevents);
  if (cmd === 1111) { const t = body.teams.find((x: any) => String(x.teamid) === me); hand = [...t.nowskills]; mana = client = t.mananow; }
} } as any;
const call = (cmd: number, req: unknown) => handlerForTest(cmd)!(s, req, { cmdid: cmd, uid: '1', errcode: 0 } as any);
const client1112 = (name: string, body: object) => { const t = root.lookupType(`Protocol.${name}`);
  call(1112, { clntevents: [{ type_url: `type.googleapis.com/Protocol.${name}`, value: t.encode(t.fromObject(body)).finish() }] }); };
const play = (c: Card) => { client = Math.max(0, client - c.mp); client1112('UseCardEvent', { cardid: c.uid, atkteamid: me, defteamid: '', atkcellid: '', defcellid: '' }); }; // the cost goes off at once
const wait = (ms: number) => new Promise((r) => setTimeout(r, ms));
let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };

call(1501, { ty: 9, cfgid: 110028, skinId: 0 });
call(1605, { ty: 1 });
const ready = () => [102830, 102840, 102850].every((id) => hand.some((c) => c.cardid === id));
for (let i = 0; i < 12 && !ready(); i++) { await wait(700); if (!ready()) client1112('EndRoundEvent', { teamid: me }); } // draw until all three are there
await wait(700); // the dummies' turn
const of = (id: number) => hand.find((c) => c.cardid === id)!;
const open = of(102830), spray = of(102850), elixir = of(102840);
check(`the Alchemist's cards are in hand (${hand.map((c) => c.cardid)}), mana ${mana}`, !!open && !!spray && !!elixir && mana >= 3);
if (ok) {
  play(open); // Extraction, 0 Mana: opens the choice
  const before = mana, size = hand.length;
  for (const c of [elixir, spray, elixir, spray, elixir]) play(c);
  check(`${errs} cards refused while the choice is open, all back in hand (${size})`, errs === 5 && offer.length === 2 && hand.length === size);
  check(`the client can still spend its Mana: ${client} of ${mana}`, client === before && mana === before);
  client1112('ChooseCardEvent', { cardids: [offer[1].uid], defcellid: '' });
  play(of(102850));
  check(`after the choice Healing Spray plays (mana ${before} -> ${mana})`, errs === 5 && mana === before - 3 && client === mana);
}
abandonBattle(uid);
fs.rmSync(tmp, { recursive: true, force: true });
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
