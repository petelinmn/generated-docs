---
title: "Индексы: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Индексы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [моделирование и DDL](../03-data-modeling-ddl/basics.ru.md) · **Время:** ~3 ч

## Зачем

Индекс — упорядоченная структура (B-дерево), позволяющая найти строки, не читая всю таблицу. Платят за это местом и замедлением записи.

| Индекс | Что в листьях | Сколько на таблицу |
|---|---|---|
| кластерный (clustered) | сами строки, в порядке ключа | один |
| некластерный (nonclustered) | ключ и указатель на строку | до 999 |

Таблица без кластерного индекса называется кучей (heap). `PRIMARY KEY` по умолчанию создаёт кластерный.

## Стенд

```sql
CREATE TABLE sales (
    id int IDENTITY PRIMARY KEY,
    customer_id int NOT NULL, status varchar(10) NOT NULL, created date NOT NULL,
    amount decimal(10,2) NOT NULL, code varchar(20) NOT NULL, note nvarchar(100) NULL);

INSERT sales (customer_id, status, created, amount, code, note)
SELECT value % 1000, CASE WHEN value % 100 = 0 THEN 'open' ELSE 'done' END,
       DATEADD(day, value % 365, '2025-01-01'), value % 500, CONCAT('C', value), REPLICATE(N'x', 50)
FROM GENERATE_SERIES(1, 100000);
UPDATE STATISTICS sales WITH FULLSCAN;
```

## Измерить

`SET STATISTICS IO ON` показывает число прочитанных страниц (logical reads).

```sql
SET STATISTICS IO ON;
SELECT COUNT(*) FROM sales WHERE customer_id = 42;   -- logical reads 1827 (full scan)
GO
CREATE INDEX ix_sales_customer ON sales (customer_id);
GO
SELECT COUNT(*) FROM sales WHERE customer_id = 42;   -- logical reads 2
```

Числа получены на этом стенде; у вас могут немного отличаться.

## Seek и Scan

**Index Seek** идёт по дереву к нужному диапазону, **Scan** читает индекс или таблицу целиком. Посмотреть план текстом: `SET SHOWPLAN_TEXT ON` (отдельным пакетом).

## Ошибки новичка

- ❌ Индекс на каждый столбец.
- ❌ Считать, что внешний ключ уже проиндексирован.
- ❌ Судить о скорости по маленькой таблице.

## Связанные материалы

- [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)

## Источники

- [Clustered and nonclustered indexes](https://learn.microsoft.com/sql/relational-databases/indexes/clustered-and-nonclustered-indexes-described?view=sql-server-ver16)
- [SET STATISTICS IO](https://learn.microsoft.com/sql/t-sql/statements/set-statistics-io-transact-sql?view=sql-server-ver16)
