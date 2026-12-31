---
title: "Quiz: 08 · Time series"
lang: en
track: pandas
kind: module
doc: quiz
slug: 08-time-series
part: 2
tags: [pandas, time-series, timezones, rolling-window, resampling]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Time series

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Revenue by months is needed, dates are in the index. What do you choose?

- A) `rolling(30).sum()`
- B) `resample("MS").sum()`
- C) `shift(30)`
- D) `cumsum()`

<details>
<summary>Answer</summary>


**B.** A gives a value for every day. → [Basics](basics.en.md)


</details>

## 2. 🟢 How do you parse `03/04/2026` as the third of April?

<details>
<summary>Answer</summary>


`format="%d/%m/%Y"`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why are the first six values of `rolling(7).mean()` empty?

<details>
<summary>Answer</summary>


There are fewer than seven rows in the window. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is `shift(7)` for with daily data?

<details>
<summary>Answer</summary>


To compare with the same day of the previous week. → [Basics](basics.en.md)


</details>

## 5. 🟢 A month after 31 January?

<details>
<summary>Answer</summary>


With `DateOffset(months=1)` it is 28 February. → [Basics](basics.en.md)


</details>

## 6. 🟡 Days are missing in the data. Which window is right for "the last two days"?

<details>
<summary>Answer</summary>


`rolling("2D")`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Time is written in UTC but without a zone. How do you get Riga time?

<details>
<summary>Answer</summary>


`tz_localize("UTC")`, then `tz_convert("Europe/Riga")`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How do zero and `NaN` for a missing day differ?

<details>
<summary>Answer</summary>


"There were no sales" and "there is no data". → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why can `rolling(center=True)` not be a feature for a forecast?

<details>
<summary>Answer</summary>


The window contains future values. → [Expert](expert.en.md)


</details>

## 10. 🔴 Old code divided integer dates by 10⁹ and broke on pandas 3. Why?

<details>
<summary>Answer</summary>


The precision is now microseconds and not nanoseconds. → [Expert](expert.en.md)


</details>
