---
title: "Упражнения: типы данных и схема"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Упражнения: типы данных и схема

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Подобрать типы

**Задача:** Создай таблицу `readings` для показаний датчиков: время (UTC), номер датчика (до 50 000), место (около 20 значений), температура с точностью до сотых. Вставь две строки и выведи типы колонок из `system.columns`.

**Ожидаемый результат:**

```text
┌─name────────┬─type───────────────────┐
│ ts          │ DateTime('UTC')        │
│ sensor      │ UInt16                 │
│ place       │ LowCardinality(String) │
│ temperature │ Decimal(5, 2)          │
└─────────────┴────────────────────────┘
```

<details><summary>Подсказка</summary>

50 000 помещается в `UInt16`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE readings
(
    ts          DateTime('UTC'),
    sensor      UInt16,
    place       LowCardinality(String),
    temperature Decimal(5, 2)
)
ENGINE = MergeTree
ORDER BY (sensor, ts);

INSERT INTO readings VALUES
    ('2026-12-08 10:00:00', 1, 'hall', 21.50),
    ('2026-12-08 10:01:00', 2, 'roof', -3.25);

SELECT name, type FROM system.columns
WHERE database = currentDatabase() AND table = 'readings'
ORDER BY position;
```

```text
┌─name────────┬─type───────────────────┐
│ ts          │ DateTime('UTC')        │
│ sensor      │ UInt16                 │
│ place       │ LowCardinality(String) │
│ temperature │ Decimal(5, 2)          │
└─────────────┴────────────────────────┘
```

`Decimal(5, 2)` вмещает значения до ±999.99.

</details>

## 2. 🟡 Метки и атрибуты

**Задача:** Для таблицы товаров с `tags Array(String)` и `attrs Map(String, String)` посчитай, сколько товаров имеет каждую метку, и сколько из них красные (`attrs['color'] = 'red'`).

**Ожидаемый результат:**

```text
┌─tag─────┬─products─┬─red─┐
│ gift    │        2 │   1 │
│ kitchen │        2 │   1 │
└─────────┴──────────┴─────┘
```

<details><summary>Подсказка</summary>

`arrayJoin(tags)` в `SELECT` разворачивает строки, дальше обычный `GROUP BY`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE products (name String, tags Array(String), attrs Map(String, String))
ENGINE = MergeTree ORDER BY name;

INSERT INTO products VALUES
    ('mug', ['kitchen', 'gift'], {'color': 'red'}),
    ('pan', ['kitchen'], {'color': 'black'}),
    ('card', ['gift'], {});

SELECT arrayJoin(tags) AS tag,
       count() AS products,
       countIf(attrs['color'] = 'red') AS red
FROM products
GROUP BY tag
ORDER BY tag;
```

```text
┌─tag─────┬─products─┬─red─┐
│ gift    │        2 │   1 │
│ kitchen │        2 │   1 │
└─────────┴──────────┴─────┘
```

У товара без цвета `attrs['color']` — пустая строка, поэтому он не считается красным.

</details>

## 3. 🔴 Сравнить кодеки

**Задача:** Загрузи миллион временных меток с шагом в секунду в две колонки: без кодека и с `CODEC(DoubleDelta, ZSTD)`. Выведи, во сколько раз (округлённо до целых десятков) вторая меньше первой, — проверь, что больше чем в 100 раз.

**Ожидаемый результат:**

```text
┌─more_than_100_times─┐
│                   1 │
└─────────────────────┘
```

<details><summary>Подсказка</summary>

`data_compressed_bytes` из `system.columns`; одним запросом отношение даёт `maxIf(...) / maxIf(...)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE clock
(
    id    UInt32,
    plain DateTime('UTC'),
    packed DateTime('UTC') CODEC(DoubleDelta, ZSTD)
)
ENGINE = MergeTree ORDER BY id;

INSERT INTO clock
SELECT number, toDateTime('2026-01-01 00:00:00', 'UTC') + number AS t, t
FROM numbers(1000000);

OPTIMIZE TABLE clock FINAL;

SELECT maxIf(data_compressed_bytes, name = 'plain')
       / maxIf(data_compressed_bytes, name = 'packed') > 100 AS more_than_100_times
FROM system.columns
WHERE database = currentDatabase() AND table = 'clock';
```

```text
┌─more_than_100_times─┐
│                   1 │
└─────────────────────┘
```

Временные ряды с постоянным шагом — идеальный случай: вторые разности равны нулю.

</details>
