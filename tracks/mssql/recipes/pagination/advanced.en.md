---
title: "Pagination: production-ready"
lang: en
track: mssql
kind: recipe
doc: advanced
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Pagination: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The cost of a large OFFSET

Skipped rows are read anyway. On the test bed: `OFFSET 0` takes 3 logical reads, `OFFSET 90000` takes 382.

## Keyset pagination

Pass the key of the last row shown:



```sql
DECLARE @c datetime2(3), @i int;
SELECT @c = created, @i = id FROM posts
ORDER BY created DESC, id DESC OFFSET 89999 ROWS FETCH NEXT 1 ROWS ONLY;   -- stands for "last seen row"

SELECT TOP (3) id FROM posts
WHERE created <= @c AND (created < @c OR id < @i)
ORDER BY created DESC, id DESC;           -- 10000, 9999, 9998 with 3 logical reads
```


The `created <= @c` condition gives the index a seek boundary, the second part resolves equal values. T-SQL has no tuple comparison `(a, b) < (x, y)`.

Give the client an opaque cursor (encoded key values) and limit the page size.

## Sources

- [Pagination](https://learn.microsoft.com/ef/core/querying/pagination)

## Related materials

- [Performance](../../modules/09-performance-plans/overview.en.md)
