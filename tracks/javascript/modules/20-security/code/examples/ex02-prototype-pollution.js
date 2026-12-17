/**
 * Example: prototype pollution through a naive merge and a safe version.
 *
 * Module: javascript/20-security (advanced)
 * Run: node examples/ex02-prototype-pollution.js
 */

function naiveMerge(target, source) {
  for (const key of Object.keys(source)) {
    if (source[key] && typeof source[key] === 'object') naiveMerge((target[key] ??= {}), source[key]);
    else target[key] = source[key];
  }
  return target;
}
naiveMerge({}, JSON.parse('{"__proto__": {"polluted": true}}'));
console.log('after the naive merge a new object has polluted =', {}.polluted);
delete Object.prototype.polluted; // clean up the damage of the demo

const BAD = new Set(['__proto__', 'constructor', 'prototype']);
function deepMerge(target, source) {
  for (const key of Object.keys(source)) {
    if (BAD.has(key)) continue;
    const v = source[key];
    if (v && typeof v === 'object' && !Array.isArray(v)) {
      if (!Object.hasOwn(target, key)) target[key] = {};
      deepMerge(target[key], v);
    } else {
      target[key] = v;
    }
  }
  return target;
}
deepMerge({}, JSON.parse('{"__proto__": {"polluted": true}}'));
console.log({}.polluted, deepMerge({ a: { b: 1 } }, { a: { c: 2 } }));
