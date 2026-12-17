/** Solution to exercise 3. */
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
