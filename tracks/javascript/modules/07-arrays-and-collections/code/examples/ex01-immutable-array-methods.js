/**
 * Example: non-mutating array methods (toSorted, with, toSpliced) and what sort() does by default.
 *
 * Module: javascript/07-arrays-and-collections (basics)
 * Run: node examples/ex01-immutable-array-methods.js
 */

const src = [5, 3, 5, 10, 1, 3];
console.log([...new Set(src)].toSorted((a, b) => a - b), src);
console.log('default sort is textual:', [10, 9, 1].toSorted());

const items = ['a', 'b', 'c'];
console.log(items.with(1, 'X'), items.toSpliced(0, 1), items.toSpliced(1, 0, 'Z'), items);

const people = [{ n: 'Ann', age: 30 }, { n: 'Bob', age: 25 }, { n: 'Cy', age: 30 }];
console.log(Object.groupBy(people, (p) => p.age));
console.log(people.findLast((p) => p.age === 30)?.n, people.at(-1).n);
