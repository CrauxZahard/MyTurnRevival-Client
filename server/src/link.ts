// Test server stand-in for account linking (the in-game redeem-code box links a save to a website account on the live
// server). Every code is answered "Incorrect code".
export const CD = { ok: 0, wrong: 160401 } as const;

export function receiveCdKey(_req: Record<string, unknown>, _ip: string): { code: number } {
  return { code: CD.wrong };
}
