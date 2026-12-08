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
updated: 2026-12-08
---

# ClickHouse basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** SQL, Docker · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data types and schema](../02-data-types-and-schema/overview.en.md)

## Sources

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: clickhouse-client](https://clickhouse.com/docs/interfaces/cli)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
- [ClickHouse: CREATE TABLE](https://clickhouse.com/docs/sql-reference/statements/create/table)
