---
title: "Quiz: Data quality"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Quiz: Data quality

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a successful pipeline run mean?

- A) the data is correct
- B) the code ran without errors
- C) there are no duplicates
- D) the data is fresh

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which dimension does a duplicate violate?

<details><summary>Answer</summary>

Uniqueness.

</details>

## 3. 🟢 What is quarantine?

<details><summary>Answer</summary>

A place for set-aside rows.

</details>

## 4. 🟢 What does freshness check?

<details><summary>Answer</summary>

How new the data is.

</details>

## 5. 🟡 How many checks fail on an empty table in the example?

<details><summary>Answer</summary>

None of the five.

</details>

## 6. 🟡 Will `total < 0` find gaps?

<details><summary>Answer</summary>

No.

</details>

## 7. 🟡 Duplicate payments found. Publish?

<details><summary>Answer</summary>

No: it is critical.

</details>

## 8. 🟡 Find the mistake: `dropna()` before publication

<details><summary>Answer</summary>

Losing rows without a trace.

</details>

## 9. 🔴 What does write–audit–publish give?

<details><summary>Answer</summary>

Consumers do not see unchecked data.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Wrong data is already in reports. The plan?

<details><summary>Key points of a good answer</summary>

- warn consumers;
- stop spreading;
- lineage;
- fix, recompute, add a check.

</details>
