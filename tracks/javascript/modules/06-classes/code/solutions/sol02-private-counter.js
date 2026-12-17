/** Solution to exercise 2. */
class Counter {
  #n = 0;
  inc() { return ++this.#n; }
  get value() { return this.#n; }
}
const c = new Counter();
console.log(c.inc(), c.inc(), c.value, Object.keys(c));
