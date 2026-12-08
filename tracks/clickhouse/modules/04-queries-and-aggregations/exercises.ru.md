---
title: "Упражнения: запросы и агрегации"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Упражнения: запросы и агрегации

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Отчёт одним запросом

**Задача:** По таблице продаж из модуля выведи для каждого дня: выручку, число проданных кружек и самый дорогой проданный в этот день товар.

**Ожидаемый результат:**

```text
┌────────day─┬─revenue─┬─mugs─┬─most_expensive─┐
│ 2026-12-01 │      36 │    3 │ mug            │
│ 2026-12-02 │    24.5 │    1 │ mug            │
│ 2026-12-04 │     124 │    0 │ bag            │
└────────────┴─────────┴──────┴────────────────┘
```

<details><summary>Подсказка</summary>

`sumIf` и `argMax(product, price)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE sales
(
    day     Date,
    city    LowCardinality(String),
    product LowCardinality(String),
    qty     UInt16,
    price   Decimal(10, 2)
)
ENGINE = MergeTree
ORDER BY (city, day);

INSERT INTO sales VALUES
    ('2026-12-01', 'Oslo', 'mug', 2, 12.50),
    ('2026-12-01', 'Riga', 'mug', 1, 11.00),
    ('2026-12-02', 'Oslo', 'pen', 10, 1.20),
    ('2026-12-02', 'Oslo', 'mug', 1, 12.50),
    ('2026-12-04', 'Riga', 'bag', 1, 40.00),
    ('2026-12-04', 'Oslo', 'bag', 2, 42.00);

SELECT day,
       sum(qty * price) AS revenue,
       sumIf(qty, product = 'mug') AS mugs,
       argMax(product, price) AS most_expensive
FROM sales
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─revenue─┬─mugs─┬─most_expensive─┐
│ 2026-12-01 │      36 │    3 │ mug            │
│ 2026-12-02 │    24.5 │    1 │ mug            │
│ 2026-12-04 │     124 │    0 │ bag            │
└────────────┴─────────┴──────┴────────────────┘
```

Все три показателя вычисляются за один проход по данным.

</details>

## 2. 🟡 Доли в итоге

**Задача:** Выведи выручку по городам и долю каждого города в процентах от общей выручки (округлённо до одного знака).

**Ожидаемый результат:**

```text
┌─city─┬─revenue─┬─share─┐
│ Oslo │   133.5 │  72.4 │
│ Riga │      51 │  27.6 │
└──────┴─────────┴───────┘
```

<details><summary>Подсказка</summary>

Окно без `ORDER BY` — `sum(revenue) OVER ()` — даёт общий итог рядом с каждой строкой.

</details>

<details><summary>Решение</summary>

```sql
SELECT city,
       sum(qty * price) AS revenue,
       round(100 * toFloat64(revenue) / toFloat64(sum(revenue) OVER ()), 1) AS share
FROM sales
GROUP BY city
ORDER BY revenue DESC;
```

```text
┌─city─┬─revenue─┬─share─┐
│ Oslo │   133.5 │  72.4 │
│ Riga │      51 │  27.6 │
└──────┴─────────┴───────┘
```

Оконная функция выполняется после группировки, поэтому работает с уже посчитанными суммами.

</details>

## 3. 🔴 Воронка по дням

**Задача:** По событиям из модуля посчитай для каждого дня, сколько пользователей посмотрели товар и сколько из них добавили его в корзину в течение часа.

**Ожидаемый результат:**

```text
┌────────day─┬─viewed─┬─added─┐
│ 2026-12-01 │      2 │     1 │
│ 2026-12-02 │      1 │     1 │
└────────────┴────────┴───────┘
```

<details><summary>Подсказка</summary>

Сначала `windowFunnel` по паре (день, пользователь), потом `countIf(level >= 1)` и `countIf(level >= 2)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE steps (user_id UInt32, ts DateTime('UTC'), event LowCardinality(String))
ENGINE = MergeTree ORDER BY (user_id, ts);

INSERT INTO steps VALUES
    (1, '2026-12-01 10:00:00', 'view'), (1, '2026-12-01 10:05:00', 'cart'),
    (1, '2026-12-01 10:09:00', 'buy'),
    (2, '2026-12-01 11:00:00', 'view'), (2, '2026-12-01 15:00:00', 'cart'),
    (3, '2026-12-01 12:00:00', 'cart'),
    (4, '2026-12-02 09:00:00', 'view'), (4, '2026-12-02 09:01:00', 'cart');

SELECT day, countIf(level >= 1) AS viewed, countIf(level >= 2) AS added
FROM
(
    SELECT toDate(ts) AS day, user_id,
           windowFunnel(3600)(ts, event = 'view', event = 'cart') AS level
    FROM steps
    GROUP BY day, user_id
)
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─viewed─┬─added─┐
│ 2026-12-01 │      2 │     1 │
│ 2026-12-02 │      1 │     1 │
└────────────┴────────┴───────┘
```

Группировка по дню делает воронку дневной: цепочка, перешедшая через полночь, разорвётся.

</details>
