---
title: "Quiz: indexes"
lang: en
track: mssql
kind: module
doc: quiz
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: indexes

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many clustered indexes per table?

<details><summary>Answer</summary>

At most one: it orders the rows themselves. → [Basics](basics.en.md)

</details>

## 2. 🟢 What is a table without a clustered index?

<details><summary>Answer</summary>

A heap. → [Basics](basics.en.md)

</details>

## 3. 🟢 What do logical reads show?

<details><summary>Answer</summary>

The number of pages read. → [Basics](basics.en.md)

</details>

## 4. 🟢 What is better for a large table and a rare value?

- A) Seek
- B) Scan

<details><summary>Answer</summary>

**A.** A scan reads everything. → [Basics](basics.en.md)

</details>

## 5. 🟡 Why `INCLUDE`?

<details><summary>Answer</summary>

To cover the query and remove key lookups. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Does an index on `(a, b)` give a seek by `b`?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select conditions that seek an index on `code varchar`

- [ ] A) `code = 'C5'`
- [ ] B) `LEFT(code,2) = 'C5'`
- [ ] C) `code LIKE 'C5%'`
- [ ] D) `code LIKE '%5'`

<details><summary>Answer</summary>

**A, C.** B applies a function to the column, D has an unknown start. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the problem: an `nvarchar` parameter, a `varchar` column.

<details><summary>Answer</summary>

The column is converted and scanned. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 How do you allow many `NULL`s while values stay unique?

<details><summary>Answer</summary>

A filtered unique index `WHERE x IS NOT NULL`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Maximum bytes of a nonclustered key?

<details><summary>Answer</summary>

1700. → [Expert](expert.en.md)

</details>

## 11. 🔴 What happens if you disable the clustered index?

<details><summary>Answer</summary>

The table becomes inaccessible. → [Expert](expert.en.md)

</details>

## 12. 🔴 Open question: inserts slowed after adding eight indexes. What do you do?

<details><summary>Key points of a good answer</summary>

Check usage statistics, merge overlapping ones, drop the unused, measure.

→ [Expert](expert.en.md)

</details>
