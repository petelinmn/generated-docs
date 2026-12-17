/** Solution to exercise 2. */
import { z } from 'zod';
const Env = z
  .object({
    PORT: z.coerce.number().int().min(1).max(65535),
    DEBUG: z.stringbool().default(false),
    MODE: z.enum(['dev', 'prod']).default('dev'),
  })
  .transform((e) => ({ port: e.PORT, debug: e.DEBUG, mode: e.MODE }));
console.log(Env.parse({ PORT: '8080', DEBUG: 'true' }));
