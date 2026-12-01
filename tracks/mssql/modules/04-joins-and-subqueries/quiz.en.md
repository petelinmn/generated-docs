---
title: "Quiz: joins and subqueries"
lang: en
track: mssql
kind: module
doc: quiz
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: joins and subqueries

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md). Data from the basics level.

## 1. 🟢 How many rows does `customers LEFT JOIN orders` by customer give?

- A) 3
- B) 4
- C) 5
- D) 12

<details><summary>Answer</summary>

**B.** Three pairs plus Eve's row without an order. 3 is `INNER`, 5 is `FULL`, 12 is `CROSS`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `CROSS JOIN` do?

<details><summary>Answer</summary>

Every combination of rows. → [Basics](basics.en.md)

</details>

## 3. 🟢 Why is Eve's `COUNT(*)` 1?

<details><summary>Answer</summary>

The outer join gives one `NULL` row for Eve; `COUNT(o.id)` returns 0. → [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug: `SELECT id FROM customers c JOIN orders o ON o.customer_id = c.id;`

<details><summary>Answer</summary>

Both tables have `id`: the name is ambiguous. → [Basics](basics.en.md)

</details>

## 5. 🟢 Where does the filter go so customers without large orders stay?

<details><summary>Answer</summary>

In `ON`: `WHERE` would drop the `NULL` rows. → [Basics](basics.en.md)

</details>

## 6. 🟡 What does `NOT IN` return when the subquery has a `NULL`?

<details><summary>Answer</summary>

Nothing. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 `OUTER APPLY` versus `CROSS APPLY`?

<details><summary>Answer</summary>

The former keeps left rows with no result. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Select what is true of a CTE

- [ ] A) Visible within one statement
- [ ] B) Always stored in a temporary table
- [ ] C) May be recursive
- [ ] D) Lives until the session ends

<details><summary>Answer</summary>

**A, C.** The result is not materialized and does not outlive the statement. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 200 levels of recursion without hints?

<details><summary>Answer</summary>

Error 530: the limit is 100. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Which algorithm builds an in-memory table?

<details><summary>Answer</summary>

Hash Join. → [Expert](expert.en.md)

</details>

## 11. 🔴 What does `x > ALL` over an empty set give?

<details><summary>Answer</summary>

True for any row. → [Expert](expert.en.md)

</details>

## 12. 🔴 Open question: a report of order and payment totals per customer inflates both. Why, and how to fix it?

<details><summary>Key points of a good answer</summary>

Two "many" relations multiply rows; aggregate each separately and join the results.

→ [Expert](expert.en.md)

</details>
