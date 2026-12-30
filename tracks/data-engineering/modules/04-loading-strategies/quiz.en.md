---
title: "Quiz: Loading strategies"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Quiz: Loading strategies

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a watermark?

- A) a file signature
- B) the boundary of loaded data
- C) a kind of index
- D) a date format

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Does a query by `updated_at` see a hard delete?

<details><summary>Answer</summary>

No: the row is gone.

</details>

## 3. 🟢 What does an upsert do?

<details><summary>Answer</summary>

Inserts or updates by key.

</details>

## 4. 🟢 When is a full load appropriate?

<details><summary>Answer</summary>

When the table is small and fits the window.

</details>

## 5. 🟡 Why was order 4 lost?

<details><summary>Answer</summary>

Committed later with a time earlier than the mark.

</details>

## 6. 🟡 What makes a load with overlap safe?

<details><summary>Answer</summary>

An upsert by key.

</details>

## 7. 🟡 What would you choose for immutable events with a growing `id`?

<details><summary>Answer</summary>

Appending by `id` with overlap and deduplication: `id` values are also committed out of order.

</details>

## 8. 🟡 Find the mistake: the mark is saved before the data is written

<details><summary>Answer</summary>

On a failure the data is skipped forever.

</details>

## 9. 🔴 Why is a stopped CDC consumer dangerous for the source?

<details><summary>Answer</summary>

The slot retains the log and the disk fills.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 The total in the warehouse is below the source's. How to search?

<details><summary>Key points of a good answer</summary>

- reconcile by period and find keys;
- late commits, rows without an `updated_at` update;
- joins and filters of the transformation;
- backfill and protection against recurrence.

</details>
