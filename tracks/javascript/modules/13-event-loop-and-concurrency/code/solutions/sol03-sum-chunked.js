/** Solution to exercise 3. */
const sumChunked = (n, chunk = 1e5) => new Promise((res) => { let i = 0, s = 0; (function step() { const end = Math.min(i + chunk, n); for (; i < end; i++) s += i; if (i < n) setImmediate(step); else res(s); })(); });
let ticks = 0; const iv = setInterval(() => ticks++, 1);
const total = await sumChunked(5e6); clearInterval(iv);
console.log(total, ticks > 0);
