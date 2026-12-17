/**
 * Example: closures in a loop with var and let.
 *
 * Module: javascript/03-scopes-and-hoisting (basics)
 * Run: node examples/ex02-loop-closures.js
 */

const withVar = [];
for (var i = 0; i < 3; i++) withVar.push(() => i);

const withLet = [];
for (let j = 0; j < 3; j++) withLet.push(() => j);

const withIife = [];
for (var k = 0; k < 3; k++) withIife.push(((n) => () => n)(k));

console.log('var :', withVar.map((f) => f()));
console.log('let :', withLet.map((f) => f()));
console.log('iife:', withIife.map((f) => f()));
