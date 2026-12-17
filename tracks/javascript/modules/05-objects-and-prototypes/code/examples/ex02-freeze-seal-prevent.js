/**
 * Example: what freeze, seal and preventExtensions allow (in strict mode).
 *
 * Module: javascript/05-objects-and-prototypes (advanced)
 * Run: node examples/ex02-freeze-seal-prevent.js
 */

const attempt = (label, fn) => {
  try { fn(); console.log(label.padEnd(10), 'ok'); } catch (e) { console.log(label.padEnd(10), e.constructor.name); }
};
const variants = {
  frozen: Object.freeze({ a: 1 }),
  sealed: Object.seal({ a: 1 }),
  nonExtensible: Object.preventExtensions({ a: 1 }),
};
for (const [name, o] of Object.entries(variants)) {
  console.log(`-- ${name}`);
  attempt('change a', () => { o.a = 2; });
  attempt('add b', () => { o.b = 1; });
  attempt('delete a', () => { delete o.a; });
}
