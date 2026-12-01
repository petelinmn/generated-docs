---
title: "Индексы: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Индексы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Key Lookup и покрывающий индекс

Если нужного столбца нет в некластерном индексе, сервер для каждой найденной строки идёт в кластерный (Key Lookup). `INCLUDE` добавляет столбцы в листья:

```sql
SELECT SUM(amount) FROM sales WHERE customer_id = 42;   -- logical reads 317 (lookups)

CREATE INDEX ix_sales_customer ON sales (customer_id) INCLUDE (amount) WITH (DROP_EXISTING = ON);

SELECT SUM(amount) FROM sales WHERE customer_id = 42;   -- logical reads 3
```

## Составной ключ

Индекс `(a, b)` помогает искать по `a` и по `a` вместе с `b`, но не позволяет сделать seek только по `b`. Сначала столбцы равенства, затем диапазона.

## Фильтрованный индекс

Индексирует только часть строк: меньше и дешевле.

```sql
CREATE INDEX ix_open ON sales (created) INCLUDE (amount) WHERE status = 'open';
-- on the test bed: 5 pages, versus 248-309 pages of the full nonclustered indexes
```

Он используется, только если оптимизатор уверен, что условие запроса укладывается в фильтр; с параметром вместо константы это не всегда так.

## Уникальный индекс и NULL

В SQL Server уникальный индекс допускает **только один** `NULL` (в PostgreSQL — по умолчанию много). Обход — фильтр:

```sql
CREATE TABLE u (x int NULL);
CREATE UNIQUE INDEX ux ON u (x) WHERE x IS NOT NULL;
INSERT u VALUES (NULL), (NULL);   -- allowed
```

## SARG: условие, пригодное для поиска

| Условие по индексу на `code varchar` | План |
|---|---|
| `code = 'C5'` | Index Seek |
| `code LIKE 'C5%'` | Index Seek |
| `code = N'C5'` | Index Scan |
| `LEFT(code, 2) = 'C5'` | Index Scan |
| `code LIKE '%5'` | Index Scan |

Функция над столбцом и неявное преобразование типа столбца мешают поиску. `N'...'` против `varchar` заставил преобразовать **столбец** в `nvarchar`. Поведение зависит от сортировки (collation) базы; результат получен на настройках контейнера по умолчанию. Следите за типом параметров из приложения.

## Лучшие практики

- Кластерный ключ — узкий, уникальный, неизменяемый, возрастающий: он входит в каждый некластерный индекс.
- Проверяйте использование (`sys.dm_db_index_usage_stats`) и удаляйте лишние.

## Источники

- [Create indexes with included columns](https://learn.microsoft.com/sql/relational-databases/indexes/create-indexes-with-included-columns?view=sql-server-ver16)
- [Create filtered indexes](https://learn.microsoft.com/sql/relational-databases/indexes/create-filtered-indexes?view=sql-server-ver16)

## Связанные материалы

- [Производительность и планы](../09-performance-plans/overview.ru.md)
