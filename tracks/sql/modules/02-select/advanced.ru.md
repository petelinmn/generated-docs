---
title: "SELECT: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# SELECT: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Логический порядок выполнения

`FROM` → `WHERE` → `GROUP BY` → `HAVING` → `SELECT` → `DISTINCT` → `ORDER BY` → `LIMIT`. Поэтому псевдоним из `SELECT` нельзя использовать в `WHERE`, но можно в `ORDER BY`:

```sql
SELECT name, price AS p FROM products WHERE p > 100;
```

```text
ERROR:  column "p" does not exist
LINE 1: SELECT name, price AS p FROM products WHERE p > 100;
                                                    ^
```

```sql
SELECT name, price AS p FROM products ORDER BY p DESC LIMIT 2;
```

```text
    name    |   p
------------+--------
 Monitor 27 | 329.00
 Monitor 24 | 199.00
(2 rows)
```

## Выражения: строки, даты, CASE, приведение типов

```sql
SELECT name || ' (' || category || ')' AS label, upper(left(name, 3)) AS code, length(name) AS len FROM products WHERE id <= 3 ORDER BY id;
```

```text
        label         | code | len
----------------------+------+-----
 Keyboard (input)     | KEY  |   8
 Mouse (input)        | MOU  |   5
 Monitor 27 (display) | MON  |  10
(3 rows)
```

```sql
SELECT name, added, added + 30 AS plus30, date_trunc('month', added)::date AS month_start, extract(month FROM added) AS m FROM products WHERE id IN (1,6) ORDER BY id;
```

```text
   name   |   added    |   plus30   | month_start | m
----------+------------+------------+-------------+---
 Keyboard | 2026-01-10 | 2026-02-09 | 2026-01-01  | 1
 Webcam   | 2026-03-05 | 2026-04-04 | 2026-03-01  | 3
(2 rows)
```

```sql
SELECT name, CASE WHEN price < 25 THEN 'cheap' WHEN price < 100 THEN 'mid' ELSE 'premium' END AS tier FROM products WHERE id IN (2,6,3) ORDER BY id;
```

```text
    name    |  tier
------------+---------
 Mouse      | cheap
 Monitor 27 | premium
 Webcam     | mid
(3 rows)
```

```sql
SELECT name, price::int AS price_int, CAST(price AS text) AS price_text, '42'::int + 1 AS parsed FROM products WHERE id = 1;
```

```text
   name   | price_int | price_text | parsed
----------+-----------+------------+--------
 Keyboard |        50 | 49.90      |     43
(1 row)
```

Приведение — `::тип` или `CAST(... AS тип)`; `price::int` округляет, а не отбрасывает дробную часть.

## Keyset-пагинация

`OFFSET n` заставляет базу прочитать и выбросить `n` строк, чем глубже страница, тем дороже. Альтернатива — запомнить последнее значение ключа и взять следующие:

```sql
SELECT id, name FROM products WHERE id > 6 ORDER BY id LIMIT 3;
```

```text
 id |    name
----+------------
  7 | Headset
  8 | Speaker
  9 | Cable HDMI
(3 rows)
```

Запрос продолжает после `id = 6` и использует индекс по ключу ([индексы](../10-indexes/overview.ru.md)). Минус: нужен стабильный уникальный порядок и нельзя «прыгнуть» на страницу N.

## Подзапрос в условии

```sql
SELECT name FROM products WHERE price > ALL (SELECT price FROM products WHERE category = 'audio');
```

```text
    name
------------
 Monitor 27
 Monitor 24
(2 rows)
```

`> ALL` — дороже каждого товара категории `audio` (максимум 89.90). Подробнее — [подзапросы](../07-subqueries-and-cte/overview.ru.md).

## Лучшие практики

- Перечисляйте столбцы вместо `SELECT *`.
- Всегда задавайте `ORDER BY` вместе с `LIMIT`.
- Не оборачивайте индексируемый столбец в функцию в `WHERE` (`WHERE lower(name) = ...` не использует обычный индекс).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL: Pattern Matching](https://www.postgresql.org/docs/17/functions-matching.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
