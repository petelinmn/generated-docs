---
title: "Агрегация: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Агрегация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md), [соединения](../03-joins/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-joins/basics.ru.md) строки соединялись, теперь их нужно свести к итогам: суммам, количествам, средним. Именно итоги нужны в отчётах. К концу модуля читатель умеет:

- считать `count`, `sum`, `avg`, `min`, `max` и знать, как они обходятся с `NULL`;
- группировать строки через `GROUP BY` и отбирать группы через `HAVING`;
- строить условные агрегаты через `FILTER` и группировать по выражению.

## Модель: стопки карточек и счёты

**Агрегатная функция** (aggregate) — свёртка набора строк в одно значение: «сколько», «на какую сумму», «самая дорогая». Без группировки свёртка идёт по всей таблице и результат — одна строка. **Группировка** (`GROUP BY`) раскладывает карточки по стопкам с одинаковым значением (по региону) и считает итог для каждой стопки отдельно. Строки выбирают дважды: **`WHERE`** отбирает карточки до раскладки, **`HAVING`** отбирает стопки после подсчёта. Агрегаты пропускают `NULL` (кроме `count(*)`), поэтому пустые значения не искажают сумму, но влияют на среднее.

```mermaid
flowchart LR
  T["sales: 8 rows"] --> W["WHERE: keep rows"]
  W --> G["GROUP BY region: piles"]
  G --> A["sum, count, avg per pile"]
  A --> H["HAVING: keep piles"]
  H --> R["result: one row per pile"]
```

## Подготовка

В примерах модуля используется таблица `sales`: восемь продаж в трёх регионах (север, юг, восток) за три месяца. Поле `discount` заполнено в трёх строках, в остальных стоит `NULL`. Скрипт создаёт таблицу и данные; запросы из разделов выполняются в `psql` после него.

```sql
CREATE TABLE sales (id int PRIMARY KEY, region text NOT NULL, product text NOT NULL, qty int NOT NULL,
                    price numeric(8,2) NOT NULL, discount numeric(3,2), sold_on date NOT NULL);
INSERT INTO sales VALUES
  (1, 'north', 'pen',  10,  1.40, NULL, '2026-01-10'),
  (2, 'north', 'pen',   5,  1.50, NULL, '2026-01-15'),
  (3, 'south', 'pen',  20,  1.45, NULL, '2026-01-20'),
  (4, 'north', 'book',  2, 12.50, 0.10, '2026-02-05'),
  (5, 'south', 'book',  4, 11.25, 0.05, '2026-02-18'),
  (6, 'east',  'book',  3, 12.00, NULL, '2026-03-02'),
  (7, 'east',  'lamp',  2, 29.00, 0.10, '2026-03-09'),
  (8, 'south', 'lamp',  1, 30.00, NULL, '2026-03-20');
```

## Агрегатные функции

```sql
SELECT count(*) AS rows, count(discount) AS with_discount, sum(qty) AS units, avg(qty) AS avg_qty, min(price), max(price) FROM sales;
```

```text
 rows | with_discount | units |      avg_qty       | min  |  max
------+---------------+-------+--------------------+------+-------
    8 |             3 |    47 | 5.8750000000000000 | 1.40 | 30.00
(1 row)
```

`count(*)` считает строки (8), `count(discount)` — только непустые (3). `avg(qty)` = 47 / 8.

## GROUP BY

```sql
SELECT region, count(*) AS n, sum(qty * price) AS revenue FROM sales GROUP BY region ORDER BY region;
```

```text
 region | n | revenue
--------+---+---------
 east   | 2 |   94.00
 north  | 3 |   46.50
 south  | 3 |  104.00
(3 rows)
```

```sql
SELECT region, product, sum(qty) AS units FROM sales GROUP BY region, product ORDER BY 1, 2;
```

```text
 region | product | units
--------+---------+-------
 east   | book    |     3
 east   | lamp    |     2
 north  | book    |     2
 north  | pen     |    15
 south  | book    |     4
 south  | lamp    |     1
 south  | pen     |    20
(7 rows)
```

Каждая комбинация значений из `GROUP BY` образует группу.

## Правило списка выбора

Столбец, которого нет в `GROUP BY`, нельзя выбирать без агрегата:

```sql
SELECT region, product, sum(qty) FROM sales GROUP BY region;
```

```text
ERROR:  column "sales.product" must appear in the GROUP BY clause or be used in an aggregate function
LINE 1: SELECT region, product, sum(qty) FROM sales GROUP BY region;
                       ^
```

## WHERE и HAVING

`WHERE` отбирает строки до группировки:

```sql
SELECT region, sum(qty) FROM sales WHERE sold_on >= '2026-02-01' GROUP BY region ORDER BY 1;
```

```text
 region | sum
--------+-----
 east   |   5
 north  |   2
 south  |   5
(3 rows)
```

`HAVING` отбирает группы по значению агрегата:

```sql
SELECT region, sum(qty*price) AS revenue FROM sales GROUP BY region HAVING sum(qty*price) > 100 ORDER BY 1;
```

```text
 region | revenue
--------+---------
 south  |  104.00
(1 row)
```

## DISTINCT и группировка по выражению

```sql
SELECT count(DISTINCT product) AS products, count(DISTINCT region) AS regions FROM sales;
```

```text
 products | regions
----------+---------
        3 |       3
(1 row)
```

```sql
SELECT date_trunc('month', sold_on)::date AS month, count(*), sum(qty*price) AS revenue FROM sales GROUP BY 1 ORDER BY 1;
```

```text
   month    | count | revenue
------------+-------+---------
 2026-01-01 |     3 |   50.50
 2026-02-01 |     2 |   70.00
 2026-03-01 |     3 |  124.00
(3 rows)
```

## Сценарий: отчёт по продажам

Таблица `sales` хранит восемь продаж в трёх регионах. Четыре запроса показывают `FILTER` для условных агрегатов, поведение `avg` с `NULL`, отбор групп через `HAVING` и агрегат по пустому набору.

```sql
-- 1. One pass, several aggregates: FILTER counts a part of the rows
SELECT region,
       sum(qty * price)                                          AS revenue,
       sum(qty * price) FILTER (WHERE discount IS NOT NULL)      AS discounted_revenue,
       count(*) FILTER (WHERE discount IS NULL)                  AS full_price_sales
FROM sales GROUP BY region ORDER BY region;

-- 2. Average over NULL: avg skips empty values
SELECT avg(discount) AS avg_discount_all_rows, avg(coalesce(discount, 0)) AS avg_discount_with_zero FROM sales;

-- 3. Regions by revenue share, only those above 30 % (HAVING works on groups)
SELECT region, sum(qty * price) AS revenue,
       round(100 * sum(qty * price) / (SELECT sum(qty * price) FROM sales), 1) AS share_pct
FROM sales GROUP BY region
HAVING sum(qty * price) > 0.3 * (SELECT sum(qty * price) FROM sales)
ORDER BY revenue DESC;

-- 4. An aggregate over an empty set
SELECT count(*) AS n, sum(qty) AS total_qty FROM sales WHERE region = 'west';
```

```text
-- 1. One pass, several aggregates: FILTER counts a part of the rows
SELECT region,
       sum(qty * price)                                          AS revenue,
       sum(qty * price) FILTER (WHERE discount IS NOT NULL)      AS discounted_revenue,
       count(*) FILTER (WHERE discount IS NULL)                  AS full_price_sales
FROM sales GROUP BY region ORDER BY region;
 region | revenue | discounted_revenue | full_price_sales 
--------+---------+--------------------+------------------
 east   |   94.00 |              58.00 |                1
 north  |   46.50 |              25.00 |                2
 south  |  104.00 |              45.00 |                2
(3 rows)

-- 2. Average over NULL: avg skips empty values
SELECT avg(discount) AS avg_discount_all_rows, avg(coalesce(discount, 0)) AS avg_discount_with_zero FROM sales;
 avg_discount_all_rows  | avg_discount_with_zero 
------------------------+------------------------
 0.08333333333333333333 | 0.03125000000000000000
(1 row)

-- 3. Regions by revenue share, only those above 30 % (HAVING works on groups)
SELECT region, sum(qty * price) AS revenue,
       round(100 * sum(qty * price) / (SELECT sum(qty * price) FROM sales), 1) AS share_pct
FROM sales GROUP BY region
HAVING sum(qty * price) > 0.3 * (SELECT sum(qty * price) FROM sales)
ORDER BY revenue DESC;
 region | revenue | share_pct 
--------+---------+-----------
 south  |  104.00 |      42.5
 east   |   94.00 |      38.4
(2 rows)

-- 4. An aggregate over an empty set
SELECT count(*) AS n, sum(qty) AS total_qty FROM sales WHERE region = 'west';
 n | total_qty 
---+-----------
 0 |          
(1 row)
```

### Разбор

- Запрос 1: `FILTER (WHERE ...)` ограничивает строки, которые участвуют в конкретном агрегате; один проход по таблице даёт и полную выручку, и выручку по продажам со скидкой, и число продаж без скидки.
- Запрос 2: `avg(discount)` усредняет только три непустых значения, а `avg(coalesce(discount, 0))` учитывает все восемь строк, поэтому второе число меньше. Какой смысл нужен, решает задача: «средняя скидка среди скидочных продаж» или «средняя скидка по всем продажам».
- Запрос 3: `HAVING` отбирает группы по агрегату (`> 30 %` общей выручки), а доля считается подзапросом, который возвращает одно число. Условие в `WHERE` не может ссылаться на `sum(...)`: оно выполняется до группировки.
- Запрос 4: без `GROUP BY` над пустым набором `count(*)` равен `0`, а `sum(qty)` — `NULL`: сумма пустого набора не ноль, а неизвестно.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| итоги по группам (по региону, месяцу) | `GROUP BY` и агрегаты | цикл по строкам в приложении |
| условия на итог группы (выручка больше порога) | `HAVING` | `WHERE`: он работает до группировки |
| несколько условных итогов за один проход | `FILTER (WHERE ...)` | несколько запросов или `CASE` внутри агрегата |
| число различных значений | `count(DISTINCT x)` | подзапрос с `DISTINCT` |
| итог рядом с каждой строкой, без схлопывания | оконные функции ([модуль 08](../08-window-functions/basics.ru.md)) | `GROUP BY` с обратным соединением |
| итоги по времени | `date_trunc` и `GROUP BY` | `to_char` без учёта порядка |

Сравнение с аналогами: `GROUP BY` соответствует `groupby` в [pandas](../../../python/overview.ru.md) и `reduce` по ключам в [JavaScript](../../../javascript/overview.ru.md), но выполняется внутри базы и использует индексы и статистику ([планы запросов](../11-query-plans/basics.ru.md)). В отличие от оконных функций, группировка уменьшает число строк. Для хранилищ данных с отчётами по миллиардам строк используют колоночные базы ([ClickHouse](../../../clickhouse/overview.ru.md)).

## Попробуйте сами

1. Что покажет `count(discount)` по таблице `sales`, а что `count(*)`?
2. Почему `WHERE sum(qty) > 10` вызывает ошибку, а `HAVING sum(qty) > 10` нет?
3. Что вернёт `sum(qty)` для региона без продаж, если запрос без `GROUP BY`?

<details>
<summary>Ответы</summary>

1. `count(discount)` = 3 (только непустые), `count(*)` = 8 (раздел «Агрегатные функции»).
2. `WHERE` выполняется до группировки, и суммы ещё не посчитаны; `HAVING` проверяет уже посчитанные агрегаты групп.
3. `NULL`: сумма по пустому набору неизвестна, а не ноль (запрос 4 сценария). Нулевое значение даёт `coalesce(sum(qty), 0)`.

</details>

## Итоги

- Агрегаты (`count`, `sum`, `avg`, `min`, `max`) сворачивают набор строк в одно значение и пропускают `NULL`.
- `GROUP BY` формирует группы; в список выбора попадают только столбцы группировки и агрегаты.
- `WHERE` отбирает строки до группировки, `HAVING` — группы после.
- `FILTER (WHERE ...)` строит условные агрегаты в одном проходе; `count(DISTINCT x)` считает различные значения.
- Сумма и среднее по пустому набору — `NULL`, а `count(*)` — ноль.

**Дальше:** отчёты читают данные, а как они попадают в таблицы и меняются? Вставка, обновление и удаление — в [модуле 05](../05-data-modification/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
