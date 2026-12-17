/** Solution to exercise 1. */
class Countdown { constructor(n) { this.n = n; } *[Symbol.iterator]() { for (let i = this.n; i > 0; i--) yield i; } }
console.log([...new Countdown(3)], Math.max(...new Countdown(4)));
