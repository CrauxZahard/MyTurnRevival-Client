// Load test: N simulated players log in (usercenter loginWeb + game 1002) and then send lobby requests back to back (each
// player waits for its answer, then sends the next). Prints throughput and per-request latency (median / p95 / p99).
//   npx tsx tools/load_test.ts --players 100 [--secs 20] [--uc-port 10919] [--game-port 10920] [--mix lobby|ping|save]
//   mix lobby: time sync, arena overview (loads + saves the player), leaderboard, shop, friends, Circle feed
//   mix ping:  time sync only (the floor: framing, protobuf, one socket write)
//   mix save:  arena overview only (one load + one save of the player per request)
// Point it only at a local test server with its own temp data dir (it creates accounts named load<N>), started with
// MT_MAX_CONN_PER_IP above N (default 8 per IP) and MT_LOG_FRAMES=0 (as live).
import net from 'node:net';
import { Lv1Msg, msgType } from '../src/proto.ts';

const arg = (k: string, d: string) => { const i = process.argv.indexOf(`--${k}`); return i > 0 ? process.argv[i + 1] : d; };
const N = Number(arg('players', '100'));
const secs = Number(arg('secs', '20'));
const ucPort = Number(arg('uc-port', '10919'));
const gamePort = Number(arg('game-port', '10920'));
const mixName = arg('mix', 'lobby');
const month = new Date().toISOString().slice(0, 7).replace('-', '');
const MIXES: Record<string, [number, Record<string, unknown>][]> = {
  lobby: [[1001, {}], [1441, {}], [1442, { month: Number(month), battleType: 5 }], [1711, {}], [1901, {}], [1933, { page: 0, cricleType: 1 }]],
  ping: [[1001, {}]],
  save: [[1441, {}]],
};
const mix = MIXES[mixName];

function frame(uid: number, cmdid: number, body: Record<string, unknown>): Buffer {
  const t = msgType('request', cmdid)!;
  const env = Lv1Msg.encode(Lv1Msg.fromObject({
    fields: { uid, pyrid: 0, errcode: 0, secretkey: 0, cmdid, iszip: false, tm: Math.floor(Date.now() / 1000) },
    lv2Msg: t.encode(t.fromObject(body)).finish(),
  })).finish();
  const f = Buffer.alloc(4 + env.length);
  f.writeInt32BE(4 + env.length, 0);
  Buffer.from(env).copy(f, 4);
  return f;
}

const lat = new Map<number, number[]>(); // cmd -> latencies (ms)
const errors = new Map<string, number>();
let measuring = false;
let done = 0;
const loginMs: number[] = [];

async function player(i: number) {
  const t0 = performance.now();
  const r = await fetch(`http://127.0.0.1:${ucPort}/usercenter/loginWeb`, {
    method: 'POST', headers: { 'content-type': 'application/json', 'cf-connecting-ip': `10.9.${i >> 8}.${i & 255}` }, // one address per player (login limit: 20/min per address)
    body: JSON.stringify({ phoneUuid: `load-${i}`, uuid: '', svrId: 1, channel: 'ch_2000', language: 'English' }),
  });
  const j = (await r.json()) as { userId: number; loginToken: string };
  const sock = net.connect(gamePort, '127.0.0.1');
  sock.setNoDelay(true);
  let buf = Buffer.alloc(0);
  let uid = 1;
  let waiting: { uid: number; cmd: number; t: number; res: () => void } | null = null;
  const reply = new Map<number, () => void>(); // cmd -> resolver for pushes we wait on (login)
  sock.on('data', (chunk) => {
    buf = Buffer.concat([buf, chunk]);
    while (buf.length >= 4 && buf.length >= buf.readInt32BE(0)) {
      const len = buf.readInt32BE(0);
      const env = Lv1Msg.decode(buf.subarray(4, len)) as unknown as { fields: { cmdid: number; uid: number; errcode: number } };
      buf = buf.subarray(len);
      const { cmdid, uid: ruid, errcode } = env.fields;
      if (errcode) errors.set(`${cmdid}:${errcode}`, (errors.get(`${cmdid}:${errcode}`) ?? 0) + 1);
      reply.get(cmdid)?.();
      if (waiting && cmdid === waiting.cmd && (Number(ruid) === waiting.uid || !Number(ruid))) {
        const w = waiting; waiting = null;
        if (measuring) { (lat.get(w.cmd) ?? lat.set(w.cmd, []).get(w.cmd)!).push(performance.now() - w.t); done++; }
        w.res();
      }
    }
  });
  sock.on('error', (e) => errors.set(`socket:${e.message}`, (errors.get(`socket:${e.message}`) ?? 0) + 1));
  await new Promise<void>((res) => sock.on('connect', () => res()));
  await new Promise<void>((res) => {
    reply.set(1002, () => { reply.delete(1002); res(); });
    sock.write(frame(uid++, 1002, { pid: 1002, userid: j.userId, logintoken: j.loginToken, uuid: '', channel: 'ch_2000', gameId: 20035, languageStr: 'English', nickName: `load${i}` }));
  });
  loginMs.push(performance.now() - t0);
  let k = i;
  return {
    async run(until: number) {
      let next = performance.now();
      while (performance.now() < until) {
        // at most 25 requests/s per player: the server disconnects a client far above 30/s (game.ts RATE)
        const gap = next - performance.now();
        if (gap > 0) await new Promise((r) => setTimeout(r, gap));
        next = Math.max(next, performance.now() - 1000) + 40;
        const [cmd, body] = mix[k++ % mix.length];
        await new Promise<void>((res) => {
          const u = uid++;
          waiting = { uid: u, cmd, t: performance.now(), res };
          sock.write(frame(u, cmd, body));
          setTimeout(() => { if (waiting?.uid === u) { errors.set(`timeout:${cmd}`, (errors.get(`timeout:${cmd}`) ?? 0) + 1); waiting = null; res(); } }, 10000);
        });
      }
    },
    close: () => sock.end(),
  };
}

const q = (a: number[], p: number) => { const s = [...a].sort((x, y) => x - y); return s[Math.min(s.length - 1, Math.floor(p * s.length))] ?? 0; };
console.log(`${N} players, mix ${mixName}, ${secs} s`);
const tl = performance.now();
const ps = [];
for (let i = 0; i < N; i += 50) ps.push(...(await Promise.all(Array.from({ length: Math.min(50, N - i) }, (_, j) => player(i + j)))));
console.log(`logins: ${N} in ${((performance.now() - tl) / 1000).toFixed(1)} s, median ${q(loginMs, 0.5).toFixed(0)} ms, p95 ${q(loginMs, 0.95).toFixed(0)} ms`);
await Promise.all(ps.map((p) => p.run(performance.now() + 2000))); // warm-up
measuring = true;
const t = performance.now();
await Promise.all(ps.map((p) => p.run(t + secs * 1000)));
const el = (performance.now() - t) / 1000;
measuring = false;
const all = [...lat.values()].flat();
console.log(`total ${(done / el).toFixed(0)} req/s, median ${q(all, 0.5).toFixed(1)} ms, p95 ${q(all, 0.95).toFixed(1)} ms, p99 ${q(all, 0.99).toFixed(1)} ms`);
for (const [cmd, a] of [...lat].sort((x, y) => x[0] - y[0])) {
  console.log(`  ${cmd}: ${String(a.length).padStart(6)} reqs, median ${q(a, 0.5).toFixed(1).padStart(6)} ms, p95 ${q(a, 0.95).toFixed(1).padStart(6)} ms`);
}
if (errors.size) console.log(`errors: ${JSON.stringify(Object.fromEntries(errors))}`);
for (const p of ps) p.close();
setTimeout(() => process.exit(0), 300);
