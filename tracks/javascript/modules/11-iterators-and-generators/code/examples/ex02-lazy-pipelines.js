/**
 * Example: infinite generators, take, chunk and iterator helpers.
 *
 * Module: javascript/11-iterators-and-generators (advanced)
 * Run: node examples/ex02-lazy-pipelines.js
 */

function* fib() { let [a, b] = [0, 1]; while (true) { yield a; [a, b] = [b, a + b]; } }
function* take(n, it) { if (n <= 0) return; let i = 0; for (const v of it) { yield v; if (++i >= n) return; } }
function* chunk(it, size) {
  let buf = [];
  for (const v of it) { buf.push(v); if (buf.length === size) { yield buf; buf = []; } }
  if (buf.length) yield buf;
}
console.log([...take(8, fib())].join(' '));
console.log([...chunk([1, 2, 3, 4, 5], 2)]);
console.log(fib().filter((x) => x % 2 === 0).take(5).toArray()); // iterator helpers (Node 22+)
