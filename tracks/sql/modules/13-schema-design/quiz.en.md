---
title: "Quiz: schema design"
lang: en
track: sql
kind: module
doc: quiz
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
status: draft
updated: 2026-12-15
---

# Quiz: schema design

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the problem of a flat table with a duplicated email?

- A) queries too fast
- B) an update anomaly
- C) no primary key
- D) `SELECT` impossible

<details><summary>Answer</summary>

**B.** The data contradicts itself.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to store the "student — course" relationship?

- A) a list of courses in the student row
- B) a `course_id` column in the student
- C) a separate column per course
- D) a junction table with a composite key

<details><summary>Answer</summary>

**D.** A composite PK forbids duplicates.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why the `unit_price` column in `order_items`?

- A) a price snapshot at order time
- B) a design error
- C) for an index
- D) for `JOIN`

<details><summary>Answer</summary>

**A.** The price in `products` changes.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the foreign key `orders.customer_id` do?

- A) speeds up queries
- B) encrypts
- C) forbids a reference to a nonexistent customer
- D) creates a customer

<details><summary>Answer</summary>

**C.** Verified with an error.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is the convention for a foreign key to a customer?

- A) `cust`
- B) `customer_id`
- C) `CustomerFK`
- D) `c`

<details><summary>Answer</summary>

**B.** `<entity>_id`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How to make `email` unique only among non-deleted rows?

- A) a plain `UNIQUE`
- B) `CHECK`
- C) a partial unique index `WHERE deleted_at IS NULL`
- D) a trigger on `SELECT`

<details><summary>Answer</summary>

**C.** Verified.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to forbid overlapping price periods?

- A) `EXCLUDE USING gist` on the range
- B) `UNIQUE (valid)`
- C) `CHECK (valid > 0)`
- D) a B-tree index

<details><summary>Answer</summary>

**A.** `btree_gist` is needed for `=` on the key.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is `jsonb` with GIN for?

- A) for the main data structure
- B) for money
- C) for primary keys
- D) for sparse attributes and content search

<details><summary>Answer</summary>

**D.** The `@>` operator.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why `tenant_id` in a composite foreign key?

- A) for speed
- B) so rows cannot reference another tenant's data
- C) to cascade deletes
- D) for sorting

<details><summary>Answer</summary>

**B.** Verified with an error.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Which antipattern is `owner_type` + `owner_id`?

- A) EAV
- B) soft deletion
- C) a polymorphic reference without a foreign key
- D) partitioning

<details><summary>Answer</summary>

**C.** No referential integrity.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What is wrong with random `uuid` v4 as a primary key?

- A) too short
- B) not unique
- C) forbidden in PostgreSQL
- D) inserts are scattered over the whole B-tree and the key takes 16 bytes

<details><summary>Answer</summary>

**D.** The key size repeats in all indexes.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What must be part of a unique key of a partitioned table?

- A) the partition key
- B) any index
- C) an `id` column
- D) `NULL`

<details><summary>Answer</summary>

**A.** Otherwise uniqueness cannot be guaranteed.
→ [Expert](expert.en.md)

</details>
