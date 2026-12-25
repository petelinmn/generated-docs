---
title: "Pagination: production"
lang: en
track: postgresql
kind: recipe
doc: advanced
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Pagination: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The table is from [the minimal solution](basics.en.md).

## Why not OFFSET

The server computes and discards every skipped row:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM posts ORDER BY created_at DESC, id DESC LIMIT 20 OFFSET 50000;

EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM posts WHERE (created_at, id) < ('2026-01-12 13:46+00', 50000)
ORDER BY created_at DESC, id DESC LIMIT 20;
```

```text
 Limit (actual rows=20 loops=1)
   ->  Index Scan using posts_created_id on posts (actual rows=50020 loops=1)

 Limit (actual rows=20 loops=1)
   ->  Index Scan using posts_created_id on posts (actual rows=20 loops=1)
         Index Cond: (ROW(created_at, id) < ROW('2026-01-12 13:46:00+00'::timestamp with time zone, 50000))
```

## Duplicates and gaps

With `OFFSET` a new row shifts everything, and page two repeats rows of page one:

```sql
BEGIN;
SELECT id FROM posts ORDER BY created_at DESC, id DESC LIMIT 3;
INSERT INTO posts (created_at, title) VALUES ('2027-01-01+00', 'new');
SELECT id FROM posts ORDER BY created_at DESC, id DESC LIMIT 3 OFFSET 3;
ROLLBACK;
```

```text
   id
--------
 100000
  99999
  99998

  id
-------
 99998
 99997
 99996
```

`99998` is shown twice. A keyset cursor does not do that: it is tied to a value, not a position.

## The cursor in an API

- Return an opaque string (for example base64 of JSON with `created_at` and `id`), not column numbers.
- Validate decoded values and pass them as parameters.
- Cap the page size on the server.
- To know whether there is a next page, ask for `limit + 1`.

## Keyset together with a filter

An index on the sort key does not help the filter: the server walks it and discards other rows. 20 posts of one author out of 100:

```text
index (created_at DESC, id DESC):
  Index Scan   Filter: (author = 7)   Rows Removed by Filter: 1974
index (author, created_at DESC, id DESC):
  Index Only Scan   Index Cond: (author = 7)
```

Equality filter columns go to the start of the index, followed by the sort key. Every frequently used set of filters needs its own index, so the API limits the set of filters.

## Common mistakes

- ❌ Sorting by a non-unique column → ✅ add the key.
- ❌ An index that does not match the order → ✅ the same columns and directions.
- ❌ `count(*)` for every page → ✅ it reads the whole result; is an exact number needed?

## Sources

- [Indexes and ORDER BY](https://www.postgresql.org/docs/17/indexes-ordering.html)
- [LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
