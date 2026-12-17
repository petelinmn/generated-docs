/** Solution to exercise 4. */
function* fib() { let [a, b] = [0, 1]; while (true) { yield a; [a, b] = [b, a + b]; } }
function* chunk(it, size) { let buf = []; for (const v of it) { buf.push(v); if (buf.length === size) { yield buf; buf = []; } } if (buf.length) yield buf; }
console.log([...chunk([1, 2, 3, 4, 5], 2)]);
console.log(fib().filter((x) => x % 2 === 0).take(5).toArray());
