---
title: "Exercises: date-fns"
lang: en
track: javascript
kind: library
doc: exercises
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Exercises: date-fns

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 In 30 days

**Task:** for December 4, 2026 print the date 30 days later in the format `yyyy-MM-dd` and a flag whether it is before January 1, 2027.

**Expected result:** `2027-01-03 false`.

<details><summary>Hint</summary>

`addDays`, `format`, `isBefore`.

</details>

<details><summary>Solution</summary>

```js
import { addDays, format, isBefore } from "date-fns";

const start = new Date(2026, 11, 4);
const later = addDays(start, 30);
console.log(format(later, "yyyy-MM-dd"), isBefore(later, new Date(2027, 0, 1)));
```

```text
2027-01-03 false
```

</details>

## 2. 🟡 Safe parsing

**Task:** write `toDate(text)`: it accepts `dd/MM/yyyy` and returns a `yyyy-MM-dd` string or `null` for an invalid date; check `04/12/2026`, `31/02/2026` and `abc`.

**Expected result:** `2026-12-04`, `null`, `null`.

<details><summary>Hint</summary>

`parse` with a reference date and `isValid`.

</details>

<details><summary>Solution</summary>

```js
import { format, isValid, parse } from "date-fns";

function toDate(text) {
  const d = parse(text, "dd/MM/yyyy", new Date(0));
  return isValid(d) ? format(d, "yyyy-MM-dd") : null;
}

console.log(toDate("04/12/2026"), toDate("31/02/2026"), toDate("abc"));
```

```text
2026-12-04 null null
```

</details>

## 3. 🔴 Business days

**Task:** count the business days (Mon–Fri) in December 2026: list the days of the month, filter out weekends and print the count and the first Friday.

**Expected result:** `23 2026-12-04`.

<details><summary>Hint</summary>

`eachDayOfInterval`, `isWeekend`, `getDay`.

</details>

<details><summary>Solution</summary>

```js
import { eachDayOfInterval, endOfMonth, format, getDay, isWeekend, startOfMonth } from "date-fns";

const month = new Date(2026, 11, 1);
const days = eachDayOfInterval({ start: startOfMonth(month), end: endOfMonth(month) });
const working = days.filter((d) => !isWeekend(d));
const firstFriday = days.find((d) => getDay(d) === 5);
console.log(working.length, format(firstFriday, "yyyy-MM-dd"));
```

```text
23 2026-12-04
```

</details>
