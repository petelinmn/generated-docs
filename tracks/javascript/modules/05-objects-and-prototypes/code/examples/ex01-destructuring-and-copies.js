/**
 * Example: destructuring, spread, shallow vs deep copy.
 *
 * Module: javascript/05-objects-and-prototypes (basics)
 * Run: node examples/ex01-destructuring-and-copies.js
 */

const source = { id: 1, user: { name: 'Ann' }, tags: ['a', 'b', 'c'], created: new Date(0) };
const { id, user: { name }, tags: [first, ...others], role = 'guest' } = source;
console.log(id, name, first, others, role);

const shallow = { ...source };
shallow.user.name = 'changed';
console.log('shallow copy shares nested objects:', source.user.name);

const deep = structuredClone({ user: { name: 'Ann' }, created: new Date(0) });
deep.user.name = 'changed';
console.log('structuredClone keeps Date and is independent:', deep.created instanceof Date, deep.user.name);
