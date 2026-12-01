---
title: "JSON and XML: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# JSON and XML: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [queries](../02-tsql-queries/basics.en.md) · **Time:** ~2 h

SQL Server 2022 has no separate `json` type: the document is stored in `nvarchar` and parsed by functions.

## Reading values

```sql
DECLARE @j nvarchar(max) = N'{"id":1,"name":"Ada","tags":["a","b"],"addr":{"city":"Oslo"}}';

SELECT JSON_VALUE(@j, '$.name'), JSON_VALUE(@j, '$.addr.city'), JSON_VALUE(@j, '$.tags[1]');  -- Ada, Oslo, b
SELECT JSON_QUERY(@j, '$.addr');   -- {"city":"Oslo"}
SELECT JSON_VALUE(@j, '$.addr');   -- NULL: an object is not a scalar
SELECT ISJSON(@j), ISJSON('x');    -- 1, 0
```

`JSON_VALUE` is for scalars, `JSON_QUERY` for objects and arrays.

## From rows to JSON

```sql
CREATE TABLE o (id int IDENTITY PRIMARY KEY,
                doc nvarchar(max) CONSTRAINT ck_json CHECK (ISJSON(doc) = 1));
INSERT o VALUES (N'{"customer":"Ada","total":50}'), (N'{"customer":"Bob","total":70}');

SELECT id, JSON_VALUE(doc, '$.customer') AS [c.name]
FROM o ORDER BY id
FOR JSON PATH, ROOT('orders');
-- {"orders":[{"id":1,"c":{"name":"Ada"}},{"id":2,"c":{"name":"Bob"}}]}
```

## Beginner mistakes

- ❌ A column without an `ISJSON` check.
- ❌ `JSON_VALUE` on an object and surprise at `NULL`.
- ❌ Everything in JSON, including what you join and filter by.

## Sources

- [JSON data in SQL Server](https://learn.microsoft.com/sql/relational-databases/json/json-data-sql-server?view=sql-server-ver16)
- [FOR JSON](https://learn.microsoft.com/sql/relational-databases/json/format-query-results-as-json-with-for-json-sql-server?view=sql-server-ver16)

## Related materials

- [PostgreSQL: JSONB](../../../postgresql/modules/08-json-and-operators/overview.en.md)
