---
title: "Quiz: partitioning"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: partitioning

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A partition is declared `FROM ('2026-01-01') TO ('2026-02-01')`. Where does `2026-02-01` go?

- A) Into this partition
- B) Not here: the upper bound is exclusive
- C) Into both
- D) Always into `DEFAULT`

<details><summary>Answer</summary>

**B.** It needs a partition starting at `2026-02-01`; it goes to `DEFAULT` only if there is none and `DEFAULT` exists.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which primary key is allowed with `PARTITION BY RANGE (created_at)`?

- A) `(id)`
- B) `(id, created_at)`
- C) `(kind)`
- D) None

<details><summary>Answer</summary>

**B.** The key must include all partitioning columns. A and C do not.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which condition allows pruning?

- A) `date_trunc('month', created_at) = ...`
- B) `created_at >= ... AND created_at < ...`
- C) `kind = 'click'`
- D) `id = 5`

<details><summary>Answer</summary>

**B.** A condition on the key itself. A hides the key in a function; C and D do not touch it.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens on inserting a row with no matching partition and no `DEFAULT`?

- A) A partition is created automatically
- B) The row goes into the parent
- C) An error
- D) The row is silently dropped

<details><summary>Answer</summary>

**C.** The parent stores no rows and partitions are not created automatically.

→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is the cheapest way to remove a whole old month?

- A) `DELETE` by range
- B) `DROP TABLE` of the partition
- C) `VACUUM FULL`
- D) `UPDATE` of the key

<details><summary>Answer</summary>

**B.** It is a catalog operation. `DELETE` leaves dead rows.

→ [Basics](basics.en.md)

</details>

## 6. 🟡 Select all correct statements about `DETACH ... CONCURRENTLY`

- [ ] A) Not allowed inside a transaction block
- [ ] B) Not allowed when there is a `DEFAULT`
- [ ] C) Deletes the partition's data
- [ ] D) Takes `SHARE UPDATE EXCLUSIVE` on the parent

<details><summary>Answer</summary>

**A, B, D.** C is wrong: the partition remains an ordinary table.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What lets `ATTACH` skip scanning the table?

- A) An index on the key
- B) A valid `CHECK` that implies the bounds
- C) `ANALYZE`
- D) An empty parent

<details><summary>Answer</summary>

**B.** Only a `CHECK` proves that all rows fit.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the bug

```sql
CREATE INDEX CONCURRENTLY ON events (kind);
```

<details><summary>Answer</summary>

`CONCURRENTLY` is not supported on a partitioned table. Use `CREATE INDEX ON ONLY`, per-partition indexes with `CONCURRENTLY` and `ALTER INDEX ... ATTACH PARTITION`.

→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does an `UPDATE` do when the new key belongs to another partition?

- A) Always an error
- B) Moves the row
- C) Leaves it in place
- D) Copies the row

<details><summary>Answer</summary>

**B.** The row is moved to the matching partition.

→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Who refreshes the statistics of the partitioned parent?

- A) Autovacuum
- B) `ANALYZE`, run manually or on a schedule
- C) `VACUUM` of the partitions
- D) No statistics are needed

<details><summary>Answer</summary>

**B.** Autovacuum does not analyze partitioned tables.

→ [Advanced](advanced.en.md)

</details>

## 11. 🟡 Which method has no `DEFAULT`?

- A) `RANGE`
- B) `LIST`
- C) `HASH`
- D) All have it

<details><summary>Answer</summary>

**C.** Hash remainders define the partitions explicitly.

→ [Advanced](advanced.en.md)

</details>

## 12. 🔴 What does this code print?

```sql
CREATE TABLE q (a int, b int) PARTITION BY RANGE (a, b);
CREATE TABLE q1 PARTITION OF q FOR VALUES FROM (1, 1) TO (3, 1);
INSERT INTO q VALUES (2, 999);
SELECT tableoid::regclass, * FROM q;
```

<details><summary>Answer</summary>

```text
 tableoid | a |  b
----------+---+-----
 q1       | 2 | 999
```

Bounds compare as rows: `(2, 999)` is above `(1, 1)` and below `(3, 1)`.

→ [Expert](expert.en.md)

</details>

## 13. 🔴 Open question: a 2 TB table was partitioned by date and lookups by `id` got slower. Why, and what do you do?

<details><summary>Key points of a good answer</summary>

- Without a date condition every partition's index is probed, and planning time grows.
- Pass the date (or a range) in the query; use fewer partitions.
- Reconsider the key if most access is by `id`.
- Check the plan with `EXPLAIN (ANALYZE, BUFFERS)`.

→ [Expert](expert.en.md)

</details>
