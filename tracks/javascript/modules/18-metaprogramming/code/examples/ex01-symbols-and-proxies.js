/**
 * Example: symbol keys, a counting Proxy with Reflect and a read-only view.
 *
 * Module: javascript/18-metaprogramming (basics)
 * Run: node examples/ex01-symbols-and-proxies.js
 */

const ID = Symbol('id');
const user = { name: 'Ann', [ID]: 42 };
console.log(Object.keys(user), JSON.stringify(user), user[ID], Reflect.ownKeys(user).length);

const counts = {};
const watched = new Proxy({ a: 1, b: 2 }, {
  get(t, k, r) { counts[k] = (counts[k] ?? 0) + 1; return Reflect.get(t, k, r); },
});
watched.a; watched.a; watched.b;
console.log(counts);

const readonly = (obj) => new Proxy(obj, {
  set() { throw new TypeError('read-only'); },
  deleteProperty() { throw new TypeError('read-only'); },
});
const cfg = readonly({ port: 80, nested: { x: 1 } });
console.log(cfg.port);
try { cfg.port = 1; } catch (e) { console.log(e.message); }
try { delete cfg.port; } catch (e) { console.log(e.message); }
cfg.nested.x = 2; // the view is shallow
console.log('nested stays mutable:', cfg.nested.x);
