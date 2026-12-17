/**
 * Example: counting with an object and with Map; ordering rules of keys.
 *
 * Module: javascript/05-objects-and-prototypes (basics)
 * Run: node examples/ex04-keys-order-and-counting.js
 */

const freq = {};
for (const ch of 'abracadabra') freq[ch] = (freq[ch] ?? 0) + 1;
console.log(Object.entries(freq).sort((a, b) => b[1] - a[1]));

// integer-like keys come first in ascending order: a classic surprise
console.log(Object.keys({ b: 1, 2: 1, a: 1, 1: 1 }));
console.log([...new Map([['b', 1], [2, 1], ['a', 1], [1, 1]]).keys()]);
