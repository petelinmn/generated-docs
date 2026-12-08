---
title: "Quiz: joins and dictionaries"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: joins and dictionaries

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which table is the hash table built from in a plain hash join?

a) из левой / the left
b) из правой / the right
c) из обеих / both

<details><summary>Answer</summary>

**b.** The left side is streamed, the right one is loaded into memory.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```sql
SELECT r.name = '' AS empty, r.name IS NULL AS is_null
FROM (SELECT 1 AS id) AS l
LEFT JOIN (SELECT 2 AS id, 'x' AS name) AS r ON r.id = l.id;
```

<details><summary>Answer</summary>

`1, 0`: there is no match, so the name is an empty string, not `NULL`.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `LEFT ANTI JOIN` keep?

a) левые строки без пары / left rows without a match
b) левые строки с парой / left rows with a match
c) правые строки без пары / right rows without a match

<details><summary>Answer</summary>

**a.** Rows with a match are kept by `SEMI`, unmatched right rows by `RIGHT ANTI`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which function reads an attribute from a dictionary?

a) `joinGet`
b) `dictGet`
c) `lookup`

<details><summary>Answer</summary>

**b.** `joinGet` reads from a `Join` engine table; there is no `lookup` function.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which condition suits an `ASOF JOIN`?

a) `ON a.k = b.k AND a.ts >= b.ts`
b) `ON a.ts >= b.ts`
c) `ON a.k = b.k`

<details><summary>Answer</summary>

**a.** It needs key equalities and one inequality at the end.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 A dictionary with `LIFETIME(0)`. A key was added to the source. What does `dictGet` return?

a) новое значение / the new value
b) значение по умолчанию до перезагрузки / the default until reloaded
c) ошибку / an error

<details><summary>Answer</summary>

**b.** Periodic refresh is off; `SYSTEM RELOAD DICTIONARY` is needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug: `SELECT u.id FROM users u LEFT JOIN orders o ON o.user_id = u.id WHERE o.id IS NULL` for "users without orders".

<details><summary>Answer</summary>

With `join_use_nulls = 0` a missing match has `o.id = 0`, not `NULL`, so the result is empty. Use `LEFT ANTI JOIN`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 The right side does not fit in memory. What helps? (several)

a) `join_algorithm = 'grace_hash'`
b) фильтр в подзапросе / a filter in a subquery
c) `join_use_nulls = 1`
d) `full_sorting_merge`

<details><summary>Answer</summary>

**a, b, d.** `join_use_nulls` changes only the values in the result.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why did the sum double after adding a join with a reference table?

<details><summary>Answer</summary>

The reference has two rows per key and `ALL JOIN` duplicated the fact rows. ClickHouse guarantees no uniqueness; remove duplicates or use `ANY` or a dictionary.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: an events table of billions of rows and a reference of 5 million users. Reports need the plan and the country. How do you model it?

<details><summary>Key points of a good answer</summary>

- Decide whether you need the value at event time or the current one.
- At event time: write `LowCardinality` columns into the fact table on insert.
- Current: keep `user_id`, take attributes from a dictionary (`HASHED`), estimate memory.
- If the reports are fixed, pre-aggregate with a view.
- Keep a plain `JOIN` for ad hoc queries, filtering the right side.

→ [Expert](expert.en.md)

</details>
