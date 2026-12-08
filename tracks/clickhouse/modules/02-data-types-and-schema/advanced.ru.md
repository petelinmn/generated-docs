---
title: "Типы данных и схема: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Типы данных и схема: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## LowCardinality

`LowCardinality(T)` заменяет значения номерами в словаре. Запросы и вставки пишутся так же, как для обычного типа, а на диске и в памяти работают с маленькими числами.

```sql
CREATE TABLE logs
(
    id      UInt64,
    plain   String,
    encoded LowCardinality(String)
)
ENGINE = MergeTree
ORDER BY id;

INSERT INTO logs
SELECT number,
       ['information', 'warning', 'error'][number % 3 + 1] AS level,
       level
FROM numbers(1000000);

OPTIMIZE TABLE logs FINAL;

SELECT name,
       formatReadableSize(data_uncompressed_bytes) AS raw,
       formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = currentDatabase() AND table = 'logs' AND name != 'id'
ORDER BY position;
```

```text
┌─name────┬─raw────────┬─compressed─┐
│ plain   │ 14.94 MiB  │ 69.30 KiB  │
│ encoded │ 978.53 KiB │ 5.00 KiB   │
└─────────┴────────────┴────────────┘
```

Эффект тем меньше, чем больше различных значений. Ориентир из документации: выгодно примерно до 10 000 различных значений и может стать хуже обычного типа после 100 000.

## Nullable

`Nullable(T)` разрешает `NULL`. Рядом с колонкой хранится отдельная маска пропусков, а функции должны её учитывать. По умолчанию такую колонку нельзя использовать в ключе сортировки. Часто достаточно значения-заменителя (пустая строка, 0), если оно не путается с настоящими данными.

```sql
CREATE TABLE marks (name String, score Nullable(UInt8)) ENGINE = MergeTree ORDER BY name;
INSERT INTO marks VALUES ('ann', 90), ('bob', NULL), ('cat', 0);

SELECT count() AS rows, count(score) AS known, avg(score) AS average,
       countIf(score = 0) AS zeros, countIf(isNull(score)) AS nulls
FROM marks;
```

```text
┌─rows─┬─known─┬─average─┬─zeros─┬─nulls─┐
│    3 │     2 │      45 │     1 │     1 │
└──────┴───────┴─────────┴───────┴───────┘
```

## Массивы, кортежи, Map

`Array(T)` — список, `Tuple(...)` — набор фиксированных полей, `Map(K, V)` — пары ключ-значение. `arrayJoin` разворачивает массив в строки.

```sql
CREATE TABLE posts
(
    id    UInt32,
    tags  Array(LowCardinality(String)),
    point Tuple(x Int16, y Int16),
    attrs Map(String, String)
)
ENGINE = MergeTree
ORDER BY id;

INSERT INTO posts VALUES
    (1, ['sql', 'db'], (3, 4), {'lang': 'en'}),
    (2, ['db'], (0, 1), {});

SELECT id, tags[1] AS first_tag, length(tags) AS n, point.x, attrs['lang'] AS lang
FROM posts ORDER BY id;

SELECT arrayJoin(tags) AS tag, count() AS posts
FROM posts GROUP BY tag ORDER BY tag;
```

```text
┌─id─┬─first_tag─┬─n─┬─point.x─┬─lang─┐
│  1 │ sql       │ 2 │       3 │ en   │
│  2 │ db        │ 1 │       0 │      │
└────┴───────────┴───┴─────────┴──────┘
┌─tag─┬─posts─┐
│ db  │     2 │
│ sql │     1 │
└─────┴───────┘
```

Индексы массивов начинаются с 1. Отсутствующий ключ `Map` даёт значение по умолчанию, а не ошибку.

## JSON

Тип `JSON` раскладывает пути документа в отдельные подколонки, поэтому чтение одного пути не разбирает весь документ. Тип значения по одному и тому же пути может различаться между строками.

```sql
CREATE TABLE raw_events (id UInt8, data JSON) ENGINE = MergeTree ORDER BY id;

INSERT INTO raw_events VALUES
    (1, '{"user": {"id": 7}, "tags": ["a"]}'),
    (2, '{"user": {"id": "guest"}}');

SELECT id, data.user.id AS user_id, dynamicType(data.user.id) AS type, data.missing AS missing
FROM raw_events ORDER BY id;

SELECT sum(data.user.id.:Int64) AS sum_of_numeric_ids FROM raw_events;
```

```text
┌─id─┬─user_id─┬─type───┬─missing─┐
│  1 │ 7       │ Int64  │ ᴺᵁᴸᴸ    │
│  2 │ guest   │ String │ ᴺᵁᴸᴸ    │
└────┴─────────┴────────┴─────────┘
┌─sum_of_numeric_ids─┐
│                  7 │
└────────────────────┘
```

Запись `путь.:Тип` читает только значения этого типа; отсутствующий путь даёт `NULL`. Если поле известно заранее, объяви тип в самом `JSON(user.id UInt64)` или вынеси его в обычную колонку.

## Кодеки сжатия

По умолчанию колонки сжимаются LZ4. Кодек задаётся на колонку; специализированный (`Delta`, `DoubleDelta`, `Gorilla`, `T64`) готовит данные, а общий (`LZ4`, `ZSTD`) сжимает.

```sql
CREATE TABLE series
(
    id           UInt64,
    lz4          UInt64 CODEC(LZ4),
    zstd         UInt64 CODEC(ZSTD),
    delta        UInt64 CODEC(Delta, ZSTD),
    double_delta UInt64 CODEC(DoubleDelta, ZSTD)
)
ENGINE = MergeTree
ORDER BY id;

INSERT INTO series
SELECT number, number * 10, number * 10, number * 10, number * 10
FROM numbers(1000000);

OPTIMIZE TABLE series FINAL;

SELECT name, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = currentDatabase() AND table = 'series' AND name != 'id'
ORDER BY position;
```

```text
┌─name─────────┬─compressed─┐
│ lz4          │ 3.86 MiB   │
│ zstd         │ 988.10 KiB │
│ delta        │ 378.59 KiB │
│ double_delta │ 9.24 KiB   │
└──────────────┴────────────┘
```

Ряд здесь идеально ровный, поэтому разница максимальна. На реальных данных кодеки сравнивают так же — измерением.

## Лучшие практики

- Сначала узкие точные типы, потом `LowCardinality`, потом кодеки.
- Измерять сжатие по `system.columns` на настоящих данных.
- Избегать `Nullable` там, где есть естественное значение по умолчанию.
- Известные поля событий — отдельными колонками, остальное — `JSON`.

## Частые ошибки

- `LowCardinality` на колонке с уникальными значениями.
- Путать `0` и `NULL` при замене `Nullable` значением по умолчанию.
- Ждать ошибку при обращении к несуществующему пути `JSON` или ключу `Map`.
- Выбирать кодек по чужому тесту.

## Сравнение с другими треками

| Задача | ClickHouse | PostgreSQL |
|---|---|---|
| Перечисление строк | `LowCardinality`, `Enum` | `enum`, справочная таблица |
| Документы | `JSON` с подколонками | `jsonb` с индексами GIN |
| Пропуск значения | значение по умолчанию типа | `NULL` |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Основы ClickHouse](../01-clickhouse-basics/advanced.ru.md)

## Источники

- [ClickHouse: LowCardinality](https://clickhouse.com/docs/sql-reference/data-types/lowcardinality)
- [ClickHouse: Nullable](https://clickhouse.com/docs/sql-reference/data-types/nullable)
- [ClickHouse: JSON](https://clickhouse.com/docs/sql-reference/data-types/newjson)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
- [ClickHouse: Selecting data types](https://clickhouse.com/docs/best-practices/select-data-types)
