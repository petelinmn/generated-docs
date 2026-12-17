/** Solution to exercise 2. */
import pino from 'pino';
const out = [];
const log = pino(
  { base: null, timestamp: false, redact: { paths: ['password', 'card.number'], remove: true } },
  { write: (s) => out.push(s.trimEnd()) },
);
log.info({ user: 'ann', password: 'p', card: { number: '1234' } }, 'payment');
console.log(out[0]);
