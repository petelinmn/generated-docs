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
updated: 2026-12-08
---

# Data types and schema: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [MergeTree and the primary key](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: Data types](https://clickhouse.com/docs/sql-reference/data-types)
- [ClickHouse: Integers](https://clickhouse.com/docs/sql-reference/data-types/int-uint)
- [ClickHouse: Decimal](https://clickhouse.com/docs/sql-reference/data-types/decimal)
- [ClickHouse: DateTime](https://clickhouse.com/docs/sql-reference/data-types/datetime)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
