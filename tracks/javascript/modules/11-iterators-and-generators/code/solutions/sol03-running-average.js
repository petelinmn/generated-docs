/** Solution to exercise 3. */
function* avg() { let sum = 0, n = 0; while (true) { const x = yield n ? sum / n : undefined; sum += x; n++; } }
const a = avg(); a.next(); console.log(a.next(10).value, a.next(20).value, a.next(60).value);
