/**
 * Example: cancellation with AbortController, a bounded pool and retry.
 *
 * Module: javascript/12-promises-and-async-await (expert)
 * Run: node examples/ex03-timeout-pool-retry.js
 */

const sleep = (ms, v) => new Promise((r) => setTimeout(r, ms, v));

function withTimeout(fn, ms) {
  const ac = new AbortController();
  const t = setTimeout(() => ac.abort(new Error('timeout')), ms);
  return fn(ac.signal).finally(() => clearTimeout(t));
}
const work = (ms) => (signal) => new Promise((res, rej) => {
  const t = setTimeout(res, ms, 'done');
  signal.addEventListener('abort', () => { clearTimeout(t); rej(signal.reason); });
});
console.log(await withTimeout(work(5), 50));
try { await withTimeout(work(50), 5); } catch (e) { console.log(e.message); }

async function pool(items, n, fn) {
  const out = [];
  let i = 0;
  await Promise.all(Array.from({ length: n }, async () => {
    while (i < items.length) { const k = i++; out[k] = await fn(items[k]); }
  }));
  return out; // the order of results follows the order of items
}
async function retry(fn, times) {
  for (let i = 0; ; i++) {
    try { return await fn(); } catch (e) { if (i >= times) throw e; } // `return await` keeps the catch active
  }
}
const attempts = {};
const flaky = async (x) => {
  attempts[x] = (attempts[x] ?? 0) + 1;
  await sleep(1);
  if (x % 2 === 0 && attempts[x] < 2) throw new Error('retry ' + x);
  return x * 10;
};
console.log(await pool([1, 2, 3, 4], 2, (x) => retry(() => flaky(x), 2)), attempts);
