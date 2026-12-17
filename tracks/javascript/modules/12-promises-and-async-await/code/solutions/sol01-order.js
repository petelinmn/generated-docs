/** Solution to exercise 1. */
console.log('A');
setTimeout(() => console.log('D'), 0);
Promise.resolve().then(() => console.log('C'));
(async () => { console.log('B'); await null; console.log('C2'); })();
console.log('A2');
