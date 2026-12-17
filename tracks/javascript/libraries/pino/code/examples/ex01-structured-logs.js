/**
 * Example: structured records, child loggers and redaction, written to an in-memory destination.
 *
 * Library: javascript/pino (basics)
 * Run: npm install   # once
 *      node examples/ex01-structured-logs.js
 */

import pino from 'pino';

const out = [];
const dest = { write: (s) => out.push(s.trimEnd()) }; // any object with write() is a destination
const log = pino({ base: null, timestamp: false, redact: { paths: ['password', 'card.number'], remove: true } }, dest);

log.info({ port: 3000 }, 'ready');
log.child({ reqId: 'r1' }).info('handled');
log.info({ user: 'ann', password: 'p', card: { number: '1234' } }, 'payment');
log.debug('below the default level: not written');
console.log(out.join('\n'));
