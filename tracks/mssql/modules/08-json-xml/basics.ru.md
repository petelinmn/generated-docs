---
title: "JSON и XML: базовая теория"
lang: ru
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

# JSON и XML: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [запросы](../02-tsql-queries/basics.ru.md) · **Время:** ~2 ч

В SQL Server 2022 отдельного типа `json` нет: документ хранят в `nvarchar` и разбирают функциями.

## Чтение значений

```sql
DECLARE @j nvarchar(max) = N'{"id":1,"name":"Ada","tags":["a","b"],"addr":{"city":"Oslo"}}';

SELECT JSON_VALUE(@j, '$.name'), JSON_VALUE(@j, '$.addr.city'), JSON_VALUE(@j, '$.tags[1]');  -- Ada, Oslo, b
SELECT JSON_QUERY(@j, '$.addr');   -- {"city":"Oslo"}
SELECT JSON_VALUE(@j, '$.addr');   -- NULL: an object is not a scalar
SELECT ISJSON(@j), ISJSON('x');    -- 1, 0
```

`JSON_VALUE` — для скаляров, `JSON_QUERY` — для объектов и массивов.

## Из строк в JSON

```sql
CREATE TABLE o (id int IDENTITY PRIMARY KEY,
                doc nvarchar(max) CONSTRAINT ck_json CHECK (ISJSON(doc) = 1));
INSERT o VALUES (N'{"customer":"Ada","total":50}'), (N'{"customer":"Bob","total":70}');

SELECT id, JSON_VALUE(doc, '$.customer') AS [c.name]
FROM o ORDER BY id
FOR JSON PATH, ROOT('orders');
-- {"orders":[{"id":1,"c":{"name":"Ada"}},{"id":2,"c":{"name":"Bob"}}]}
```

## Ошибки новичка

- ❌ Столбец без проверки `ISJSON`.
- ❌ `JSON_VALUE` для объекта и удивление `NULL`.
- ❌ Всё в JSON, включая то, по чему соединяют и фильтруют.

## Источники

- [JSON data in SQL Server](https://learn.microsoft.com/sql/relational-databases/json/json-data-sql-server?view=sql-server-ver16)
- [FOR JSON](https://learn.microsoft.com/sql/relational-databases/json/format-query-results-as-json-with-for-json-sql-server?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: JSONB](../../../postgresql/modules/08-json-and-operators/overview.ru.md)
