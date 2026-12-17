/**
 * Example: calendar arithmetic in UTC and how local time can surprise.
 *
 * Module: javascript/08-strings-numbers-dates-regex (advanced)
 * Run: node examples/ex02-dates-in-utc.js
 */

const daysInMonth = (y, m) => new Date(Date.UTC(y, m + 1, 0)).getUTCDate();
const addDays = (d, n) => new Date(d.getTime() + n * 864e5);
console.log(daysInMonth(2024, 1), daysInMonth(2023, 1), daysInMonth(2024, 11));
console.log(addDays(new Date(Date.UTC(2024, 1, 28)), 2).toISOString().slice(0, 10));

// a date-only ISO string is UTC, a date-time without an offset is local time
console.log(new Date('2024-05-17').toISOString(), '| months are zero-based:', new Date(2024, 0, 31).getMonth());
console.log('invalid date:', new Date('nope').getTime(), String(new Date('nope')));
