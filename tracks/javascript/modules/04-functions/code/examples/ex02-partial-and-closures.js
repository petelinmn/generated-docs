/**
 * Example: partial application with bind and independent counters made by a factory.
 *
 * Module: javascript/04-functions (advanced)
 * Run: node examples/ex02-partial-and-closures.js
 */

const volume = (h, w, d) => h * w * d;
const volumeOfHeight10 = volume.bind(null, 10);
console.log('bind fixes leading arguments:', volumeOfHeight10(2, 3), 'length =', volumeOfHeight10.length);

const makeCounter = (step = 1) => {
  let c = 0;
  return () => (c += step);
};
const a = makeCounter();
const b = makeCounter(5);
console.log('independent counters:', a(), a(), b(), b(), a());

try { new makeCounter(); } catch (e) { console.log(`${e.name}: ${e.message}`); }
