/** Solution to exercise 2. */
import { format, isValid, parse } from 'date-fns';
function toDate(text) {
  const d = parse(text, 'dd/MM/yyyy', new Date(0));
  return isValid(d) ? format(d, 'yyyy-MM-dd') : null;
}
console.log(toDate('04/12/2026'), toDate('31/02/2026'), toDate('abc'));
