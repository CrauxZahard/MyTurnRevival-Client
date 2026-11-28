// Test server stand-in for the Circle (posts, card trades, challenges: not part of the test server).
export const coolsMsg = (_uid: number): Record<string, unknown>[] => [];
export const swapsMsg = (_uid: number): Record<string, unknown>[] => [];
export const duelsMsg = (_uid: number): Record<string, unknown>[] => [];
export function registerCircle() {}
