// Social task triggers, in-process against a throwaway copy of the local data: every pass task is put on two players, then the
// real request handlers run (post, like a player's post, like a card comment, like a profile, card comment, card trade) and the
// task counters are checked. Live report 2026-12-01: "Give 1 like" (conType 24) never moved (only official posts counted).
//   npx tsx tools/test_task_triggers.ts [userA] [userB]
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-tasks-'));
fs.cpSync(path.resolve('data'), tmp, { recursive: true, filter: (f) => !f.includes(`${path.sep}backups`) });
process.env.MT_DATA_DIR = tmp;
const { handlerForTest } = await import('../src/game.ts');
const { loadPlayer, savePlayer, addItem } = await import('../src/players.ts');
const { table } = await import('../src/cfg.ts');
const { registerCircle } = await import('../src/circle.ts');
const { registerComments } = await import('../src/comments.ts');
const { registerCollects } = await import('../src/collects.ts');
registerCircle(); registerComments(); registerCollects();
const { flushStores } = await import('../src/social_store.ts'); // Circle writes are coalesced: write before reading the file

const A = Number(process.argv[2]) || 1000015, B = Number(process.argv[3]) || 1000001;
const passIds = (() => {
  const groups = new Set(Object.values(table('Cfg_PassTask_Json')).filter((r) => Number(r.enabled)).map((r) => Number(r.taskGroup)));
  return Object.entries(table('Cfg_Task_Json')).filter(([, r]) => groups.has(Number(r.group))).map(([id]) => Number(id));
})();
const reset = (uid: number) => {
  const p = loadPlayer(uid)! as any;
  p.passTasks = { 0: { until: Math.floor(Date.now() / 1000) + 86400, tasks: passIds.map((id) => ({ id, step: 0, state: -1 })) }, 1: { until: 2e9, tasks: [] }, 2: { until: 2e9, tasks: [] } };
  savePlayer(p);
};
const stepOf = (uid: number, conType: number) => {
  const p = loadPlayer(uid)! as any;
  return Math.max(0, ...p.passTasks[0].tasks.filter((t: any) => Number(table('Cfg_Task_Json')[t.id].conType) === conType).map((t: any) => t.step));
};
const sent: { cmd: number; body: any; err?: number }[] = [];
const sess = (uid: number) => ({ userId: uid, id: uid, send: (cmd: number, body: any, h?: any) => sent.push({ cmd, body, err: h?.errcode }) }) as any;
const call = async (uid: number, cmd: number, req: Record<string, unknown>) => {
  sent.length = 0;
  handlerForTest(cmd)!(sess(uid), req, { cmdid: cmd, uid: '1', errcode: 0 } as any);
  await new Promise((r) => setTimeout(r, 20));
  return sent.find((x) => x.cmd === cmd);
};
reset(A); reset(B);
const checks: [string, boolean][] = [];

// A posts, B likes it (a player's post, Circle 3)
const post = await call(A, 1931, { publisherId: A, tweet: 'task test', tweetType: 0 });
checks.push([`A posts (1931 err ${post?.err ?? 0}): "Make 1 Circle post" (11) = ${stepOf(A, 11)}`, stepOf(A, 11) === 1]);
flushStores();
const db = JSON.parse(fs.readFileSync(path.join(tmp, 'social', 'circle.json'), 'utf8'));
const tw = db.tweets.filter((t: any) => t.uid === A).at(-1);
await call(B, 1939, { userId: A, tweetId: tw?.id, cricleType: 3 });
checks.push([`B likes A's post: "Give 1 like" (24) = ${stepOf(B, 24)}`, stepOf(B, 24) === 1]);

// card comment (20) by A, liked by B
reset(B);
await call(A, 4001, { cardId: 100110, comment: 'nice card' });
checks.push([`A comments a card: "Post 1 card comment" (20) = ${stepOf(A, 20)}`, stepOf(A, 20) === 1]);
const comments = JSON.parse(fs.readFileSync(path.join(tmp, 'comments.json'), 'utf8'));
const c = (comments.cards['100110'] as any[]).filter((x) => x.userId === A).at(-1);
await call(B, 4004, { cardId: 100110, commentId: c?.commentId, operation: true });
checks.push([`B likes A's card comment: (24) = ${stepOf(B, 24)}`, stepOf(B, 24) === 1]);

// profile like ("Respect" after a battle)
reset(B);
await call(B, 1619, { likeId: A });
checks.push([`B likes A's profile: (24) = ${stepOf(B, 24)}`, stepOf(B, 24) === 1]);

// card trade: both sides count
reset(A); reset(B);
const items = Object.entries(table('Cfg_Item_Json')).filter(([, r]) => Number(r.itemType) === 3).map(([id]) => Number(id));
const [X, Y] = items;
for (const u of [A, B]) { const p = loadPlayer(u)!; addItem(p, X, 30); addItem(p, Y, 30); savePlayer(p); }
const off = await call(A, 1940, { swapOutItemId: X, swapInItemId: Y });
flushStores();
const db2 = JSON.parse(fs.readFileSync(path.join(tmp, 'social', 'circle.json'), 'utf8'));
const sw = db2.tweets.filter((t: any) => t.uid === A && t.swap).at(-1);
const acc = await call(B, 1941, { tweetId: sw?.id });
checks.push([`trade (offer err ${off?.err ?? 0}, accept err ${acc?.err ?? 0}): "Complete 3 card exchanges" (16) A ${stepOf(A, 16)} B ${stepOf(B, 16)}`, stepOf(A, 16) === 1 && stepOf(B, 16) === 1]);

// Coverage: every condition type a reachable task uses (pass groups, events still to run, career) has a trigger in the server.
// Counted by a progress call (taskProgress / careerEvent) or computed from the player's state (career.ts progress, events 18/19).
const TRIGGERED: Record<number, string> = {
  1: 'battle kills', 2: 'cards played by type', 5: 'mana spent', 6: 'turns', 7: 'damage', 8: 'shield', 9: 'heal', 10: 'spectate (1130)',
  11: 'Circle post', 12: 'summons', 13: 'battles / wins', 14: 'wins with a hero', 15: 'emotes', 16: 'card trades (both sides)',
  18: 'event challenge battle', 19: 'listed tasks done', 20: 'card comments', 21: 'card upgrades', 24: 'likes (posts, comments, profiles)',
  25: 'battle shares', 26: 'card stars (state)', 27: 'hero level (state)', 28: 'heroes at level (state)', 30: 'gold spent', 31: 'Plumes spent',
  32: 'cards at stars (state)', 33: 'career tasks claimed', 34: 'card-shop buys', 35: 'talents (state)', 36: 'best rank (state)',
  37: 'opponent likes', 38: 'item gains', 41: 'status updates', 103: 'log in',
};
const now = Date.now() / 1000;
const groups = new Set(Object.values(table('Cfg_PassTask_Json')).filter((r) => Number(r.enabled)).map((r) => Number(r.taskGroup)));
const reach = new Set<number>(Object.entries(table('Cfg_Task_Json')).filter(([, r]) => groups.has(Number(r.group))).map(([id]) => Number(id)));
for (const e of Object.values(table('Cfg_EventConfig_Json')))
  if (Number(e.eventType) === 0 && Number(e.isValid) === 1 && Number(e.startDate) > 0 && Number(e.endDate) > now)
    for (const x of String(Array.isArray(e.taskID) ? e.taskID.join(';') : e.taskID ?? '').split(';').map(Number)) if (x) reach.add(x);
for (const ch of Object.values(table('Cfg_CareerTask_Json'))) for (const i of [1, 2, 3, 4, 5]) if (Number(ch[`taskID${i}`])) reach.add(Number(ch[`taskID${i}`]));
const missing = [...reach].filter((id) => table('Cfg_Task_Json')[id] && !TRIGGERED[Number(table('Cfg_Task_Json')[id].conType)]);
checks.push([`every reachable task (${reach.size}) has a trigger${missing.length ? `; missing: ${missing.map((id) => `${id}:${table('Cfg_Task_Json')[id].conType}`).join(', ')}` : ''}`, !missing.length]);

for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
fs.rmSync(tmp, { recursive: true, force: true });
process.exit(checks.every((k) => k[1]) ? 0 : 1);
