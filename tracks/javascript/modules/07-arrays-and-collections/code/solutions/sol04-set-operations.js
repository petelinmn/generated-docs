/** Solution to exercise 4. */
const A = new Set(['js', 'node', 'web']), B = new Set(['web', 'css', 'js']);
console.log([...A.intersection(B)], [...A.difference(B)], [...A.union(B)]);
