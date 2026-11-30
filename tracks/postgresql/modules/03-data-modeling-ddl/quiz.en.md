---
title: "Quiz: schema design"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, primary-key, foreign-key, constraints]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: schema design

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 Type for a money amount?

- A) `numeric(12,2)`
- B) `double precision`
- C) `text`

<details><summary>Answer</summary>

**A.** `double precision` is approximate, `text` cannot do arithmetic.

</details>

## 2. 🟢 What does `PRIMARY KEY` guarantee? (several)

- A) Uniqueness
- B) `NOT NULL`
- C) No gaps in numbers

<details><summary>Answer</summary>

**A, B.**

</details>

## 3. 🟢 Where is a unique email reliably enforced?

- A) A check in the application before insert
- B) `UNIQUE` on the table
- C) `DEFAULT`

<details><summary>Answer</summary>

**B.** Two concurrent transactions both pass a check in code.

</details>

## 4. 🟢 Find the problem (an order must have a customer)

```sql
CREATE TABLE orders (id bigint PRIMARY KEY, customer_id bigint REFERENCES customers(id));
```

<details><summary>Answer</summary>

`customer_id` lacks `NOT NULL`.

</details>

## 5. 🟡 Default foreign key action?

- A) `CASCADE`
- B) `SET NULL`
- C) `NO ACTION`

<details><summary>Answer</summary>

**C.**

</details>

## 6. 🟡 What creates an index automatically? (several)

- A) `PRIMARY KEY`
- B) `UNIQUE`
- C) `REFERENCES`
- D) `CHECK`

<details><summary>Answer</summary>

**A, B.**

</details>

## 7. 🟡 Status values are often added and removed. What to use?

- A) enum
- B) a lookup table
- C) `boolean`

<details><summary>Answer</summary>

**B.** An enum value cannot be dropped.

</details>

## 8. 🟡 Can you insert a value into a `GENERATED ALWAYS AS (net + tax) STORED` column?

<details><summary>Answer</summary>

No: the error is `cannot insert a non-DEFAULT value`.

</details>

## 9. 🔴 What happens?

```sql
CREATE TABLE u (x int UNIQUE);
INSERT INTO u VALUES (NULL), (NULL);
```

- A) Both rows are inserted
- B) Unique violation

<details><summary>Answer</summary>

**A.** Use `NULLS NOT DISTINCT` to forbid it.

</details>

## 10. 🔴 What does the query return?

```sql
SELECT 'abcdef'::varchar(3);
```

<details><summary>Answer</summary>

`abc`: an explicit cast truncates, while inserting into a column would fail.

</details>

## 11. 🔴 When is a `DEFERRABLE INITIALLY DEFERRED` foreign key checked?

- A) After each row
- B) At `COMMIT`
- C) Never

<details><summary>Answer</summary>

**B.**

</details>

## 12. 🔴 Open question: how do you rename a column without downtime?

<details><summary>Answer</summary>

`RENAME` itself is quick, but the old application version breaks. Expand (new column), write both, backfill, switch reads, drop the old one.

</details>
