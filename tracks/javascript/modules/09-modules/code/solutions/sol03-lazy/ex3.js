/** Solution to exercise 3: node solutions/sol03-lazy/ex3.js */
const load = () => import('./heavy.js');
console.log('before');
const a = await load(); console.log(a.default());
const b = await load(); console.log(a === b);
