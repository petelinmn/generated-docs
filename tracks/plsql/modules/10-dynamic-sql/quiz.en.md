---
title: "Quiz: dynamic SQL"
lang: en
track: plsql
kind: module
doc: quiz
slug: 10-dynamic-sql
part: 2
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: dynamic SQL

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to run DDL from PL/SQL?

- A) Directly in a block
- B) With `SELECT`
- C) Impossible
- D) `EXECUTE IMMEDIATE`

<details><summary>Answer</summary>

**D.** Static DDL is not allowed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `USING` pass?

- A) Values of bind variables
- B) The table name
- C) Privileges
- D) The statement text

<details><summary>Answer</summary>

**A.** Values.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is SQL injection?

- A) A lock
- B) Input becomes part of the statement
- C) A slow query
- D) A type error

<details><summary>Answer</summary>

**B.** String concatenation.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to protect a value?

- A) With string length
- B) `UPPER`
- C) With a bind variable
- D) With quotes by hand

<details><summary>Answer</summary>

**C.** The value is not parsed as SQL.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Can a column name be bound?

- A) Yes
- B) Only in `ORDER BY`
- C) Only as a number
- D) No

<details><summary>Answer</summary>

**D.** The name takes part in parsing.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 `SQL_OBJECT_NAME` for a missing object?

- A) ORA-44002
- B) `NULL`
- C) `FALSE`
- D) An empty string

<details><summary>Answer</summary>

**A.** An exception.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Two `:x` in a dynamic `SELECT`: how many values?

- A) Always an error
- B) Two
- C) One
- D) Zero

<details><summary>Answer</summary>

**B.** Positional.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why `DBMS_SQL`?

- A) For DDL only
- B) For triggers
- C) Columns unknown in advance
- D) It is always faster

<details><summary>Answer</summary>

**C.** Column description.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Roles in a definer's rights procedure for dynamic SQL…

- A) are in effect
- B) are in effect for DDL
- C) depend on `USING`
- D) are not in effect

<details><summary>Answer</summary>

**D.** Direct grants are needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is injection in definer's rights especially dangerous?

- A) The code runs with the owner's privileges
- B) It disables audit
- C) It drops roles
- D) It is always DDL

<details><summary>Answer</summary>

**A.** Privilege escalation.
→ [Expert](expert.en.md)

</details>
