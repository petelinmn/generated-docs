---
title: "Quiz: Data pipelines"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Quiz: Data pipelines

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why is analytics moved out of the application database?

- A) databases cannot do `GROUP BY`
- B) heavy queries disturb work and there is no history
- C) SQL requires it
- D) to store data twice

<details><summary>Answer</summary>

**B.** Databases can aggregate, but reports compete with orders for resources.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does an "idempotent load" mean?

<details><summary>Answer</summary>

A rerun for the same period gives the same result.

</details>

## 3. 🟢 Where is data transformed in ELT?

<details><summary>Answer</summary>

Inside the warehouse, after loading raw data.

</details>

## 4. 🟢 What is a mart?

<details><summary>Answer</summary>

A table prepared for particular questions.

</details>

## 5. 🟡 What does a repeated `load_append` for the same day produce?

<details><summary>Answer</summary>

Two identical rows: the total in the mart doubles.

</details>

## 6. 🟡 Yesterday's revenue is needed by morning. Batch or stream?

<details><summary>Answer</summary>

Batch: seconds change nothing, and streaming costs more.

</details>

## 7. 🟡 Find the mistake: `DELETE` and `INSERT` without a transaction

<details><summary>Answer</summary>

A failure between them leaves an empty period; readers may see it even without a failure.

</details>

## 8. 🟡 An API returned a bad format. Retry?

<details><summary>Answer</summary>

No: the error is permanent. Set aside and report.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How to get an "exactly once" result with repeated delivery?

<details><summary>Answer</summary>

By an idempotent write by key or a shared transaction of the result and the read position.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design morning revenue from three sources

<details><summary>Key points of a good answer</summary>

- a raw layer for each source;
- a date parameter and a time zone;
- atomic period replacement;
- checks and an alert;
- recomputation for late data.

</details>
