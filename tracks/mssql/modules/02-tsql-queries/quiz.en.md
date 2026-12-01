---
title: "Quiz: T-SQL queries"
lang: en
track: mssql
kind: module
doc: quiz
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Quiz: T-SQL queries

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `OFFSET ... FETCH` require?

- A) `ORDER BY`
- B) `GROUP BY`
- C) An index
- D) `TOP`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Where is `NULL` with `ORDER BY x`?

- A) First
- B) Last
- C) Dropped
- D) Random

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 3. 🟢 `COUNT(discount)` counts

- A) All rows
- B) Non-`NULL` rows
- C) Distinct values
- D) Zeros only

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 What filters groups?

<details><summary>Answer</summary>

`HAVING`. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `NOT IN` over a list with `NULL` return?

- A) All rows
- B) Nothing
- C) An error
- D) Only `NULL`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does a window function differ from `GROUP BY`?

<details><summary>Answer</summary>

Rows are not collapsed. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 `UNION ALL` versus `UNION`

<details><summary>Answer</summary>

It keeps duplicates and does no work to remove them. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does `ISNULL(CAST(NULL AS varchar(2)), 'long text')` print?

- A) `long text`
- B) `lo`
- C) `NULL`
- D) Error

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 9. 🔴 `5 / 2` in T-SQL

- A) 2.5
- B) 2
- C) 3
- D) Error

<details><summary>Answer</summary>

**B.** Integer division. → [Expert](expert.en.md)

</details>

## 10. 🔴 Find the bug: `SELECT total*2 AS dbl FROM orders WHERE dbl > 50`

<details><summary>Answer</summary>

The alias is not visible in `WHERE`. Repeat the expression or use a CTE. → [Expert](expert.en.md)

</details>
