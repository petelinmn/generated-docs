/**
 * Example: the iteration protocol by hand, a generator method and spread over an iterable.
 *
 * Module: javascript/11-iterators-and-generators (basics)
 * Run: node examples/ex01-custom-iterables.js
 */

class Countdown {
  constructor(n) { this.n = n; }
  *[Symbol.iterator]() { for (let i = this.n; i > 0; i--) yield i; }
}
console.log([...new Countdown(3)], Math.max(...new Countdown(4)));

// the same protocol written out: an object with next() and an iterator that is also iterable
const manual = {
  [Symbol.iterator]() {
    let i = 0;
    return { next: () => (i < 3 ? { value: i++, done: false } : { value: undefined, done: true }), return() { console.log('return() called'); return { done: true }; } };
  },
};
for (const v of manual) { if (v === 1) break; } // break calls return()
console.log(Array.from(manual), Object.fromEntries(new Map([['a', 1]])));
