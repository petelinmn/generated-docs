---
title: "Data modification: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Data modification: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**MVCC.** `UPDATE` in PostgreSQL does not change a row in place: a new version is created, the old one is marked obsolete and later removed by `VACUUM`. So mass updates bloat the table, and an `UPDATE` that does not change indexed columns can use a HOT update.

**ON CONFLICT.** Uses a unique index as the arbiter: a trial insert and, on conflict, an update of the found row under a lock. `DO UPDATE` must specify the conflict target; `DO NOTHING` need not. One command cannot update one row twice (error "cannot affect row a second time").

**MERGE.** For each source row looks for a match in the target; unlike `ON CONFLICT` it needs no unique index, but under concurrent insertion it may itself violate uniqueness and fail. PostgreSQL 17 added `RETURNING`/`merge_action()` and `WHEN NOT MATCHED BY SOURCE`.

**RETURNING.** Returns rows as they are after the change (for `DELETE` — the deleted ones); can be used inside a CTE.

**Sequences.** `nextval` is not transactional: a value is "spent" even on rollback.

## Reference

| Command | Purpose | Note |
|---|---|---|
| `INSERT ... VALUES/SELECT` | adding | `DEFAULT` for omitted columns |
| `UPDATE ... SET ... WHERE` | changing | without `WHERE` — all rows |
| `DELETE ... WHERE` | deleting | without `WHERE` — all rows |
| `RETURNING` | affected rows | works in a CTE |
| `ON CONFLICT DO NOTHING/UPDATE` | upsert | a unique index is needed |
| `MERGE` | insert/update/delete by matching | PG 15+, extended in 17 |
| `UPDATE ... FROM`, `DELETE ... USING` | change by another table | duplicates in the source — nondeterminism |
| `TRUNCATE` | fast clearing | locks the table |
| `OVERRIDING SYSTEM VALUE` | explicit identity | for `ALWAYS` |

## Gotchas

### Gotcha 1. `UPDATE`/`DELETE` without `WHERE`

They affect the whole table (verified: `UPDATE ... price*1.1` changed 4 rows); run in a transaction.

### Gotcha 2. Identity is not manual

`GENERATED ALWAYS` rejects an explicit `id` (verified).

### Gotcha 3. `DO NOTHING` returns nothing

`RETURNING` is empty on conflict (verified).

### Gotcha 4. Gaps in `id`

Rollbacks and errors spend sequence values: `Z9` got 10 (verified).

### Gotcha 5. An error in a multi-row `INSERT`

The whole statement rolls back: `Q1` was not inserted at all (verified).

### Gotcha 6. `CHECK` must be explicit

The price `-1` was inserted without error because there is no constraint for it (verified).

## Code review checklist

- [ ] Mass `UPDATE`/`DELETE` are previewed with a `SELECT` with the same `WHERE` and run in a transaction.
- [ ] "Insert or update" is `ON CONFLICT`/`MERGE`, not `SELECT` + `INSERT`.
- [ ] The source for `UPDATE FROM`/`MERGE` has no duplicates by key.
- [ ] Needed values are returned via `RETURNING`, not a second query.
- [ ] Batches are large but split into sensible sizes.
- [ ] Constraints (`CHECK`, `NOT NULL`) protect data from bad values.

## Interview questions

**1. What does `RETURNING` return?**

<details><summary>Answer</summary>

Values of the affected rows after the change, including generated `id`s.

</details>

**2. (Trick) (Trick) What happens with `UPDATE items SET price = price * 1.1`?**

<details><summary>Answer</summary>

All rows change: no `WHERE` (verified: 4).

</details>

**3. How does `DO NOTHING` differ from `DO UPDATE`?**

<details><summary>Answer</summary>

The first skips the conflicting row, the second updates the existing one.

</details>

**4. What is `EXCLUDED`?**

<details><summary>Answer</summary>

The row that was attempted to insert, inside `DO UPDATE`.

</details>

**5. (Trick) (Trick) Is an identity value rolled back on `ROLLBACK`?**

<details><summary>Answer</summary>

No: sequences are non-transactional, gaps form.

</details>

**6. Why `MERGE` if there is `ON CONFLICT`?**

<details><summary>Answer</summary>

Matching by an arbitrary condition and different actions (update/insert/delete), without a unique index.

</details>

**7. What does `merge_action()` do?**

<details><summary>Answer</summary>

In `RETURNING` shows INSERT/UPDATE/DELETE for a row (PostgreSQL 17).

</details>

**8. (Trick) (Trick) If the second row of a multi-row `INSERT` violates uniqueness, will the first be inserted?**

<details><summary>Answer</summary>

No: the statement is atomic (verified with `Q1`).

</details>

**9. How does `TRUNCATE` differ from `DELETE` without `WHERE`?**

<details><summary>Answer</summary>

Does not scan rows, faster, takes a strong table lock.

</details>

**10. How to atomically "insert or update"?**

<details><summary>Answer</summary>

`INSERT ... ON CONFLICT (key) DO UPDATE`.

</details>

## Cheat sheet

```text
INSERT … RETURNING   UPDATE/DELETE without WHERE = whole table
upsert: ON CONFLICT (key) DO UPDATE SET … = EXCLUDED.…
MERGE + merge_action()   UPDATE FROM / DELETE USING
tx: BEGIN…ROLLBACK   identity with gaps
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Data Manipulation](https://www.postgresql.org/docs/17/dml.html)
- [PostgreSQL: INSERT](https://www.postgresql.org/docs/17/sql-insert.html)
- [PostgreSQL: MERGE](https://www.postgresql.org/docs/17/sql-merge.html)
- [PostgreSQL: Returning Data From Modified Rows](https://www.postgresql.org/docs/17/dml-returning.html)
