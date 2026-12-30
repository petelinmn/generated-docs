---
title: "Quiz: Stream processing"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink and Spark Structured Streaming (from the documentation)"
status: draft
updated: 2026-12-30
---

# Quiz: Stream processing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why windows?

- A) for compression
- B) to get totals over an endless stream
- C) for encryption
- D) for schemas

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is event time?

<details><summary>Answer</summary>

When the fact happened.

</details>

## 3. 🟢 Into which window of size 5 does time 12 fall?

<details><summary>Answer</summary>

10–15.

</details>

## 4. 🟢 What does a watermark say?

<details><summary>Answer</summary>

No earlier events are expected.

</details>

## 5. 🟡 What does raising the allowed lateness give?

<details><summary>Answer</summary>

More complete, but later and more state.

</details>

## 6. 🟡 Why did window 0–5 give 15 with waiting 0?

<details><summary>Answer</summary>

It closed before the late ones arrived.

</details>

## 7. 🟡 Which window for a user's "visits"?

<details><summary>Answer</summary>

Session.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a phone clock in the future accepted as is

<details><summary>Answer</summary>

The watermark jumps and the others become late.

</details>

## 9. 🔴 How to get exactly-once in a sink database?

<details><summary>Answer</summary>

An idempotent upsert or a transaction with the position.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design a live sales counter

<details><summary>Key points of a good answer</summary>

- windows by event time;
- a watermark from measured delays;
- deduplication;
- updatable results and a nightly reconciliation.

</details>
