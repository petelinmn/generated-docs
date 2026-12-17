/**
 * Example: function composition, currying and partial application.
 *
 * Module: javascript/10-closures-and-functional (advanced)
 * Run: node examples/ex02-pipe-and-currying.js
 */

const pipe = (...fns) => (x) => fns.reduce((v, f) => f(v), x);
const compose = (...fns) => (x) => fns.reduceRight((v, f) => f(v), x);
const slug = pipe((s) => s.trim(), (s) => s.toLowerCase(), (s) => s.replace(/\s+/g, '-'));
console.log(slug('  Hello Big World '), compose((x) => x + 1, (x) => x * 2)(5));

const curry = (fn) => function curried(...args) {
  return args.length >= fn.length ? fn(...args) : (...more) => curried(...args, ...more);
};
const add3 = curry((a, b, c) => a + b + c);
console.log(add3(1)(2)(3), add3(1, 2)(3), add3(1)(2, 3));
