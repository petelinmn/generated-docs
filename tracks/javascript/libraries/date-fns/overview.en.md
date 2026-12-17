---
title: "date-fns"
lang: en
track: javascript
kind: library
doc: overview
slug: date-fns
part: 2
levels: [1, 2, 3, 4, 5]
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-17
---

# date-fns

🌐 [Русский](overview.ru.md) · **English**

> date-fns is a set of small pure functions for working with dates in JavaScript: formatting, parsing, arithmetic, comparison, intervals.

## In short

The built-in `Date` is mutable, counts months from zero and interprets strings in different ways. date-fns adds functions over ordinary `Date`s: each returns a new value and is imported separately, so only what is needed reaches the bundle.

## Key ideas

- Functions are pure: `addDays(d, 1)` returns a new `Date`.
- `format`/`parse` use tokens (`yyyy-MM-dd HH:mm`); `YYYY` and `DD` are an error.
- `parseISO` + `isValid` instead of `new Date(string)`.
- `differenceInDays` and `differenceInCalendarDays` count differently.
- Locales are imported from `date-fns/locale`.
- Time zones are a separate topic: `Date` stores a moment in time, not a zone.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| Date arithmetic and formatting in an app | date-fns |
| Only display with a zone | `Intl.DateTimeFormat` |
| The language's new date API | `Temporal` (when available in your environment) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | formatting and parsing, adding and subtracting, comparing, differences |
| [2. Advanced theory](advanced.en.md) | period boundaries, intervals, locales, time zones and `Date` pitfalls |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript date-fns level 6` |

## Related materials

- [02 · Types and values](../../modules/02-types-and-values/overview.en.md)
- [08 · Strings, numbers, dates, regular expressions](../../modules/08-strings-numbers-dates-regex/overview.en.md)
