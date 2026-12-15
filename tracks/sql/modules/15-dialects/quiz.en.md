---
title: "Quiz: sQL dialects"
lang: en
track: sql
kind: module
doc: quiz
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
status: draft
updated: 2026-12-15
---

# Quiz: sQL dialects

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which pagination syntax works in SQL Server?

- A) `LIMIT 10`
- B) `TOP 10` or `OFFSET … FETCH`
- C) `ROWNUM <= 10`
- D) `LIMIT … OFFSET`

<details><summary>Answer</summary>

**B.** `LIMIT` is a syntax error.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to concatenate strings in SQL Server?

- A) `+` or `CONCAT`
- B) only `||`
- C) only `&`
- D) `MERGE`

<details><summary>Answer</summary>

**A.** `||` is PostgreSQL and SQLite.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `SELECT 1/0` return in SQLite?

- A) a division error
- B) 0
- C) 1
- D) `NULL`

<details><summary>Answer</summary>

**D.** Verified.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where does `NULL` land with `ORDER BY v` in PostgreSQL?

- A) first
- B) vanishes
- C) last
- D) depends on the type

<details><summary>Answer</summary>

**C.** In SQL Server — first.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Are `'a'` and `'A'` equal in SQL Server by default?

- A) no
- B) yes
- C) only in `CASE`
- D) only in SQLite

<details><summary>Answer</summary>

**B.** The default collation is case-insensitive.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How to express upsert in SQL Server?

- A) `ON CONFLICT`
- B) `REPLACE`
- C) `MERGE`
- D) `UPSERT`

<details><summary>Answer</summary>

**C.** PostgreSQL and SQLite use `ON CONFLICT`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens on inserting `'abc'` into `INTEGER` in SQLite?

- A) it is stored as text
- B) an error
- C) becomes 0
- D) becomes `NULL`

<details><summary>Answer</summary>

**A.** Dynamic typing.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Does SQL Server allow an alias in `GROUP BY`?

- A) yes
- B) only in a subquery
- C) only in SQLite
- D) no

<details><summary>Answer</summary>

**D.** Repeat the expression.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 The equivalent of `IS DISTINCT FROM` in SQLite?

- A) `<>`
- B) `IS NOT`
- C) `!=`
- D) `LIKE`

<details><summary>Answer</summary>

**B.** `IS` compares `NULL`-aware.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Which is the standard replacement of `LIMIT`/`TOP`?

- A) `ROWNUM`
- B) `SAMPLE`
- C) `FETCH FIRST n ROWS ONLY`
- D) `HEAD`

<details><summary>Answer</summary>

**C.** SQL:2008.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does collation determine?

- A) column type
- B) row count
- C) query plan
- D) string comparison and sorting

<details><summary>Answer</summary>

**D.** Affects `=`, `ORDER BY`, `UNIQUE`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `STRICT` mode in SQLite do?

- A) enables column type checks
- B) enables encryption
- C) disables indexes
- D) enables `FULL JOIN`

<details><summary>Answer</summary>

**A.** Since 3.37.
→ [Expert](expert.en.md)

</details>
