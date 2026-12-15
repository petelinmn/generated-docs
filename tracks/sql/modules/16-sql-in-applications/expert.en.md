---
title: "SQL in applications: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
versions: "PostgreSQL 17.5, Python 3.14 (sqlite3), SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL in applications: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**How a parameter works.** In PostgreSQL's extended protocol the Parse, Bind and Execute messages are separate: the query text is parsed on its own, and values are sent in Bind and never go through SQL parsing. So injection is impossible at the protocol level. Client drivers that substitute values themselves (escaping) do not give this property — it depends on the implementation.

**Plans.** After several executions of a prepared statement, the server compares the average cost of custom plans with the cost of the generic one (per the documentation `plan_cache_mode = auto` uses the generic plan if it is not much more expensive than the average cost of custom plans). For skewed data the generic plan can be bad: parameters cannot be taken into account in selectivity estimation.

**Transactions and retry.** At `REPEATABLE READ` and `SERIALIZABLE` PostgreSQL may reject a transaction with a serialization failure (SQLSTATE 40001) or a deadlock (40P01); correct code retries the whole transaction ([module 12](../12-transactions-and-isolation/expert.en.md)). A retry is safe only with idempotent side effects — hence idempotency keys.

**Zero-downtime migrations.** The principle: each application version must work with both the old and the new schema. So deleting and renaming are done over several releases: add the new, write to both, move data, read the new, drop the old. `ALTER TABLE` takes locks, so migrations set `lock_timeout` and retry on failure.

**Pooling.** A session-level pooler hands a client a connection for the whole session; a transaction-level one — for a single transaction (higher efficiency, but you cannot rely on `SET`, session locks and prepared statements without pooler support).

## Reference

| Topic | Technique | Note |
|---|---|---|
| Values | parameters (`?`, `%s`, `$1`) | driver-dependent |
| Identifiers | whitelist | cannot be a parameter |
| Transaction | `with conn:` / `BEGIN … COMMIT` | keep it short |
| Retry | idempotency key + `ON CONFLICT` | unique constraint |
| N+1 | JOIN, `IN`, `LATERAL`, eager loading | count queries |
| Pagination | keyset (`WHERE id > $last ORDER BY id LIMIT n`) | needs a unique key |
| Plan | `plan_cache_mode` | `auto` by default |
| Migrations | version + expand/backfill/contract | `IF NOT EXISTS`, `lock_timeout` |
| `ADD COLUMN … DEFAULT` | constant — no rewrite | `random()` — rewrite |

## Gotchas

### Gotcha 1. Placeholder in `ORDER BY`

`ORDER BY ?` with `"name"` did not sort the rows: sorting by a constant (verified).

### Gotcha 2. Concatenation with an f-string

`x' OR '1'='1` returned all three rows (verified).

### Gotcha 3. `ADD COLUMN … DEFAULT random()`

Rewrites the table, unlike a constant (verified via `pg_relation_filenode`).

### Gotcha 4. `OFFSET` on deep pages

The index read 90,010 rows for ten (verified with `EXPLAIN ANALYZE`).

### Gotcha 5. Generic plan for skewed data

The generic plan is the same index plan for rare and frequent values, the custom one chose `Seq Scan` for the frequent one (verified).

### Gotcha 6. Exception without rollback

Without `with conn:`/`ROLLBACK` the first part of the operation stays in an open transaction.

## Code review checklist

- [ ] No concatenation of values into SQL; all values go as parameters.
- [ ] Dynamic identifiers (sorting, tables) come from a whitelist.
- [ ] A transaction covers the whole business operation and has no external calls inside.
- [ ] No N+1: the query count per application request does not grow with data size.
- [ ] Pagination of large sets is keyset; `ORDER BY` contains a unique key.
- [ ] Migrations are versioned, idempotent and compatible with the running application version.
- [ ] The application's DB user has minimal privileges.

## Interview questions

**1. Why does a parameterized query protect against injection?**

<details><summary>Answer</summary>

The query text and the values are sent separately; a value is not parsed as SQL (in the extended protocol Parse and Bind are separate).

</details>

**2. (Trick) (Trick) Can a column name in `ORDER BY` be passed as a parameter?**

<details><summary>Answer</summary>

No: a parameter is a value, the sort will use a constant (verified). Use a whitelist.

</details>

**3. What is N+1 and how to find it?**

<details><summary>Answer</summary>

One query for a list and one per element. Count queries per application request (log, tracing, `pg_stat_statements`).

</details>

**4. How is keyset pagination better than `OFFSET`?**

<details><summary>Answer</summary>

It does not read skipped rows: 10 versus 90,010 in the measurement; but it cannot jump to an arbitrary page.

</details>

**5. (Trick) (Trick) Is `ADD COLUMN … DEFAULT` always fast?**

<details><summary>Answer</summary>

No: a constant one — no rewrite, a volatile one (`random()`) — rewrite (verified).

</details>

**6. What is expand → backfill → contract?**

<details><summary>Answer</summary>

A compatible migration: add a nullable column, fill it, then tighten the constraint.

</details>

**7. Why an idempotency key?**

<details><summary>Answer</summary>

So that a retry after a failure does not double the effect: a unique constraint + `ON CONFLICT DO NOTHING`.

</details>

**8. (Trick) (Trick) What does a pool of 500 connections give with `max_connections = 100`?**

<details><summary>Answer</summary>

Connection errors: the sum of connections across all instances must fit in the server limit.

</details>

**9. Why can a generic plan be worse?**

<details><summary>Answer</summary>

It is built without parameter values and ignores distribution skew (in the measurement an index for the frequent value instead of `Seq Scan`).

</details>

**10. What should code do on a serialization failure?**

<details><summary>Answer</summary>

Retry the whole transaction, with idempotent side effects.

</details>

## Cheat sheet

```text
parameters: ?, %s, $1 · identifiers: whitelist
N+1: count queries · keyset: WHERE id > $last
ADD COLUMN DEFAULT const: no rewrite
retry = whole transaction + idempotency key
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: PREPARE](https://www.postgresql.org/docs/17/sql-prepare.html)
- [PostgreSQL: plan_cache_mode](https://www.postgresql.org/docs/17/runtime-config-query.html#GUC-PLAN-CACHE-MODE)
- [PostgreSQL: ALTER TABLE (notes on ADD COLUMN)](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL: INSERT ... ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html#SQL-ON-CONFLICT)
- [PostgreSQL: Connection settings (max_connections)](https://www.postgresql.org/docs/17/runtime-config-connection.html)
- [Python: sqlite3 — DB-API 2.0 interface](https://docs.python.org/3/library/sqlite3.html)
- [OWASP: SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [Use The Index, Luke: Fetching next page (keyset pagination)](https://use-the-index-luke.com/sql/partial-results/fetch-next-page)
