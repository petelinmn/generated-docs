/**
 * Example: a barrel file and lazy loading with import().
 *
 * Module: javascript/09-modules (advanced)
 * Run: node examples/ex02-barrel-and-lazy/main.js
 */
import * as api from './index.js';
import Counter from './math.js';

console.log(Object.keys(api), api.Counter === Counter, 'default' in api);

console.log('before');
const a = await import('./heavy.js');
console.log(a.default());
const b = await import('./heavy.js');
console.log('evaluated once, same namespace:', a === b);
