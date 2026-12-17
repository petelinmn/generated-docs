/**
 * Example: report which runtime, module format and arguments the script runs with.
 *
 * Module: javascript/01-environment (basics)
 * Run: node examples/ex01-runtime-report.js one two
 */

console.log('node', process.version);
console.log('module format:', typeof require === 'undefined' ? 'ESM' : 'CommonJS');
console.log('file:', import.meta.filename.split(/[\\/]/).pop());
console.log('user arguments:', process.argv.slice(2));
console.log('strict mode:', (function () { return this === undefined; })());
