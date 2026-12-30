---
title: "Quiz: Dates, time and time zones"
lang: en
track: python
kind: module
doc: quiz
slug: 11b-dates-and-time
part: 1
tags: [python, datetime, timezones, zoneinfo]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Quiz: Dates, time and time zones

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a naive `datetime`?

- A) without microseconds
- B) without zone information
- C) a date only
- D) always UTC

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `date(2027, 1, 5) - date(2026, 12, 29)` print?

<details><summary>Answer</summary>

```text
7 days, 0:00:00
```

</details>

## 3. 🟢 Why may `ZoneInfo` fail on Windows?

<details><summary>Answer</summary>

There is no system zone database: the `tzdata` package is needed.

</details>

## 4. 🟢 What does `astimezone` change?

<details><summary>Answer</summary>

The representation, not the instant.

</details>

## 5. 🟡 What is the difference of two Berlin `12:00` on 28 and 29 March 2026?

<details><summary>Answer</summary>

`1 day, 0:00:00`, although 23 hours passed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) Past events are conveniently stored in UTC.
- [ ] B) `replace(tzinfo=…)` converts time into a zone.
- [ ] C) In autumn one local hour repeats.
- [ ] D) An equality comparison of naive and aware raises.

<details><summary>Answer</summary>

**A, C.** `replace` only sticks a zone on; `==` returns `False`.

</details>

## 7. 🟡 What do you store for a meeting "in half a year at 10:00 Berlin"?

<details><summary>Answer</summary>

The local time and `Europe/Berlin`.

</details>

## 8. 🔴 What does `timedelta(seconds=-1).seconds` print?

<details><summary>Answer</summary>

```text
86399
```

→ [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug: `elapsed = (datetime.now() - start).seconds`

<details><summary>Answer</summary>

Days and microseconds are lost, the clock may be changed. Use `time.monotonic()`.

</details>

## 10. 🔴 How do you make a function that uses "now" testable?

<details><summary>Answer</summary>

Pass the instant as an argument.

</details>
