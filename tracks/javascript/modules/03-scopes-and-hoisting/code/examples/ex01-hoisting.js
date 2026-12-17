/**
 * Example: var is hoisted as undefined, a function declaration entirely, let/const/class stay in the TDZ.
 *
 * Module: javascript/03-scopes-and-hoisting (basics)
 * Run: node examples/ex01-hoisting.js
 */

console.log(typeof a, a); // undefined undefined
var a = 1;
console.log(f()); // ok
function f() { return 'ok'; }

const attempt = (fn) => {
  try { fn(); } catch (e) { console.log(`${e.name}: ${e.message}`); }
};
attempt(() => { console.log(l1); let l1 = 1; });
attempt(() => { console.log(c1); const c1 = 1; });
attempt(() => new K());
class K {}
