/** Solution to exercise 1. */
function kind(x) {
  if (x === null) return 'null';
  if (Array.isArray(x)) return 'array';
  if (Number.isNaN(x)) return 'nan';
  return typeof x;
}
console.log(kind(null), kind([]), kind(NaN), kind(10n), kind(() => {}));
