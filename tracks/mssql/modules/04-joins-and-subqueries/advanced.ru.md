---
title: "Соединения и подзапросы: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Соединения и подзапросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## NOT IN и NULL

Если подзапрос возвращает хотя бы один `NULL`, `NOT IN` не вернёт ни строки: сравнение с `NULL` даёт «неизвестно».

```sql
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders);  -- no rows
```

Используйте `NOT EXISTS`.

## APPLY

`APPLY` выполняет правую часть **для каждой строки слева** и может ссылаться на неё. `CROSS APPLY` убирает строки без результата, `OUTER APPLY` оставляет. Типичная задача — «самый крупный заказ каждого клиента»:

```sql
SELECT c.name, x.id, x.total
FROM customers c
CROSS APPLY (SELECT TOP (1) id, total FROM orders o
             WHERE o.customer_id = c.id ORDER BY total DESC) AS x;
-- Ada 10 50.00, Bob 12 70.00   (OUTER APPLY also returns Eve NULL NULL)
```

`CROSS APPLY (VALUES ...)` разворачивает столбцы в строки:

```sql
SELECT o.id, v.k, v.val
FROM orders o
CROSS APPLY (VALUES ('total', o.total), ('double', o.total * 2)) AS v(k, val)
WHERE o.id = 10;
-- 10 total 50.00
-- 10 double 100.00
```

## CTE

Общее табличное выражение (common table expression) даёт имя подзапросу в пределах одной инструкции. Результат CTE **не материализуется**: каждое обращение выполняет запрос заново. Для многократного использования большого результата берите временную таблицу.

```sql
WITH totals AS (SELECT customer_id, SUM(total) AS s FROM orders GROUP BY customer_id)
SELECT c.name, t.s FROM totals t JOIN customers c ON c.id = t.customer_id;
```

Предыдущая инструкция перед `WITH` должна заканчиваться точкой с запятой.

## Рекурсивный CTE

```sql
CREATE TABLE emp (id int PRIMARY KEY, boss int NULL, name nvarchar(20));
INSERT emp VALUES (1, NULL, N'Root'), (2, 1, N'Lead'), (3, 2, N'Dev');
GO
WITH tree AS (
    SELECT id, name, 0 AS lvl FROM emp WHERE boss IS NULL      -- anchor
    UNION ALL
    SELECT e.id, e.name, t.lvl + 1 FROM emp e JOIN tree t ON e.boss = t.id
)
SELECT name, lvl FROM tree ORDER BY lvl;                       -- Root 0, Lead 1, Dev 2
```

По умолчанию рекурсия ограничена 100 уровнями, иначе ошибка 530. Подсказка `OPTION (MAXRECURSION n)` принимает от 0 до 32767; 0 снимает ограничение — тогда цикл в данных даст бесконечный запрос.

## Операции над множествами

| Оператор | Результат | Дубликаты |
|---|---|---|
| `UNION` | объединение | убирает |
| `UNION ALL` | объединение | оставляет, дешевле |
| `INTERSECT` | общее | убирает |
| `EXCEPT` | есть в первом, нет во втором | убирает |

Они считают два `NULL` одинаковыми, в отличие от `=`.

## Лучшие практики

- Проверяйте кардинальность: одна строка на клиента или несколько.
- Индексируйте столбцы внешних ключей: SQL Server не создаёт такой [индекс](../05-indexes/overview.ru.md) сам.

## Источники

- [FROM: APPLY](https://learn.microsoft.com/sql/t-sql/queries/from-transact-sql?view=sql-server-ver16)
- [WITH common_table_expression](https://learn.microsoft.com/sql/t-sql/queries/with-common-table-expression-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Индексы](../05-indexes/overview.ru.md)
