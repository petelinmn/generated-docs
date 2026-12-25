---
title: "Продвинутые запросы: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Продвинутые запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [оконные функции](../08-window-functions/basics.ru.md), [подзапросы и CTE](../07-subqueries-and-cte/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 07](../07-subqueries-and-cte/basics.ru.md) появились подзапросы и CTE, в [модуле 08](../08-window-functions/basics.ru.md) — оконные функции, в [модуле 09](../09-set-operations-and-conditionals/basics.ru.md) — `CASE` и `LATERAL`. Теперь эти средства складываются в готовые приёмы. К концу модуля читатель умеет:

- выбирать первые N строк в группе и строить сводные таблицы;
- удалять дубликаты и считать доли и накопления;
- решать задачи о сериях, сессиях и путях в графе.

## Модель: набор шаблонов

Сложные запросы редко пишутся с нуля: задача сводится к одному из известных шаблонов, как в шахматах дебют сводится к известной схеме. Основные «детали» шаблонов — оконные функции (номер строки в группе, предыдущая строка, нарастающий итог), условная агрегация (`FILTER`, `CASE`), `LATERAL` и рекурсивные CTE. Типичный шаблон: **сначала пронумеровать или пометить строки окном, затем отфильтровать или сгруппировать результат внешним запросом**.

```mermaid
flowchart LR
  T["table"] --> W["window: row_number, lag, running sum"]
  W --> F["outer query: WHERE or GROUP BY"]
  F --> R["result"]
```

## Подготовка

Для разделов и сценария нужны небольшие таблицы: `products(id, category, name, price)`, `sales(region, quarter, amount)`, `dups(id, email, created)`, `logins(user_id, day)`, `events(id, user_id, ts)`, `edges(src, dst, w)`. Каждый приём — шаблон из реальных отчётов и вопросов на собеседованиях. Раздел «Дубликаты» удаляет строки из `dups`, поэтому его удобно выполнять на свежей копии таблицы.

```sql
CREATE TABLE products (id int PRIMARY KEY, category text, name text, price int);
INSERT INTO products VALUES (1,'a','A1',10),(2,'a','A2',30),(3,'a','A3',20),(4,'b','B1',5),(5,'b','B2',50),(6,'c','C1',7);
CREATE TABLE sales (region text, quarter int, amount int);
INSERT INTO sales VALUES ('EU',1,100),('EU',2,150),('EU',3,120),('US',1,200),('US',2,180),('US',4,300);
CREATE TABLE dups (id int PRIMARY KEY, email text, created date);
INSERT INTO dups VALUES (1,'a@x.com','2026-01-01'),(2,'a@x.com','2026-02-01'),(3,'b@x.com','2026-01-05'),(4,'a@x.com','2026-03-01'),(5,'c@x.com','2026-01-07');
CREATE TABLE logins (user_id int, day date);
INSERT INTO logins VALUES (1,'2026-03-01'),(1,'2026-03-02'),(1,'2026-03-03'),(1,'2026-03-05'),(1,'2026-03-06'),(1,'2026-03-09'),(2,'2026-03-01'),(2,'2026-03-03');
CREATE TABLE events (id int PRIMARY KEY, user_id int, ts timestamp);
INSERT INTO events VALUES (1,1,'2026-03-01 10:00'),(2,1,'2026-03-01 10:10'),(3,1,'2026-03-01 10:25'),(4,1,'2026-03-01 12:00'),(5,1,'2026-03-01 12:20'),(6,2,'2026-03-01 09:00');
CREATE TABLE edges (src text, dst text, w int);
INSERT INTO edges VALUES ('A','B',4),('A','C',1),('C','B',2),('B','D',1),('C','D',5);
```

## Top-N на группу

Две самые дорогие позиции в каждой категории. Вариант с `row_number()`:

```sql
SELECT category, name, price FROM (SELECT *, row_number() OVER (PARTITION BY category ORDER BY price DESC) AS rn FROM products) p WHERE rn <= 2 ORDER BY category, rn;
```

```text
 category | name | price
----------+------+-------
 a        | A2   |    30
 a        | A3   |    20
 b        | B2   |    50
 b        | B1   |     5
 c        | C1   |     7
(5 rows)
```

Вариант с `LATERAL` (хорош, когда есть индекс `(category, price DESC)`, а групп мало):

```sql
SELECT c.category, t.name, t.price FROM (SELECT DISTINCT category FROM products) c CROSS JOIN LATERAL (SELECT name, price FROM products p WHERE p.category = c.category ORDER BY price DESC LIMIT 2) t ORDER BY c.category, t.price DESC;
```

```text
 category | name | price
----------+------+-------
 a        | A2   |    30
 a        | A3   |    20
 b        | B2   |    50
 b        | B1   |     5
 c        | C1   |     7
(5 rows)
```

Результат одинаков. Выбор: `row_number()` читает всё один раз, `LATERAL` делает отдельный запрос на группу.

## Лидер группы

```sql
SELECT category, (array_agg(name ORDER BY price DESC))[1] AS priciest, max(price) AS max_price FROM products GROUP BY category ORDER BY category;
```

```text
 category | priciest | max_price
----------+----------+-----------
 a        | A2       |        30
 b        | B2       |        50
 c        | C1       |         7
(3 rows)
```

`array_agg(... ORDER BY ...)[1]` берёт значение «из строки с максимумом» — короткая замена оконной функции, когда нужна одна колонка.

## Сводные таблицы (pivot)

В PostgreSQL сводную таблицу строят условной агрегацией: `FILTER` для каждого значения. Оператора `PIVOT` нет, поэтому набор столбцов должен быть известен заранее:

```sql
SELECT region,
  sum(amount) FILTER (WHERE quarter = 1) AS q1,
  sum(amount) FILTER (WHERE quarter = 2) AS q2,
  sum(amount) FILTER (WHERE quarter = 3) AS q3,
  sum(amount) FILTER (WHERE quarter = 4) AS q4,
  sum(amount) AS total
FROM sales GROUP BY region ORDER BY region;
```

```text
 region | q1  | q2  | q3  | q4  | total
--------+-----+-----+-----+-----+-------
 EU     | 100 | 150 | 120 |     |   370
 US     | 200 | 180 |     | 300 |   680
(2 rows)
```

Пропущенные комбинации дают `NULL`; заменить на 0 можно `coalesce`:

```sql
SELECT region, coalesce(sum(amount) FILTER (WHERE quarter = 3), 0) AS q3 FROM sales GROUP BY region ORDER BY region;
```

```text
 region | q3
--------+-----
 EU     | 120
 US     |   0
(2 rows)
```

Обратная операция (unpivot) — `LATERAL (VALUES ...)`:

```sql
SELECT s.region, v.quarter_name, v.amount FROM (SELECT 'EU' AS region, 100 AS q1, 150 AS q2) s CROSS JOIN LATERAL (VALUES ('q1', s.q1), ('q2', s.q2)) AS v(quarter_name, amount);
```

```text
 region | quarter_name | amount
--------+--------------+--------
 EU     | q1           |    100
 EU     | q2           |    150
(2 rows)
```

## Дубликаты

Найти дубликаты и пронумеровать записи для каждого email (новые — первыми):

```sql
SELECT id, email, row_number() OVER (PARTITION BY email ORDER BY created DESC) AS rn FROM dups ORDER BY email, rn;
```

```text
 id |  email  | rn
----+---------+----
  4 | a@x.com |  1
  2 | a@x.com |  2
  1 | a@x.com |  3
  3 | b@x.com |  1
  5 | c@x.com |  1
(5 rows)
```

Удалить все, кроме самой свежей:

```sql
DELETE FROM dups WHERE id IN (SELECT id FROM (SELECT id, row_number() OVER (PARTITION BY email ORDER BY created DESC) AS rn FROM dups) s WHERE rn > 1) RETURNING id, email;
```

```text
 id |  email
----+---------
  1 | a@x.com
  2 | a@x.com
(2 rows)
```

```sql
SELECT * FROM dups ORDER BY id;
```

```text
 id |  email  |  created
----+---------+------------
  3 | b@x.com | 2026-01-05
  4 | a@x.com | 2026-03-01
  5 | c@x.com | 2026-01-07
(3 rows)
```

## Доли и накопления

```sql
SELECT name, price, round(100.0 * price / sum(price) OVER (PARTITION BY category), 1) AS pct_of_cat, sum(price) OVER (PARTITION BY category ORDER BY price) AS running FROM products ORDER BY category, price;
```

```text
 name | price | pct_of_cat | running
------+-------+------------+---------
 A1   |    10 |       16.7 |      10
 A3   |    20 |       33.3 |      30
 A2   |    30 |       50.0 |      60
 B1   |     5 |        9.1 |       5
 B2   |    50 |       90.9 |      55
 C1   |     7 |      100.0 |       7
(6 rows)
```

Доля позиции в категории и накопительная сумма внутри категории.

## Медиана

`avg` уязвим к выбросам. Медиана — `percentile_cont(0.5)` (с интерполяцией) или `percentile_disc(0.5)` (реальное значение):

```sql
SELECT percentile_cont(0.5) WITHIN GROUP (ORDER BY price) AS median, percentile_disc(0.5) WITHIN GROUP (ORDER BY price) AS median_disc, avg(price) AS mean FROM products;
```

```text
 median | median_disc |        mean
--------+-------------+---------------------
     15 |          10 | 20.3333333333333333
(1 row)
```

## Сценарий: серии, сессии и пути

Три классические задачи отчётов и собеседований на небольших таблицах `logins`, `events` и `edges`: серии подряд идущих дней («острова»), разбиение событий на сессии по паузе и самый дешёвый путь в графе.

```sql
-- 1. Gaps and islands: streaks of consecutive login days
SELECT user_id, min(day) AS streak_start, max(day) AS streak_end, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) t
GROUP BY user_id, grp
ORDER BY user_id, streak_start;

-- 2. Sessionization: a new session starts after a 30-minute pause
SELECT user_id, session, min(ts) AS started, max(ts) AS ended, count(*) AS events
FROM (SELECT *, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session
      FROM (SELECT *, CASE WHEN ts - lag(ts) OVER (PARTITION BY user_id ORDER BY ts) > interval '30 minutes' THEN 1 ELSE 0 END AS new_session FROM events) a) b
GROUP BY user_id, session
ORDER BY user_id, session;

-- 3. The cheapest path in a graph with a recursive CTE
WITH RECURSIVE paths AS (
  SELECT dst, w AS cost, 'A>' || dst AS path FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.path || '>' || e.dst FROM paths p JOIN edges e ON e.src = p.dst
)
SELECT DISTINCT ON (dst) dst, cost, path FROM paths ORDER BY dst, cost;
```

```text
-- 1. Gaps and islands: streaks of consecutive login days
SELECT user_id, min(day) AS streak_start, max(day) AS streak_end, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) t
GROUP BY user_id, grp
ORDER BY user_id, streak_start;
 user_id | streak_start | streak_end | days 
---------+--------------+------------+------
       1 | 2026-03-01   | 2026-03-03 |    3
       1 | 2026-03-05   | 2026-03-06 |    2
       1 | 2026-03-09   | 2026-03-09 |    1
       2 | 2026-03-01   | 2026-03-01 |    1
       2 | 2026-03-03   | 2026-03-03 |    1
(5 rows)

-- 2. Sessionization: a new session starts after a 30-minute pause
SELECT user_id, session, min(ts) AS started, max(ts) AS ended, count(*) AS events
FROM (SELECT *, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session
      FROM (SELECT *, CASE WHEN ts - lag(ts) OVER (PARTITION BY user_id ORDER BY ts) > interval '30 minutes' THEN 1 ELSE 0 END AS new_session FROM events) a) b
GROUP BY user_id, session
ORDER BY user_id, session;
 user_id | session |       started       |        ended        | events 
---------+---------+---------------------+---------------------+--------
       1 |       0 | 2026-03-01 10:00:00 | 2026-03-01 10:25:00 |      3
       1 |       1 | 2026-03-01 12:00:00 | 2026-03-01 12:20:00 |      2
       2 |       0 | 2026-03-01 09:00:00 | 2026-03-01 09:00:00 |      1
(3 rows)

-- 3. The cheapest path in a graph with a recursive CTE
WITH RECURSIVE paths AS (
  SELECT dst, w AS cost, 'A>' || dst AS path FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.path || '>' || e.dst FROM paths p JOIN edges e ON e.src = p.dst
)
SELECT DISTINCT ON (dst) dst, cost, path FROM paths ORDER BY dst, cost;
 dst | cost |  path   
-----+------+---------
 B   |    3 | A>C>B
 C   |    1 | A>C
 D   |    4 | A>C>B>D
(3 rows)
```

### Разбор

- Запрос 1: из даты вычитается номер строки; у подряд идущих дней разность одинакова и становится ключом группы. Пользователь 1 получил серии 1–3 марта (3 дня), 5–6 марта (2 дня) и 9 марта (1 день): разрыв меняет разность и открывает новую группу.
- Запрос 2: `lag(ts)` даёт время предыдущего события, `CASE` ставит 1, если пауза больше 30 минут, а `sum(...) OVER` нарастающим итогом превращает единицы в номер сессии. Пользователь 1: события в 10:00, 10:10, 10:25 — сессия 0 (между ними паузы не больше 30 минут), событие в 12:00 открывает сессию 1. У первого события `lag` равен `NULL`, сравнение даёт `NULL`, и `CASE` ставит 0.
- Запрос 3: рекурсивный CTE перебирает все пути из `A`, накапливая стоимость и маршрут, а `DISTINCT ON (dst)` оставляет для каждой вершины путь с наименьшей стоимостью: до `B` дешевле через `C` (1 + 2 = 3), чем напрямую (4). Приём работает на графе без циклов: при цикле рекурсия не завершится.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| первые N в каждой группе | `row_number()` во вложенном запросе | `LATERAL ... LIMIT`, если есть индекс и мало групп |
| один столбец «из строки с максимумом» | `array_agg(... ORDER BY ...)[1]` | самосоединение по `max` |
| сводная таблица | условная агрегация `FILTER` | динамическое число столбцов: нужен код приложения |
| удалить дубликаты | `DELETE` по `row_number() > 1` | `DISTINCT` для чтения, но не для удаления |
| медиана | `percentile_cont(0.5)` | `avg` при выбросах |
| серии подряд идущих значений | «острова»: значение минус номер строки | цикл в приложении |
| сессии по паузе | `lag` + нарастающая сумма | самосоединение с условием по времени |
| путь или иерархия | рекурсивный CTE | много запросов из приложения |

Сравнение с аналогами: В хранилищах и [ClickHouse](../../../clickhouse/overview.ru.md) такие приёмы выполняются на колоночных движках быстрее, а в аналитических СУБД бывают встроенные `PIVOT`, `QUALIFY` (фильтр по оконной функции) и функции сессий ([диалекты](../15-dialects/basics.ru.md)). То же можно написать в приложении, но тогда в него приходят все строки; запрос в базе передаёт только результат. Оконные функции разобраны в [модуле 08](../08-window-functions/basics.ru.md), рекурсия — в [модуле 07](../07-subqueries-and-cte/basics.ru.md). Для графов большого размера лучше графовая БД или алгоритмы вне SQL ([алгоритмы](../../../algorithms/overview.ru.md)).

## Попробуйте сами

1. Чем вариант `row_number()` для top-N отличается от `LATERAL ... LIMIT`?
2. Почему в запросе «серии дней» из даты вычитается номер строки?
3. Что даст `percentile_disc(0.5)` для значений 5, 7, 10, 20, 30, 50, в чём отличие от `percentile_cont(0.5)`?

<details>
<summary>Ответы</summary>

1. `row_number()` читает таблицу один раз и нумерует все строки; `LATERAL` выполняет отдельный запрос на группу и выигрывает, когда групп мало и есть подходящий индекс (раздел «Top-N по группе»).
2. У подряд идущих дат разность «дата − номер строки» постоянна, поэтому она годится как ключ группировки; разрыв меняет её (запрос 1 сценария).
3. `percentile_disc(0.5)` вернёт реальное значение из набора — 10, а `percentile_cont(0.5)` — интерполированное 15 (раздел «Медиана»; для шести значений проверено запуском).

</details>

## Итоги

- Сложные запросы собираются из шаблонов: окно нумерует или помечает строки, внешний запрос фильтрует или группирует.
- Top-N в группе — `row_number()` или `LATERAL`, сводная таблица — `FILTER`, дубликаты — `row_number() > 1`.
- Серии и сессии решаются разностью с номером строки и `lag` с нарастающей суммой.
- Рекурсивный CTE обходит иерархии и графы без циклов.
- Медиана устойчива к выбросам в отличие от среднего.

**Дальше:** приёмы написаны для PostgreSQL, а в другой СУБД синтаксис отличается. Различия диалектов — в [модуле 15](../15-dialects/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Window Functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: WITH Queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: Set Returning Functions (generate_series)](https://www.postgresql.org/docs/17/functions-srf.html)
- [PostgreSQL: JSON Functions](https://www.postgresql.org/docs/17/functions-json.html)
