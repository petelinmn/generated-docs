/**
 * Example: defaults, rest, the arguments object and the parseInt trap.
 *
 * Module: javascript/04-functions (basics)
 * Run: node examples/ex03-function-forms.js
 */

function declared(a, b = a * 2, ...rest) {
  return { a, b, rest, args: arguments.length, length: declared.length };
}
console.log(declared(1));
console.log(declared(1, undefined, 3, 4)); // undefined triggers the default, null would not

const parsed = ['1', '2', '3'].map(parseInt); // the classic trap: map passes the index as the radix
console.log('map(parseInt):', parsed, 'vs map(Number):', ['1', '2', '3'].map(Number));

const fact = (n) => (n <= 1n ? 1n : n * fact(n - 1n));
console.log('20! =', fact(20n));
