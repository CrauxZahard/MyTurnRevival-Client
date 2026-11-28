// Test server stand-in for the revival's admin module (admin panel, bans, maintenance, notices, gift codes are not part of
// the public test server). Same exports the game modules use; nothing is stored.
import type http from 'node:http';
import { log } from './log.ts';

interface Ban { until: number; reason: string; by: string; at: number }

/** Game events (battles, purchases, ...): the live server keeps them for its statistics; here they only go to the log. */
export function event(type: string, userId: number, _data: Record<string, unknown> = {}) {
  log.info(`event ${type} (user ${userId})`);
}
export const maintenance = () => ({ on: false, message: '', whitelist: [] as number[] });
export const blockedByMaintenance = (_userId: number) => false;
export function banOf(_userId: number): Ban | null {
  return null;
}
/** null = the notices of content/notices.json. */
export const noticesOverride = (): null => null;
export const downloadsState = () => ({ on: false, message: 'Downloads are not served by the test server.' });
export function handleAdmin(_req: http.IncomingMessage, res: http.ServerResponse) {
  res.writeHead(404).end();
}
export function startAdmin() {}
