---
title: "Joins and dictionaries: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Joins and dictionaries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## ASOF JOIN

`ASOF` finds for each left row **one closest** right row: first by equality of keys, then by an inequality (usually time). The inequality must come last.

```sql
CREATE TABLE rates (cur LowCardinality(String), ts DateTime('UTC'), rate Decimal(8, 2))
ENGINE = MergeTree ORDER BY (cur, ts);
CREATE TABLE payments (id UInt32, cur LowCardinality(String), ts DateTime('UTC'))
ENGINE = MergeTree ORDER BY id;

INSERT INTO rates VALUES
    ('EUR', '2026-12-08 10:00:00', 1.10), ('EUR', '2026-12-08 12:00:00', 1.20);
INSERT INTO payments VALUES
    (1, 'EUR', '2026-12-08 09:00:00'), (2, 'EUR', '2026-12-08 11:00:00'),
    (3, 'EUR', '2026-12-08 13:00:00');

SELECT p.id, p.ts, r.rate
FROM payments AS p
ASOF LEFT JOIN rates AS r ON p.cur = r.cur AND p.ts >= r.ts
ORDER BY p.id;
```

```text
┌─id─┬──────────────────ts─┬─rate─┐
│  1 │ 2026-12-08 09:00:00 │    0 │
│  2 │ 2026-12-08 11:00:00 │  1.1 │
│  3 │ 2026-12-08 13:00:00 │  1.2 │
└────┴─────────────────────┴──────┘
```

Payment 1 happened before the first rate and got 0: a default value again.

## What happens to memory

In a hash join the right side is loaded into memory as a whole. The optimizer in 26.8 can swap sides itself (`query_plan_join_swap_table = auto`) and reorder tables, but do not rely on it: write the smaller table on the right and filter it. Swapping is disabled below to show the difference:

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
limits = {"max_memory_usage": 50_000_000, "join_algorithm": "hash",
          "query_plan_join_swap_table": "false"}

for left, right in [(10, 5_000_000), (5_000_000, 10)]:
    query = (f"SELECT count() FROM numbers({left}) AS a "
             f"INNER JOIN numbers({right}) AS b USING (number)")
    try:
        print(left, right, client.query(query, settings=limits).result_rows[0][0])
    except Exception as error:
        print(left, right, re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
10 5000000 MEMORY_LIMIT_EXCEEDED
5000000 10 10
```

## Join algorithms

`join_algorithm` sets what may be used. The default in 26.8 is `direct,parallel_hash,hash,ie_join`.

| Algorithm | Idea | When |
|---|---|---|
| `hash` | one hash table from the right side | a small right table |
| `parallel_hash` | several hash tables in parallel | faster but more memory |
| `grace_hash` | hashing in buckets with spill to disk | the right side does not fit in memory |
| `full_sorting_merge` | sort both sides and merge | big tables, especially already sorted by the key |
| `partial_merge` | the right side is sorted, little memory | saving memory at the cost of speed |
| `direct` | key lookup in a dictionary or `Join` table | the right side is a "key → value" structure |

```sql
SELECT count() FROM numbers(1000000) AS a
INNER JOIN numbers(500000) AS b USING (number)
SETTINGS join_algorithm = 'grace_hash';

SELECT count() FROM numbers(1000000) AS a
INNER JOIN numbers(500000) AS b USING (number)
SETTINGS join_algorithm = 'full_sorting_merge';
```

```text
┌─count()─┐
│  500000 │
└─────────┘
┌─count()─┐
│  500000 │
└─────────┘
```

The result is the same; only memory and time change. Compare them in `system.query_log` (the `memory_usage` and `query_duration_ms` columns).

## Dictionary layouts and updates

| `LAYOUT` | Key | Feature |
|---|---|---|
| `FLAT` | `UInt64`, small values | an array, the fastest |
| `HASHED` | `UInt64` | a hash table |
| `COMPLEX_KEY_HASHED` | several columns or a string | a composite key |
| `CACHE` | `UInt64` | only requested keys stay in memory |
| `RANGE_HASHED` | key + date range | values valid during a period |
| `IP_TRIE` | IP prefixes | lookup by subnet |
| `DIRECT` | any | no cache, queries the source |

The source can be a ClickHouse table, PostgreSQL, MySQL, a file, HTTP and more. Until `LIFETIME` expires the dictionary serves old data; it can be forced to reread:

```sql
CREATE TABLE cities (id UInt64, name String) ENGINE = MergeTree ORDER BY id;
INSERT INTO cities VALUES (1, 'Oslo');

CREATE DICTIONARY city_dict (id UInt64, name String DEFAULT 'unknown')
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'cities'))
LAYOUT(FLAT())
LIFETIME(0);

SELECT dictGet('city_dict', 'name', 1) AS first;
INSERT INTO cities VALUES (2, 'Rome');
SELECT dictGet('city_dict', 'name', 2) AS before_reload;
SYSTEM RELOAD DICTIONARY city_dict;
SELECT dictGet('city_dict', 'name', 2) AS after_reload;
SELECT dictHas('city_dict', 9) AS has, dictGetOrDefault('city_dict', 'name', 9, '-') AS other;
```

```text
┌─first─┐
│ Oslo  │
└───────┘
┌─before_reload─┐
│ unknown       │
└───────────────┘
┌─after_reload─┐
│ Rome         │
└──────────────┘
┌─has─┬─other─┐
│   0 │ -     │
└─────┴───────┘
```

`LIFETIME(0)` turns periodic refresh off. Load status and errors are in `system.dictionaries`.

## Denormalization

Columnar storage makes repeated values cheap: a customer name in every order row compresses to almost nothing, especially with `LowCardinality`. So attributes needed by many queries are often written straight into the fact table: by the application, by `INSERT SELECT` or by a materialized view with `dictGet`.

The price is history: a renamed customer keeps the old name in old rows. That is good when you need the value at the time of the event and bad when you need the current one: then keep the key and take the name from a dictionary.

## Best practices

- Filter and aggregate each side in a subquery before joining.
- Write the smaller table on the right.
- Use `IN` or `SEMI JOIN` for existence checks.
- Make sure the right key is unique or use `ANY`.
- Give the keys on both sides the same type.
- Keep small reference tables in dictionaries.

## Common mistakes

- Joining raw fact tables and filtering afterwards.
- Using `ANY` while expecting a particular row of several.
- A dictionary of hundreds of millions of keys without estimating memory.
- Carrying a normalized OLTP schema into ClickHouse as it is.

## Comparison with other tracks

| | `JOIN` | Dictionary | Denormalization |
|---|---|---|---|
| Freshness | at query time | up to `LIFETIME` | at insert time |
| Query cost | building a hash table | an in-memory lookup | reading a column |
| Memory | per query | permanent | none |
| Changing the reference | free | a reload | rewriting rows |

## Related materials

- Next: [expert theory](expert.en.md)
- [Materialized views](../06-materialized-views-and-projections/advanced.en.md): enrichment at insert time

## Sources

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: Minimize and optimize JOINs](https://clickhouse.com/docs/best-practices/minimize-optimize-joins)
- [ClickHouse: Dictionaries](https://clickhouse.com/docs/dictionary)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
- [ClickHouse: Denormalizing data](https://clickhouse.com/docs/data-modeling/denormalization)
