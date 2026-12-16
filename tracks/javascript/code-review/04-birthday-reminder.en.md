---
title: "04 · Date reminders"
lang: en
track: javascript
kind: code-review
doc: task
slug: 04-birthday-reminder
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 04 · Date reminders 🟢

🌐 [Русский](04-birthday-reminder.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A reminder service. Requirements:

- The event date is a string `"YYYY-MM-DD"`: a calendar day without time or time zone.
- `addDays(date, n)` returns a **new** string in the same format.
- `isDue(date, today)` is `true` if the event day is today or earlier.
- The result does not depend on the server's time zone.

## Code

`birthday-reminder.js`:

```javascript
export function addDays(date, days) {
  const result = new Date(date)
  result.setDate(result.getDate() + days)
  return `${result.getFullYear()}-${result.getMonth()}-${result.getDate()}`
}

export function isDue(date, today) {
  return new Date(date) == new Date(today) || new Date(date) < new Date(today)
}

export function parseId(text) {
  const id = parseInt(text)
  if (id == NaN) {
    throw new Error('bad id')
  }
  return id
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 2 blockers and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Lines 2 and 3 · important · UTC and local time are mixed**

A `"YYYY-MM-DD"` string is parsed as midnight **UTC**, while `getDate`/`setDate` use **local** time. West of Greenwich that is already the previous day. Stay in UTC: `setUTCDate`, `getUTCDate`.

**PR comment:** "Parsed as UTC, read as local"

</details>

<details><summary>Problem 2</summary>

**Line 4 · blocker · the month is off by one**

`getMonth` returns 0–11, and there is no zero padding: `2026-2-16` instead of `2026-03-16`. The simplest is `toISOString().slice(0, 10)`.

**PR comment:** "Blocker: `getMonth` is zero-based, the date is wrong"

</details>

<details><summary>Problem 3</summary>

**Line 8 · blocker · today's event never fires**

`==` compares objects by reference, two `new Date` are always different. Strings in the `YYYY-MM-DD` format compare directly: `date <= today`.

**PR comment:** "Blocker: no reminder on the day itself"

</details>

<details><summary>Problem 4</summary>

**Line 12 · important · `parseInt` accepts junk**

`parseInt('12abc')` is `12`. For an identifier use `Number` and `Number.isInteger`.

**PR comment:** "`'12abc'` passes as 12"

</details>

<details><summary>Problem 5</summary>

**Line 13 · important · a comparison with `NaN` is always false**

`NaN` equals nothing, itself included. The error is never thrown. Use `Number.isNaN` or a `Number.isInteger` check.

**PR comment:** "`== NaN` never matches"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** Going past the end of a month (`31 + 1`) is not an error: `Date` carries the extra days into the next month and year.

</details>

<details><summary>Comments that do not count</summary>

`Temporal.PlainDate` models a calendar day without a zone directly; ask whether the target runtime supports it. The input string format is not validated.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/birthday-reminder.js](code/fixed/birthday-reminder.js), [code/tests/birthday-reminder.test.js](code/tests/birthday-reminder.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/birthday-reminder.test.js
```

</details>

<details><summary>Related materials</summary>

- [Strings, numbers, dates, regular expressions](../modules/08-strings-numbers-dates-regex/overview.en.md)
- [Types and values](../modules/02-types-and-values/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Date: date time string format](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date#date_time_string_format)
- [Number.isNaN](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Number/isNaN)

</details>
