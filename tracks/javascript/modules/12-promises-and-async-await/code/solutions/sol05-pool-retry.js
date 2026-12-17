/** Solution to exercise 5. */
async function pool(items, n, fn) {
  const out = [];
  let i = 0;
  await Promise.all(Array.from({ length: n }, async () => { while (i < items.length) { const k = i++; out[k] = await fn(items[k]); } }));
  return out;
}
const attempts = {};
const flaky = async (x) => { attempts[x] = (attempts[x] ?? 0) + 1; if (x % 2 === 0 && attempts[x] < 2) throw new Error('retry ' + x); return x * 10; };
async function retry(fn, times) { for (let i = 0; ; i++) { try { return await fn(); } catch (e) { if (i >= times) throw e; } } }
console.log(await pool([1, 2, 3, 4], 2, (x) => retry(() => flaky(x), 2)), attempts);
