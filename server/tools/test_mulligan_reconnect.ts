// Back during the opening-hand exchange after its deadline (live report 2026-12-14: a reconnect 40 s into the 30 s exchange).
// The dialog was offered again with the old, passed deadline: its timer had run out, so the client confirmed at once on its
// own and was left with an empty dialog. The returning player now gets a fresh deadline (at least 20 s) and the fallback timer
// moves with it; a reconnect well inside the deadline keeps it.
// In-process against a throwaway copy of the local data, the exchange shortened to 1 s:   npx tsx tools/test_mulligan_reconnect.ts
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-mulrc-'));
fs.cpSync(path.resolve('data'), tmp, { recursive: true, filter: (f) => !f.includes(`${path.sep}backups`) && !f.includes(`${path.sep}battles${path.sep}`) });
process.env.MT_DATA_DIR = tmp;
process.env.MT_MULLIGAN_SECS = '1';
const { handlerForTest } = await import('../src/game.ts');
const { registerBattle, startBattle, abandonBattle, resumeBattle } = await import('../src/battle.ts');
const { root } = await import('../src/proto.ts');
registerBattle();
const uid = Number(process.argv[2]) || 1000015;
const sent: { cmd: number; body: any }[] = [];
const mk = (id: number) => ({ userId: uid, id, send: (cmd: number, body: any) => sent.push({ cmd, body }) } as any);
const sess = mk(1);
const call = (s: any, cmd: number, req: unknown) => handlerForTest(cmd)!(s, req, { cmdid: cmd, uid: '1', errcode: 0 } as any);
const wait = (ms: number) => new Promise((r) => setTimeout(r, ms));
const checks: [string, boolean][] = [];
const offerOf = () => {
  const b = sent.filter((x) => x.cmd === 1111 && x.body.reconnect === 2).pop()?.body;
  return { b, cards: (b?.teams.find((t: any) => String(t.teamid) === String(uid))?.initskills ?? []).length };
};

startBattle([sess], 5);
call(sess, 1605, { ty: 1 });
await wait(600);
const first = offerOf();
checks.push([`offered: ${first.cards} cards, ${first.b?.roundEndTime - Date.now() / 1000 | 0} s`, first.cards === 5]);
await wait(2000); // the 1 s deadline has passed, the player is away
sent.length = 0;
const back = mk(2);
resumeBattle(back); // login with waitbattle: the battle push follows after 1.5 s
await wait(1800);
const again = offerOf();
const left = again.b ? again.b.roundEndTime - Math.floor(Date.now() / 1000) : -1;
checks.push([`offered again after the deadline: ${again.cards} cards, ${left} s left`, again.cards === 5 && left >= 18]);
// the fallback moved too: nothing finishes the exchange in the next seconds (it would have at 1 + 15 s)
await wait(15000);
checks.push([`still in the exchange 15 s later (no StartFightEvent)`, !sent.some((x) => x.cmd === 1112)]);
const discard = root.lookupType('Protocol.DiscardEvent');
call(back, 1112, { clntevents: [{ type_url: 'type.googleapis.com/Protocol.DiscardEvent', value: discard.encode(discard.fromObject({ cardids: [] })).finish() }] });
await wait(300);
checks.push([`the answer starts the fight`, sent.some((x) => x.cmd === 1112)]);
abandonBattle(uid);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
fs.rmSync(tmp, { recursive: true, force: true });
process.exit(checks.every((c) => c[1]) ? 0 : 1);
