/** Solution to exercise 2: node solutions/sol02-barrel/ex2.js */
import * as api from './index.js';
import Counter from './math.js';
console.log(Object.keys(api), api.Counter === Counter, 'default' in api);
