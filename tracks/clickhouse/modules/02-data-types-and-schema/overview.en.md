---
title: "Data types and schema"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 02-data-types-and-schema
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2027-01-02
---

# Data types and schema

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A column type in ClickHouse decides not only the allowed values but also the size on disk, the read speed and the behaviour on bad input. The module covers numbers, strings, dates, the `LowCardinality` dictionary encoding, `Nullable`, composite types and `JSON`, computed columns and compression codecs. It also shows where ClickHouse silently changes a value instead of raising an error.

## Key ideas

- Take the narrowest type the values are sure to fit.
- `LowCardinality(String)` is for strings with few distinct values.
- `Nullable` costs extra space and time and does not belong in the key.
- Money is `Decimal`, not `Float`.
- Codecs such as `Delta` and `DoubleDelta` compress monotonic series strongly.

## Minimal example

```sql
CREATE TABLE payments
(
    ts       DateTime('UTC') CODEC(DoubleDelta, ZSTD),
    id       UInt64,
    country  LowCardinality(String),
    amount   Decimal(12, 2),
    tags     Array(String),
    day      Date MATERIALIZED toDate(ts)
)
ENGINE = MergeTree
ORDER BY (country, ts);

INSERT INTO payments VALUES
    ('2026-12-08 10:00:00', 1, 'NO', 19.90, ['web']),
    ('2026-12-08 11:30:00', 2, 'LV', 5.05, []);

SELECT *, day FROM payments ORDER BY id;
```

```text
┌──────────────────ts─┬─id─┬─country─┬─amount─┬─tags────┬────────day─┐
│ 2026-12-08 10:00:00 │  1 │ NO      │   19.9 │ ['web'] │ 2026-12-08 │
│ 2026-12-08 11:30:00 │  2 │ LV      │   5.05 │ []      │ 2026-12-08 │
└─────────────────────┴────┴─────────┴────────┴─────────┴────────────┘
```

## When to use and when not

- ✅ Think about types before loading: changing them later rewrites data.
- ✅ Use `JSON` for the genuinely variable part of an event.
- ❌ Declare everything as `String` and `Nullable` "just in case".
- ❌ Put into `JSON` fields that are known in advance and used in filters and the key.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | numbers, strings, dates, `Decimal`, defaults |
| [2. Advanced](advanced.en.md) | `LowCardinality`, `Nullable`, arrays, `Map`, `JSON`, codecs |
| [3. Expert](expert.en.md) | type storage, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 02-data-types-and-schema level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 02-data-types-and-schema level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [ClickHouse basics](../01-clickhouse-basics/overview.en.md)
- Next: [03 · MergeTree and the primary key](../03-mergetree-and-primary-key/overview.en.md)
- [Data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md): integers, overflow, IEEE 754
- [Data modelling in PostgreSQL](../../../postgresql/modules/03-data-modeling-ddl/overview.en.md)
- [clickhouse-connect — the Python ClickHouse client](../../libraries/clickhouse-connect/overview.en.md)
