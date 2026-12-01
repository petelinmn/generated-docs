---
title: "JSON and XML: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# JSON and XML: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## OPENJSON

Turns JSON into rows. Without `WITH` it yields `key`, `value`, `type`; with `WITH`, typed columns. It needs compatibility level 130 or higher.

```sql
DECLARE @j nvarchar(max) = N'{"id":1,"name":"Ada","tags":["a","b"],"addr":{"city":"Oslo"}}';
SELECT * FROM OPENJSON(@j)
WITH (id int, name nvarchar(20), city nvarchar(20) '$.addr.city', tags nvarchar(max) AS JSON);
-- 1  Ada  Oslo  ["a","b"]
```

## Modifying

```sql
SELECT JSON_MODIFY(@j, '$.name', 'Bob');       -- replace
SELECT JSON_MODIFY(@j, 'append $.tags', 'c');  -- ["a","b","c"]
SELECT JSON_MODIFY(@j, '$.id', NULL);          -- removes "id" (lax mode)
```

## Building

`JSON_OBJECT` and `JSON_ARRAY` (2022). By default the object keeps `NULL` and the array skips it: `JSON_OBJECT('a':1,'b':NULL)` → `{"a":1,"b":null}`, `JSON_ARRAY(1,NULL,2)` → `[1,2]`. `FOR JSON` omits `NULL` properties by default; `INCLUDE_NULL_VALUES` includes them and `WITHOUT_ARRAY_WRAPPER` removes the array.

## Indexing

There is no "JSON index": add a computed column and index it.

```sql
ALTER TABLE o ADD customer AS CAST(JSON_VALUE(doc, '$.customer') AS nvarchar(100));
GO
CREATE INDEX ix_customer ON o (customer);
```

| Query condition | Plan on the test bed |
|---|---|
| `WHERE customer = N'c42'` | Index Seek |
| `WHERE CAST(JSON_VALUE(doc,'$.customer') AS nvarchar(100)) = N'c42'` | Index Seek |
| `WHERE JSON_VALUE(doc,'$.customer') = N'c42'` | Clustered Index Scan |

The expression must match the column definition. The simplest way is to filter by the column itself.

## Sources

- [OPENJSON](https://learn.microsoft.com/sql/t-sql/functions/openjson-transact-sql?view=sql-server-ver16)
- [JSON_MODIFY](https://learn.microsoft.com/sql/t-sql/functions/json-modify-transact-sql?view=sql-server-ver16)
- [Index JSON data](https://learn.microsoft.com/sql/relational-databases/json/index-json-data?view=sql-server-ver16)

## Related materials

- [Indexes](../05-indexes/overview.en.md)
