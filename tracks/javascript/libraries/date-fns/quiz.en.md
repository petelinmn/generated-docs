---
title: "Quiz: date-fns"
lang: en
track: javascript
kind: library
doc: quiz
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Quiz: date-fns

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What number is December in `new Date(2026, ?, 4)`?

- A) 1
- B) 11
- C) 12
- D) 10

<details><summary>Answer</summary>

**B.** Months in `Date` are counted from zero.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `parseISO("not a date")` return?

- A) Throws an error
- B) The current date
- C) `Invalid Date`
- D) `null`

<details><summary>Answer</summary>

**C.** Check `isValid`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Does `addDays(d, 1)` change the original `d`?

- A) Yes
- B) Only in strict mode
- C) Depends on the zone
- D) No, it returns a new `Date`

<details><summary>Answer</summary>

**D.** date-fns functions are pure.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which token is the month in `format`?

- A) `MM`
- B) `mm`
- C) `M` — minutes
- D) `mo`

<details><summary>Answer</summary>

**A.** `mm` is minutes.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is `differenceInCalendarDays` for 23:00 and 01:00 of the next day?

- A) −1
- B) 1
- C) 0
- D) 2

<details><summary>Answer</summary>

**B.** `differenceInDays` would give 0.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What day does the week start on by default in `startOfWeek`?

- A) Saturday
- B) Depends on the OS
- C) Sunday
- D) Monday

<details><summary>Answer</summary>

**C.** Changed with `{ weekStartsOn: 1 }`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `addMonths(new Date(2026, 0, 31), 1)` do?

- A) March 3
- B) Throws an error
- C) February 31
- D) Returns February 28

<details><summary>Answer</summary>

**D.** The day is clamped to the month's length.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you get Russian month names?

- A) `{ locale: ru }` from `date-fns/locale`
- B) `format.ru()`
- C) `setLocale("ru")`
- D) Impossible

<details><summary>Answer</summary>

**A.** The locale is a function option.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why may `new Date("2026-12-04")` and `parseISO("2026-12-04")` give different dates?

- A) Depends on the Node.js version
- B) The first is UTC midnight, the second local
- C) It is a bug
- D) Different calendars

<details><summary>Answer</summary>

**B.** Visible in zones west of UTC.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does `format(d, "YYYY-MM-DD")` throw?

- A) A locale is required
- B) The date is invalid
- C) `YYYY`/`DD` are the week-year and day of year
- D) Hyphens are forbidden

<details><summary>Answer</summary>

**C.** Use `yyyy` and `dd`.
→ [Expert theory](expert.en.md)

</details>
