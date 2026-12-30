---
title: "Quiz: Transformations with dbt"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Quiz: Transformations with dbt

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a dbt model?

- A) a table created by hand
- B) a file with one `SELECT`
- C) a Python loading script
- D) a database schema

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does dbt know the order?

<details><summary>Answer</summary>

From `ref`.

</details>

## 3. 🟢 When does a test fail?

<details><summary>Answer</summary>

When the query returned rows.

</details>

## 4. 🟢 Does dbt load data from an API?

<details><summary>Answer</summary>

No.

</details>

## 5. 🟡 Why did the mart get `SKIP`?

<details><summary>Answer</summary>

A test failed on the model it depends on.

</details>

## 6. 🟡 What does a direct table name instead of `ref` do?

<details><summary>Answer</summary>

The dependency is lost.

</details>

## 7. 🟡 When is incremental materialization needed?

<details><summary>Answer</summary>

When full recreation is too slow.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: incremental without `unique_key`, rows are updated

<details><summary>Answer</summary>

Duplicates appear.

</details>

## 9. 🔴 What does `state:modified+` give?

<details><summary>Answer</summary>

Running changed models and their descendants.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 How to introduce dbt over forty scripts?

<details><summary>Key points of a good answer</summary>

- declare sources;
- move layer by layer reconciling results;
- tests on keys;
- CI and a schedule.

</details>
