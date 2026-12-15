---
title: "Quiz: dDL and constraints"
lang: en
track: sql
kind: module
doc: quiz
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
status: draft
updated: 2026-12-15
---

# Quiz: dDL and constraints

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which type for a money amount?

- A) `double precision`
- B) `numeric(p,s)`
- C) `real`
- D) `text`

<details><summary>Answer</summary>

**B.** An exact type without rounding errors.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 `PRIMARY KEY` is...

- A) only `NOT NULL`
- B) only `UNIQUE`
- C) `UNIQUE` + `NOT NULL`
- D) an index without constraints

<details><summary>Answer</summary>

**C.** One per table.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happens on `INSERT ... pages = 0` with `CHECK (pages > 0)`?

- A) an error, the row is not inserted
- B) the row is inserted
- C) `pages` becomes `NULL`
- D) the table is dropped

<details><summary>Answer</summary>

**A.** Verified.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a foreign key do by default when deleting a referenced parent?

- A) cascades the delete
- B) nulls references
- C) ignores
- D) refuses with an error

<details><summary>Answer</summary>

**D.** `NO ACTION`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does `DROP TABLE IF EXISTS x` do if `x` is absent?

- A) an error
- B) a notice and continues
- C) creates `x`
- D) drops the whole database

<details><summary>Answer</summary>

**B.** Safe to re-run.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Does `(NULL, 1)` pass `CHECK (a < b)`?

- A) no, always an error
- B) no, unless `b` is `NULL`
- C) yes, the condition yields `NULL`
- D) only in a transaction

<details><summary>Answer</summary>

**C.** `CHECK` rejects only false.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to allow only one `(1, NULL)` in `UNIQUE (a,b)`?

- A) `NULLS NOT DISTINCT`
- B) `NOT NULL` without `UNIQUE`
- C) `DEFERRABLE`
- D) `CHECK`

<details><summary>Answer</summary>

**A.** PostgreSQL 15+.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why `NOT VALID`?

- A) disable a constraint forever
- B) speed up `SELECT`
- C) rename
- D) add a constraint without checking old rows

<details><summary>Answer</summary>

**D.** Then `VALIDATE CONSTRAINT`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `DEFERRABLE INITIALLY DEFERRED` give?

- A) speeds insert
- B) check at `COMMIT`
- C) forbids transactions
- D) drops an index

<details><summary>Answer</summary>

**B.** A child row before the parent.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What will the next auto-generated row get after a manual `id=10` into a `BY DEFAULT` identity?

- A) 11
- B) 10
- C) 1
- D) an error

<details><summary>Answer</summary>

**C.** The sequence does not know the manual value.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does PostgreSQL create automatically for `PRIMARY KEY`/`UNIQUE`?

- A) a trigger
- B) a table
- C) a view
- D) a unique B-tree index

<details><summary>Answer</summary>

**D.** But no index is created for a foreign key.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Is `ALTER TABLE` inside a transaction rolled back in PostgreSQL?

- A) yes, DDL is transactional
- B) no, always committed
- C) only `DROP`
- D) only in `SERIALIZABLE`

<details><summary>Answer</summary>

**A.** Verified: after `ROLLBACK` the column is absent.
→ [Expert](expert.en.md)

</details>
