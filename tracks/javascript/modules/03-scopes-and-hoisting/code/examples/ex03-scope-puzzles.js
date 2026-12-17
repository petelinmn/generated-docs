/**
 * Example: module scope and the scope of default parameters.
 *
 * Module: javascript/03-scopes-and-hoisting (advanced)
 * Run: node examples/ex03-scope-puzzles.js
 */

var gv = 1;
let gl = 2;
console.log('module scope does not touch globalThis:', globalThis.gv, globalThis.gl, '(use node -e to see 1 undefined)');

// the closure in a default value is created in the parameter scope; `var a` in the body is another variable
const result = ((a, b = () => a) => {
  var a = 2;
  return [a, b()];
})(1);
console.log('body a and the closure result:', result);

// shadowing: the inner let hides the outer one only inside the block
const x = 'outer';
{
  const x = 'inner';
  console.log(x);
}
console.log(x);
