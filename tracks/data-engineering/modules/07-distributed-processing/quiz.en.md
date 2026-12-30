---
title: "Quiz: Distributed processing"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Quiz: Distributed processing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a shuffle?

- A) sorting a file
- B) redistributing rows between machines by key
- C) removing duplicates
- D) compression

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does one task process?

<details><summary>Answer</summary>

One partition.

</details>

## 3. 🟢 When is a Spark plan executed?

<details><summary>Answer</summary>

On an action.

</details>

## 4. 🟢 What is skew?

<details><summary>Answer</summary>

Some partitions are much larger.

</details>

## 5. 🟡 Will adding machines help with one hot key?

<details><summary>Answer</summary>

No.

</details>

## 6. 🟡 What is needed after salting?

<details><summary>Answer</summary>

A second aggregation.

</details>

## 7. 🟡 A small reference table and huge facts: which join?

<details><summary>Answer</summary>

Broadcast.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `collect()` of a billion rows

<details><summary>Answer</summary>

The driver runs out of memory.

</details>

## 9. 🔴 What does AQE do with skew?

<details><summary>Answer</summary>

Splits large partitions in joins.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A job takes an hour, 199 of 200 tasks a minute. The plan?

<details><summary>Key points of a good answer</summary>

- find the hot key;
- check `NULL` in the key;
- salt, broadcast or separate processing;
- AQE.

</details>
