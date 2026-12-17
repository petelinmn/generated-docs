/** Solution to exercise 1. */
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
const m = median(() => { calls++; let s = 0; for (let i = 0; i < 1e5; i++) s += i; return s; }, 5);
console.log(typeof m, m >= 0, calls);
