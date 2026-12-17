/** Solution to exercise 3. */
const o = { n: { v: 1 }, d: new Date(0) };
const shallow = { ...o }; shallow.n.v = 99;
console.log(o.n.v);
const o2 = { n: { v: 1 }, d: new Date(0) };
const deep = structuredClone(o2); deep.n.v = 99;
console.log(o2.n.v, deep.d instanceof Date);
