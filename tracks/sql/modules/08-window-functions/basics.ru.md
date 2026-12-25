---
title: "Оконные функции: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Оконные функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [агрегация](../04-aggregation/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 04](../04-aggregation/basics.ru.md) группировка сворачивала строки в итог, но сами строки пропадали. Иногда итог нужен рядом с каждой строкой: доля от общей суммы, номер в рейтинге, разница с прошлым днём. К концу модуля читатель умеет:

- писать оконные функции с `OVER`, `PARTITION BY` и `ORDER BY`;
- нумеровать и ранжировать строки через `row_number`, `rank`, `dense_rank` и выбирать top-N в группе;
- считать нарастающий итог, скользящее среднее и сравнивать со строкой через `lag` и `lead`.

## Модель: окно в таблице

**Оконная функция** (window function) считает значение для каждой строки по «окну» — набору связанных с ней строк, но не схлопывает строки в одну, как `GROUP BY`. Представьте таблицу и рамку, которую двигают по строкам: для каждой строки видно соседей из рамки и по ним считается итог. Окно задаёт `OVER (...)`: `PARTITION BY` делит строки на независимые группы, `ORDER BY` задаёт порядок внутри группы, а **рамка** (frame, `ROWS BETWEEN ...`) — какие соседи видны. Порядок выполнения: сначала `WHERE`, `GROUP BY`, `HAVING`, потом оконные функции, поэтому в `WHERE` их использовать нельзя.

```mermaid
flowchart LR
  F["FROM / WHERE / GROUP BY / HAVING"] --> W["window functions: OVER (PARTITION BY ... ORDER BY ... frame)"]
  W --> S["SELECT list"]
  S --> O["ORDER BY / LIMIT"]
```

## Подготовка

В примерах модуля используется таблица `sales(id, region, rep, day, amount)`: восемь продаж в двух регионах, `EU` (всего 550) и `US` (всего 800), 1350 в сумме. Скрипт создаёт таблицу и данные; запросы из разделов выполняются в `psql` после него.

```sql
CREATE TABLE sales (id int PRIMARY KEY, region text NOT NULL, rep text NOT NULL, day date NOT NULL, amount int NOT NULL);
INSERT INTO sales VALUES
  (1, 'EU', 'Ann', '2026-01-01', 100), (2, 'EU', 'Bob', '2026-01-02', 200),
  (3, 'EU', 'Ann', '2026-01-03', 200), (4, 'EU', 'Bob', '2026-01-04',  50),
  (5, 'US', 'Cid', '2026-01-01', 300), (6, 'US', 'Dee', '2026-01-02', 300),
  (7, 'US', 'Cid', '2026-01-03', 120), (8, 'US', 'Dee', '2026-01-05',  80);
```

## OVER и PARTITION BY

`OVER ()` — окно из всех строк; `PARTITION BY` делит на независимые группы:

```sql
SELECT id, region, amount, sum(amount) OVER () AS total, sum(amount) OVER (PARTITION BY region) AS region_total FROM sales ORDER BY id;
```

```text
 id | region | amount | total | region_total
----+--------+--------+-------+--------------
  1 | EU     |    100 |  1350 |          550
  2 | EU     |    200 |  1350 |          550
  3 | EU     |    200 |  1350 |          550
  4 | EU     |     50 |  1350 |          550
  5 | US     |    300 |  1350 |          800
  6 | US     |    300 |  1350 |          800
  7 | US     |    120 |  1350 |          800
  8 | US     |     80 |  1350 |          800
(8 rows)
```

Сравните с `GROUP BY`, который оставляет по строке на регион:

```sql
SELECT region, sum(amount) AS region_total FROM sales GROUP BY region ORDER BY region;
```

```text
 region | region_total
--------+--------------
 EU     |          550
 US     |          800
(2 rows)
```

## Нумерация и ранги

`row_number()` даёт уникальные номера, `rank()` — с пропусками после ничьей, `dense_rank()` — без пропусков:

```sql
SELECT id, region, amount, row_number() OVER (PARTITION BY region ORDER BY amount DESC) AS rn, rank() OVER (PARTITION BY region ORDER BY amount DESC) AS rnk, dense_rank() OVER (PARTITION BY region ORDER BY amount DESC) AS drnk FROM sales ORDER BY region, rn;
```

```text
 id | region | amount | rn | rnk | drnk
----+--------+--------+----+-----+------
  2 | EU     |    200 |  1 |   1 |    1
  3 | EU     |    200 |  2 |   1 |    1
  1 | EU     |    100 |  3 |   3 |    2
  4 | EU     |     50 |  4 |   4 |    3
  5 | US     |    300 |  1 |   1 |    1
  6 | US     |    300 |  2 |   1 |    1
  7 | US     |    120 |  3 |   3 |    2
  8 | US     |     80 |  4 |   4 |    3
(8 rows)
```

В регионе EU две продажи по 200: у них `rank` 1 и 1, следующая получает 3, а `dense_rank` — 2. `row_number` различает равные строки произвольно, поэтому при равенстве добавляйте уточнение в `ORDER BY`.

## Top-N на группу

Оконные функции нельзя использовать в `WHERE` (проверено):

```sql
SELECT id, rank() OVER (ORDER BY amount) FROM sales WHERE rank() OVER (ORDER BY amount) = 1;
```

```text
ERROR:  window functions are not allowed in WHERE
LINE 1: ...d, rank() OVER (ORDER BY amount) FROM sales WHERE rank() OVE...
                                                             ^
```

Нужен подзапрос или CTE: сначала нумерация, потом фильтр:

```sql
SELECT * FROM (SELECT id, region, amount, row_number() OVER (PARTITION BY region ORDER BY amount DESC, id) AS rn FROM sales) s WHERE rn <= 2 ORDER BY region, rn;
```

```text
 id | region | amount | rn
----+--------+--------+----
  2 | EU     |    200 |  1
  3 | EU     |    200 |  2
  5 | US     |    300 |  1
  6 | US     |    300 |  2
(4 rows)
```

## Нарастающий итог

`sum() OVER (ORDER BY ...)` — накопительная сумма:

```sql
SELECT day, amount, sum(amount) OVER (ORDER BY day) AS running FROM sales WHERE region = 'EU' ORDER BY day;
```

```text
    day     | amount | running
------------+--------+---------
 2026-01-01 |    100 |     100
 2026-01-02 |    200 |     300
 2026-01-03 |    200 |     500
 2026-01-04 |     50 |     550
(4 rows)
```

## LAG и LEAD

`lag` смотрит на предыдущую строку, `lead` — на следующую; третий аргумент — значение по умолчанию:

```sql
SELECT day, amount, lag(amount) OVER (ORDER BY day) AS prev, amount - lag(amount) OVER (ORDER BY day) AS diff, lead(amount, 1, 0) OVER (ORDER BY day) AS next FROM sales WHERE region = 'US' ORDER BY day;
```

```text
    day     | amount | prev | diff | next
------------+--------+------+------+------
 2026-01-01 |    300 |      |      |  300
 2026-01-02 |    300 |  300 |    0 |  120
 2026-01-03 |    120 |  300 | -180 |   80
 2026-01-05 |     80 |  120 |  -40 |    0
(4 rows)
```

## Доля от итога

```sql
SELECT id, amount, round(100.0 * amount / sum(amount) OVER (), 1) AS pct_of_total FROM sales ORDER BY id;
```

```text
 id | amount | pct_of_total
----+--------+--------------
  1 |    100 |          7.4
  2 |    200 |         14.8
  3 |    200 |         14.8
  4 |     50 |          3.7
  5 |    300 |         22.2
  6 |    300 |         22.2
  7 |    120 |          8.9
  8 |     80 |          5.9
(8 rows)
```

## Сценарий: динамика продаж по регионам

Таблица `sales` содержит продажи двух регионов. Оконные функции строят нарастающий итог и скользящее среднее отдельно в каждом регионе, считают изменение к прошлому дню, находят лучшую продажу каждого менеджера и показывают влияние `ORDER BY` внутри окна.

```sql
-- 1. A running total that restarts in every region, and a moving average of the last 2 sales
SELECT region, day, amount,
       sum(amount) OVER (PARTITION BY region ORDER BY day)                                  AS running,
       round(avg(amount) OVER (PARTITION BY region ORDER BY day ROWS BETWEEN 1 PRECEDING AND CURRENT ROW), 1) AS avg_last_2
FROM sales ORDER BY region, day;

-- 2. The change against the previous day in percent
SELECT day, amount,
       round(100.0 * (amount - lag(amount) OVER (ORDER BY day)) / lag(amount) OVER (ORDER BY day), 1) AS change_pct
FROM sales WHERE region = 'EU' ORDER BY day;

-- 3. The best sale of every rep (ties broken by id), found with a window in a subquery
SELECT rep, region, amount FROM (
  SELECT rep, region, amount,
         row_number() OVER (PARTITION BY rep ORDER BY amount DESC, id) AS rn
  FROM sales) s
WHERE rn = 1 ORDER BY region, rep;

-- 4. Without ORDER BY inside the window the sum is the same for the whole group; with it, the sum is cumulative
SELECT id, amount,
       sum(amount) OVER (PARTITION BY region)                AS group_sum,
       sum(amount) OVER (PARTITION BY region ORDER BY id)    AS cumulative
FROM sales WHERE region = 'US' ORDER BY id;
```

```text
-- 1. A running total that restarts in every region, and a moving average of the last 2 sales
SELECT region, day, amount,
       sum(amount) OVER (PARTITION BY region ORDER BY day)                                  AS running,
       round(avg(amount) OVER (PARTITION BY region ORDER BY day ROWS BETWEEN 1 PRECEDING AND CURRENT ROW), 1) AS avg_last_2
FROM sales ORDER BY region, day;
 region |    day     | amount | running | avg_last_2 
--------+------------+--------+---------+------------
 EU     | 2026-01-01 |    100 |     100 |      100.0
 EU     | 2026-01-02 |    200 |     300 |      150.0
 EU     | 2026-01-03 |    200 |     500 |      200.0
 EU     | 2026-01-04 |     50 |     550 |      125.0
 US     | 2026-01-01 |    300 |     300 |      300.0
 US     | 2026-01-02 |    300 |     600 |      300.0
 US     | 2026-01-03 |    120 |     720 |      210.0
 US     | 2026-01-05 |     80 |     800 |      100.0
(8 rows)

-- 2. The change against the previous day in percent
SELECT day, amount,
       round(100.0 * (amount - lag(amount) OVER (ORDER BY day)) / lag(amount) OVER (ORDER BY day), 1) AS change_pct
FROM sales WHERE region = 'EU' ORDER BY day;
    day     | amount | change_pct 
------------+--------+------------
 2026-01-01 |    100 |           
 2026-01-02 |    200 |      100.0
 2026-01-03 |    200 |        0.0
 2026-01-04 |     50 |      -75.0
(4 rows)

-- 3. The best sale of every rep (ties broken by id), found with a window in a subquery
SELECT rep, region, amount FROM (
  SELECT rep, region, amount,
         row_number() OVER (PARTITION BY rep ORDER BY amount DESC, id) AS rn
  FROM sales) s
WHERE rn = 1 ORDER BY region, rep;
 rep | region | amount 
-----+--------+--------
 Ann | EU     |    200
 Bob | EU     |    200
 Cid | US     |    300
 Dee | US     |    300
(4 rows)

-- 4. Without ORDER BY inside the window the sum is the same for the whole group; with it, the sum is cumulative
SELECT id, amount,
       sum(amount) OVER (PARTITION BY region)                AS group_sum,
       sum(amount) OVER (PARTITION BY region ORDER BY id)    AS cumulative
FROM sales WHERE region = 'US' ORDER BY id;
 id | amount | group_sum | cumulative 
----+--------+-----------+------------
  5 |    300 |       800 |        300
  6 |    300 |       800 |        600
  7 |    120 |       800 |        720
  8 |     80 |       800 |        800
(4 rows)
```

### Разбор

- Запрос 1: `PARTITION BY region` перезапускает счёт в каждом регионе; `ROWS BETWEEN 1 PRECEDING AND CURRENT ROW` задаёт рамку из текущей и предыдущей строки, поэтому первое среднее равно самой сумме.
- Запрос 2: `lag(amount)` берёт значение предыдущей строки; у первого дня предыдущей нет, результат `NULL`. Падение с 200 до 50 даёт `-75.0`.
- Запрос 3: окно нельзя использовать в `WHERE`, поэтому нумерация строк выполняется во вложенном запросе, а условие `rn = 1` накладывается снаружи. Добавленный `id` в `ORDER BY` делает выбор однозначным при равных суммах.
- Запрос 4: без `ORDER BY` в окне сумма одинакова для всей группы (800), а с `ORDER BY` рамка по умолчанию идёт от начала группы до текущей строки (и включает равные по порядку строки), поэтому сумма нарастает.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| доля строки от итога, отклонение от среднего | `sum() OVER ()`, `avg() OVER (PARTITION BY ...)` | подзапрос и соединение |
| рейтинг, номер строки, top-N в группе | `row_number`, `rank`, `dense_rank` во вложенном запросе | `LIMIT` на каждую группу в приложении |
| нарастающий итог, скользящее среднее | `sum() OVER (ORDER BY ...)`, рамка `ROWS` | цикл в приложении |
| сравнение с предыдущей или следующей строкой | `lag`, `lead` | самосоединение по номеру |
| итог только по группам, без детальных строк | `GROUP BY` | оконная функция и `DISTINCT` |
| фильтр по значению оконной функции | вложенный запрос или CTE | `WHERE` (это ошибка) |

Сравнение с аналогами: Оконная функция отличается от `GROUP BY` тем, что оставляет все строки; одну и ту же задачу часто можно решить и подзапросом ([модуль 07](../07-subqueries-and-cte/basics.ru.md)), но окна короче и обычно быстрее, потому что таблица читается один раз. В [pandas](../../../python/overview.ru.md) аналоги — `groupby().transform`, `rolling`, `shift`; MySQL поддерживает окна с версии 8.0, SQLite — с 3.25 ([диалекты](../15-dialects/basics.ru.md)). Для задач «топ-N на группу» и «разрывы и острова» окна — основной инструмент ([продвинутые запросы](../14-advanced-queries/basics.ru.md)).

## Попробуйте сами

1. Что покажет `rank()` для сумм 200, 200, 100 в одном окне, а `dense_rank()`?
2. Почему в запросе 4 сценария `sum(amount) OVER (PARTITION BY region)` равен 800 в каждой строке, а с `ORDER BY id` нарастает?
3. Как выбрать две самые крупные продажи каждого региона?

<details>
<summary>Ответы</summary>

1. `rank`: 1, 1, 3 (после ничьей пропуск); `dense_rank`: 1, 1, 2 (без пропуска) (раздел «Нумерация и ранги»).
2. Без `ORDER BY` окно — вся группа, сумма одна и та же. С `ORDER BY` рамка по умолчанию идёт от начала группы до текущей строки, поэтому сумма растёт.
3. Пронумеровать строки `row_number() OVER (PARTITION BY region ORDER BY amount DESC, id)` во вложенном запросе и выбрать `rn <= 2` снаружи (раздел «Top-N в группе»).

</details>

## Итоги

- Оконная функция считает по окну строк и сохраняет все строки; окно задаёт `OVER`.
- `PARTITION BY` делит на группы, `ORDER BY` задаёт порядок, рамка `ROWS BETWEEN` ограничивает соседей.
- `row_number`, `rank`, `dense_rank` нумеруют; для top-N нумерацию делают во вложенном запросе.
- Нарастающий итог — `sum() OVER (ORDER BY ...)`, скользящее среднее — рамка из нескольких строк.
- `lag` и `lead` читают соседние строки, `NULL` у первой или последней — нормально.

**Дальше:** результаты запросов можно объединять, сравнивать и ветвить по условию. `UNION`, `CASE`, `COALESCE` и `LATERAL` — в [модуле 09](../09-set-operations-and-conditionals/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Window Functions (tutorial)](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: Window Function Calls](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-WINDOW-FUNCTIONS)
- [PostgreSQL: Window Functions (reference)](https://www.postgresql.org/docs/17/functions-window.html)
