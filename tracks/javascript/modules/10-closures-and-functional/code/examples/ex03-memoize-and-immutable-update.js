/**
 * Example: memoization with several arguments and structural sharing in immutable updates.
 *
 * Module: javascript/10-closures-and-functional (expert)
 * Run: node examples/ex03-memoize-and-immutable-update.js
 */

function memoize(fn) {
  const cache = new Map();
  return (...args) => {
    const k = JSON.stringify(args); // fits only arguments that serialize without loss
    if (!cache.has(k)) cache.set(k, fn(...args));
    return cache.get(k);
  };
}
let calls = 0;
const add = memoize((a, b) => { calls++; return a + b; });
console.log(add(1, 2), add(1, 2), add(2, 1), 'calls =', calls);

const setIn = (obj, [k, ...rest], v) => ({ ...obj, [k]: rest.length ? setIn(obj[k] ?? {}, rest, v) : v });
const state = { user: { name: 'A', tags: ['x'] }, theme: { dark: false } };
const next = setIn(state, ['user', 'name'], 'B');
console.log(next.user.name, state.user.name, 'untouched branches shared:', next.theme === state.theme, next.user.tags === state.user.tags);
