---
title: "Quiz: partitioning"
lang: en
track: mssql
kind: module
doc: quiz
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: partitioning

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a partition function set?

<details><summary>Answer</summary>

Range boundaries. → [Basics](basics.en.md)

</details>

## 2. 🟢 Partitions with three boundaries?

<details><summary>Answer</summary>

Four. → [Basics](basics.en.md)

</details>

## 3. 🟢 Where does a boundary date go with `RANGE RIGHT`?

<details><summary>Answer</summary>

Into the partition on the right. → [Basics](basics.en.md)

</details>

## 4. 🟢 The default: `LEFT` or `RIGHT`?

<details><summary>Answer</summary>

`LEFT`. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `SWITCH` move?

<details><summary>Answer</summary>

A whole partition, by changing metadata. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why is `SPLIT` of a non-empty partition risky?

<details><summary>Answer</summary>

It moves data. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug: `PRIMARY KEY (id)` on a table partitioned by date.

<details><summary>Answer</summary>

The key must include the date. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does a non-aligned index break?

<details><summary>Answer</summary>

`SWITCH`. → [Expert](expert.en.md)

</details>

## 9. 🔴 When are extra partitions skipped?

<details><summary>Answer</summary>

When there is a condition on the partitioning key. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: keep 24 months of logs and drop old ones without hour-long locks. How?

<details><summary>Key points of a good answer</summary>

Monthly partitions, empty partitions at the ends, a sliding window with `SWITCH`/`MERGE`.

→ [Expert](expert.en.md)

</details>
