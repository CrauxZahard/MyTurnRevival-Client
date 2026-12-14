// Loads the game's protobuf schemas (server/proto, decoded from the client's .pb descriptors) plus the C#-only envelope.
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import protobuf from 'protobufjs';

const here = path.dirname(fileURLToPath(import.meta.url));
// Schemas generated from the client's C# protobuf classes (tools/cs_to_proto.py). server/proto/ (from the original Lua .pb) is an
// older, incomplete snapshot kept for reference.
const protoFile = path.resolve(here, '..', 'proto_cs', 'Protocol.proto');

// Wire envelope: Protocol.Lv1Msg { AddField fields = 1; bytes lv2Msg = 2; }.

export const root = new protobuf.Root();
root.loadSync(protoFile, { keepCase: true });
root.resolveAll();

export const Lv1Msg = root.lookupType('Protocol.Lv1Msg');
export const AddField = root.lookupType('Protocol.AddField');

export function msgType(kind: 'request' | 'response', id: number): protobuf.Type | null {
  try {
    return root.lookupType(`Protocol.${kind}${id}`);
  } catch {
    return null;
  }
}

export interface Header {
  uid: number | Long | string;
  pyrid: number;
  errcode: number;
  secretkey: number;
  cmdid: number;
  iszip: boolean;
  tm: number;
}
type Long = { low: number; high: number; unsigned: boolean };

/**
 * Deep defaults for a message: every singular sub-message field is filled (recursively, to `depth` levels) so the C# client
 * never sees a null object where it expects one. Repeated fields stay empty, scalars are left to proto3 defaults.
 * `override` values win and are merged recursively.
 */
export function withDefaults(typeName: string, override: Record<string, unknown> = {}, depth = 4): Record<string, unknown> {
  const t = root.lookupType(typeName);
  const out: Record<string, unknown> = {};
  for (const f of t.fieldsArray) {
    f.resolve();
    if (!f.repeated && f.resolvedType instanceof protobuf.Type && depth > 0) {
      const sub = override[f.name];
      out[f.name] = withDefaults(f.resolvedType.fullName.replace(/^\./, ''), (sub as Record<string, unknown>) ?? {}, depth - 1);
    }
  }
  for (const [k, v] of Object.entries(override)) {
    if (!(k in out) || typeof v !== 'object' || v === null || Array.isArray(v)) out[k] = v;
  }
  return out;
}
