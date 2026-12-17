import { a } from './a.js';

// reading `a` here at the top level would hit the TDZ: a.js has not run its body yet
export const getA = () => a;
console.log('b.js loaded');
