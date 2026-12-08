---
title: "ClickHouse basics: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# ClickHouse basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Test data

The `numbers(n)` table function yields the numbers 0 to `n − 1`. They are handy for building reproducible data of any size:

```sql
CREATE TABLE events
(
    ts      DateTime('UTC'),
    user_id UInt32,
    action  LowCardinality(String),
    ms      UInt32
)
ENGINE = MergeTree
ORDER BY (action, ts);

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number,
       number % 1000,
       ['view', 'click', 'buy'][if(number % 20 = 0, 3, if(number % 4 = 0, 2, 1))],
       number % 500
FROM numbers(1000000);

SELECT count() AS rows, min(ts) AS first, max(ts) AS last FROM events;
```

```text
┌────rows─┬───────────────first─┬────────────────last─┐
│ 1000000 │ 2026-12-01 00:00:00 │ 2026-12-12 13:46:39 │
└─────────┴─────────────────────┴─────────────────────┘
```

An hourly report is a time rounding function plus grouping:

```sql
SELECT toStartOfHour(ts) AS hour,
       countIf(action = 'buy') AS purchases,
       round(100 * purchases / count(), 2) AS buy_percent
FROM events
GROUP BY hour
ORDER BY hour
LIMIT 3;
```

```text
┌────────────────hour─┬─purchases─┬─buy_percent─┐
│ 2026-12-01 00:00:00 │       180 │           5 │
│ 2026-12-01 01:00:00 │       180 │           5 │
│ 2026-12-01 02:00:00 │       180 │           5 │
└─────────────────────┴───────────┴─────────────┘
```

The `purchases` alias is used within the same `SELECT`: ClickHouse allows that.

## Space used and data read

The system tables of the `system` database describe the server itself. `system.columns` shows the size of every column:

```sql
OPTIMIZE TABLE events FINAL;

SELECT name,
       formatReadableSize(data_uncompressed_bytes) AS raw,
       formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = currentDatabase() AND table = 'events'
ORDER BY position;
```

```text
┌─name────┬─raw────────┬─compressed─┐
│ ts      │ 3.81 MiB   │ 3.83 MiB   │
│ user_id │ 3.81 MiB   │ 165.38 KiB │
│ action  │ 978.52 KiB │ 4.70 KiB   │
│ ms      │ 3.81 MiB   │ 91.75 KiB  │
└─────────┴────────────┴────────────┘
```

The `action` column, which the table is sorted by, takes almost nothing. `OPTIMIZE … FINAL` is here only to measure a single merged part; in normal work it is not run without a reason.

## Query parameters

Values are not concatenated into the query string but passed as `{name:Type}` parameters: the server checks the type and SQL injection is impossible.

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
result = client.query(
    "SELECT number FROM numbers(100) WHERE number % {divisor:UInt8} = 0 "
    "AND number > {low:UInt32} ORDER BY number LIMIT 3",
    parameters={"divisor": 7, "low": 10})
print([row[0] for row in result.result_rows])

result = client.query("SELECT {name:String} AS value", parameters={"name": "x' OR '1'='1"})
print(result.result_rows[0][0])
```

```text
[14, 21, 28]
x' OR '1'='1
```

## Batches and asynchronous inserts

Every inserted batch in `MergeTree` becomes a separate **part** on disk, and parts are merged in the background. Thousands of tiny inserts create parts faster than the server can merge them. Hence the rule: insert in large batches.

Since version 26.3 **asynchronous inserts** are on by default (`async_insert = 1`): small inserts accumulate in a server buffer and are written as one part. With `wait_for_async_insert = 1` (the default) the client gets a response only after the write, so errors are not lost.

```sql
SELECT name, value
FROM system.settings
WHERE name IN ('async_insert', 'wait_for_async_insert', 'async_insert_max_data_size')
ORDER BY name;
```

```text
┌─name───────────────────────┬─value────┐
│ async_insert               │ 1        │
│ async_insert_max_data_size │ 10485760 │
│ wait_for_async_insert      │ 1        │
└────────────────────────────┴──────────┘
```

This softens the problem but does not replace batching: a single client inserting row by row and waiting for each response still gets a part per buffer flush.

## Queries over files without a server

The `clickhouse-local` utility runs the same SQL right over files, handy for one-off processing of CSV and logs:

```bash
printf 'city,total\nOslo,60\nRiga,40\nOslo,70\n' > orders.csv
clickhouse-local -q "SELECT city, sum(total) FROM file('orders.csv', CSVWithNames) GROUP BY city ORDER BY city"
```

## Best practices

- Read only the columns you need.
- Insert in batches of thousands of rows or more.
- Pass values as parameters.
- Give time columns an explicit time zone.
- Look at `system.parts` and `system.columns` before guessing about sizes.

## Common mistakes

- Turning `wait_for_async_insert` off and never learning that inserts fail.
- Running `OPTIMIZE … FINAL` regularly: it is an expensive rewrite of the data.
- Building SQL out of user input.
- Measuring speed on an empty or tiny table.

## Comparison with other tracks

| | ClickHouse | PostgreSQL | OpenSearch |
|---|---|---|---|
| Storage | by columns | by rows | inverted index plus columnar doc values |
| Language | SQL | SQL | Query DSL |
| Strength | aggregations over billions of rows | transactions and integrity | full-text search |

## Related materials

- Next: [expert theory](expert.en.md)
- [MergeTree and the primary key](../03-mergetree-and-primary-key/overview.en.md)

## Sources

- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: Release 26.3](https://clickhouse.com/blog/clickhouse-release-26-03)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
- [ClickHouse: SELECT](https://clickhouse.com/docs/sql-reference/statements/select)
