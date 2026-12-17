/**
 * Example: fail-fast config with a zod schema, layered merge and secret masking.
 *
 * Recipe: javascript/config-from-env (advanced)
 * Run: node examples/ex02-zod-config-and-layers.js
 */

import { z } from 'zod';

const Env = z
  .object({
    HOST: z.string().default('localhost'),
    PORT: z.coerce.number().int().min(1).max(65535),
    DEBUG: z.stringbool().default(false),
    TOKEN: z.string().min(8),
  })
  .transform((e) => ({ host: e.HOST, port: e.PORT, debug: e.DEBUG, token: e.TOKEN }));

export function loadConfig(env = process.env) {
  const r = Env.safeParse(env);
  if (!r.success) {
    // report every problem at once, never print the values (they may be secrets)
    throw new Error('invalid configuration: ' + r.error.issues.map((i) => `${i.path[0]} (${i.code})`).join(', '));
  }
  return r.data;
}
const mask = (s) => s.slice(0, 2) + '***' + s.slice(-2);

console.log({ ...loadConfig({ PORT: '80', DEBUG: 'true', TOKEN: 'abcdefgh' }), token: mask('abcdefgh') });
try { loadConfig({ PORT: 'x', TOKEN: 'abc' }); } catch (e) { console.log(e.message); }

const isObj = (v) => v && typeof v === 'object' && !Array.isArray(v);
const merge = (a, b) => {
  const out = { ...a };
  for (const [k, v] of Object.entries(b)) out[k] = isObj(v) && isObj(a[k]) ? merge(a[k], v) : v;
  return out;
};
const layered = [{ db: { host: 'db.internal' } }, { db: { password: 's3cret-pass' } }].reduce(merge, { port: 3000, db: { host: 'localhost', password: '' } });
console.log({ ...layered, db: { ...layered.db, password: mask(layered.db.password) } });
