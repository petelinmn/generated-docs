/** Solution to exercise 5. */
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
async function* pages(n) { for (let p = 1; p <= n; p++) { await sleep(1); yield { page: p, items: [p * 10, p * 10 + 1] }; } }
const all = []; for await (const { items } of pages(3)) all.push(...items); console.log(all);
async function* resource() { try { yield 1; yield 2; yield 3; } finally { console.log('released'); } }
for await (const v of resource()) { if (v === 2) break; }
