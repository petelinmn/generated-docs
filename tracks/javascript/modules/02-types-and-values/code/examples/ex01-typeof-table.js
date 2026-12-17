/**
 * Example: what typeof says about different values, and a function that fixes its blind spots.
 *
 * Module: javascript/02-types-and-values (basics)
 * Run: node examples/ex01-typeof-table.js
 */

export function kind(x) {
  if (x === null) return 'null';
  if (Array.isArray(x)) return 'array';
  if (Number.isNaN(x)) return 'nan';
  return typeof x;
}

if (import.meta.main) {
  const values = [undefined, null, 42, NaN, 10n, 'text', Symbol('s'), [], {}, () => {}, new Date()];
  for (const v of values) {
    console.log(String(typeof v).padEnd(10), kind(v).padEnd(10), typeof v === kind(v) ? '' : '<- differs');
  }
}
