---
title: "JSON и XML: продвинутая теория"
lang: ru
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

# JSON и XML: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## OPENJSON

Разворачивает JSON в строки. Без `WITH` даёт `key`, `value`, `type`; с `WITH` — типизированные столбцы. Требует уровня совместимости 130 или выше.

```sql
DECLARE @j nvarchar(max) = N'{"id":1,"name":"Ada","tags":["a","b"],"addr":{"city":"Oslo"}}';
SELECT * FROM OPENJSON(@j)
WITH (id int, name nvarchar(20), city nvarchar(20) '$.addr.city', tags nvarchar(max) AS JSON);
-- 1  Ada  Oslo  ["a","b"]
```

## Изменение

```sql
SELECT JSON_MODIFY(@j, '$.name', 'Bob');       -- replace
SELECT JSON_MODIFY(@j, 'append $.tags', 'c');  -- ["a","b","c"]
SELECT JSON_MODIFY(@j, '$.id', NULL);          -- removes "id" (lax mode)
```

## Построение

`JSON_OBJECT` и `JSON_ARRAY` (2022). По умолчанию объект сохраняет `NULL`, а массив пропускает: `JSON_OBJECT('a':1,'b':NULL)` → `{"a":1,"b":null}`, `JSON_ARRAY(1,NULL,2)` → `[1,2]`. `FOR JSON` по умолчанию пропускает `NULL`-свойства; включает их `INCLUDE_NULL_VALUES`, а `WITHOUT_ARRAY_WRAPPER` убирает массив.

## Индексирование

Индекса «по JSON» нет: создают вычисляемый столбец и индекс на нём.

```sql
ALTER TABLE o ADD customer AS CAST(JSON_VALUE(doc, '$.customer') AS nvarchar(100));
GO
CREATE INDEX ix_customer ON o (customer);
```

| Условие запроса | План на стенде |
|---|---|
| `WHERE customer = N'c42'` | Index Seek |
| `WHERE CAST(JSON_VALUE(doc,'$.customer') AS nvarchar(100)) = N'c42'` | Index Seek |
| `WHERE JSON_VALUE(doc,'$.customer') = N'c42'` | Clustered Index Scan |

Выражение должно совпадать с определением столбца. Проще всего фильтровать по самому столбцу.

## Источники

- [OPENJSON](https://learn.microsoft.com/sql/t-sql/functions/openjson-transact-sql?view=sql-server-ver16)
- [JSON_MODIFY](https://learn.microsoft.com/sql/t-sql/functions/json-modify-transact-sql?view=sql-server-ver16)
- [Index JSON data](https://learn.microsoft.com/sql/relational-databases/json/index-json-data?view=sql-server-ver16)

## Связанные материалы

- [Индексы](../05-indexes/overview.ru.md)
