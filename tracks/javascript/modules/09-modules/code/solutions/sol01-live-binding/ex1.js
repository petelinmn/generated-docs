/** Solution to exercise 1: node solutions/sol01-live-binding/ex1.js */
import { n, inc } from './state.js';
console.log(n); inc(); inc(); console.log(n);
try { n = 10; } catch (e) { console.log(e.name + ': ' + e.message); }
