---
title: "Exercises: Full-text search and extensions"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Exercises: Full-text search and extensions

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Search the catalogue

**Task:** find products for the word `ceramic` sorted by rank.

**Expected result:** products 1 and 4.

<details><summary>Hint</summary>

The `search` column.

</details>

<details><summary>Solution</summary>

```sql
SELECT id, name, ts_rank(search, q) AS rank
FROM products, websearch_to_tsquery('english','ceramic') q
WHERE search @@ q
ORDER BY rank DESC, id;
```

</details>

## 2. 🟡 A fallback

**Task:** if full-text search is empty, show similar names.

**Expected result:** `Red teapot` for `teapto` with threshold 0.5.

<details><summary>Hint</summary>

Two CTEs and `NOT EXISTS`.

</details>

<details><summary>Solution</summary>

```sql
SET pg_trgm.word_similarity_threshold = 0.5;
WITH exact AS (
  SELECT id, name FROM products WHERE search @@ websearch_to_tsquery('english','teapto')
)
SELECT id, name FROM exact
UNION ALL
SELECT id, name FROM products
WHERE NOT EXISTS (SELECT 1 FROM exact) AND 'teapto' <% name;
```

</details>

## 3. 🔴 Booking without overlaps

**Task:** allow adjacent bookings (the end of one equals the start of another).

**Expected result:** a booking from 11:00 to 12:00 is inserted after 10:00–11:00.

<details><summary>Hint</summary>

A half-open interval `[)`.

</details>

<details><summary>Solution</summary>

```sql
INSERT INTO booking VALUES (1,'[2026-12-01 11:00, 2026-12-01 12:00)');
```

The right bound is not part of the interval, so `&&` is false for adjacent bookings.

</details>
