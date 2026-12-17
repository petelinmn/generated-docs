/** Solution to exercise 1. */
const sum = (...nums) => nums.reduce((a, b) => a + b, 0);
const sumWithBase = (base = 0, ...nums) => base + sum(...nums);
console.log(sum(1, 2, 3), sum(), sumWithBase(10, 1, 2), sumWithBase());
