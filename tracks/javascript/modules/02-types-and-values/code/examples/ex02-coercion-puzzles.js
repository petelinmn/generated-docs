/**
 * Example: implicit conversions that surprise. Change a line and compare with your guess.
 *
 * Module: javascript/02-types-and-values (expert)
 * Run: node examples/ex02-coercion-puzzles.js
 */

const puzzles = {
  "[10, 9, 1].sort()": [10, 9, 1].sort(),
  "[] + {}": [] + {},
  "'5' - 3": '5' - 3,
  "'5' + 3": '5' + 3,
  "null >= 0": null >= 0,
  "null == 0": null == 0,
  "undefined == null": undefined == null,
  "0.1 + 0.2 === 0.3": 0.1 + 0.2 === 0.3,
  "JSON.stringify({ a: undefined, b: NaN })": JSON.stringify({ a: undefined, b: NaN }),
  "[1, 2, 3] + ''": [1, 2, 3] + '',
  "{ n: 1 } === { n: 1 }": ({ n: 1 }) === ({ n: 1 }),
};
for (const [expr, value] of Object.entries(puzzles)) console.log(expr.padEnd(42), '->', value);
