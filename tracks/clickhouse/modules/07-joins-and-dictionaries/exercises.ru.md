---
title: "Упражнения: соединения и словари"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Упражнения: соединения и словари

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Покупатели без заказов

**Задача:** Даны `customers (id, name)` и `orders (customer_id, total)`. Выведи каждого покупателя с суммой заказов, включая тех, кто ничего не заказал.

**Ожидаемый результат:**

```text
┌─name─┬─total─┐
│ Ann  │    12 │
│ Bob  │     0 │
└──────┴───────┘
```

<details><summary>Подсказка</summary>

Агрегируй заказы в подзапросе, затем `LEFT JOIN`: ноль по умолчанию здесь как раз кстати.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE customers (id UInt32, name String) ENGINE = MergeTree ORDER BY id;
CREATE TABLE orders (customer_id UInt32, total UInt32) ENGINE = MergeTree ORDER BY customer_id;
INSERT INTO customers VALUES (1, 'Ann'), (2, 'Bob');
INSERT INTO orders VALUES (1, 5), (1, 7);

SELECT c.name, s.total
FROM customers AS c
LEFT JOIN (
    SELECT customer_id, sum(total) AS total FROM orders GROUP BY customer_id
) AS s ON s.customer_id = c.id
ORDER BY c.name;
```

```text
┌─name─┬─total─┐
│ Ann  │    12 │
│ Bob  │     0 │
└──────┴───────┘
```

Агрегация до соединения уменьшает правую сторону и исключает размножение строк.

</details>

## 2. 🟡 Тариф на момент звонка

**Задача:** Тарифы меняются во времени. Посчитай стоимость каждого звонка по тарифу, действовавшему в его начале.

**Ожидаемый результат:**

```text
┌─id─┬─cost─┐
│  1 │   20 │
│  2 │   30 │
└────┴──────┘
```

<details><summary>Подсказка</summary>

`ASOF JOIN` по времени; ключ равенства обязателен — добавь колонку зоны.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE tariffs (zone String, since DateTime('UTC'), price UInt32)
ENGINE = MergeTree ORDER BY (zone, since);
CREATE TABLE calls (id UInt32, zone String, started DateTime('UTC'), minutes UInt32)
ENGINE = MergeTree ORDER BY id;
INSERT INTO tariffs VALUES ('eu', '2026-01-01 00:00:00', 2), ('eu', '2026-07-01 00:00:00', 3);
INSERT INTO calls VALUES (1, 'eu', '2026-03-01 10:00:00', 10), (2, 'eu', '2026-08-01 10:00:00', 10);

SELECT c.id, c.minutes * t.price AS cost
FROM calls AS c
ASOF INNER JOIN tariffs AS t ON c.zone = t.zone AND c.started >= t.since
ORDER BY c.id;
```

```text
┌─id─┬─cost─┐
│  1 │   20 │
│  2 │   30 │
└────┴──────┘
```

`INNER` отбросил бы звонки раньше первого тарифа; с `LEFT` они остались бы с ценой 0 — выбери осознанно.

</details>

## 3. 🔴 Обогащение при вставке

**Задача:** Сделай так, чтобы в таблицу заказов вместе с `customer_id` записывалась страна из словаря.

**Ожидаемый результат:**

```text
┌─customer_id─┬─country─┬─total─┐
│           1 │ NO      │    10 │
│           2 │ IT      │    20 │
│           3 │ ??      │    30 │
└─────────────┴─────────┴───────┘
```

<details><summary>Подсказка</summary>

Колонка с `DEFAULT dictGet(…)` или материализованное представление.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE users (id UInt64, country String) ENGINE = MergeTree ORDER BY id;
INSERT INTO users VALUES (1, 'NO'), (2, 'IT');
CREATE DICTIONARY user_country (id UInt64, country String DEFAULT '??')
PRIMARY KEY id SOURCE(CLICKHOUSE(TABLE 'users')) LAYOUT(HASHED()) LIFETIME(0);

CREATE TABLE raw (customer_id UInt64, total UInt32) ENGINE = Null;
CREATE TABLE enriched (customer_id UInt64, country LowCardinality(String), total UInt32)
ENGINE = MergeTree ORDER BY (country, customer_id);
CREATE MATERIALIZED VIEW enriched_mv TO enriched AS
SELECT customer_id, dictGet('user_country', 'country', customer_id) AS country, total
FROM raw;

INSERT INTO raw VALUES (1, 10), (2, 20), (3, 30);
SELECT * FROM enriched ORDER BY customer_id;
```

```text
┌─customer_id─┬─country─┬─total─┐
│           1 │ NO      │    10 │
│           2 │ IT      │    20 │
│           3 │ ??      │    30 │
└─────────────┴─────────┴───────┘
```

Движок `Null` ничего не хранит и служит только точкой входа для представления. Неизвестный пользователь помечен `??`.

</details>
