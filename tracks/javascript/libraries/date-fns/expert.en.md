---
title: "date-fns: expert"
lang: en
track: javascript
kind: library
doc: expert
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# date-fns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15, date-fns 4.4.0.

## Reference

| Group | Functions |
|---|---|
| Formatting and parsing | `format`, `formatDistance`, `formatDuration`, `parse`, `parseISO`, `isValid` |
| Adding/subtracting | `addDays`, `addWeeks`, `addMonths`, `addYears`, `addHours`, `addMinutes`, `subDays` and others |
| Comparing | `isBefore`, `isAfter`, `isEqual`, `isSameDay`, `isWithinInterval`, `compareAsc`, `compareDesc` |
| Differences | `differenceInDays`, `differenceInCalendarDays`, `differenceInHours`, `differenceInMonths`, `intervalToDuration` |
| Boundaries | `startOf*` / `endOf*` (`Day`, `Week`, `Month`, `Year`) |
| Intervals | `eachDayOfInterval`, `eachWeekOfInterval`, `eachMonthOfInterval` |
| Getters | `getDay`, `getWeek`, `getDaysInMonth`, `isLeapYear`, `isWeekend` |
| Locales and fp | `date-fns/locale`, `date-fns/fp` |

> ⚠️ Check: this list gives an overview by group and does not replace the full list of date-fns functions — check the "Functions" section of the documentation.

## Internals

Each function is a separate module with a pure implementation over `Date`; there is no common wrapper. That is why a bundler drops unused functions (tree-shaking), and the result is always a new `Date` object.

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const d = new Date(2026, 11, 4);
const e = addDays(d, 1);
console.log(d === e, format(d, "dd"), format(e, "dd"));

const m = new Date(2026, 11, 4);
m.setDate(m.getDate() + 1);          // the native Date mutates
console.log(format(m, "dd"));
```

```text
false 04 05
05
```

## Gotchas

- **`Date` is mutable**, date-fns is not; mixing `setDate` and `addDays` causes confusion.
- **`new Date("2026-12-04")` and `parseISO`** give different moments in zones other than UTC.
- **An invalid date** (`new Date("x")`) does not fail until you call `format`:

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const bad = new Date("x");
console.log(isValid(bad));
try {
  format(bad, "yyyy");
} catch (e) {
  console.log(e.name, "-", e.message);
}
console.log(isValid(new Date(2026, 1, 31)), format(new Date(2026, 1, 31), "yyyy-MM-dd"));   // JS Date rolls Feb 31 over
```

```text
false
RangeError - Invalid time value
true 2026-03-03
```

- **JavaScript "rolls over" nonexistent dates**: `new Date(2026, 1, 31)` is March 3, not an error; `parse` strictly rejects such a string.
- **`differenceInDays` is truncated down**: check whether you need the calendar variant.
- **The tokens `YYYY`/`DD`** are forbidden by default so you do not get the week-year instead of the year.
- **Daylight saving time**: a "day" is not always 24 hours; `addDays` works by the calendar rather than adding 24 hours.

## Trade-offs and alternatives

- **Luxon**, **Day.js**, **Moment** — object APIs; Moment is legacy and in maintenance mode.
- **`Temporal`** — a new built-in API with types for dates, times and zones; as it arrives in environments it will become the main choice.
- **`Intl.DateTimeFormat`** — built-in formatting with a locale and a zone, no dependencies.

## Interview questions

<details><summary>1. Why are months counted from zero in `new Date(2026, 11, 4)`?</summary>

That is how the built-in `Date` works: months 0–11. `11` is December; it is a common source of bugs, and `parseISO("2026-12-04")` avoids it.

→ [basics](basics.en.md#core-functions)

</details>

<details><summary>2. How does `parseISO` differ from `new Date(string)`?</summary>

A date-only string is parsed by `new Date` as UTC midnight and by `parseISO` as local midnight; so a date may "shift" by a day.

→ [advanced](advanced.en.md#time-zones)

</details>

<details><summary>3. What does `parseISO` return for an invalid string?</summary>

`Invalid Date`; check `isValid`. Formatting functions throw `RangeError` on it.

→ [basics](basics.en.md#parsing-dates)

</details>

<details><summary>4. How does `differenceInDays` differ from `differenceInCalendarDays`?</summary>

The first counts full 24-hour spans, the second — changes of calendar day: 23:00 and 01:00 of the next day — 0 versus 1.

→ [basics](basics.en.md#comparing-and-differences)

</details>

<details><summary>5. What does `addMonths(January 31, 1)` give?</summary>

The last day of February (28 or 29): the day of month is clamped to the month's length.

→ [basics](basics.en.md#adding-and-subtracting)

</details>

<details><summary>6. Why does `format(d, "YYYY-MM-DD")` throw?</summary>

`YYYY` and `DD` are the week-year and day-of-year tokens; date-fns forbids using them by mistake: use `yyyy` and `dd`.

→ [advanced](advanced.en.md#format-tokens)

</details>

<details><summary>7. Do date-fns functions mutate the original date?</summary>

No: each returns a new `Date` (unlike `setDate` and other `Date` methods).

→ [expert](expert.en.md#internals)

</details>

<details><summary>8. What day does the week start on in `startOfWeek`?</summary>

Sunday by default; for Monday use `{ weekStartsOn: 1 }` (or a locale).

→ [advanced](advanced.en.md#period-boundaries)

</details>

<details><summary>9. How do you get Russian month names?</summary>

`import { ru } from "date-fns/locale"` and the option `{ locale: ru }` in `format`, `formatDistance`.

→ [advanced](advanced.en.md#locales)

</details>

<details><summary>10. Why is date-fns good for tree-shaking?</summary>

Each function is a separate export: the bundler includes only the used ones, unlike a monolithic object.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Strings, numbers, dates, regex](../../modules/08-strings-numbers-dates-regex/overview.en.md)

## Sources

- [date-fns: documentation](https://date-fns.org/docs/Getting-Started)
- [date-fns: format](https://date-fns.org/docs/format)
- [MDN: Date](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date)
- [MDN: Intl.DateTimeFormat](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/DateTimeFormat)
