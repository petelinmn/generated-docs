---
title: "SELECT: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# SELECT: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [реляционная модель](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

Запросы выполнены на PostgreSQL 17.5, вывод скопирован из запуска. Таблица `products`: 10 товаров с категорией, ценой, остатком (`stock`, у двух `NULL`) и датой добавления.

## Выбор, выражения, сортировка

```sql
SELECT name, price, price * 1.2 AS price_with_vat FROM products WHERE category = 'input' ORDER BY price DESC;
```

```text
   name   | price | price_with_vat
----------+-------+----------------
 Webcam   | 59.00 |         70.800
 Keyboard | 49.90 |         59.880
 Mouse    | 19.50 |         23.400
(3 rows)
```

`price * 1.2` вычисляется для каждой строки; `AS` даёт имя столбцу; `ORDER BY ... DESC` — по убыванию.

## Фильтрация

```sql
SELECT name, price FROM products WHERE price BETWEEN 20 AND 50 AND category IN ('input','audio','accessory') ORDER BY price;
```

```text
     name     | price
--------------+-------
 USB hub      | 24.00
 Laptop stand | 34.00
 Speaker      | 45.00
 Keyboard     | 49.90
(4 rows)
```

```sql
SELECT name FROM products WHERE name LIKE 'Monitor%' OR name ILIKE '%hdmi%' ORDER BY name;
```

```text
    name
------------
 Cable HDMI
 Monitor 24
 Monitor 27
(3 rows)
```

`LIKE` чувствителен к регистру, `ILIKE` (расширение PostgreSQL) — нет; `%` — любая последовательность символов.

## Уникальные значения

```sql
SELECT DISTINCT category FROM products ORDER BY category;
```

```text
 category
-----------
 accessory
 audio
 display
 input
(4 rows)
```

## NULL в сортировке и условиях

```sql
SELECT name, stock FROM products ORDER BY stock DESC NULLS LAST, name LIMIT 4;
```

```text
    name    | stock
------------+-------
 Cable HDMI |   100
 Mouse      |    40
 Speaker    |    20
 Keyboard   |    15
(4 rows)
```

В PostgreSQL по умолчанию `NULL` считается больше любого значения: при `DESC` он идёт первым, поэтому `NULLS LAST` ставит его в конец.

```sql
SELECT name, stock, COALESCE(stock, 0) AS stock_or_zero, stock > 0 AS in_stock FROM products WHERE id IN (4,5) ORDER BY id;
```

```text
    name    | stock | stock_or_zero | in_stock
------------+-------+---------------+----------
 Monitor 24 |     0 |             0 | f
 USB hub    |       |             0 |
(2 rows)
```

`stock > 0` для `NULL` даёт `NULL` — товар без данных не «в наличии» и не «нет в наличии».

## Постраничная выдача

```sql
SELECT id, name FROM products ORDER BY id LIMIT 3 OFFSET 3;
```

```text
 id |    name
----+------------
  4 | Monitor 24
  5 | USB hub
  6 | Webcam
(3 rows)
```

`LIMIT 3 OFFSET 3` — строки 4–6 при фиксированном порядке. Без `ORDER BY` страницы были бы случайными.

## Целочисленное деление

```sql
SELECT 7 / 2 AS int_div, 7 / 2.0 AS numeric_div, 7 % 2 AS modulo, round(2.5) AS r25, round(3.5) AS r35, round(2.5::float8) AS rf25;
```

```text
 int_div |    numeric_div     | modulo | r25 | r35 | rf25
---------+--------------------+--------+-----+-----+------
       3 | 3.5000000000000000 |      1 |   3 |   4 |    2
(1 row)
```

`7 / 2` с целыми — `3`; `round(2.5)` для `numeric` даёт 3 (от нуля), для `float8` — 2 (к чётному): будьте осторожны с типами.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL: Pattern Matching](https://www.postgresql.org/docs/17/functions-matching.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
