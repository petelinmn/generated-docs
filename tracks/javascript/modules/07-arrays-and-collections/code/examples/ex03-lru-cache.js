/**
 * Example: an LRU cache built on the insertion order of Map.
 *
 * Module: javascript/07-arrays-and-collections (expert)
 * Run: node examples/ex03-lru-cache.js
 */

export class Lru {
  #cap;
  #map = new Map();
  constructor(cap) { this.#cap = cap; }
  get(k) {
    if (!this.#map.has(k)) return undefined;
    const v = this.#map.get(k);
    this.#map.delete(k); // re-insert: the key becomes the most recent
    this.#map.set(k, v);
    return v;
  }
  set(k, v) {
    this.#map.delete(k);
    this.#map.set(k, v);
    if (this.#map.size > this.#cap) this.#map.delete(this.#map.keys().next().value); // the oldest key is first
    return this;
  }
  keys() { return [...this.#map.keys()]; }
}

if (import.meta.main) {
  const c = new Lru(2);
  c.set('a', 1).set('b', 2);
  c.get('a');
  c.set('c', 3);
  console.log(c.keys(), c.get('b'));
}
