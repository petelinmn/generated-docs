---
title: "SQL-запросы: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 02-sql-queries
part: 1
tags: [null, distinct, case, unions, window-functions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# SQL-запросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) и ту же таблицу `orders`.

## NULL и трёхзначная логика

Условие может быть истинным, ложным или неизвестным; `WHERE` пропускает только истинные.

| Выражение | Результат |
|---|---|
| `NULL = NULL` | NULL |
| `NULL IS NOT DISTINCT FROM NULL` | true |
| `1 NOT IN (2, NULL)` | NULL |
| `TRUE OR NULL` | true |
| `FALSE AND NULL` | false |
| `'a' \|\| NULL` | NULL |
| `concat('a', NULL, 'b')` | `ab` |

`coalesce(x, 0)` подставляет первое не `NULL` значение, `nullif(a, b)` даёт `NULL`, если значения равны (удобно против деления на ноль).

При сортировке `NULL` считается больше любых значений: по возрастанию он в конце, по убыванию — в начале.

```sql
SELECT id, amount FROM orders ORDER BY amount DESC, id;
-- 4 NULL | 5 90.00 | 6 90.00 | 2 40.00 | 1 25.00 | 3 10.00
SELECT id, amount FROM orders ORDER BY amount DESC NULLS LAST, id;
-- 5 | 6 | 2 | 1 | 3 | 4
```

## DISTINCT и DISTINCT ON

`DISTINCT` убирает повторяющиеся строки результата. `DISTINCT ON (выражения)` — расширение PostgreSQL: оставляет первую строку каждой группы согласно `ORDER BY`, который должен начинаться с тех же выражений.

```sql
SELECT DISTINCT ON (customer) customer, id, amount
FROM orders ORDER BY customer, amount DESC NULLS LAST, id;
-- Ada 2 40.00 | Grace 5 90.00 | Linus 3 10.00
```

## CASE и FILTER

```sql
SELECT id, CASE WHEN amount IS NULL THEN 'unknown'
                WHEN amount >= 50   THEN 'big'
                ELSE 'small' END AS size
FROM orders ORDER BY id;
-- small, small, small, unknown, big, big

SELECT status, count(*), count(*) FILTER (WHERE amount >= 40) AS big
FROM orders GROUP BY status ORDER BY status;
-- canceled 1 1 | new 2 0 | paid 3 2
```

## Операции над наборами

| Операция | Результат |
|---|---|
| `UNION` | строки из обоих, без повторов |
| `UNION ALL` | всё подряд |
| `INTERSECT` | общие строки |
| `EXCEPT` | есть в первом, нет во втором |

```sql
SELECT customer FROM orders WHERE status = 'paid'
EXCEPT     SELECT customer FROM orders WHERE status = 'canceled';   -- Ada
SELECT customer FROM orders WHERE status = 'paid'
EXCEPT ALL SELECT customer FROM orders WHERE status = 'canceled';   -- Ada, Ada
```

Обе части обязаны иметь одинаковое число столбцов совместимых типов.

## Оконные функции

Агрегат с `OVER` не сворачивает строки: каждая остаётся и получает значение по своему окну.

```sql
SELECT id, customer, amount,
       sum(amount)  OVER (PARTITION BY customer ORDER BY id) AS running,
       row_number() OVER (PARTITION BY customer ORDER BY id) AS n
FROM orders ORDER BY customer, id;
```

```text
 id | customer | amount | running | n
----+----------+--------+---------+---
  1 | Ada      |  25.00 |   25.00 | 1
  2 | Ada      |  40.00 |   65.00 | 2
  5 | Grace    |  90.00 |   90.00 | 1
  6 | Grace    |  90.00 |  180.00 | 2
  3 | Linus    |  10.00 |   10.00 | 1
  4 | Linus    |        |   10.00 | 2
```

`rank` оставляет пропуски после равных значений (1, 1, 3), `dense_rank` — нет (1, 1, 2), `row_number` всегда различает строки. `lag` и `lead` читают соседние строки окна.

## Частые ошибки

- ❌ `ORDER BY amount DESC` и ждать наибольшую сумму первой при наличии `NULL` → ✅ `NULLS LAST`.
- ❌ `UNION` там, где дубликаты невозможны или нужны → ✅ `UNION ALL`.
- ❌ `DISTINCT` против дублей от соединения → ✅ найти причину размножения строк.
- ❌ Фильтр по оконной функции в `WHERE` → ✅ подзапрос или CTE.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)

## Источники

- [PostgreSQL 17: sorting rows](https://www.postgresql.org/docs/17/queries-order.html)
- [PostgreSQL 17: combining queries](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL 17: window functions tutorial](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL 17: conditional expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
