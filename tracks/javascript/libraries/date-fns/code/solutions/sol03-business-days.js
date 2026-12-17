/** Solution to exercise 3. */
import { eachDayOfInterval, endOfMonth, format, getDay, isWeekend, startOfMonth } from 'date-fns';
const month = new Date(2026, 11, 1);
const days = eachDayOfInterval({ start: startOfMonth(month), end: endOfMonth(month) });
const working = days.filter((d) => !isWeekend(d));
const firstFriday = days.find((d) => getDay(d) === 5);
console.log(working.length, format(firstFriday, 'yyyy-MM-dd'));
