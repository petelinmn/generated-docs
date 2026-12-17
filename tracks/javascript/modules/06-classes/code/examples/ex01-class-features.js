/**
 * Example: fields, private members, accessors, static members and static blocks.
 *
 * Module: javascript/06-classes (basics)
 * Run: node examples/ex01-class-features.js
 */

class Counter {
  static #created = 0;
  static get created() { return Counter.#created; }
  static { Counter.#created = 0; } // static initialization block

  #n = 0;
  step = 1;

  constructor() { Counter.#created++; }
  inc() { return (this.#n += this.step); }
  get value() { return this.#n; }
  set value(v) { if (v < 0) throw new RangeError('negative'); this.#n = v; }
  static isCounter(x) { return #n in x; } // brand check
}

const c = new Counter();
console.log(c.inc(), c.inc(), c.value, Object.keys(c), Counter.created);
console.log('brand check:', Counter.isCounter(c), Counter.isCounter({}));
try { c.value = -1; } catch (e) { console.log(`${e.name}: ${e.message}`); }
