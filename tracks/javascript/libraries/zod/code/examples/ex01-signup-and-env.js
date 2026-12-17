/**
 * Example: object schemas, safeParse issue codes, coercion and defaults for environment variables.
 *
 * Library: javascript/zod (basics)
 * Run: npm install   # once
 *      node examples/ex01-signup-and-env.js
 */

import { z } from 'zod';

const Signup = z.object({ email: z.email(), age: z.number().int().min(18) });
console.log(Signup.parse({ email: 'a@b.co', age: 20 }));
const r = Signup.safeParse({ email: 'bad', age: 10 });
console.log(r.error.issues.map((i) => `${i.path.join('.')}: ${i.code}`));

const Env = z
  .object({
    PORT: z.coerce.number().int().min(1).max(65535),
    DEBUG: z.stringbool().default(false),
    MODE: z.enum(['dev', 'prod']).default('dev'),
  })
  .transform((e) => ({ port: e.PORT, debug: e.DEBUG, mode: e.MODE }));
console.log(Env.parse({ PORT: '8080', DEBUG: 'true' }));
console.log(Env.safeParse({ PORT: 'x' }).success);
