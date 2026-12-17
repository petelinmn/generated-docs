/** Solution to exercise 4. */
function withTimeout(fn, ms) { const ac = new AbortController(); const t = setTimeout(() => ac.abort(new Error('timeout')), ms); return fn(ac.signal).finally(() => clearTimeout(t)); }
const work = (ms) => (signal) => new Promise((res, rej) => { const t = setTimeout(res, ms, 'done'); signal.addEventListener('abort', () => { clearTimeout(t); rej(signal.reason); }); });
console.log(await withTimeout(work(5), 50));
try { await withTimeout(work(50), 5); } catch (e) { console.log(e.message); }
