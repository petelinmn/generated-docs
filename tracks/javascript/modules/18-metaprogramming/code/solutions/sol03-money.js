/** Solution to exercise 3. */
class Money { constructor(c, cur) { this.c = c; this.cur = cur; } [Symbol.toPrimitive](hint) { return hint === 'string' ? `${(this.c / 100).toFixed(2)} ${this.cur}` : this.c; } }
const m = new Money(1999, 'USD'); console.log(`${m}`, m + 1, m > 1000, String(m));
