/** Solution to exercise 3. */
const v = []; for (var a = 0; a < 3; a++) v.push(() => a);
const l = []; for (let b = 0; b < 3; b++) l.push(() => b);
const w = []; for (var c = 0; c < 3; c++) w.push(((n) => () => n)(c));
console.log(v.map((f) => f()), l.map((f) => f()), w.map((f) => f()));
