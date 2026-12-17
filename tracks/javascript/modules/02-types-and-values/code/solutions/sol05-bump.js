/** Solution to exercise 5: return a new object instead of mutating the argument. */
const bump = (o) => ({ ...o, n: o.n + 1 });
const a = { n: 1 };
const b = bump(a);
console.log(a.n, b.n, a === b, { n: 1 } === { n: 1 });
