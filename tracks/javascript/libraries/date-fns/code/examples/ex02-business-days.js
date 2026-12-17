/**
 * Example: intervals, weekends and calendar boundaries.
 *
 * Library: javascript/date-fns (advanced)
 * Run: npm install   # once
 *      node examples/ex02-business-days.js
 */

import { differenceInCalendarDays, eachDayOfInterval, endOfMonth, format, getDay, isWeekend, startOfMonth } from 'date-fns';

const month = new Date(2026, 11, 1);
const days = eachDayOfInterval({ start: startOfMonth(month), end: endOfMonth(month) });
const working = days.filter((d) => !isWeekend(d));
const firstFriday = days.find((d) => getDay(d) === 5);
console.log(working.length, format(firstFriday, 'yyyy-MM-dd'));
console.log('days in the interval:', days.length, '| calendar days to the new year:', differenceInCalendarDays(new Date(2027, 0, 1), new Date(2026, 11, 25)));
