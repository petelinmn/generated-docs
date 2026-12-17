/**
 * Example: Promise.all, allSettled, race, any and promisify.
 *
 * Module: javascript/12-promises-and-async-await (advanced)
 * Run: node examples/ex02-combinators.js
 */

const sleep = (ms, v) => new Promise((r) => setTimeout(r, ms, v));

const promisify = (fn) => (...a) => new Promise((res, rej) => fn(...a, (err, v) => (err ? rej(err) : res(v))));
const readLater = (cb) => setTimeout(() => cb(null, 'data'), 1);
const failLater = (cb) => setTimeout(() => cb(new Error('cb failed')), 1);
console.log(await promisify(readLater)());
try { await promisify(failLater)(); } catch (e) { console.log(e.message); }

const res = await Promise.allSettled([sleep(2, 'a'), Promise.reject(new Error('bad')), sleep(1, 'c')]);
console.log(res.filter((r) => r.status === 'fulfilled').map((r) => r.value), res.filter((r) => r.status === 'rejected').map((r) => r.reason.message));

console.log('race:', await Promise.race([sleep(20, 'slow'), sleep(1, 'fast')]));
console.log('any:', await Promise.any([Promise.reject(new Error('x')), sleep(1, 'first success')]));
try { await Promise.any([Promise.reject(new Error('x'))]); } catch (e) { console.log(e.constructor.name, e.errors.length); }
