/**
 * Example: a live binding; an importer cannot assign to an imported name.
 *
 * Module: javascript/09-modules (basics)
 * Run: node examples/ex01-live-binding/main.js
 */
import { n, inc } from './state.js';
import * as ns from './state.js';

console.log(n);
inc();
inc();
console.log(n, ns.n);
try { n = 10; } catch (e) { console.log(`${e.name}: ${e.message}`); }
