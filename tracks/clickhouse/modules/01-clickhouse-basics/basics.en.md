---
title: "ClickHouse basics: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# ClickHouse basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** SQL, Docker · **Time:** ~1 h

## What this module is about

The module opens the track: the domain of the running example is analytics of website visits. By the end of the module the reader can:

- explain how a columnar database differs from a row-based one and when it matters;
- start a server and run queries from the console, over HTTP and from Python;
- create a `MergeTree` table, insert data and build the first reports.

## The model: data is stored by columns

An **analytical database** (OLAP, online analytical processing) answers questions like “how many visitors were on each page over a month”: the query touches millions of rows but a few columns. A **columnar** database stores the values of each column together and not a whole row. The analogy is a card file laid out not by person but by attribute: to add up all ages the forms need not be taken out whole. Values of one column are similar to each other so they compress very well and a query reads only the columns it needs. The **engine** of a table defines how data lies on disk; the main one is `MergeTree`: data is written in immutable parts sorted by the `ORDER BY` key and merged in the background.

```mermaid
flowchart LR
  Q["report: sum(seconds) by page"] --> R["reads columns page, seconds"]
  R --> D["column files on disk, compressed"]
  Q -.- X["columns note, user_id are not read"]
```

## Preparation

A running ClickHouse 26.8 server is needed (the start command is in the [track overview](../../overview.en.md)) with the console client `clickhouse-client`. The examples run in a separate database: `CREATE DATABASE learn` and `clickhouse-client --database learn`. The blocks of one document go in order and use tables created earlier.

## Rows and columns

A transactional database stores a whole row together: handy for reading and changing one record. A columnar one stores each column separately:

| | Row storage | Columnar storage |
|---|---|---|
| Report on 2 of 100 columns | reads all 100 | reads 2 |
| Read one whole record | one access | an access per column |
| Compression | moderate | high: similar values are adjacent |
| Typical job | orders, users | events, logs, metrics |

## Running it and clients

Start the server with the command from the [track overview](../../overview.en.md). The console client inside the container:

```bash
docker exec -it clickhouse clickhouse-client
```

The same server is available over HTTP, the standard library is enough:

```python
import urllib.request

def query(sql):
    request = urllib.request.Request("http://localhost:8123/", data=sql.encode())
    return urllib.request.urlopen(request).read().decode()

print(query("SELECT 6 * 7 AS answer FORMAT JSONEachRow"), end="")
print(query("SELECT number, number * number FROM numbers(3)"), end="")
```

```text
{"answer":42}
0	0
1	1
2	4
```

HTTP returns `TabSeparated` by default; the format is chosen with `FORMAT` at the end of a query. Applications use client libraries such as `clickhouse-connect` (`pip install clickhouse-connect`):

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_cities (name String, people UInt32) "
               "ENGINE = MergeTree ORDER BY name")
client.insert("demo_cities", [["Oslo", 709000], ["Riga", 605000], ["Bern", 134000]],
              column_names=["name", "people"])
result = client.query("SELECT name, people FROM demo_cities ORDER BY people DESC")
for row in result.result_rows:
    print(*row)
```

```text
Oslo 709000
Riga 605000
Bern 134000
```

## A table and inserting

Every table has an **engine** that defines how data is stored. The main one is `MergeTree`. `ORDER BY` sets the order of rows on disk and the primary index.

```sql
CREATE TABLE visits
(
    day     Date,
    page    String,
    user_id UInt32,
    seconds UInt16
)
ENGINE = MergeTree
ORDER BY (page, day);

INSERT INTO visits VALUES
    ('2026-12-01', '/home',  1, 30),
    ('2026-12-01', '/home',  2, 10),
    ('2026-12-01', '/price', 1, 95),
    ('2026-12-02', '/home',  1, 5),
    ('2026-12-02', '/price', 3, 40);

SELECT * FROM visits ORDER BY day, page, user_id;
```

```text
┌────────day─┬─page───┬─user_id─┬─seconds─┐
│ 2026-12-01 │ /home  │       1 │      30 │
│ 2026-12-01 │ /home  │       2 │      10 │
│ 2026-12-01 │ /price │       1 │      95 │
│ 2026-12-02 │ /home  │       1 │       5 │
│ 2026-12-02 │ /price │       3 │      40 │
└────────────┴────────┴─────────┴─────────┘
```

Without `ORDER BY` in the `SELECT` the row order is not guaranteed: blocks are processed in parallel.

## First reports

Ordinary SQL plus handy functions: `count()`, `uniqExact` (the number of distinct values), the conditional `countIf` and `sumIf`.

```sql
SELECT page,
       count() AS visits,
       uniqExact(user_id) AS users,
       countIf(seconds >= 30) AS long_visits,
       sum(seconds) AS total_seconds
FROM visits
GROUP BY page
ORDER BY page;
```

```text
┌─page───┬─visits─┬─users─┬─long_visits─┬─total_seconds─┐
│ /home  │      3 │     2 │           1 │            45 │
│ /price │      2 │     2 │           2 │           135 │
└────────┴────────┴───────┴─────────────┴───────────────┘
```

## Beginner mistakes

- Inserting one row at a time from a loop without thinking about batch size.
- Writing `SELECT *` on a wide table: every column is read.
- Assuming that `ORDER BY` in the table definition sorts query results.
- Exposing a server port without a password.

## A scenario: how much data a report reads

The table `events` with a million rows and a wide text column `note`. Two queries read it differently: one sums a single column, the other hashes all columns. The query log `system.query_log` shows how many bytes each read and `system.columns` shows how each column is compressed.

```sql
CREATE TABLE events
(
    day     Date,
    page    String,
    user_id UInt32,
    seconds UInt16,
    note    String
)
ENGINE = MergeTree
ORDER BY (page, day);

INSERT INTO events
SELECT toDate('2026-12-01') + number % 30, concat('/p', toString(number % 20)), number % 5000, number % 300, repeat('x', 100)
FROM numbers(1000000);

SELECT count() AS rows, uniqExact(page) AS pages FROM events;

SELECT sum(seconds) FROM events SETTINGS log_comment = 'one_column';

SELECT sum(cityHash64(*)) > 0 AS read_all FROM events SETTINGS log_comment = 'all_columns';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn01' AND log_comment IN ('one_column', 'all_columns')
ORDER BY log_comment DESC
LIMIT 1 BY log_comment;

SELECT name, formatReadableSize(data_uncompressed_bytes) AS raw, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn01' AND table = 'events'
ORDER BY name;
```

```text
CREATE TABLE events
(
    day     Date,
    page    String,
    user_id UInt32,
    seconds UInt16,
    note    String
)
ENGINE = MergeTree
ORDER BY (page, day);

INSERT INTO events
SELECT toDate('2026-12-01') + number % 30, concat('/p', toString(number % 20)), number % 5000, number % 300, repeat('x', 100)
FROM numbers(1000000);

SELECT count() AS rows, uniqExact(page) AS pages FROM events;
   ┌────rows─┬─pages─┐
1. │ 1000000 │    20 │
   └─────────┴───────┘

SELECT sum(seconds) FROM events SETTINGS log_comment = 'one_column';
   ┌─sum(seconds)─┐
1. │    149490000 │ -- 149.49 million
   └──────────────┘

SELECT sum(cityHash64(*)) > 0 AS read_all FROM events SETTINGS log_comment = 'all_columns';
   ┌─read_all─┐
1. │        1 │
   └──────────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn01' AND log_comment IN ('one_column', 'all_columns')
ORDER BY log_comment DESC
LIMIT 1 BY log_comment;
   ┌─query───────┬─read_rows─┬─read───────┐
1. │ one_column  │   1000000 │ 1.91 MiB   │
2. │ all_columns │   1000000 │ 112.06 MiB │
   └─────────────┴───────────┴────────────┘

SELECT name, formatReadableSize(data_uncompressed_bytes) AS raw, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn01' AND table = 'events'
ORDER BY name;
   ┌─name────┬─raw────────┬─compressed─┐
1. │ day     │ 1.91 MiB   │ 9.01 KiB   │
2. │ note    │ 103.00 MiB │ 422.54 KiB │
3. │ page    │ 10.97 MiB  │ 50.71 KiB  │
4. │ seconds │ 1.91 MiB   │ 9.76 KiB   │
5. │ user_id │ 3.81 MiB   │ 96.77 KiB  │
   └─────────┴────────────┴────────────┘
```

### Walkthrough

- The table is created with the `MergeTree` engine and `ORDER BY (page, day)`; a single `INSERT … SELECT` wrote a million rows, `count()` confirms it and `uniqExact(page)` finds 20 pages.
- The query over one column read all 1,000,000 rows but only 1.91 MiB: just the column `seconds` (2 bytes per value). The query over all columns read the same rows but 112.06 MiB: the main part is the column `note`. This is the gain of columnar storage: a report pays only for the columns it needs.
- Compression: `note` takes 103 MiB uncompressed and 422 KiB on disk because the values are identical; `day` is 1.91 MiB against 9 KiB. Equal neighbouring values compress best so columns with low variety are cheap.
- `SYSTEM FLUSH LOGS` writes the log buffer to disk, otherwise the queries are not yet visible in `system.query_log`; `LIMIT 1 BY log_comment` keeps one row per query.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| reports over billions of events, logs, metrics | ClickHouse | [PostgreSQL](../../../postgresql/overview.en.md): slower on big scans |
| orders, users, point reads and changes | — | PostgreSQL: rows and transactions |
| text search, relevance | — | [OpenSearch](../../../opensearch/overview.en.md) |
| cache and fast key-value | — | [Redis](../../../redis/overview.en.md) |
| data is inserted in batches and hardly changes | ClickHouse | — |
| uniqueness by key and multi-row transactions are needed | — | PostgreSQL |

Comparison with analogues: A row database (PostgreSQL) reads a record whole and is good for point operations; a columnar one reads the needed columns and is good for aggregations. ClickHouse does not check uniqueness of the primary key, is not optimised for point changes and does not replace a transactional database. A search engine ([OpenSearch](../../../opensearch/overview.en.md)) also does aggregations but builds an inverted index over text while ClickHouse reads whole columns. Cloud warehouses (BigQuery, Snowflake) solve the same task as a service.

> ⚠️ Verify: the comparison with BigQuery and Snowflake is given by general properties and was not run in the environment.

## Try it yourself

1. What changes in the scenario if the query uses `SELECT *` instead of one column?
2. Why does the column `note` of a hundred equal characters take 422 KiB and not 103 MiB?
3. Does `ORDER BY` in `CREATE TABLE` change the order of rows in the result of a `SELECT` without `ORDER BY`?

<details>
<summary>Answers</summary>

1. The query reads all columns and the amount read grows to tens of MiB as in the all-columns query of the scenario.
2. Equal values in a row compress almost completely; 422 KiB remain on disk (scenario).
3. No: `ORDER BY` in the table sets the storage order and the primary index; the result order is guaranteed only by `ORDER BY` in the query (section “A table and inserting”).

</details>

## Summary

- A columnar database reads only the needed columns and compresses similar values well.
- ClickHouse is made for analytics over big data and not for orders and point changes.
- The main engine is `MergeTree`; `ORDER BY` in the table sets the storage order and the index.
- The server is reached from the console, over HTTP and with a client library.
- The order of result rows without `ORDER BY` in the query is not guaranteed.

**Next:** what remains is to choose data types so that the table is compact and fast: this is the topic of [module 02](../02-data-types-and-schema/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data types and schema](../02-data-types-and-schema/overview.en.md)

## Sources

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: clickhouse-client](https://clickhouse.com/docs/interfaces/cli)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
- [ClickHouse: CREATE TABLE](https://clickhouse.com/docs/sql-reference/statements/create/table)
