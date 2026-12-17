/**
 * Example: the order of synchronous code, microtasks and timers.
 *
 * Module: javascript/12-promises-and-async-await (basics)
 * Run: node examples/ex01-event-loop-order.js
 */

console.log('A');
setTimeout(() => console.log('D (timer)'), 0);
Promise.resolve().then(() => console.log('C (microtask)'));
queueMicrotask(() => console.log('C1 (queueMicrotask)'));
process.nextTick(() => console.log('B1 (nextTick: in an ES module promise jobs go first, in CommonJS it is the other way round)'));
(async () => { console.log('B (sync part of async)'); await null; console.log('C2 (after await)'); })();
console.log('A2');
