---
title: "Quiz: date and time"
lang: en
track: csharp
kind: module
doc: quiz
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Quiz: date and time

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The type for a birthday?

<details><summary>Answer</summary>

`DateOnly`. A birthday has no time and no zone. → [Basics](basics.en.md)

</details>

## 2. 🟢 The type for a payment time?

<details><summary>Answer</summary>

`DateTimeOffset`. A payment is an instant, and the offset makes it unambiguous. → [Basics](basics.en.md)

</details>

## 3. 🟢 `TimeSpan.FromHours(36).Days`?

<details><summary>Answer</summary>

`1`. It is the whole days within the duration, not all of it. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which format goes between systems?

<details><summary>Answer</summary>

`O` with `InvariantCulture`. It keeps precision and does not depend on machine settings. → [Basics](basics.en.md)

</details>

## 5. 🟡 What is an ambiguous time?

<details><summary>Answer</summary>

A local time that happens twice when clocks move back. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you store a future call in Berlin time?

<details><summary>Answer</summary>

Local date and time plus `Europe/Berlin`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: `var took = DateTime.UtcNow - started;`

<details><summary>Answer</summary>

The system clock may be adjusted; use `Stopwatch`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why inject `TimeProvider`?

<details><summary>Answer</summary>

To control time in tests. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 `new DateTimeOffset(2026,1,1,12,0,0,TimeSpan.Zero) == new DateTimeOffset(2026,1,1,15,0,0,TimeSpan.FromHours(3))`?

<details><summary>Answer</summary>

`True`: instants are compared. The offset does not affect equality. → [Expert](expert.en.md)

</details>

## 10. 🔴 Are `DateTime` 12:00 `Utc` and 12:00 `Local` equal?

<details><summary>Answer</summary>

Yes, `Kind` is ignored. Only ticks are compared. → [Expert](expert.en.md)

</details>
