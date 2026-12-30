---
title: "Quiz: Warehouse modeling"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Quiz: Warehouse modeling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a fact table hold?

- A) product descriptions
- B) events with numbers
- C) settings
- D) copies of the source

<details><summary>Answer</summary>

**B.** Descriptions are in dimensions.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is determined first?

<details><summary>Answer</summary>

The grain, after choosing the process.

</details>

## 3. 🟢 What does a star look like?

<details><summary>Answer</summary>

A fact in the centre, dimensions around.

</details>

## 4. 🟢 What does SCD 1 do?

<details><summary>Answer</summary>

Overwrites the value.

</details>

## 5. 🟡 Anna moved. How to keep past reports?

<details><summary>Answer</summary>

SCD 2.

</details>

## 6. 🟡 Why 140 instead of 75?

<details><summary>Answer</summary>

The join by `customer_id` matched two versions and multiplied rows.

</details>

## 7. 🟡 Can warehouse stock for all days of a month be added up?

<details><summary>Answer</summary>

No: stock is not additive over time.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a fact with `customer_key = NULL`

<details><summary>Answer</summary>

An inner join loses the sale; an "unknown" row is needed.

</details>

## 9. 🔴 Why can average baskets by city not be averaged?

<details><summary>Answer</summary>

Cities have different weights; add sums and counts.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design a model of order delivery

<details><summary>Key points of a good answer</summary>

- grain: one order in an accumulating snapshot;
- stage dates as role-playing dimensions;
- durations as facts;
- customer and carrier dimensions.

</details>
