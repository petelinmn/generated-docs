---
title: "date-fns: advanced"
lang: en
track: javascript
kind: library
doc: advanced
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# date-fns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15, date-fns 4.4.0.

## Period boundaries

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const d = new Date(2026, 11, 4, 15, 45);       // a Friday
console.log(format(startOfDay(d), "yyyy-MM-dd HH:mm"));
console.log(format(startOfWeek(d), "yyyy-MM-dd EEE"), format(startOfWeek(d, { weekStartsOn: 1 }), "yyyy-MM-dd EEE"));
console.log(format(startOfMonth(d), "yyyy-MM-dd"), format(endOfMonth(d), "yyyy-MM-dd HH:mm"));
```

```text
2026-12-04 00:00
2026-11-29 Sun 2026-11-30 Mon
2026-12-01 2026-12-31 23:59
```

`startOfDay`, `startOfWeek`, `startOfMonth`, `endOfMonth` and similar set period boundaries. The week starts on Sunday by default: for Monday use `{ weekStartsOn: 1 }`.

## Intervals

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const start = new Date(2026, 11, 1);
const end = new Date(2026, 11, 4);
console.log(eachDayOfInterval({ start, end }).map((d) => format(d, "dd")));
console.log(isWithinInterval(new Date(2026, 11, 2), { start, end }), isWithinInterval(new Date(2026, 11, 9), { start, end }));

const dur = intervalToDuration({ start: new Date(2026, 0, 1), end: new Date(2026, 2, 15, 6) });
console.log(dur);
console.log(formatDuration(dur));
```

```text
[ '01', '02', '03', '04' ]
true false
{ months: 2, days: 14, hours: 6 }
2 months 14 days 6 hours
```

`eachDayOfInterval` lists the days, `isWithinInterval` checks membership (the bounds are included), `intervalToDuration` turns an interval into an object `{ years, months, days, ... }`, and `formatDuration` into text.

## Locales

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
import { ru, enUS } from "date-fns/locale";
const d = new Date(2026, 11, 4);
console.log(format(d, "d MMMM yyyy, EEEE", { locale: ru }));
console.log(format(d, "d MMMM yyyy, EEEE", { locale: enUS }));
console.log(formatDistance(new Date(2026, 11, 4), new Date(2026, 11, 1), { addSuffix: true }));
console.log(formatDistance(new Date(2026, 11, 4), new Date(2026, 11, 1), { addSuffix: true, locale: ru }));
```

```text
4 декабря 2026, пятница
4 December 2026, Friday
in 3 days
через 3 дня
```

A locale is imported from `date-fns/locale` and passed with the option `{ locale }` to `format`, `formatDistance` and other functions.

## Time zones

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
// the same strings, different meaning
const utc = new Date("2026-12-04");            // date-only ISO string: parsed as UTC midnight
const local = parseISO("2026-12-04");          // date-only ISO string: parsed as local midnight
console.log(utc.toISOString(), "|", local.toISOString());
console.log(utc.getDate(), local.getDate());
```

```text
2026-12-04T00:00:00.000Z | 2026-12-04T05:00:00.000Z
3 4
```

The strings are identical but the meaning differs: `new Date("2026-12-04")` is midnight UTC, `parseISO("2026-12-04")` is local midnight. In the `America/New_York` zone the first "slips" to the previous day. `Date` stores a moment in time (milliseconds since the epoch), not a zone: calculations in a given zone need separate tools (`Intl.DateTimeFormat` with `timeZone` or the `@date-fns/tz` package).

> ⚠️ Check: the `@date-fns/tz` package and its API were not run in this material; check the documentation before use.

## The functional variant

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
import { addDays as addDaysFp } from "date-fns/fp";
console.log(format(addDaysFp(3)(new Date(2026, 11, 4)), "yyyy-MM-dd"));
console.log(typeof addDays, typeof addDaysFp);
```

```text
2026-12-07
function function
```

`date-fns/fp` holds the same functions in a "curried" form (arguments in reverse order) — handy for composition.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [08 · Strings, numbers, dates, regex](../../modules/08-strings-numbers-dates-regex/overview.en.md)

## Sources

- [date-fns: documentation](https://date-fns.org/docs/Getting-Started)
- [date-fns: Time zones](https://github.com/date-fns/tz)
- [MDN: Date](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date)
