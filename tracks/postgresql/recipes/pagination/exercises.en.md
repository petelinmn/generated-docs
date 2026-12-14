---
title: "Exercises: pagination"
lang: en
track: postgresql
kind: recipe
doc: exercises
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: pagination

🌐 [Русский](exercises.ru.md) · **English**

> The `posts` table is from [the minimal solution](basics.en.md).

## 1. 🟢 The second page of 5

**Task:** get the first page of 5, then the second using its last row.

<details><summary>Hint</summary>

`(created_at, id) < (...)`.

</details>

<details><summary>Solution</summary>

```sql
WITH first AS (
    SELECT created_at, id FROM posts ORDER BY created_at DESC, id DESC LIMIT 5
), last AS (
    SELECT created_at, id FROM first ORDER BY created_at, id LIMIT 1
)
SELECT p.id FROM posts p, last
WHERE (p.created_at, p.id) < (last.created_at, last.id)
ORDER BY p.created_at DESC, p.id DESC LIMIT 5;
```

In an application the cursor arrives as parameters, not a subquery.

</details>

## 2. 🟡 A page backwards

**Task:** get the 3 rows before the cursor `('2026-01-24 03:31+00', 99995)` in the usual output order.

<details><summary>Hint</summary>

`>` with ascending order, then re-sort.

</details>

<details><summary>Solution</summary>

```sql
SELECT * FROM (
    SELECT id, created_at FROM posts
    WHERE (created_at, id) > ('2026-01-24 03:31+00', 99995)
    ORDER BY created_at, id LIMIT 3
) page
ORDER BY created_at DESC, id DESC;
```

The inner query takes the rows closest to the cursor, the outer restores the usual order.

</details>

## 3. 🔴 Pagination with a filter

**Task:** page only through posts whose title ends in `7` without reading the whole table.

<details><summary>Hint</summary>

A partial index with the same predicate.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX posts_sevens ON posts (created_at DESC, id DESC) WHERE title LIKE '%7';
SELECT id, title FROM posts WHERE title LIKE '%7' ORDER BY created_at DESC, id DESC LIMIT 3;
```

The query predicate must match the index predicate.

</details>
