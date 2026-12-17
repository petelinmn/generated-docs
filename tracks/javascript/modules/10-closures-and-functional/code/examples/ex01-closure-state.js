/**
 * Example: private state in closures: counter factory, once, debounce-like guard.
 *
 * Module: javascript/10-closures-and-functional (basics)
 * Run: node examples/ex01-closure-state.js
 */

function makeCounter(step = 1) {
  let n = 0; // lives as long as the returned functions do
  return { inc: () => (n += step), reset: () => { n = 0; }, get: () => n };
}
const a = makeCounter(5);
const b = makeCounter();
a.inc(); a.inc(); b.inc();
console.log(a.get(), b.get());

const once = (fn) => {
  let done = false, result;
  return (...args) => (done ? result : ((done = true), (result = fn(...args))));
};
const init = once(() => { console.log('initializing'); return 42; });
console.log(init(), init());
