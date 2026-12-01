---
title: "Запросы T-SQL: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Запросы T-SQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблица `orders` — из [базовой теории](basics.ru.md).

## Оконные функции

Окно считает агрегат, не сворачивая строки:

```sql
SELECT id, customer, total,
       SUM(total) OVER (PARTITION BY customer ORDER BY id) AS running,
       ROW_NUMBER() OVER (PARTITION BY customer ORDER BY total DESC) AS rn
FROM orders ORDER BY customer, id;
```

```text
id  customer  total  running  rn
1   ann       30.00  30.00    2
3   ann       50.00  80.00    1
2   bob       20.00  20.00    2
5   bob       70.00  90.00    1
4   cat       20.00  20.00    1
```

## CTE

Общее табличное выражение (CTE) даёт имя промежуточному результату:

```sql
WITH big AS (SELECT customer, SUM(total) AS t FROM orders GROUP BY customer)
SELECT * FROM big WHERE t >= 80 ORDER BY customer;
```

```text
customer  t
ann       80.00
bob       90.00
```

## Склейка строк и множества

```sql
SELECT STRING_AGG(customer, ',') WITHIN GROUP (ORDER BY id) AS names FROM orders;
SELECT customer FROM orders WHERE status = 'new' EXCEPT SELECT customer FROM orders WHERE status = 'paid';
```

```text
names
ann,bob,ann,cat,bob

customer
bob
cat
```

`UNION` убирает дубли, `UNION ALL` оставляет и дешевле; `INTERSECT` — общие строки, `EXCEPT` — разность.

## NOT IN и NULL

```sql
SELECT id FROM orders WHERE id NOT IN (SELECT id FROM (VALUES (1), (NULL)) v(id));
```

Результат пуст: сравнение с `NULL` неизвестно для каждой строки. Используйте `NOT EXISTS`.

## Лучшие практики

- Перечисляйте столбцы.
- Условия на столбец без функций, чтобы работал индекс.
- Для больших смещений — пагинация по ключу.

## Частые ошибки

- ❌ Использовать псевдоним из `SELECT` в `WHERE` → ошибка: `WHERE` выполняется раньше.
- ❌ `UNION` там, где нужен `UNION ALL`.

## Связанные материалы

- [Пагинация в PostgreSQL](../../../postgresql/recipes/pagination/overview.ru.md)

## Источники

- [OVER clause](https://learn.microsoft.com/sql/t-sql/queries/select-over-clause-transact-sql?view=sql-server-ver16)
- [WITH common_table_expression](https://learn.microsoft.com/sql/t-sql/queries/with-common-table-expression-transact-sql?view=sql-server-ver16)
- [STRING_AGG](https://learn.microsoft.com/sql/t-sql/functions/string-agg-transact-sql?view=sql-server-ver16)
