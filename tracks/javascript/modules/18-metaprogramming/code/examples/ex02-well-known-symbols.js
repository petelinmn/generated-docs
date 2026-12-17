/**
 * Example: Symbol.toPrimitive, Symbol.iterator, Symbol.toStringTag and Symbol.hasInstance.
 *
 * Module: javascript/18-metaprogramming (advanced)
 * Run: node examples/ex02-well-known-symbols.js
 */

class Money {
  constructor(c, cur) { this.c = c; this.cur = cur; }
  [Symbol.toPrimitive](hint) { return hint === 'string' ? `${(this.c / 100).toFixed(2)} ${this.cur}` : this.c; }
  get [Symbol.toStringTag]() { return 'Money'; }
}
const m = new Money(1999, 'USD');
console.log(`${m}`, m + 1, m > 1000, String(m), Object.prototype.toString.call(m));

class Even { static [Symbol.hasInstance](n) { return n % 2 === 0; } }
console.log(2 instanceof Even, 3 instanceof Even);

const range = { from: 1, to: 3, *[Symbol.iterator]() { for (let i = this.from; i <= this.to; i++) yield i; } };
console.log([...range]);
