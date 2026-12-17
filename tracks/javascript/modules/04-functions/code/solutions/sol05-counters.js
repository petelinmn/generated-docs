/** Solution to exercise 5. */
const makeCounter = (step = 1) => { let c = 0; return () => (c += step); };
const a = makeCounter(), b = makeCounter(5);
console.log(a(), a(), b(), b(), a());
try { new makeCounter(); } catch (e) { console.log(e.name + ': ' + e.message); }
