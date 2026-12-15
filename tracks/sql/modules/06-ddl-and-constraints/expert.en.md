---
title: "DDL and constraints: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# DDL and constraints: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Storage.** Constraints are catalog objects (`pg_constraint`). `PRIMARY KEY` and `UNIQUE` are implemented by a unique B-tree index created automatically; a foreign key does **not** create an index on the child side — add it manually, otherwise deleting a parent and joins scan the child table.

**Checking.** `NOT NULL` and `CHECK` are evaluated on insert/update of a row. Foreign keys are implemented by system triggers; `DEFERRABLE` moves the check to the end of the transaction. Exclusion constraints use a GiST/SP-GiST index.

**Schema change.** Most `ALTER TABLE` forms take an `ACCESS EXCLUSIVE` lock. Adding a column with a constant `DEFAULT` does not rewrite the table in modern PostgreSQL; changing a type usually rewrites. DDL in PostgreSQL is transactional (verified above); in other DBMSs, e.g. MySQL, DDL usually implicitly commits.

**Names.** Automatic names (`books_pkey`, `books_isbn_key`, `books_pages_check`) depend on the DBMS: set names explicitly for migrations.

## Reference

| Constraint | Syntax | `NULL` behavior |
|---|---|---|
| `NOT NULL` | `col t NOT NULL` | forbids `NULL` |
| `PRIMARY KEY` | `PRIMARY KEY (a,b)` | `UNIQUE` + `NOT NULL`, one per table |
| `UNIQUE` | `UNIQUE (a,b)` | several `NULL`s allowed (`NULLS NOT DISTINCT` — no) |
| `CHECK` | `CHECK (expr)` | a `NULL` condition passes |
| `FOREIGN KEY` | `REFERENCES t(c)` | a row with `NULL` in the key is not checked (`MATCH SIMPLE`) |
| `EXCLUDE` | `EXCLUDE USING gist (...)` | `NULL`s do not conflict |
| `DEFAULT` | `DEFAULT expr` | does not fire on an explicit `NULL` |
| `GENERATED` | `AS IDENTITY` / `AS (expr) STORED` | the database sets the value |

## Gotchas

### Gotcha 1. `CHECK` and `NULL`

`CHECK (a < b)` let rows `(NULL, 1)` and `(1, NULL)` pass (verified: 2 rows). Add `NOT NULL` too.

### Gotcha 2. `UNIQUE` and `NULL`

Two `(1, NULL)` rows went into `UNIQUE (a,b)` (verified). `NULLS NOT DISTINCT` (PostgreSQL 15+) forbids it.

### Gotcha 3. Explicit `NULL` and `DEFAULT`

`INSERT ... (id, n) VALUES (2, NULL)` stored `NULL`, not `5` (verified). Use the `DEFAULT` keyword to take the default.

### Gotcha 4. Identity with a manual value

After `INSERT ... (id) VALUES (10)` the sequence gave 1 (verified): a primary key conflict is possible.

### Gotcha 5. No index on a foreign key

PostgreSQL does not create one; without an index `DELETE` of a parent scans the whole child table.

### Gotcha 6. `NOT NULL` without a default

`ADD COLUMN b int NOT NULL` to a non-empty table is an error "contains null values" (verified).

### Gotcha 7. `timestamp` versus `timestamptz`

`timestamp` ignores the zone: `'2026-03-01 10:00+02'` in `timestamptz` became `12:00+04`, while without a zone `10:00` is stored as is (verified).

## Code review checklist

- [ ] Every table has a primary key.
- [ ] Foreign keys are covered by indexes on the child side.
- [ ] Money is `numeric`, moments are `timestamptz`, not `float` and not `timestamp`.
- [ ] Invariants (`NOT NULL`, `CHECK`, `UNIQUE`) are in the schema, not only in code.
- [ ] Constraints are named explicitly.
- [ ] Migrations on large tables account for locks (`NOT VALID`, `CONCURRENTLY`).
- [ ] `ON DELETE CASCADE` is justified and will not destroy extra data.

## Interview questions

**1. How does `PRIMARY KEY` differ from `UNIQUE`?**

<details><summary>Answer</summary>

`PRIMARY KEY` = `UNIQUE` + `NOT NULL`, one per table. `UNIQUE` allows `NULL`, and there may be several.

</details>

**2. (Trick) (Trick) How many `(1, NULL)` rows can be inserted into `UNIQUE (a,b)`?**

<details><summary>Answer</summary>

As many as you like: `NULL`s are not equal (verified: 2). With `NULLS NOT DISTINCT` — one.

</details>

**3. (Trick) (Trick) Will the row `(NULL, 1)` pass `CHECK (a < b)`?**

<details><summary>Answer</summary>

Yes: the condition yields `NULL`, and `CHECK` rejects only false.

</details>

**4. Why index a foreign key column?**

<details><summary>Answer</summary>

PostgreSQL does not create it; without an index deleting a parent and joins scan the child table.

</details>

**5. How does `NO ACTION` differ from `RESTRICT`?**

<details><summary>Answer</summary>

Both forbid, but `NO ACTION` is checked at the end of the statement and may be deferred (`DEFERRABLE`), `RESTRICT` immediately.

</details>

**6. What does `NOT VALID` do?**

<details><summary>Answer</summary>

Adds a constraint without checking existing rows, new ones are checked; later `VALIDATE CONSTRAINT`.

</details>

**7. (Trick) (Trick) Why won't `numeric(5,2)` hold 12345.678?**

<details><summary>Answer</summary>

At most three digits before the point: error "numeric field overflow" (verified).

</details>

**8. Why `numeric` for money, not `double precision`?**

<details><summary>Answer</summary>

`double precision` is inexact: `0.1+0.2 <> 0.3` (verified), `numeric` is exact.

</details>

**9. Is DDL transactional?**

<details><summary>Answer</summary>

In PostgreSQL yes: `ALTER` inside `BEGIN ... ROLLBACK` is undone (verified). In MySQL usually not (implicit commit).

</details>

**10. What is an exclusion constraint?**

<details><summary>Answer</summary>

Generalized uniqueness by an operator, e.g. "no overlapping ranges" (`EXCLUDE USING gist`).

</details>

**11. (Trick) (Trick) What does an explicit `NULL` give in a column with `DEFAULT`?**

<details><summary>Answer</summary>

`NULL`, not the default (verified).

</details>

**12. Identity or `serial`?**

<details><summary>Answer</summary>

Identity is standard SQL and the sequence strictly belongs to the column; `serial` is an old shorthand.

</details>

## Cheat sheet

```text
type: numeric money, timestamptz moments   PK = UNIQUE + NOT NULL
UNIQUE and CHECK let NULL pass   FK without index = slow
NOT VALID → VALIDATE   DDL is transactional (PG)
NULLS NOT DISTINCT   DEFAULT ≠ explicit NULL
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: Data Types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
