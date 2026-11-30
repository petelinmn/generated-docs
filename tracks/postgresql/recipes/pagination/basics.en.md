---
title: "Pagination: the minimal solution"
lang: en
track: postgresql
kind: recipe
doc: basics
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Pagination: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL queries](../../modules/02-sql-queries/basics.en.md), [indexes](../../modules/05-indexes/basics.en.md) · **Time:** ~1 h

A list has to be served in pages. There are two ways: by offset and by key (keyset).

## Data

Three rows per minute, so `created_at` values repeat.

```sql
SET timezone = 'UTC';
CREATE TABLE posts (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    created_at timestamptz NOT NULL,
    title text NOT NULL
);
INSERT INTO posts (created_at, title)
SELECT timestamptz '2026-01-01 00:00+00' + (g / 3) * interval '1 minute', 'post ' || g
FROM generate_series(1, 100000) g;
CREATE INDEX posts_created_id ON posts (created_at DESC, id DESC);
ANALYZE posts;
```

## First and next page

The order must be **total**: `created_at` repeats, so the unique `id` is added. The next page starts strictly after the last row shown:

```sql
SELECT id, created_at, title FROM posts ORDER BY created_at DESC, id DESC LIMIT 3;

SELECT id, created_at, title FROM posts
WHERE (created_at, id) < ('2026-01-24 03:32+00', 99998)
ORDER BY created_at DESC, id DESC LIMIT 3;
```

```text
   id   |       created_at       |    title
--------+------------------------+-------------
 100000 | 2026-01-24 03:33:00+00 | post 100000
  99999 | 2026-01-24 03:33:00+00 | post 99999
  99998 | 2026-01-24 03:32:00+00 | post 99998

  id   |       created_at       |   title
-------+------------------------+------------
 99997 | 2026-01-24 03:32:00+00 | post 99997
 99996 | 2026-01-24 03:32:00+00 | post 99996
 99995 | 2026-01-24 03:31:00+00 | post 99995
```

The page cursor is the `(created_at, id)` pair of the last row.

## Related materials

- [Indexes](../../modules/05-indexes/overview.en.md)

## Sources

- [LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
- [Row comparison](https://www.postgresql.org/docs/17/functions-comparisons.html)
