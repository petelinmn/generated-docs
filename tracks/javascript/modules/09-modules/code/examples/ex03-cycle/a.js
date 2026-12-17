/**
 * Example: a cyclic import that works because the value is read later.
 *
 * Module: javascript/09-modules (expert)
 * Run: node examples/ex03-cycle/a.js
 */
import { getA } from './b.js';

export const a = 'A';
console.log('a.js:', getA());
