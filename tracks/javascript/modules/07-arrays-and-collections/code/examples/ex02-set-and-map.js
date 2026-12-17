/**
 * Example: Set algebra, Map with object keys and counting words.
 *
 * Module: javascript/07-arrays-and-collections (advanced)
 * Run: node examples/ex02-set-and-map.js
 */

const A = new Set(['js', 'node', 'web']);
const B = new Set(['web', 'css', 'js']);
console.log([...A.intersection(B)], [...A.difference(B)], [...A.union(B)], A.isSubsetOf(A.union(B)));

const counts = new Map();
for (const w of 'to be or not to be'.split(' ')) counts.set(w, (counts.get(w) ?? 0) + 1);
console.log([...counts].sort((a, b) => b[1] - a[1]));

const key = { id: 1 };
const byObject = new Map([[key, 'value']]);
console.log('object key works:', byObject.get(key), 'a copy does not:', byObject.get({ id: 1 }));

console.log('NaN is a valid Set member:', new Set([NaN, NaN]).size, '| -0 and +0 are one key:', new Set([0, -0]).size);
