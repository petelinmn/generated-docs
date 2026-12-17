/** Solution to exercise 1. */
import { z } from 'zod';
const Signup = z.object({ email: z.email(), age: z.number().int().min(18) });
console.log(Signup.parse({ email: 'a@b.co', age: 20 }));
const r = Signup.safeParse({ email: 'bad', age: 10 });
console.log(r.error.issues.map((i) => i.code));
