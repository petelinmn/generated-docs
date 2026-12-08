---
title: "Data types and schema: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Data types and schema: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Every column of a part is stored in compressed blocks. Numeric types are dense fixed-width arrays, so vector instructions process them. `String` is bytes plus offsets, `Array` elements plus offsets in separate files, `Nullable` values plus a separate mask, `LowCardinality` a dictionary plus numbers.

`JSON` stores frequent paths as dynamic subcolumns (up to 1024 by default) and the rest together in a shared structure that is more expensive to read.

## Reference

### Type families

| Family | Types |
|---|---|
| Integers | `Int8`–`Int256`, `UInt8`–`UInt256`, `Bool` |
| Fractional | `Float32`, `Float64`, `BFloat16`, `Decimal(P, S)` |
| Strings | `String`, `FixedString(N)`, `Enum8`, `Enum16`, `UUID`, `IPv4`, `IPv6` |
| Time | `Date`, `Date32`, `DateTime`, `DateTime64`, `Time`, `Time64` |
| Composite | `Array`, `Tuple`, `Map`, `Nested`, `JSON`, `Variant`, `Dynamic` |
| Modifiers | `Nullable`, `LowCardinality` |
| Aggregate states | `AggregateFunction`, `SimpleAggregateFunction` |

### Conversions

| Function | On bad input |
|---|---|
| `toUInt8(x)` | error on an unparsable string; an out-of-range number wraps |
| `toUInt8OrNull(x)` | `NULL` (for strings) |
| `toUInt8OrZero(x)` | `0` (for strings) |
| `accurateCast(x, 'UInt8')` | error, including out of range |
| `accurateCastOrNull(x, 'UInt8')` | `NULL` |

### Codecs

| Codec | Good for |
|---|---|
| `LZ4` (default), `LZ4HC` | general use, fast reads |
| `ZSTD(level)` | stronger compression, more CPU |
| `Delta` | monotonic series |
| `DoubleDelta` | regular time series |
| `Gorilla`, `FPC` | slowly changing floating point values |
| `T64` | integers with a small actual range |

## Gotchas

### A numeric conversion does not check the range

```sql
SELECT toUInt8(300) AS wrapped,
       toUInt8OrZero('abc') AS or_zero,
       toUInt8OrNull('abc') AS or_null,
       accurateCastOrNull(300, 'UInt8') AS checked;
```

```text
┌─wrapped─┬─or_zero─┬─or_null─┬─checked─┐
│      44 │       0 │    ᴺᵁᴸᴸ │    ᴺᵁᴸᴸ │
└─────────┴─────────┴─────────┴─────────┘
```

When an out-of-range value must be visible, use `accurateCast` or `accurateCastOrNull`.

### Dates are clamped to the bounds

```sql
SELECT toDate('1960-05-01') AS date,
       toDate32('1960-05-01') AS date32,
       toDate('2200-01-01') AS far,
       toDateTime('2200-01-01 00:00:00', 'UTC') AS far_time;
```

```text
┌───────date─┬─────date32─┬────────far─┬────────────far_time─┐
│ 1970-01-01 │ 1960-05-01 │ 2149-06-06 │ 2106-02-07 06:28:15 │
└────────────┴────────────┴────────────┴─────────────────────┘
```

Instead of an error you get the boundary value of the type. A birth date in `Date` is a classic way to get a crowd born on 1 January 1970.

### FixedString is padded with zeros

```sql
WITH toFixedString('ab', 4) AS value
SELECT length(value) AS length,
       hex(value) AS bytes,
       value = 'ab' AS equals,
       length(toString(value)) AS as_string;
```

```text
┌─length─┬─bytes────┬─equals─┬─as_string─┐
│      4 │ 61620000 │      1 │         2 │
└────────┴──────────┴────────┴───────────┘
```

The length is always `N` bytes, although comparison with a string ignores the trailing zeros. Use `String` for variable-length strings.

### Enum rejects an unknown value

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_enum (s Enum8('new' = 1, 'done' = 2)) "
               "ENGINE = MergeTree ORDER BY s")
try:
    client.command("INSERT INTO demo_enum VALUES ('lost')")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
UNKNOWN_ELEMENT_OF_ENUM
```

A new value needs `ALTER TABLE … MODIFY COLUMN`. If the set of values changes often, `LowCardinality(String)` is more convenient.

### Nullable cannot go into the key

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
try:
    client.command("CREATE OR REPLACE TABLE demo_key (x Nullable(Int32)) "
                   "ENGINE = MergeTree ORDER BY x")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
ILLEGAL_COLUMN
```

It can be allowed with the `allow_nullable_key` setting, but removing `Nullable` is usually the right fix.

### A Float sum depends on order

```sql
SELECT (1e16 + 1) - 1e16 AS float,
       toDecimal128('10000000000000000', 2) + 1 - toDecimal128('10000000000000000', 2) AS decimal;
```

```text
┌─float─┬─decimal─┐
│     0 │       1 │
└───────┴─────────┘
```

Parallel aggregation adds parts in varying order, so `Float` sums may differ slightly between runs. For money and reconciliation use `Decimal` or integer cents.

## Trade-offs and alternatives

- A narrow type saves space, but overflow happens silently.
- `ZSTD` reduces volume at the cost of CPU, especially on insert.
- `JSON` gives flexibility, but typed columns are faster and keep garbage out.
- `Enum` validates values, `LowCardinality` needs no schema changes.

## Interview questions

**1. How does `LowCardinality` differ from `Enum`?**

<details><summary>Answer</summary>

`Enum` fixes the value set in the schema and rejects others; `LowCardinality` builds a dictionary from the data and accepts anything.

</details>

**2. Why not make every column `Nullable`?**

<details><summary>Answer</summary>

The extra mask takes space and slows computation, such a column does not fit the key, and the meaning of `NULL` is often not needed.

</details>

**3. What is stored in a `DateTime` with a time zone?**

<details><summary>Answer</summary>

An instant in seconds; the zone affects parsing and display.

</details>

**4. What happens when 1960 is inserted into `Date`?**

<details><summary>Answer</summary>

The value is clamped to the lower bound 1970-01-01; `Date32` is needed.

</details>

**5. When does `DoubleDelta` help?**

<details><summary>Answer</summary>

When differences of adjacent values are nearly constant: regular timestamps, counters.

</details>

**6. How does `MATERIALIZED` differ from `ALIAS`?**

<details><summary>Answer</summary>

`MATERIALIZED` is computed on insert and stored, `ALIAS` on read and takes no space.

</details>

**7. How does `JSON` differ from a string holding JSON?**

<details><summary>Answer</summary>

Paths are stored as separate subcolumns: only what is needed is read. A string would have to be parsed whole in every query.

</details>

**8. Why is the type of a sum of two `UInt8` values `UInt16`?**

<details><summary>Answer</summary>

Arithmetic results are widened to hold the sum of two maximum values.

</details>

**9. What does a missing `Map` key return?**

<details><summary>Answer</summary>

The default of the value type, for example an empty string.

</details>

**10. How do you know whether a codec helped?**

<details><summary>Answer</summary>

Load real data and compare `data_compressed_bytes` in `system.columns`, as well as query and insert times.

</details>

## Cheat sheet

| Data | Type |
|---|---|
| Identifier | `UInt64`, `UUID` |
| Money | `Decimal(P, 2)` |
| Status, country, log level | `LowCardinality(String)` |
| Event time | `DateTime('UTC')` or `DateTime64(3, 'UTC')`, with `CODEC(DoubleDelta, ZSTD)` for regular series |
| Labels | `Array(LowCardinality(String))` |
| Arbitrary attributes | `JSON` or `Map` |

## Related materials

- [Data representation](../../../computer-architecture/modules/01-data-representation/expert.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: Data types](https://clickhouse.com/docs/sql-reference/data-types)
- [ClickHouse: Integers](https://clickhouse.com/docs/sql-reference/data-types/int-uint)
- [ClickHouse: DateTime](https://clickhouse.com/docs/sql-reference/data-types/datetime)
- [ClickHouse: JSON](https://clickhouse.com/docs/sql-reference/data-types/newjson)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
