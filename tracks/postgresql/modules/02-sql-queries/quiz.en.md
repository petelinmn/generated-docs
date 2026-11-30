---
title: "Quiz: SQL queries"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 02-sql-queries
part: 1
tags: [sql, select, where, having, null, aggregates]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Quiz: SQL queries

🌐 [Русский](quiz.ru.md) · **English**

> The `orders` table comes from the [fundamentals](basics.en.md). 🟢 basic · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you find rows without an amount?

- A) `amount = NULL`
- B) `amount IS NULL`
- C) `amount == NULL`

<details><summary>Answer</summary>

**B.** Comparing with `NULL` is unknown and yields no rows; SQL has no `==`.

</details>

## 2. 🟢 What guarantees row order?

- A) Insertion order
- B) The primary key
- C) `ORDER BY`

<details><summary>Answer</summary>

**C.**

</details>

## 3. 🟢 What does `count(amount)` give over the whole table?

- A) 6
- B) 5
- C) 255

<details><summary>Answer</summary>

**B.** `NULL` is skipped; `count(*)` gives 6, `sum` gives 255.

</details>

## 4. 🟢 Where do you filter on `sum(amount)`?

- A) `WHERE`
- B) `HAVING`
- C) `ORDER BY`

<details><summary>Answer</summary>

**B.**

</details>

## 5. 🟡 What does the query return?

```sql
SELECT 1 NOT IN (2, NULL);
```

- A) true
- B) false
- C) NULL

<details><summary>Answer</summary>

**C.** It is unknown whether 1 differs from the `NULL` value.

</details>

## 6. 🟡 Which row comes first with `ORDER BY amount DESC, id`?

- A) id 5
- B) id 4
- C) id 3

<details><summary>Answer</summary>

**B.** `NULL` sorts first in descending order.

</details>

## 7. 🟡 Which operations remove duplicates? (several)

- A) `UNION`
- B) `UNION ALL`
- C) `EXCEPT`
- D) `INTERSECT`

<details><summary>Answer</summary>

**A, C, D.** Only the `ALL` forms keep duplicates.

</details>

## 8. 🟡 Find the bug

```sql
SELECT customer, amount*2 AS d FROM orders WHERE d > 50;
```

<details><summary>Answer</summary>

`WHERE` cannot see the alias: `WHERE amount*2 > 50`.

</details>

## 9. 🟡 Values 90, 90, 40: what does descending `rank()` give?

- A) 1, 1, 2
- B) 1, 2, 3
- C) 1, 1, 3

<details><summary>Answer</summary>

**C.** A is `dense_rank`, B is `row_number`.

</details>

## 10. 🔴 What is `sum(amount) OVER (ORDER BY amount)` for order 5 among non-NULL rows?

- A) 165
- B) 255
- C) 90

<details><summary>Answer</summary>

**B.** The default frame includes peer row 6.

</details>

## 11. 🔴 What does the query return?

```sql
SELECT sum(amount), count(*) FROM orders WHERE false;
```

<details><summary>Answer</summary>

`NULL`, `0`.

</details>

## 12. 🔴 Open question: when is keyset pagination unsuitable?

<details><summary>Answer</summary>

When you need to jump to an arbitrary page number, or the sort has no unambiguous key.

</details>
