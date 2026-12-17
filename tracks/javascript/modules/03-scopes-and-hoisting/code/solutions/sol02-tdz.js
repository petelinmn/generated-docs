/** Solution to exercise 2. */
const t = (f) => { try { f(); } catch (e) { console.log(e.name + ': ' + e.message); } };
t(() => { console.log(l1); let l1 = 1; });
t(() => { console.log(c1); const c1 = 1; });
t(() => new K()); class K {}
