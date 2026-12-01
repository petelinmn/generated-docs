---
title: "Quiz: modeling and DDL"
lang: en
track: mssql
kind: module
doc: quiz
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Quiz: modeling and DDL

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The type for money?

- A) `float`
- B) `decimal`
- C) `real`
- D) `varchar`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Which index does `PRIMARY KEY` create by default?

- A) Clustered
- B) Columnstore
- C) Hash
- D) None

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 3. 🟢 Does `FOREIGN KEY` create an index?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟢 `DECLARE @v varchar = 'abc'`: what is in `@v`?

- A) `abc`
- B) `a`
- C) `NULL`
- D) Error

<details><summary>Answer</summary>

**B.** The default length in a declaration is 1. → [Basics](basics.en.md)

</details>

## 5. 🟡 How many `NULL`s does a `UNIQUE` constraint allow?

- A) None
- B) One
- C) Any number
- D) Two

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `is_not_trusted = 1` mean?

<details><summary>Answer</summary>

The constraint was not verified for all rows. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Is `CREATE TABLE` inside a transaction rolled back?

<details><summary>Answer</summary>

Yes. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 After `ALTER TABLE a ALTER COLUMN price decimal(14,2)` a former `NOT NULL` column

- A) Stays `NOT NULL`
- B) Allows `NULL`
- C) Is dropped
- D) Always errors

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 9. 🔴 What remains in `@t` after `ROLLBACK`?

<details><summary>Answer</summary>

The inserted rows: a table variable does not roll back. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: GUID or `IDENTITY` for a key?

<details><summary>Key points of a good answer</summary>

- Where it is generated and whether that matters.
- Key width and clustered index fragmentation.
- Predictability in public APIs.

→ [Expert](expert.en.md)

</details>
