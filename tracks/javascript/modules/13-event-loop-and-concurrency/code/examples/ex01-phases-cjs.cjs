/**
 * Example: the order of sync code, nextTick, microtasks, timers and setImmediate (CommonJS).
 *
 * Module: javascript/13-event-loop-and-concurrency (basics)
 * Run: node examples/ex01-phases-cjs.cjs
 */
console.log('A');
process.nextTick(() => console.log('B nextTick'));
Promise.resolve().then(() => console.log('C promise'));
queueMicrotask(() => console.log('D microtask'));
setTimeout(() => console.log('E timeout 0'), 0);
// from the main module the order of these two is not guaranteed: it depends on how fast the process started
setImmediate(() => console.log('F setImmediate'));
console.log('G');
