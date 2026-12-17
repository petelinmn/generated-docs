/** Solution to exercise 1. */
import pino from 'pino';
const out = [];
const log = pino({ base: null, timestamp: false }, { write: (s) => out.push(s.trimEnd()) });
log.info({ port: 3000 }, 'ready');
log.child({ reqId: 'r1' }).info('handled');
console.log(out.join('\n'));
