/** Solution to exercise 3: a fixed tolerance only fits values of the order of one. */
const almostEqual = (a, b) => Math.abs(a - b) < Number.EPSILON;
console.log(almostEqual(0.1 + 0.2, 0.3), almostEqual(1, 1.1));
