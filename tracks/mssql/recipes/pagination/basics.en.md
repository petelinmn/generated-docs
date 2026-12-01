---
title: "Pagination: minimal solution"
lang: en
track: mssql
kind: recipe
doc: basics
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Pagination: minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [T-SQL queries](../../modules/02-tsql-queries/basics.en.md), [indexes](../../modules/05-indexes/basics.en.md)

## OFFSET / FETCH



```sql
CREATE TABLE posts (id int IDENTITY PRIMARY KEY, created datetime2(3) NOT NULL, title nvarchar(50));
INSERT posts (created, title)
SELECT DATEADD(minute, value / 3, '2026-01-01'), CONCAT(N'p', value) FROM GENERATE_SERIES(1, 100000);
CREATE INDEX ix_posts_page ON posts (created DESC, id DESC) INCLUDE (title);

SELECT id FROM posts ORDER BY created DESC, id DESC
OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY;     -- 100000, 99999, 99998
```


`ORDER BY` is required and must be **unambiguous**: add a unique column, otherwise rows with equal keys may repeat or vanish between pages.

## Sources

- [ORDER BY: OFFSET and FETCH](https://learn.microsoft.com/sql/t-sql/queries/select-order-by-clause-transact-sql?view=sql-server-ver16)

## Related materials

- [Pagination in a C# API](../../../csharp/recipes/pagination-filtering/overview.en.md)
