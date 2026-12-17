/**
 * Example: a median-of-runs micro-benchmark and a look at memory usage.
 *
 * Module: javascript/19-performance-and-memory (basics)
 * Run: node examples/ex01-measuring.js
 */

function median(fn, runs, warmup = 3) {
  for (let i = 0; i < warmup; i++) fn(); // let the JIT see the function first
  const times = [];
  for (let i = 0; i < runs; i++) {
    const t0 = performance.now();
    fn();
    times.push(performance.now() - t0);
  }
  times.sort((a, b) => a - b);
  return times[Math.floor(times.length / 2)];
}

let calls = 0;
const sumLoop = () => { calls++; let s = 0; for (let i = 0; i < 1e5; i++) s += i; return s; };
const m = median(sumLoop, 5);
console.log(typeof m, m >= 0, 'calls =', calls);

const before = process.memoryUsage().heapUsed;
const big = Array.from({ length: 1e5 }, (_, i) => ({ i }));
const after = process.memoryUsage().heapUsed;
console.log('allocating 100k objects grew the heap:', after - before > 0, '| kept alive:', big.length);

// array methods vs a plain loop: measure, do not guess
const data = Array.from({ length: 1e5 }, (_, i) => i);
console.log('reduce  median ms >= 0:', median(() => data.reduce((a, b) => a + b, 0), 7) >= 0);
console.log('for     median ms >= 0:', median(() => { let s = 0; for (const x of data) s += x; return s; }, 7) >= 0);
