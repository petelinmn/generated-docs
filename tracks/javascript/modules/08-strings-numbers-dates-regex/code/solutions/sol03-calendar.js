/** Solution to exercise 3. */
const daysInMonth = (y, m) => new Date(Date.UTC(y, m + 1, 0)).getUTCDate();
const addDays = (d, n) => new Date(d.getTime() + n * 864e5);
console.log(daysInMonth(2024, 1), daysInMonth(2023, 1), daysInMonth(2024, 11), addDays(new Date(Date.UTC(2024, 1, 28)), 2).toISOString().slice(0, 10));
