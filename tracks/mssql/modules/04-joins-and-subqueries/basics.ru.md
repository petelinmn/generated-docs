---
title: "Соединения и подзапросы: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Соединения и подзапросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [запросы T-SQL](../02-tsql-queries/basics.ru.md), [моделирование](../03-data-modeling-ddl/basics.ru.md) · **Время:** ~3 ч

## Данные для примеров

```sql
CREATE TABLE customers (id int PRIMARY KEY, name nvarchar(50));
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NULL, total decimal(10,2));
INSERT customers VALUES (1, N'Ada'), (2, N'Bob'), (3, N'Eve');
INSERT orders VALUES (10, 1, 50), (11, 1, 20), (12, 2, 70), (13, NULL, 5);
```

## Виды соединений

| Соединение | Что в результате | Строк здесь |
|---|---|---|
| `INNER JOIN` | только пары, прошедшие условие | 3 |
| `LEFT JOIN` | все слева, справа `NULL`, если пары нет | 4 |
| `RIGHT JOIN` | зеркально | |
| `FULL JOIN` | все с обеих сторон | 5 |
| `CROSS JOIN` | все комбинации | 12 |

```sql
SELECT c.name, o.id
FROM customers AS c
LEFT JOIN orders AS o ON o.customer_id = c.id
ORDER BY c.id, o.id;
-- Ada 10, Ada 11, Bob 12, Eve NULL
```

## ON и WHERE во внешнем соединении

Условие в `ON` решает, какие строки считать парой. Условие в `WHERE` фильтрует результат и отбрасывает строки с `NULL`.

```sql
SELECT c.name, o.id FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id AND o.total > 30;   -- Ada 10, Bob 12, Eve NULL

SELECT c.name, o.id FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id WHERE o.total > 30; -- Ada 10, Bob 12
```

## Агрегаты после соединения

```sql
SELECT c.name, COUNT(*) AS rows_count, COUNT(o.id) AS orders_count, SUM(o.total) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name;
-- Ada 2 2 70.00
-- Bob 1 1 70.00
-- Eve 1 0 NULL
```

`COUNT(*)` считает и пустую строку внешнего соединения; для «сколько заказов» берите `COUNT(o.id)`.

## EXISTS: есть ли связанные строки

```sql
SELECT name FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);      -- Ada, Bob

SELECT name FROM customers c
WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);  -- Eve
```

`EXISTS` не размножает строки, а соединение с таблицей «многие» — размножает.

## Ошибки новичка

- ❌ Забытое условие соединения: декартово произведение.
- ❌ Фильтр правой таблицы в `WHERE` после `LEFT JOIN`.
- ❌ Имя столбца без псевдонима таблицы, когда оно есть в обеих: `Ambiguous column name`.
- ❌ Синтаксис `USING (...)`: в T-SQL его нет, пишите `ON`.

## Связанные материалы

- [Запросы T-SQL](../02-tsql-queries/overview.ru.md)
- [PostgreSQL: соединения](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)

## Источники

- [Joins](https://learn.microsoft.com/sql/relational-databases/performance/joins?view=sql-server-ver16)
- [EXISTS](https://learn.microsoft.com/sql/t-sql/language-elements/exists-transact-sql?view=sql-server-ver16)
