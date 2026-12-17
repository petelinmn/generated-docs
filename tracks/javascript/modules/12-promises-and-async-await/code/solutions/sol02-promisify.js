/** Solution to exercise 2. */
function readLater(cb) { setTimeout(() => cb(null, 'data'), 1); }
function failLater(cb) { setTimeout(() => cb(new Error('cb failed')), 1); }
const promisify = (fn) => (...a) => new Promise((res, rej) => fn(...a, (err, v) => (err ? rej(err) : res(v))));
console.log(await promisify(readLater)());
try { await promisify(failLater)(); } catch (e) { console.log(e.message); }
