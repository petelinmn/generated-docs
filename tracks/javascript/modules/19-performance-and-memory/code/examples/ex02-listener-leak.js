/**
 * Example: a listener leak and the fix with AbortSignal.
 *
 * Module: javascript/19-performance-and-memory (advanced)
 * Run: node examples/ex02-listener-leak.js
 */

import { EventEmitter } from 'node:events';

const bus = new EventEmitter();
const leaky = () => { bus.on('data', () => {}); }; // added on every "request", never removed
for (let i = 0; i < 3; i++) leaky();
console.log('leaked listeners after 3 requests:', bus.listenerCount('data'));
bus.removeAllListeners('data');

const controllers = [];
for (let i = 0; i < 3; i++) {
  const ctl = new AbortController();
  const handler = () => {};
  bus.on('data', handler);
  ctl.signal.addEventListener('abort', () => bus.off('data', handler), { once: true });
  controllers.push(ctl);
}
console.log('before:', bus.listenerCount('data'));
controllers.forEach((c) => c.abort());
console.log('after:', bus.listenerCount('data'));

// the same idea built in: events.on / once accept a signal, and addListener limits warn at 10+
