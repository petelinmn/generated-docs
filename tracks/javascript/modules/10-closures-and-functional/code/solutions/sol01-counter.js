/** Solution to exercise 1. */
function makeCounter(step = 1) { let n = 0; return { inc: () => (n += step), reset: () => { n = 0; }, get: () => n }; }
const c = makeCounter(5); c.inc(); c.inc(); console.log(c.get()); c.reset(); console.log(c.get());
const other = makeCounter(); other.inc(); console.log(other.get(), c.get());
