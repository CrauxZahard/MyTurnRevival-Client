// Development only: run Lua in a connected game client and get the result back (for building Lua UI without a CDN rebuild and
// two app restarts per try). Off unless the server runs with MT_DEV_EVAL=1 (pc/dev.py sets it for the local server; the deployed
// server never does), and only from the same machine (127.0.0.1).
//   POST /usercenter/devLua {userId?, code}  -> {out}     (tools/devlua.py; userId defaults to the only / first session)
//   push 9199 {id, code} -> the client's RevivalUI.lua runs it (loadstring + pcall), answers request9199 {id, out}
import protobuf from 'protobufjs';
import { on, sessions } from './game.ts';
import { root } from './proto.ts';

export const devLuaOn = () => process.env.MT_DEV_EVAL === '1';

protobuf.parse(`syntax = "proto3";
package Protocol;
message request9199 { int32 id = 1; string out = 2; }
message response9199 { int32 id = 1; string code = 2; }
`, root, { keepCase: true });
root.resolveAll();

let nextId = 1;
const waiting = new Map<number, (out: string) => void>();

export function registerDevLua() {
  if (!devLuaOn()) return;
  on(9199, (_s, req) => {
    const r = req as { id?: number; out?: string };
    const done = waiting.get(Number(r.id));
    if (done) { waiting.delete(Number(r.id)); done(String(r.out ?? '')); }
  });
}

export function devLua(body: Record<string, unknown>): Promise<{ status: number; body: unknown }> {
  const userId = Number(body.userId) || 0;
  const s = [...sessions].find((x) => x.userId && (!userId || x.userId === userId));
  if (!s) return Promise.resolve({ status: 404, body: { error: 'no game session' } });
  const id = nextId++;
  return new Promise((resolve) => {
    const t = setTimeout(() => { waiting.delete(id); resolve({ status: 504, body: { error: 'no answer within 10 s' } }); }, 10_000);
    waiting.set(id, (out) => { clearTimeout(t); resolve({ status: 200, body: { out, userId: s.userId } }); });
    s.send(9199, { id, code: String(body.code ?? '') });
  });
}
