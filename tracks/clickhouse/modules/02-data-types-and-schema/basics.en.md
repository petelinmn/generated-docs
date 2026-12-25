---
title: "Data types and schema: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-24
---

# Data types and schema: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 01](../01-clickhouse-basics/basics.en.md) showed that a query pays for the columns read and compression depends on the values. A column type defines how many bytes a value takes and how it compresses. By the end of the module the reader can:

- choose numeric types, `Decimal` for money, strings, dates and times;
- apply `LowCardinality`, `Enum` and compression codecs;
- set default values with `DEFAULT`, `MATERIALIZED` and `ALIAS`.

## The model: a type is the price of storage

A **data type** defines the size of a value, the allowed range and the way it compresses. The analogy is the box size in a move: books in a “TV box” still travel but more boxes are needed. Three techniques cut the size. **`LowCardinality(String)`** is dictionary encoding: unique values are stored once and the column holds numeric references; it suits few distinct values (status, country). A **codec** is a way to compress a column: `DoubleDelta` stores differences of differences and suits increasing time, `ZSTD` is general-purpose. **`Nullable(T)`** adds a hidden column of `NULL` flags and costs space so it is not taken without need.

```mermaid
flowchart LR
  V["value 'paid' repeated 1,000,000 times"] --> D["dictionary: 4 entries"]
  V --> R["column of small references"]
  D --> S["small on disk"]
  R --> S
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

## Numbers

Integers are signed or unsigned, 8 to 256 bits wide: `Int8` … `Int256`, `UInt8` … `UInt256`. Fractional types are `Float32`, `Float64` and the exact `Decimal(P, S)`: `P` significant digits, `S` of them after the point.

| Type | Bytes | Range |
|---|---|---|
| `UInt8` | 1 | 0 … 255 |
| `Int16` | 2 | −32,768 … 32,767 |
| `UInt32` | 4 | 0 … 4,294,967,295 |
| `Int64` | 8 | ±9.2·10¹⁸ |
| `Bool` | 1 | `true` / `false` |

For money use `Decimal`: binary fractions cannot represent `0.1` exactly.

```sql
SELECT 0.1 + 0.2 AS float,
       toDecimal64('0.1', 2) + toDecimal64('0.2', 2) AS decimal,
       toTypeName(decimal) AS decimal_type;
```

```text
┌───────────────float─┬─decimal─┬─decimal_type───┐
│ 0.30000000000000004 │     0.3 │ Decimal(18, 2) │
└─────────────────────┴─────────┴────────────────┘
```

The result of integer arithmetic gets a wider type so that it fits:

```sql
SELECT toUInt8(200) + toUInt8(100) AS sum,
       toTypeName(sum) AS type,
       7 / 2 AS division,
       intDiv(7, 2) AS integer_division;
```

```text
┌─sum─┬─type───┬─division─┬─integer_division─┐
│ 300 │ UInt16 │      3.5 │                3 │
└─────┴────────┴──────────┴──────────────────┘
```

## Strings

`String` is a byte sequence of any length, with no limit and no encoding: `length` counts bytes, `lengthUTF8` characters. `FixedString(N)` is exactly `N` bytes, for codes of constant length. `Enum8` and `Enum16` are a list of allowed values stored as numbers.

```sql
SELECT length('héllo') AS bytes, lengthUTF8('héllo') AS characters;
```

```text
┌─bytes─┬─characters─┐
│     6 │          5 │
└───────┴────────────┘
```

## Date and time

| Type | Stores | Range |
|---|---|---|
| `Date` | a day, 2 bytes | 1970-01-01 … 2149-06-06 |
| `Date32` | a day, 4 bytes | 0000-01-01 … 9999-12-31 (narrower in older versions) |
| `DateTime` | seconds, 4 bytes | 1970 … 2106 |
| `DateTime64(p)` | fractions of a second, `p` digits | wider, 8 bytes |

The time zone is part of the type and affects how a value is shown and parsed; what is stored is an instant.

```sql
SELECT toDateTime('2026-12-08 10:35:00', 'UTC') AS utc,
       toTimeZone(utc, 'Europe/Moscow') AS moscow,
       toStartOfHour(utc) AS hour,
       toYYYYMM(utc) AS month,
       toDateTime64('2026-12-08 10:35:00.123456', 3, 'UTC') AS millis;
```

```text
┌─────────────────utc─┬──────────────moscow─┬────────────────hour─┬──month─┬──────────────────millis─┐
│ 2026-12-08 10:35:00 │ 2026-12-08 13:35:00 │ 2026-12-08 10:00:00 │ 202612 │ 2026-12-08 10:35:00.123 │
└─────────────────────┴─────────────────────┴─────────────────────┴────────┴─────────────────────────┘
```

## Default values

A column omitted in an insert gets the default of its type (`0`, an empty string), not `NULL`. An expression can be given explicitly:

```sql
CREATE TABLE items
(
    id     UInt32,
    qty    UInt16 DEFAULT 1,
    note   String,
    label  String MATERIALIZED concat('item-', toString(id)),
    double UInt32 ALIAS qty * 2
)
ENGINE = MergeTree
ORDER BY id;

INSERT INTO items (id) VALUES (7);

SELECT * FROM items;
SELECT id, label, double FROM items;
```

```text
┌─id─┬─qty─┬─note─┐
│  7 │   1 │      │
└────┴─────┴──────┘
┌─id─┬─label──┬─double─┐
│  7 │ item-7 │      2 │
└────┴────────┴────────┘
```

| Kind | Stored | Can be inserted | In `SELECT *` |
|---|---|---|---|
| `DEFAULT` | yes | yes | yes |
| `MATERIALIZED` | yes | no | no |
| `ALIAS` | no, computed on read | no | no |

## Beginner mistakes

- Storing money in `Float64`.
- Storing dates and numbers as strings.
- Taking `UInt8` for a value that will one day exceed 255.
- Expecting `NULL` in an omitted column.

## A scenario: the same data in two schemas

A million orders are stored twice: in the table `t_wide` with “lazy” types (`String`, `Nullable(Float64)`) and in `t_tight` with chosen ones (`LowCardinality(String)`, `Decimal(10, 2)`, a codec for time). The sizes come from `system.columns`.

```sql
CREATE TABLE t_wide
(
    id      UInt32,
    status  String,
    country String,
    price   Nullable(Float64),
    ts      DateTime
)
ENGINE = MergeTree ORDER BY id;

CREATE TABLE t_tight
(
    id      UInt32,
    status  LowCardinality(String),
    country LowCardinality(String),
    price   Decimal(10, 2),
    ts      DateTime CODEC(DoubleDelta, ZSTD)
)
ENGINE = MergeTree ORDER BY id;

INSERT INTO t_wide
SELECT number, ['new', 'paid', 'shipped', 'closed'][number % 4 + 1], ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], number % 1000 / 10, toDateTime('2026-12-01 00:00:00') + number
FROM numbers(1000000);

INSERT INTO t_tight SELECT id, status, country, price, ts FROM t_wide;

SELECT table, formatReadableSize(sum(data_compressed_bytes)) AS compressed, formatReadableSize(sum(data_uncompressed_bytes)) AS raw
FROM system.columns
WHERE database = 'learn02' AND table IN ('t_wide', 't_tight')
GROUP BY table
ORDER BY table;

SELECT name, type, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn02' AND table = 't_tight'
ORDER BY name;

SELECT toTypeName(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_type, toUInt8(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_number;

SELECT CAST('closed' AS Enum8('new' = 1, 'paid' = 2));
```

```text
CREATE TABLE t_wide
(
    id      UInt32,
    status  String,
    country String,
    price   Nullable(Float64),
    ts      DateTime
)
ENGINE = MergeTree ORDER BY id;

CREATE TABLE t_tight
(
    id      UInt32,
    status  LowCardinality(String),
    country LowCardinality(String),
    price   Decimal(10, 2),
    ts      DateTime CODEC(DoubleDelta, ZSTD)
)
ENGINE = MergeTree ORDER BY id;

INSERT INTO t_wide
SELECT number, ['new', 'paid', 'shipped', 'closed'][number % 4 + 1], ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], number % 1000 / 10, toDateTime('2026-12-01 00:00:00') + number
FROM numbers(1000000);

INSERT INTO t_tight SELECT id, status, country, price, ts FROM t_wide;

SELECT table, formatReadableSize(sum(data_compressed_bytes)) AS compressed, formatReadableSize(sum(data_uncompressed_bytes)) AS raw
FROM system.columns
WHERE database = 'learn02' AND table IN ('t_wide', 't_tight')
GROUP BY table
ORDER BY table;
   ┌─table───┬─compressed─┬─raw───────┐
1. │ t_tight │ 4.35 MiB   │ 17.17 MiB │
2. │ t_wide  │ 8.27 MiB   │ 38.15 MiB │
   └─────────┴────────────┴───────────┘

SELECT name, type, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn02' AND table = 't_tight'
ORDER BY name;
   ┌─name────┬─type───────────────────┬─compressed─┐
1. │ country │ LowCardinality(String) │ 5.38 KiB   │
2. │ id      │ UInt32                 │ 3.83 MiB   │
3. │ price   │ Decimal(10, 2)         │ 514.25 KiB │
4. │ status  │ LowCardinality(String) │ 4.73 KiB   │
5. │ ts      │ DateTime               │ 4.54 KiB   │
   └─────────┴────────────────────────┴────────────┘

SELECT toTypeName(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_type, toUInt8(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_number;
   ┌─enum_type────────────────────┬─enum_number─┐
1. │ Enum8('new' = 1, 'paid' = 2) │           2 │
   └──────────────────────────────┴─────────────┘

SELECT CAST('closed' AS Enum8('new' = 1, 'paid' = 2));
Code: 691. DB::Exception: Unknown element 'closed' for enum (UNKNOWN_ELEMENT_OF_ENUM)
```

### Walkthrough

- The same million rows in `t_tight` take noticeably less space: compare the `compressed` columns of the two tables: 8.27 MiB against 4.35 MiB. The gain comes not from one reason but from the sum: `LowCardinality` stores a dictionary of values and numeric references, `Decimal` instead of `Nullable(Float64)` removes a separate column of `NULL` flags, the `DoubleDelta` codec stores differences of neighbouring timestamps.
- The per-column list shows where the bytes remain: `ts` with the `DoubleDelta` codec takes 4.54 KiB because neighbouring timestamps differ by a second and the differences are constant; `status` and `country` take 4–5 KiB; the heaviest is `id` (3.83 MiB): increasing numbers without a codec hardly compress.
- `Enum8` stores the list of allowed values as numbers: `'paid'` is 2 and a value outside the list raises an error on cast, unlike `String`, which accepts anything.

## When to use what

| Data | Type | Does not suit, better |
|---|---|---|
| a counter, an identifier | `UInt32`/`UInt64` by range | `String` |
| money | `Decimal(P, S)` | `Float64`: rounding errors |
| status, country, category (tens of values) | `LowCardinality(String)` or `Enum8` | `String`: more space |
| millions of unique strings (URL, e-mail) | `String` | `LowCardinality`: the dictionary grows |
| event time | `DateTime` / `DateTime64(3)` | a string with a date |
| a field whose value may be unknown | `Nullable(T)` only when needed | `Nullable` everywhere |

Comparison with analogues: ClickHouse types are stricter and smaller than in [PostgreSQL](../../../postgresql/overview.en.md): there are `UInt8…UInt256`, columns are not `NULL` automatically and `Nullable` is a conscious choice. `Enum` resembles the PostgreSQL enumeration type but is stored as a number and checked on cast. `LowCardinality` has no direct analogue in PostgreSQL: a similar aim is reached there by normalisation (a reference table and a foreign key). The type descriptions are in the [documentation](https://clickhouse.com/docs/sql-reference/data-types).

## Try it yourself

1. What happens with `CAST('closed' AS Enum8('new' = 1, 'paid' = 2))`?
2. Why is `toUInt8(200) + toUInt8(100)` 300 and not 44?
3. When is `LowCardinality(String)` harmful?

<details>
<summary>Answers</summary>

1. An `UNKNOWN_ELEMENT_OF_ENUM` error: `Enum` stores a fixed list of values (scenario).
2. The result of arithmetic gets a wider type (`UInt16`) so that the value fits (section “Numbers”).
3. When there are very many distinct values (millions): the dictionary grows and stops saving space (model).

</details>

## Summary

- A type defines the size of a value and the compression; choose the minimal sufficient one.
- Use `Decimal` for money and not `Float64`.
- `LowCardinality` and `Enum` suit columns with few values; codecs suit series like time.
- `Nullable` adds a hidden column of flags; an omitted column gets the default value and not `NULL`.
- `DEFAULT`, `MATERIALIZED`, `ALIAS` differ in whether values are stored and whether they appear in `SELECT *`.

**Next:** how data is placed on disk and why query speed depends on `ORDER BY` is in [module 03](../03-mergetree-and-primary-key/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [MergeTree and the primary key](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: Data types](https://clickhouse.com/docs/sql-reference/data-types)
- [ClickHouse: Integers](https://clickhouse.com/docs/sql-reference/data-types/int-uint)
- [ClickHouse: Decimal](https://clickhouse.com/docs/sql-reference/data-types/decimal)
- [ClickHouse: DateTime](https://clickhouse.com/docs/sql-reference/data-types/datetime)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
