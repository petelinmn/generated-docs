/**
 * Example: keeping the loop responsive: a sum split into chunks with setImmediate, and unref().
 *
 * Module: javascript/13-event-loop-and-concurrency (advanced)
 * Run: node examples/ex02-chunked-work.js
 */

setInterval(() => console.log('never printed'), 1000).unref(); // does not keep the process alive

const sumChunked = (n, chunk = 1e5) => new Promise((res) => {
  let i = 0, s = 0;
  (function step() {
    const end = Math.min(i + chunk, n);
    for (; i < end; i++) s += i;
    if (i < n) setImmediate(step); // let timers and I/O run between chunks
    else res(s);
  })();
});

let ticks = 0;
const iv = setInterval(() => ticks++, 1);
const total = await sumChunked(5e6);
clearInterval(iv);
console.log(total, 'the timer fired during the computation:', ticks > 0);
