---
title: "Оконные функции: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Оконные функции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Рамка окна (frame)

После `ORDER BY` в окне есть **рамка** — набор строк, который видит функция для текущей строки. Режимы: `ROWS` (по числу строк), `RANGE` (по значению ключа сортировки, включая «одинаковые» строки-peers) и `GROUPS` (по группам одинаковых значений).

Рамка по умолчанию при наличии `ORDER BY` — `RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`. Поэтому при одинаковых ключах нарастающий итог «прыгает» сразу на всю группу равных значений, а `ROWS` считает строго построчно:

```sql
SELECT id, amount, sum(amount) OVER (ORDER BY amount) AS running_default, sum(amount) OVER (ORDER BY amount ROWS UNBOUNDED PRECEDING) AS running_rows FROM sales WHERE region = 'EU' ORDER BY amount, id;
```

```text
 id | amount | running_default | running_rows
----+--------+-----------------+--------------
  4 |     50 |              50 |           50
  1 |    100 |             150 |          150
  2 |    200 |             550 |          350
  3 |    200 |             550 |          550
(4 rows)
```

У двух строк со значением 200 `running_default` одинаков (550), а `running_rows` растёт 350 → 550.

### last_value и рамка по умолчанию

`last_value` с рамкой по умолчанию возвращает текущую строку, а не последнюю в окне. Чтобы получить настоящее последнее значение, расширьте рамку:

```sql
SELECT day, amount, first_value(amount) OVER w AS first, last_value(amount) OVER w AS last_default, last_value(amount) OVER (ORDER BY day ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS last_full FROM sales WHERE region = 'EU' WINDOW w AS (ORDER BY day) ORDER BY day;
```

```text
    day     | amount | first | last_default | last_full
------------+--------+-------+--------------+-----------
 2026-01-01 |    100 |   100 |          100 |        50
 2026-01-02 |    200 |   100 |          200 |        50
 2026-01-03 |    200 |   100 |          200 |        50
 2026-01-04 |     50 |   100 |           50 |        50
(4 rows)
```

Столбец `last_default` повторяет `amount`; `last_full` равен 50. `WINDOW w AS (...)` задаёт именованное окно, которое можно переиспользовать.

### Скользящее среднее

```sql
SELECT day, amount, round(avg(amount) OVER (ORDER BY day ROWS BETWEEN 1 PRECEDING AND CURRENT ROW), 1) AS moving_avg FROM sales WHERE region = 'EU' ORDER BY day;
```

```text
    day     | amount | moving_avg
------------+--------+------------
 2026-01-01 |    100 |      100.0
 2026-01-02 |    200 |      150.0
 2026-01-03 |    200 |      200.0
 2026-01-04 |     50 |      125.0
(4 rows)
```

`ROWS BETWEEN 1 PRECEDING AND CURRENT ROW` — текущая и предыдущая строки.

### RANGE по значению

В `RANGE` можно задать смещение по значению ключа, например «за последние 2 дня» (по датам):

```sql
SELECT day, amount, count(*) OVER (ORDER BY day RANGE BETWEEN INTERVAL '1 day' PRECEDING AND CURRENT ROW) AS in_last_2_days FROM sales WHERE region = 'US' ORDER BY day;
```

```text
    day     | amount | in_last_2_days
------------+--------+----------------
 2026-01-01 |    300 |              1
 2026-01-02 |    300 |              2
 2026-01-03 |    120 |              2
 2026-01-05 |     80 |              1
(4 rows)
```

5 января в окне только сама строка: 4 января продаж нет, а 3 января уже вне рамки в 1 день.

### GROUPS

```sql
SELECT id, amount, sum(amount) OVER (ORDER BY amount GROUPS BETWEEN 1 PRECEDING AND CURRENT ROW) AS groups_sum FROM sales WHERE region = 'EU' ORDER BY amount, id;
```

```text
 id | amount | groups_sum
----+--------+------------
  4 |     50 |         50
  1 |    100 |        150
  2 |    200 |        500
  3 |    200 |        500
(4 rows)
```

## Другие функции

`ntile(n)` делит на `n` корзин, `percent_rank()` и `cume_dist()` дают относительное положение:

```sql
SELECT id, amount, ntile(3) OVER (ORDER BY amount DESC, id) AS bucket, percent_rank() OVER (ORDER BY amount) AS pct, cume_dist() OVER (ORDER BY amount) AS cume FROM sales ORDER BY amount DESC, id;
```

```text
 id | amount | bucket |         pct         | cume
----+--------+--------+---------------------+-------
  5 |    300 |      1 |  0.8571428571428571 |     1
  6 |    300 |      1 |  0.8571428571428571 |     1
  2 |    200 |      1 |  0.5714285714285714 |  0.75
  3 |    200 |      2 |  0.5714285714285714 |  0.75
  7 |    120 |      2 | 0.42857142857142855 |   0.5
  1 |    100 |      2 |  0.2857142857142857 | 0.375
  8 |     80 |      3 | 0.14285714285714285 |  0.25
  4 |     50 |      3 |                   0 | 0.125
(8 rows)
```

`nth_value(x, n)` — n-е значение рамки (с полной рамкой):

```sql
SELECT id, amount, nth_value(amount, 2) OVER (ORDER BY id ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS second FROM sales WHERE region = 'EU' ORDER BY id;
```

```text
 id | amount | second
----+--------+--------
  1 |    100 |    200
  2 |    200 |    200
  3 |    200 |    200
  4 |     50 |    200
(4 rows)
```

## FILTER

`FILTER (WHERE ...)` ограничивает строки агрегата; работает и с обычными агрегатами, и с оконными:

```sql
SELECT region, count(*) FILTER (WHERE amount >= 200) AS big, sum(amount) FILTER (WHERE rep = 'Ann') AS ann_total FROM sales GROUP BY region ORDER BY region;
```

```text
 region | big | ann_total
--------+-----+-----------
 EU     |   2 |       300
 US     |   2 |
(2 rows)
```

```sql
SELECT id, amount, sum(amount) FILTER (WHERE amount >= 200) OVER (ORDER BY id) AS running_big FROM sales WHERE region = 'EU' ORDER BY id;
```

```text
 id | amount | running_big
----+--------+-------------
  1 |    100 |
  2 |    200 |         200
  3 |    200 |         400
  4 |     50 |         400
(4 rows)
```

## Альтернатива: DISTINCT ON

Для «одна лучшая строка на группу» в PostgreSQL есть `DISTINCT ON`:

```sql
SELECT DISTINCT ON (region) region, rep, amount FROM sales ORDER BY region, amount DESC, id;
```

```text
 region | rep | amount
--------+-----+--------
 EU     | Bob |    200
 US     | Dee |    300
(2 rows)
```

Это нестандартное расширение PostgreSQL; переносимый вариант — `row_number()` + фильтр.

## Нет QUALIFY

В некоторых СУБД (Snowflake, BigQuery) есть `QUALIFY` для фильтра по оконной функции. В PostgreSQL 17 его нет:

```sql
SELECT id, region, rank() OVER w AS r, sum(amount) OVER w AS s FROM sales WINDOW w AS (PARTITION BY region ORDER BY amount DESC) QUALIFY r = 1;
```

```text
ERROR:  syntax error at or near "QUALIFY"
LINE 1: ...W w AS (PARTITION BY region ORDER BY amount DESC) QUALIFY r ...
                                                             ^
```

## План

Окно по `PARTITION BY region ORDER BY amount DESC` требует сортировки по этим ключам, затем `WindowAgg`:

```sql
EXPLAIN (COSTS OFF) SELECT id, row_number() OVER (PARTITION BY region ORDER BY amount DESC) FROM sales;
```

```text
              QUERY PLAN
---------------------------------------
 WindowAgg
   ->  Sort
         Sort Key: region, amount DESC
         ->  Seq Scan on sales
(4 rows)
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Window Functions (tutorial)](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: Window Function Calls](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-WINDOW-FUNCTIONS)
- [PostgreSQL: Window Functions (reference)](https://www.postgresql.org/docs/17/functions-window.html)
