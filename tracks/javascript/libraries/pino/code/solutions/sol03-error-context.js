/** Solution to exercise 3. */
import pino from 'pino';
const out = [];
const log = pino({ base: null, timestamp: false }, { write: (s) => out.push(s) });
log.child({ reqId: 'r9' }).error({ err: new Error('db down') }, 'request failed');
const rec = JSON.parse(out[0]);
console.log(rec.reqId, rec.err.message, rec.err.type, rec.level);
