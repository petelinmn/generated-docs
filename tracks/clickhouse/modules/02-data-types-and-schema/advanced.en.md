---
title: "Data types and schema: advanced"
lang: en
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

# Data types and schema: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## LowCardinality

`LowCardinality(T)` replaces values with dictionary numbers. Queries and inserts are written as for the plain type, while disk and memory work with small numbers.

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

The effect shrinks as the number of distinct values grows. The documentation’s rule of thumb: beneficial below about 10,000 distinct values and possibly worse than the plain type above 100,000.

## Nullable

`Nullable(T)` allows `NULL`. A separate null mask is stored next to the column and functions must honour it. By default such a column cannot be used in the sorting key. A sentinel value (empty string, 0) is often enough if it cannot be mistaken for real data.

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

## Arrays, tuples, Map

`Array(T)` is a list, `Tuple(...)` a set of fixed fields, `Map(K, V)` key-value pairs. `arrayJoin` unfolds an array into rows.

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

Array indices start at 1. A missing `Map` key yields the default value, not an error.

## JSON

The `JSON` type splits document paths into separate subcolumns, so reading one path does not parse the whole document. The value type under one path may differ between rows.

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

The `path.:Type` form reads only the values of that type; a missing path gives `NULL`. If a field is known in advance, declare its type inside `JSON(user.id UInt64)` or move it to an ordinary column.

## Compression codecs

Columns are compressed with LZ4 by default. A codec is set per column; a specialized one (`Delta`, `DoubleDelta`, `Gorilla`, `T64`) prepares the data and a general one (`LZ4`, `ZSTD`) compresses it.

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

The series here is perfectly regular, so the difference is at its largest. Compare codecs on real data the same way: by measuring.

## Best practices

- First narrow exact types, then `LowCardinality`, then codecs.
- Measure compression in `system.columns` on real data.
- Avoid `Nullable` where there is a natural default.
- Known event fields as separate columns, the rest in `JSON`.

## Common mistakes

- `LowCardinality` on a column of unique values.
- Confusing `0` and `NULL` when replacing `Nullable` with a default.
- Expecting an error on a missing `JSON` path or `Map` key.
- Choosing a codec from someone else’s benchmark.

## Comparison with other tracks

| Task | ClickHouse | PostgreSQL |
|---|---|---|
| Enumerated strings | `LowCardinality`, `Enum` | `enum`, a lookup table |
| Documents | `JSON` with subcolumns | `jsonb` with GIN indexes |
| Omitted value | the type default | `NULL` |

## Related materials

- Next: [expert theory](expert.en.md)
- [ClickHouse basics](../01-clickhouse-basics/advanced.en.md)

## Sources

- [ClickHouse: LowCardinality](https://clickhouse.com/docs/sql-reference/data-types/lowcardinality)
- [ClickHouse: Nullable](https://clickhouse.com/docs/sql-reference/data-types/nullable)
- [ClickHouse: JSON](https://clickhouse.com/docs/sql-reference/data-types/newjson)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
- [ClickHouse: Selecting data types](https://clickhouse.com/docs/best-practices/select-data-types)
