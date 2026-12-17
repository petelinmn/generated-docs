/**
 * Example: how `this` is decided by the way of calling, and how to keep it.
 *
 * Module: javascript/04-functions (basics)
 * Run: node examples/ex01-this-rules.js
 */

const counter = {
  n: 0,
  inc() { return ++this.n; },
  arrow: () => typeof this, // arrow: `this` of the module, not of the object
};

console.log('method call:', counter.inc());

const lost = counter.inc;
try { lost(); } catch (e) { console.log('detached:', `${e.name}: ${e.message}`); }

console.log('bind:', counter.inc.bind(counter)());
console.log('call:', counter.inc.call({ n: 10 }));
console.log('apply:', counter.inc.apply({ n: 20 }, []));
console.log('arrow `this` in a module:', counter.arrow());
