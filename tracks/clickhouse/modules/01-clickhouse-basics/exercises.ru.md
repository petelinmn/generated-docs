---
title: "Упражнения: основы ClickHouse"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Упражнения: основы ClickHouse

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Первый отчёт

**Задача:** Создай таблицу `orders` (день, город, сумма), вставь шесть строк из решения и выведи по каждому городу число заказов и выручку, по убыванию выручки.

**Ожидаемый результат:**

```text
┌─city─┬─orders─┬─revenue─┐
│ Bern │      2 │     205 │
│ Oslo │      2 │     130 │
│ Riga │      2 │      70 │
└──────┴────────┴─────────┘
```

<details><summary>Подсказка</summary>

`ORDER BY` таблицы выбирай по колонкам, по которым фильтруют: здесь город и день.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE orders (day Date, city LowCardinality(String), total UInt32)
ENGINE = MergeTree ORDER BY (city, day);

INSERT INTO orders VALUES
    ('2026-12-01', 'Oslo', 60), ('2026-12-01', 'Riga', 40), ('2026-12-02', 'Oslo', 70),
    ('2026-12-02', 'Bern', 200), ('2026-12-03', 'Riga', 30), ('2026-12-03', 'Bern', 5);

SELECT city, count() AS orders, sum(total) AS revenue
FROM orders
GROUP BY city
ORDER BY revenue DESC;
```

```text
┌─city─┬─orders─┬─revenue─┐
│ Bern │      2 │     205 │
│ Oslo │      2 │     130 │
│ Riga │      2 │      70 │
└──────┴────────┴─────────┘
```

`LowCardinality` подходит для колонки с небольшим числом значений — подробнее в следующем модуле.

</details>

## 2. 🟡 Конверсия по дням

**Задача:** Сгенерируй 300 000 событий за три дня (по 100 000 в день), где каждое 10-е в первый день, каждое 20-е во второй и каждое 25-е в третий — покупка. Выведи по дням число покупок и их долю в процентах.

**Ожидаемый результат:**

```text
┌────────day─┬─purchases─┬─percent─┐
│ 2026-12-01 │     10000 │      10 │
│ 2026-12-02 │      5000 │       5 │
│ 2026-12-03 │      4000 │       4 │
└────────────┴───────────┴─────────┘
```

<details><summary>Подсказка</summary>

День — `intDiv(number, 100000)`, делитель — элемент массива `[10, 20, 25]` (индексы массивов начинаются с 1).

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE clicks (day Date, bought Bool)
ENGINE = MergeTree ORDER BY day;

INSERT INTO clicks
SELECT toDate('2026-12-01') + intDiv(number, 100000),
       number % [10, 20, 25][intDiv(number, 100000) + 1] = 0
FROM numbers(300000);

SELECT day, countIf(bought) AS purchases, round(100 * purchases / count(), 1) AS percent
FROM clicks
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─purchases─┬─percent─┐
│ 2026-12-01 │     10000 │      10 │
│ 2026-12-02 │      5000 │       5 │
│ 2026-12-03 │      4000 │       4 │
└────────────┴───────────┴─────────┘
```

Условные агрегаты позволяют посчитать числитель и знаменатель за один проход.

</details>

## 3. 🔴 Топ в каждой группе

**Задача:** По таблице `orders` из первого упражнения выведи для каждого города один самый крупный заказ: город, день, сумму.

**Ожидаемый результат:**

```text
┌─city─┬────────day─┬─total─┐
│ Bern │ 2026-12-02 │   200 │
│ Oslo │ 2026-12-02 │    70 │
│ Riga │ 2026-12-01 │    40 │
└──────┴────────────┴───────┘
```

<details><summary>Подсказка</summary>

В ClickHouse есть `LIMIT n BY колонки`.

</details>

<details><summary>Решение</summary>

```sql
SELECT city, day, total
FROM orders
ORDER BY city, total DESC
LIMIT 1 BY city;
```

```text
┌─city─┬────────day─┬─total─┐
│ Bern │ 2026-12-02 │   200 │
│ Oslo │ 2026-12-02 │    70 │
│ Riga │ 2026-12-01 │    40 │
└──────┴────────────┴───────┘
```

`LIMIT BY` оставляет первые `n` строк каждой группы после сортировки — без оконных функций.

</details>
