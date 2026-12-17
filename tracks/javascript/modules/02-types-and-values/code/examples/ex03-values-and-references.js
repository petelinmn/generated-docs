/**
 * Example: primitives are copied, objects are shared; spread makes a shallow copy.
 *
 * Module: javascript/02-types-and-values (basics)
 * Run: node examples/ex03-values-and-references.js
 */

let a = 1;
let b = a;
b++;
console.log('primitives:', a, b);

const original = { n: 1, inner: { x: 1 } };
const alias = original;
const shallow = { ...original };
const deep = structuredClone(original);
alias.n = 2;
shallow.inner.x = 99; // shared with the original: the copy is only one level deep
console.log('alias sees the change:', original.n === alias.n);
console.log('shallow copy keeps its own n:', shallow.n, 'but shares inner:', original.inner.x);
console.log('structuredClone is independent:', deep.inner.x);
