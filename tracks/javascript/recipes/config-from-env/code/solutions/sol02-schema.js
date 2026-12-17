/** Solution to exercise 2. */
import { z } from 'zod';

const Env = z.object({
  HOST: z.string().default('localhost'),
  PORT: z.coerce.number().int(),
  DEBUG: z.stringbool().default(false),
  TOKEN: z.string().min(8),
});

const ok = Env.parse({ PORT: '80', DEBUG: 'true', TOKEN: 'abcdefgh' });
console.log({ host: ok.HOST, port: ok.PORT, debug: ok.DEBUG, token: ok.TOKEN });

const bad = Env.safeParse({ PORT: 'x', TOKEN: 'abc' });
console.log(bad.error.issues.map((i) => `${i.path[0]}: ${i.code}`));
