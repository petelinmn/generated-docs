/** Solution to exercise 3. */
const counter = { n: 0, inc() { return ++this.n; } };
const lost = counter.inc;
try { lost(); } catch (e) { console.log(e.name + ': ' + e.message); }
const bound = counter.inc.bind(counter);
const wrapped = () => counter.inc();
console.log(bound(), wrapped());
