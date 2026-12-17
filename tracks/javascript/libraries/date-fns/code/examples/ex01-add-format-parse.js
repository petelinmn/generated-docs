/**
 * Example: arithmetic, formatting and safe parsing with date-fns.
 *
 * Library: javascript/date-fns (basics)
 * Run: npm install   # once
 *      node examples/ex01-add-format-parse.js
 */

import { addDays, addMonths, format, isBefore, isValid, parse } from 'date-fns';

const start = new Date(2026, 11, 4); // months are zero-based: December
const later = addDays(start, 30);
console.log(format(later, 'yyyy-MM-dd'), isBefore(later, new Date(2027, 0, 1)));
console.log('month end is clamped:', format(addMonths(new Date(2026, 0, 31), 1), 'yyyy-MM-dd'));

function toDate(text) {
  const d = parse(text, 'dd/MM/yyyy', new Date(0)); // the reference date fills the missing parts
  return isValid(d) ? format(d, 'yyyy-MM-dd') : null;
}
console.log(toDate('04/12/2026'), toDate('31/02/2026'), toDate('abc'));
