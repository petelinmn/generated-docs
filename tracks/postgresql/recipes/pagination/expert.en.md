---
title: "Pagination: scale and edge cases"
lang: en
track: postgresql
kind: recipe
doc: expert
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Pagination: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The expanded condition is worse than a row comparison

The logically equivalent `OR` form does not become an index boundary:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM posts
WHERE created_at < '2026-01-12 13:46+00'
   OR (created_at = '2026-01-12 13:46+00' AND id < 50000)
ORDER BY created_at DESC, id DESC LIMIT 20;
```

```text
 Limit (actual rows=20 loops=1)
   ->  Index Scan using posts_created_id on posts (actual rows=20 loops=1)
         Filter: (...)
         Rows Removed by Filter: 50001
```

## Edge cases

- **Mixed directions** (`a ASC, b DESC`): a row comparison does not fit; expand the predicate with an extra condition on the first column (`a >= x AND (a > x OR ...)`) so the index has a boundary.
- **`NULL` in the sort key:** the comparison is unknown and rows vanish. Make the column `NOT NULL`.
- **Backwards:** a query with `>` and the reverse order, then flip on the client.
- **A mutable key** (`updated_at`): a row can move between pages.
- **Arbitrary page numbers:** keyset cannot; offer search by date or a capped `OFFSET`.

## An approximate row count

```sql
SELECT reltuples::bigint AS estimate FROM pg_class WHERE relname = 'posts';
```

```text
 estimate
----------
   100000
```

This is an estimate from statistics, not an exact number, and it ignores `WHERE`.

## Mixed directions: a predicate with a bound

For the order `created_at, id DESC` the condition is written so that the first comparison becomes an index bound:

```sql
SELECT * FROM posts
WHERE created_at >= '2026-01-12 00:00+00'
  AND (created_at > '2026-01-12 00:00+00' OR id < 47520)
ORDER BY created_at, id DESC
LIMIT 20;
```

```text
 Index Scan using posts_mixed on posts
   Index Cond: (created_at >= '2026-01-12 00:00:00+00')
   Filter: ((created_at > '2026-01-12 00:00:00+00') OR (id < 47520))
   Rows Removed by Filter: 3
```

The `(created_at, id DESC)` index starts reading at the needed minute, and the filter discards only the already shown rows of that minute.

## Alternatives

| Method | When |
|---|---|
| keyset | feeds, APIs, large tables |
| `OFFSET` | small lists with page numbers |
| server-side cursor | one long export in one transaction |
| a materialized list of ids | a fixed snapshot of search results |

## Interview questions

**1. Why is `OFFSET` slow on far pages?**

<details><summary>Answer</summary>

Skipped rows are still computed.

</details>

**2. Why a unique column in the order?**

<details><summary>Answer</summary>

Otherwise equal rows have no defined order and get duplicated or lost.

</details>

**3. Trick: does a transaction fix page shifting between HTTP requests?**

<details><summary>Answer</summary>

No: you cannot hold a transaction across requests.

</details>

**4. What about `NULL`?**

<details><summary>Answer</summary>

A row comparison with `NULL` is not true.

</details>

## Code review checklist

- The sort order ends with a unique column, and the key columns are `NOT NULL`.
- The index matches the equality filters and the sort order.
- The cursor is validated and passed as parameters.
- The page size is limited by the server.
- An exact `count(*)` is not computed on every request without need.

## Related materials

- [EXPLAIN](../../modules/09-performance-explain/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Row comparison](https://www.postgresql.org/docs/17/functions-comparisons.html)
- [pg_class](https://www.postgresql.org/docs/17/catalog-pg-class.html)
