/** Solution to exercise 2. */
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
