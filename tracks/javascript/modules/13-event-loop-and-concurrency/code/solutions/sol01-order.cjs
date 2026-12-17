/** Solution to exercise 1 (CommonJS): node solutions/sol01-order.cjs */
console.log('A');
process.nextTick(() => console.log('B'));
Promise.resolve().then(() => console.log('C'));
queueMicrotask(() => console.log('D'));
setTimeout(() => console.log('E'), 0);
console.log('F');
