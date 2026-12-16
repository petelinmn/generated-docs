---
title: "Quiz: instrumenting applications"
lang: en
track: observability
kind: module
doc: quiz
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
status: draft
updated: 2026-12-16
---

# Quiz: instrumenting applications

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What did `StartActivity` return without a listener?

- A) `null`
- B) An empty `Activity`
- C) An exception
- D) A string

<details><summary>Answer</summary>

**A.** Hence `?.`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does R in RED mean?

- A) Replica
- B) Rate
- C) Retry
- D) Resource

<details><summary>Answer</summary>

**B.** Requests per second.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where does Prometheus take metrics?

- A) From the code directly
- B) From the application's database
- C) From `/metrics`
- D) From logs

<details><summary>Answer</summary>

**C.** Pull.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is in the `le="0.5"` bucket?

- A) Only from 0.1 to 0.5
- B) Only 0.5
- C) Above 0.5
- D) All observations ≤ 0.5

<details><summary>Answer</summary>

**D.** Cumulative.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How does OpenTelemetry learn about your `Meter`?

- A) `AddMeter` with its name
- B) Always automatically
- C) By the assembly name
- D) Through `appsettings`

<details><summary>Answer</summary>

**A.** Explicit connection.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which metric name is right?

- A) `metric1`
- B) `shop_checkout_duration_seconds`
- C) `checkoutTimeMs_total_avg`
- D) `order_8731_time`

<details><summary>Answer</summary>

**B.** The unit in the name.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where is a span appropriate?

- A) On each loop iteration
- B) Nowhere
- C) Around an external call
- D) On each getter

<details><summary>Answer</summary>

**C.** Significant operations.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `_sum` record?

- A) The number of observations
- B) The maximum
- C) The number of buckets
- D) The sum of observations

<details><summary>Answer</summary>

**D.** `_count` is the number.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How not to waste time on expensive attributes?

- A) Check whether the data is needed
- B) Always compute
- C) Remove metrics
- D) Compute in another process

<details><summary>Answer</summary>

**A.** `IsAllDataRequested`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is wrong with `$"order {id}"` in a log?

- A) Nothing
- B) The structured field is lost
- C) It does not compile
- D) It is 0 ns slower

<details><summary>Answer</summary>

**B.** Use a message template.
→ [Expert](expert.en.md)

</details>
