---
title: "SQL-запросы: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 02-sql-queries
part: 1
tags: [sql, select, where, group-by, having, order-by, limit]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# SQL-запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы PostgreSQL](../01-postgresql-basics/overview.ru.md) · **Время:** ~2 ч

## Данные для примеров

Все результаты модуля получены на PostgreSQL 17.11 с этой таблицей. У заказа 4 сумма неизвестна (`NULL`).

```sql
CREATE TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');
```

## SELECT, WHERE, ORDER BY

```sql
SELECT id, customer, amount
FROM orders
WHERE amount >= 30
ORDER BY amount DESC, id;
```

```text
 id | customer | amount
----+----------+--------
  5 | Grace    |  90.00
  6 | Grace    |  90.00
  2 | Ada      |  40.00
```

`SELECT` перечисляет столбцы и выражения, `FROM` называет источник, `WHERE` оставляет строки, для которых условие истинно, `ORDER BY` задаёт порядок. Без `ORDER BY` порядок строк не гарантирован. Второй ключ (`id`) делает порядок однозначным при равных суммах.

| Условие | Пример |
|---|---|
| сравнение | `amount >= 30`, `status <> 'new'` |
| диапазон (концы включены) | `created BETWEEN '2026-01-20' AND '2026-02-10'` |
| список | `customer IN ('Ada','Grace')` |
| шаблон | `customer LIKE 'A%'`, без учёта регистра `ILIKE 'a%'` |
| отсутствие значения | `amount IS NULL` |
| связки | `AND`, `OR`, `NOT`; `AND` связывает сильнее `OR` |

## Агрегаты и группы

```sql
SELECT customer, count(*), count(amount), sum(amount), round(avg(amount),2) AS avg
FROM orders GROUP BY customer ORDER BY customer;
```

```text
 customer | count | count |  sum   |  avg
----------+-------+-------+--------+-------
 Ada      |     2 |     2 |  65.00 | 32.50
 Grace    |     2 |     2 | 180.00 | 90.00
 Linus    |     2 |     1 |  10.00 | 10.00
```

`count(*)` считает строки, `count(amount)` — только значения не `NULL`; `sum` и `avg` тоже пропускают `NULL`.

`WHERE` фильтрует строки до группировки, `HAVING` — готовые группы:

```sql
SELECT customer, sum(amount) AS total
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY total DESC;
-- Grace 90.00 | Ada 65.00
```

## Ограничение вывода

```sql
SELECT id FROM orders ORDER BY id LIMIT 2 OFFSET 2;        -- 3, 4
SELECT id FROM orders WHERE id > 2 ORDER BY id LIMIT 2;    -- 3, 4
```

Первый вариант вычисляет и отбрасывает пропускаемые строки, поэтому дальние страницы дорожают. Второй (keyset-пагинация) продолжает с последнего увиденного ключа и может использовать индекс.

## Ошибки новичка

- ❌ `amount = NULL` → ✅ `amount IS NULL`.
- ❌ Агрегат в `WHERE` → ✅ в `HAVING`.
- ❌ `LIMIT` без `ORDER BY` → ✅ однозначная сортировка.
- ❌ `a OR b AND c` без скобок → ✅ расставить скобки.
- ❌ Двойные кавычки для строки → ✅ строки в одинарных.
- ❌ Выгрузить всю таблицу и суммировать в коде приложения → ✅ фильтровать и агрегировать в запросе.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Соединения и подзапросы](../04-joins-and-subqueries/overview.ru.md)

## Источники

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
