/**
 * Example: a discriminated union, refine/superRefine across fields and inferred types at run time.
 *
 * Library: javascript/zod (advanced)
 * Run: npm install   # once
 *      node examples/ex02-unions-and-refinements.js
 */

import { z } from 'zod';

const Event = z.discriminatedUnion('type', [
  z.object({ type: z.literal('click'), x: z.number(), y: z.number() }),
  z.object({ type: z.literal('key'), code: z.string() }),
]);
function handle(raw) {
  const e = Event.parse(raw);
  switch (e.type) {
    case 'click': return `click at ${e.x},${e.y}`;
    case 'key': return `key ${e.code}`;
  }
}
console.log(handle({ type: 'click', x: 1, y: 2 }));
console.log(handle({ type: 'key', code: 'Enter' }));
console.log(Event.safeParse({ type: 'scroll' }).error.issues[0].code);

const Range = z
  .object({ from: z.number(), to: z.number() })
  .refine((r) => r.from <= r.to, { message: 'from must not exceed to', path: ['to'] });
console.log(Range.safeParse({ from: 5, to: 1 }).error.issues[0]);

// unknown keys are stripped by default; strict() rejects them
const User = z.object({ name: z.string() });
console.log(User.parse({ name: 'Ann', extra: 1 }), User.strict().safeParse({ name: 'Ann', extra: 1 }).success);
