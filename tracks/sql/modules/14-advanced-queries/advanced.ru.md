---
title: "Продвинутые запросы: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Продвинутые запросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Gaps and islands

Задача: найти непрерывные серии (острова) дней входа. Приём: **разность даты и номера строки постоянна внутри серии**.

```sql
SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins ORDER BY user_id, day;
```

```text
 user_id |    day     |    grp
---------+------------+------------
       1 | 2026-03-01 | 2026-02-28
       1 | 2026-03-02 | 2026-02-28
       1 | 2026-03-03 | 2026-02-28
       1 | 2026-03-05 | 2026-03-01
       1 | 2026-03-06 | 2026-03-01
       1 | 2026-03-09 | 2026-03-03
       2 | 2026-03-01 | 2026-02-28
       2 | 2026-03-03 | 2026-03-01
       2 | 2026-03-04 | 2026-03-01
(9 rows)
```

У дней 1, 2, 3 марта `grp` одинаков (28 февраля): дата и номер растут синхронно. После пропуска значение меняется. Группируем по `grp`:

```sql
SELECT user_id, min(day) AS from_day, max(day) AS to_day, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) s
GROUP BY user_id, grp ORDER BY user_id, from_day;
```

```text
 user_id |  from_day  |   to_day   | days
---------+------------+------------+------
       1 | 2026-03-01 | 2026-03-03 |    3
       1 | 2026-03-05 | 2026-03-06 |    2
       1 | 2026-03-09 | 2026-03-09 |    1
       2 | 2026-03-01 | 2026-03-01 |    1
       2 | 2026-03-03 | 2026-03-04 |    2
(5 rows)
```

Альтернатива — `lag` и поиск разрывов:

```sql
SELECT user_id, day, day - lag(day) OVER (PARTITION BY user_id ORDER BY day) AS gap FROM logins ORDER BY user_id, day;
```

```text
 user_id |    day     | gap
---------+------------+-----
       1 | 2026-03-01 |
       1 | 2026-03-02 |   1
       1 | 2026-03-03 |   1
       1 | 2026-03-05 |   2
       1 | 2026-03-06 |   1
       1 | 2026-03-09 |   3
       2 | 2026-03-01 |
       2 | 2026-03-03 |   2
       2 | 2026-03-04 |   1
(9 rows)
```

Значение `gap > 1` — граница серии. Для длинных серий и подсчёта максимальной серии первый приём короче.

## Сессии по неактивности

Новая сессия начинается, если пауза больше 30 минут. Шаг 1: пометить начало (`lag` + `CASE`), шаг 2: накопительной суммой превратить метки в номера:

```sql
SELECT user_id, session_no, min(ts) AS start, max(ts) AS finish, count(*) AS events
FROM (SELECT *, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session_no
      FROM (SELECT *, CASE WHEN ts - lag(ts) OVER (PARTITION BY user_id ORDER BY ts) > interval '30 minutes' THEN 1 ELSE 0 END AS new_session FROM events) a) b
GROUP BY user_id, session_no ORDER BY user_id, session_no;
```

```text
 user_id | session_no |        start        |       finish        | events
---------+------------+---------------------+---------------------+--------
       1 |          0 | 2026-03-01 10:00:00 | 2026-03-01 10:10:00 |      2
       1 |          1 | 2026-03-01 10:50:00 | 2026-03-01 10:50:00 |      1
       1 |          2 | 2026-03-01 15:00:00 | 2026-03-01 15:20:00 |      2
       2 |          0 | 2026-03-01 11:00:00 | 2026-03-01 11:00:00 |      1
(4 rows)
```

Пользователь 1: три сессии (10:00–10:10, 10:50 и 15:00–15:20), пользователь 2 — одна.

## Заполнение пропусков во времени

Дни без измерений в `temps` пропадают из результата. Генератор календаря с `LEFT JOIN` возвращает все дни:

```sql
SELECT g::date AS day, t.t FROM generate_series('2026-03-01'::date, '2026-03-07', interval '1 day') g LEFT JOIN temps t ON t.day = g::date ORDER BY g;
```

```text
    day     | t
------------+----
 2026-03-01 | 10
 2026-03-02 | 12
 2026-03-03 |
 2026-03-04 |  9
 2026-03-05 |
 2026-03-06 |
 2026-03-07 | 15
(7 rows)
```

Пропуск можно заменить значением:

```sql
SELECT g::date AS day, coalesce(t.t, 0) AS t_or_zero FROM generate_series('2026-03-01'::date, '2026-03-04', interval '1 day') g LEFT JOIN temps t ON t.day = g::date ORDER BY g;
```

```text
    day     | t_or_zero
------------+-----------
 2026-03-01 |        10
 2026-03-02 |        12
 2026-03-03 |         0
 2026-03-04 |         9
(4 rows)
```

Либо «последним известным» (carry forward):

```sql
SELECT day, t, (SELECT t FROM temps x WHERE x.day <= d.day AND x.t IS NOT NULL ORDER BY x.day DESC LIMIT 1) AS last_known FROM (SELECT g::date AS day, t.t FROM generate_series('2026-03-01'::date, '2026-03-07', interval '1 day') g LEFT JOIN temps t ON t.day = g::date) d ORDER BY day;
```

```text
    day     | t  | last_known
------------+----+------------
 2026-03-01 | 10 |         10
 2026-03-02 | 12 |         12
 2026-03-03 |    |         12
 2026-03-04 |  9 |          9
 2026-03-05 |    |          9
 2026-03-06 |    |          9
 2026-03-07 | 15 |         15
(7 rows)
```

## Кратчайший путь в графе

Рекурсивный CTE перебирает все пути из A и накапливает стоимость; затем берётся минимум:

```sql
WITH RECURSIVE paths AS (
  SELECT dst AS node, w AS cost, ARRAY['A', dst] AS route FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.route || e.dst FROM paths p JOIN edges e ON e.src = p.node
)
SELECT node, min(cost) AS shortest FROM paths GROUP BY node ORDER BY node;
```

```text
 node | shortest
------+----------
 B    |        3
 C    |        1
 D    |        8
 E    |       11
(4 rows)
```

Сам маршрут:

```sql
WITH RECURSIVE paths AS (
  SELECT dst AS node, w AS cost, ARRAY['A', dst] AS route FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.route || e.dst FROM paths p JOIN edges e ON e.src = p.node
)
SELECT DISTINCT ON (node) node, cost, array_to_string(route, '>') AS route FROM paths ORDER BY node, cost;
```

```text
 node | cost |   route
------+------+-----------
 B    |    3 | A>C>B
 C    |    1 | A>C
 D    |    8 | A>C>B>D
 E    |   11 | A>C>B>D>E
(4 rows)
```

> Такой перебор допустим только для небольших ациклических графов: при цикле рекурсия бесконечна (см. `CYCLE` в [модуле 07](../07-subqueries-and-cte/advanced.ru.md)), а число путей растёт экспоненциально. Для больших графов используйте специализированные алгоритмы вне SQL или расширения (например, pgRouting).

## Агрегация в JSON

```sql
SELECT category, json_agg(name ORDER BY price DESC) AS names, string_agg(name, ', ' ORDER BY name) AS list, array_agg(price ORDER BY price) AS prices FROM products GROUP BY category ORDER BY category;
```

```text
 category |       names        |    list    |   prices
----------+--------------------+------------+------------
 a        | ["A2", "A3", "A1"] | A1, A2, A3 | {10,20,30}
 b        | ["B2", "B1"]       | B1, B2     | {5,50}
 c        | ["C1"]             | C1         | {7}
(3 rows)
```

```sql
SELECT jsonb_pretty(jsonb_build_object('category', category, 'items', jsonb_agg(jsonb_build_object('name', name, 'price', price) ORDER BY price))) AS doc FROM products WHERE category = 'b' GROUP BY category;
```

```text
            doc
---------------------------
 {                        +
     "items": [           +
         {                +
             "name": "B1",+
             "price": 5   +
         },               +
         {                +
             "name": "B2",+
             "price": 50  +
         }                +
     ],                   +
     "category": "b"      +
 }
(1 row)
```

Обратите внимание: `jsonb` не сохраняет порядок ключей (`items` оказался перед `category`), но сохраняет порядок элементов массива.

## Соседи и пары

Самосоединение с условием `a.id < b.id` даёт каждую пару один раз. Пары в одной категории с наибольшей разницей цен:

```sql
SELECT a.name AS a, b.name AS b, abs(a.price - b.price) AS diff FROM products a JOIN products b ON a.id < b.id AND a.category = b.category ORDER BY diff DESC, a, b LIMIT 3;
```

```text
 a  | b  | diff
----+----+------
 B1 | B2 |   45
 A1 | A2 |   20
 A1 | A3 |   10
(3 rows)
```

Соседние значения по порядку и разбиение на половины:

```sql
SELECT name, price, ntile(2) OVER (ORDER BY price) AS half, price - lag(price) OVER (ORDER BY price) AS step FROM products ORDER BY price;
```

```text
 name | price | half | step
------+-------+------+------
 B1   |     5 |    1 |
 C1   |     7 |    1 |    2
 A1   |    10 |    1 |    3
 A3   |    20 |    2 |   10
 A2   |    30 |    2 |   10
 B2   |    50 |    2 |   20
(6 rows)
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Window Functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: WITH Queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: Set Returning Functions (generate_series)](https://www.postgresql.org/docs/17/functions-srf.html)
- [PostgreSQL: JSON Functions](https://www.postgresql.org/docs/17/functions-json.html)
