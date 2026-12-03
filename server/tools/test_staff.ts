// Staff roles on the admin API (admin.ts): the local token acts as owner; /api/me reports the role; staff list add/remove;
// moderator route limits are enforced in handleAdmin (checked here through MOD_ROUTES via a fake moderator is not possible
// without Penumbra, so this covers the owner paths and the new endpoints).
// Usage (from server/): MT_DATA_DIR=<temp dir> npx tsx tools/test_staff.ts
import http from 'node:http';
import assert from 'node:assert/strict';

process.env.MT_ADMIN_TOKEN ??= 'test-token-0123456789abcdefghij';
const { handleAdmin } = await import('../src/admin.ts');

const srv = http.createServer(handleAdmin).listen(0);
const port = (srv.address() as { port: number }).port;
const call = async (method: string, path: string, body?: unknown, token = process.env.MT_ADMIN_TOKEN) => {
  const r = await fetch(`http://127.0.0.1:${port}/usercenter/admin${path}`, {
    method, headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' }, body: body ? JSON.stringify(body) : undefined,
  });
  return { status: r.status, json: await r.json() };
};

try {
  assert.equal((await call('GET', '/api/me')).json.role, 'owner');
  assert.equal((await call('GET', '/api/me', undefined, 'wrong-token-wrong-token-wrong')).status, 401);
  assert.deepEqual((await call('POST', '/api/staff', { id: 4242, name: 'Mod', role: 'moderator' })).json, { ok: true });
  assert.ok((await call('GET', '/api/staff')).json.some((x: { id: string; role: string }) => x.id === '4242' && x.role === 'moderator'));
  assert.ok((await call('POST', '/api/staff', { id: 4242, role: 'superuser' })).json.error);
  assert.deepEqual((await call('POST', '/api/staff', { id: 4242, role: '' })).json, { ok: true });
  assert.ok(!(await call('GET', '/api/staff')).json.some((x: { id: string }) => x.id === '4242'));
  assert.ok(Array.isArray((await call('GET', '/api/events?days=1')).json));
  assert.ok(Array.isArray((await call('GET', '/api/comments')).json));
  console.log('staff API: all checks passed');
} finally {
  srv.close();
}
