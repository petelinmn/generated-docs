/** Solution to exercise 1. */
import { addDays, format, isBefore } from 'date-fns';
const start = new Date(2026, 11, 4);
const later = addDays(start, 30);
console.log(format(later, 'yyyy-MM-dd'), isBefore(later, new Date(2027, 0, 1)));
