/**
 * Example: error serialization with request context and a custom level threshold.
 *
 * Library: javascript/pino (advanced)
 * Run: npm install   # once
 *      node examples/ex02-errors-and-levels.js
 */

import pino from 'pino';

const out = [];
const log = pino({ base: null, timestamp: false, level: 'warn' }, { write: (s) => out.push(s) });
log.info('dropped: below warn');
log.child({ reqId: 'r9' }).error({ err: new Error('db down') }, 'request failed');
const rec = JSON.parse(out[0]);
console.log(rec.reqId, rec.err.message, rec.err.type, rec.level, 'records written:', out.length);
console.log('stack is kept:', rec.err.stack.startsWith('Error: db down'));
