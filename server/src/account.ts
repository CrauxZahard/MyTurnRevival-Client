// Test server stand-in for the website account API (sign-in, save management on the revival website). Not available.
import type { PlayerRecord } from './players.ts';

type Reply = { status: number; body: Record<string, unknown> };
export function saveSummary(_p: PlayerRecord) {}
export async function accountApi(_name: string, _bearer: string, _body: Record<string, unknown>): Promise<Reply | null> {
  return null;
}
