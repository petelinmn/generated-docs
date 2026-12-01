---
title: "Запросы T-SQL: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Запросы T-SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы SQL Server](../01-mssql-basics/basics.ru.md) · **Время:** ~3 ч

## Данные для примеров

```sql
CREATE TABLE orders (
    id int PRIMARY KEY, customer nvarchar(50) NOT NULL, status varchar(20) NOT NULL,
    total decimal(10,2) NOT NULL, discount decimal(10,2) NULL
);
INSERT INTO orders VALUES
    (1, N'ann', 'paid', 30, NULL), (2, N'bob', 'new', 20, 5), (3, N'ann', 'paid', 50, 0),
    (4, N'cat', 'new', 20, NULL), (5, N'bob', 'canceled', 70, NULL);
```

## SELECT, фильтр, порядок

`TOP` ограничивает число строк. Без `ORDER BY` порядок не гарантирован.

```sql
SELECT TOP (3) id, total FROM orders ORDER BY total DESC;
```

```text
id  total
5   70.00
3   50.00
1   30.00
```

`WITH TIES` добавляет строки с тем же значением, что у последней:

```sql
SELECT TOP (1) WITH TIES id, total FROM orders ORDER BY total;
```

```text
id  total
2   20.00
4   20.00
```

## Пагинация

```sql
SELECT id, total FROM orders ORDER BY total DESC, id
OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
```

```text
id  total
1   30.00
2   20.00
```

`OFFSET` требует `ORDER BY`. Добавляйте уникальный столбец (`id`), чтобы порядок был однозначным.

## NULL

`NULL` — неизвестное значение: сравнение с ним не истинно.

```sql
SELECT id FROM orders WHERE discount <> 5;
SELECT id, discount FROM orders ORDER BY discount, id;
```

```text
id
3

id  discount
1   NULL
4   NULL
5   NULL
3   .00
2   5.00
```

Строки с `NULL` не попали в `<> 5`; проверяйте `IS NULL`. При сортировке по возрастанию `NULL` идут **первыми** (в PostgreSQL — последними). `sqlcmd` показывает `0.00` как `.00`.

## Агрегаты и группировка

```sql
SELECT COUNT(*) AS all_rows, COUNT(discount) AS non_null, SUM(discount) AS s, AVG(discount) AS a FROM orders;
SELECT customer, COUNT(*) AS n, SUM(total) AS total FROM orders
GROUP BY customer HAVING SUM(total) > 50 ORDER BY total DESC;
```

```text
all_rows  non_null  s     a
5         2         5.00  2.500000

customer  n  total
bob       2  90.00
ann       2  80.00
```

Агрегаты, кроме `COUNT(*)`, пропускают `NULL`: среднее посчитано по двум значениям. `WHERE` фильтрует строки до группировки, `HAVING` — группы после.

## Ошибки новичка

- ❌ Столбец в `SELECT`, которого нет в `GROUP BY` и агрегатах → ошибка 8120.
- ❌ `= NULL` → ✅ `IS NULL`.
- ❌ `TOP` без `ORDER BY` в расчёте на «первые» строки.

## Связанные материалы

- [Запросы в PostgreSQL](../../../postgresql/modules/02-sql-queries/overview.ru.md)

## Источники

- [SELECT](https://learn.microsoft.com/sql/t-sql/queries/select-transact-sql?view=sql-server-ver16)
- [TOP](https://learn.microsoft.com/sql/t-sql/queries/top-transact-sql?view=sql-server-ver16)
- [ORDER BY, OFFSET, FETCH](https://learn.microsoft.com/sql/t-sql/queries/select-order-by-clause-transact-sql?view=sql-server-ver16)
