---
title: "Schema migrations: scale and edge cases"
lang: en
track: postgresql
kind: recipe
doc: expert
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Schema migrations: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## A failed CONCURRENTLY leaves debris

```sql
CREATE TABLE d (v int);
INSERT INTO d VALUES (1), (1);
CREATE UNIQUE INDEX CONCURRENTLY d_v ON d (v);
SELECT indexrelid::regclass, indisvalid FROM pg_index WHERE indrelid = 'd'::regclass;
```

```text
ERROR:  could not create unique index "d_v"
DETAIL:  Key (v)=(1) is duplicated.
 indexrelid | indisvalid
------------+------------
 d_v        | f
```

An invalid index is not used by queries but is still maintained on writes. Drop it (`DROP INDEX CONCURRENTLY`) and retry after fixing the data.

## A single runner

Several application instances must not migrate at once. An advisory lock works:

```sql
BEGIN;
SELECT pg_try_advisory_xact_lock(hashtext('migrations'));
COMMIT;
```

`false` means someone is already migrating. A transaction lock releases itself; non-transactional migrations take a session lock.

## The lock queue

`ALTER TABLE` waits for long queries to finish, and every new query queues behind it. So even an instant DDL without `lock_timeout` can stall the application.

## Table rewrites

Adding a column with a constant `DEFAULT` does not rewrite the table; changing a type often does and holds `ACCESS EXCLUSIVE`. Test on a copy with realistic data size.

## Interview questions

**1. How do you add `NOT NULL` to a large table?**

<details><summary>Answer</summary>

`CHECK ... NOT VALID`, `VALIDATE`, `SET NOT NULL`.

</details>

**2. Why `lock_timeout`?**

<details><summary>Answer</summary>

A waiting DDL blocks the queue behind it.

</details>

**3. What is left after a failed `CREATE INDEX CONCURRENTLY`?**

<details><summary>Answer</summary>

An invalid index that must be dropped.

</details>

**4. How do you rename a column without downtime?**

<details><summary>Answer</summary>

Expand/contract over several releases.

</details>

## Code review checklist

- The migration is compatible with the previous version of the application.
- `lock_timeout` is set, there is a retry and a clear failure after it.
- Data is moved in batches, not with one `UPDATE`.
- Constraints are added with `NOT VALID`, indexes with `CONCURRENTLY` outside a transaction.
- Already applied migrations are not changed.

## Related materials

- [Transactions and locks](../../modules/06-transactions/overview.en.md)
- [Partitioning: ATTACH without a long lock](../../modules/10-partitioning/overview.en.md)

## Sources

- [Advisory Locks](https://www.postgresql.org/docs/17/explicit-locking.html)
- [Building Indexes Concurrently](https://www.postgresql.org/docs/17/sql-createindex.html)
