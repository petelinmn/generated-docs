/** Solution to exercise 2. */
function* fib() { let [a, b] = [0, 1]; while (true) { yield a; [a, b] = [b, a + b]; } }
function* take(n, it) { if (n <= 0) return; let i = 0; for (const v of it) { yield v; if (++i >= n) return; } }
console.log([...take(8, fib())].join(' '));
