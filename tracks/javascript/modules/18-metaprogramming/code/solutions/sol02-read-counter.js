/** Solution to exercise 2. */
const counts = {};
const watched = new Proxy({ a: 1, b: 2 }, { get(t, k, r) { counts[k] = (counts[k] ?? 0) + 1; return Reflect.get(t, k, r); } });
watched.a; watched.a; watched.b; console.log(counts);
