/**
 * Example: generators as coroutines: next(x), return(), throw(), async generators and cleanup.
 *
 * Module: javascript/11-iterators-and-generators (expert)
 * Run: node examples/ex03-two-way-generators.js
 */

function* avg() {
  let sum = 0, n = 0;
  while (true) { const x = yield n ? sum / n : undefined; sum += x; n++; }
}
const a = avg();
a.next(); // runs to the first yield
console.log(a.next(10).value, a.next(20).value, a.next(60).value);

function* guarded() {
  try { yield 1; yield 2; } catch (e) { console.log('caught inside:', e.message); yield 'recovered'; } finally { console.log('cleanup'); }
}
const g = guarded();
console.log(g.next(), g.throw(new Error('boom')), g.next());

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
async function* pages(n) { for (let p = 1; p <= n; p++) { await sleep(1); yield { page: p, items: [p * 10, p * 10 + 1] }; } }
const all = [];
for await (const { items } of pages(3)) all.push(...items);
console.log(all);

async function* resource() { try { yield 1; yield 2; yield 3; } finally { console.log('released'); } }
for await (const v of resource()) { if (v === 2) break; } // break runs finally
