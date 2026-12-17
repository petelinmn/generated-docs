/** Solution to exercise 1. */
const src = [5, 3, 5, 10, 1, 3];
const result = [...new Set(src)].toSorted((a, b) => a - b);
console.log(result, src);
