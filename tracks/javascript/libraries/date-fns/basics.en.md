---
title: "date-fns: basics"
lang: en
track: javascript
kind: library
doc: basics
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# date-fns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Node.js 24.15, date-fns 4.4.0 (ESM), with `TZ=UTC` unless stated otherwise.

## Installation

```console
npm install date-fns
```

## Core functions

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const d = new Date(2026, 11, 4, 10, 30);          // months are 0-based: 11 is December
console.log(format(d, "yyyy-MM-dd HH:mm"));
console.log(format(addDays(d, 30), "yyyy-MM-dd"));
console.log(differenceInDays(new Date(2026, 11, 25), d));
console.log(isBefore(d, new Date(2027, 0, 1)), isAfter(d, new Date(2027, 0, 1)));
```

```text
2026-12-04 10:30
2027-01-03
20
true false
```

`format(date, "yyyy-MM-dd HH:mm")` formats by tokens; `addDays`, `subDays`, `addMonths` and others return a new date. In `new Date(year, month, day)` the month is counted from zero.

## Parsing dates

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
console.log(parseISO("2026-12-04T10:30:00Z").toISOString());
console.log(isValid(parseISO("not a date")), String(parseISO("not a date")));
console.log(format(parse("04/12/2026", "dd/MM/yyyy", new Date()), "yyyy-MM-dd"));
console.log(isValid(parse("31/02/2026", "dd/MM/yyyy", new Date())));
```

```text
2026-12-04T10:30:00.000Z
false Invalid Date
2026-12-04
false
```

- `parseISO` parses ISO-8601; on an invalid string it returns `Invalid Date`, so check `isValid`.
- `parse(string, format, referenceDate)` parses by tokens; a nonexistent date (February 31) gives `Invalid Date`.

## Format tokens

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
console.warn = () => {};          // date-fns also warns on stderr; keep the output short
const d = new Date(2026, 11, 4);
console.log(format(d, "EEEE, d MMMM yyyy"), "|", format(d, "yy-M-d"), "|", format(d, "QQQ"), "|", format(d, "'week' w"));
try {
  format(d, "YYYY-MM-DD");
} catch (e) {
  console.log(e.name, "-", e.message.split(" for ")[0]);
}
```

```text
Friday, 4 December 2026 | 26-12-4 | Q4 | week 49
RangeError - Use `yyyy` instead of `YYYY` (in `YYYY-MM-DD`)
```

The main tokens: `yyyy` year, `MM` month, `dd` day, `HH` hours (0–23), `mm` minutes, `ss` seconds, `EEEE` weekday, `MMMM` month name. `YYYY` and `DD` are the week-year and day-of-year tokens: date-fns throws an error on them by default.

## Adding and subtracting

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
console.log(format(addMonths(new Date(2026, 0, 31), 1), "yyyy-MM-dd"));      // Jan 31 + 1 month
console.log(format(addMonths(new Date(2028, 0, 31), 1), "yyyy-MM-dd"));      // leap year
console.log(format(subDays(new Date(2026, 2, 1), 1), "yyyy-MM-dd"));

const a = new Date(2026, 11, 4, 23, 0);
const b = new Date(2026, 11, 5, 1, 0);
console.log(differenceInDays(b, a), differenceInCalendarDays(b, a));      // 2 hours apart, different calendar days
```

```text
2026-02-28
2028-02-29
2026-02-28
0 1
```

`addMonths(January 31, 1)` does not leave the month — the result is the end of February. The last line shows the difference between `differenceInDays` (full days) and `differenceInCalendarDays` (a change of calendar day).

## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Strings, numbers, dates, regex](../../modules/08-strings-numbers-dates-regex/overview.en.md)

## Sources

- [date-fns: documentation](https://date-fns.org/docs/Getting-Started)
- [date-fns: format (token table)](https://date-fns.org/docs/format)
- [date-fns: parseISO](https://date-fns.org/docs/parseISO)
