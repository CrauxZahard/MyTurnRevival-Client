// Test server stand-in for following / fans / visitors (not part of the test server). Profiles show no social data.
export const follows = (_a: number, _b: number) => false;
export function recordVisit(_viewer: number, _owner: number) {}
export function profileSocial(_viewer: number, _owner: number) {
  return { vistors: 0, fans: 0, attention: false, respect: 0, friendState: 0 };
}
export function registerSocial() {}
