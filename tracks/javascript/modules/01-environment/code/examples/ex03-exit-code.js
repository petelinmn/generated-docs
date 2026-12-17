/**
 * Example: process.exitCode and values of process.env.
 *
 * Module: javascript/01-environment (advanced)
 * Run: N=5 node examples/ex03-exit-code.js; echo "exit=$?"
 */

const n = process.env.N ?? '5';
console.log('process.env values are strings:', JSON.stringify(n + 1), 'but', Number(n) + 1, 'as a number');
console.log('done');
process.exitCode = 3; // the process ends normally, the shell sees 3
