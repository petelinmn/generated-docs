---
title: "Loading data: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Loading data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md), Python · **Time:** ~1 h

## Batches

Every inserted batch becomes a part on disk. Compare three batches with one while merges are stopped:

```sql
CREATE TABLE a (x UInt32) ENGINE = MergeTree ORDER BY x;
CREATE TABLE b (x UInt32) ENGINE = MergeTree ORDER BY x;
SYSTEM STOP MERGES a;
SYSTEM STOP MERGES b;

INSERT INTO a VALUES (1);
INSERT INTO a VALUES (2);
INSERT INTO a VALUES (3);
INSERT INTO b VALUES (1), (2), (3);

SELECT table, count() AS parts, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND active
GROUP BY table
ORDER BY table;
```

```text
┌─table─┬─parts─┬─rows─┐
│ a     │     3 │    3 │
│ b     │     1 │    3 │
└───────┴───────┴──────┘
```

The documentation advises batches of at least a thousand rows, better 10,000–100,000.

## From an application

A client sends a batch in a binary format in one request:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_batch (id UInt32, name String) "
               "ENGINE = MergeTree ORDER BY tuple()")

batch, parts = [], 0
for i in range(25_000):
    batch.append([i, f"item-{i}"])
    if len(batch) == 10_000:
        client.insert("demo_batch", batch, column_names=["id", "name"])
        batch, parts = [], parts + 1
if batch:  # do not forget the tail
    client.insert("demo_batch", batch, column_names=["id", "name"])
    parts += 1

print("requests:", parts)
print("rows:", client.query("SELECT count() FROM demo_batch").result_rows[0][0])
```

```text
requests: 3
rows: 25000
```

## INSERT SELECT

Data already in ClickHouse, or reachable through a table function, is moved without the client:

```sql
CREATE TABLE squares (n UInt32, square UInt64) ENGINE = MergeTree ORDER BY n;
INSERT INTO squares SELECT number, number * number FROM numbers(5);
SELECT * FROM squares ORDER BY n;
```

```text
┌─n─┬─square─┐
│ 0 │      0 │
│ 1 │      1 │
│ 2 │      4 │
│ 3 │      9 │
│ 4 │     16 │
└───┴────────┘
```

Columns are matched **by position**, not by name.

## Formats

After `FORMAT` the query is followed by data in that format. The common ones:

| Format | Used for |
|---|---|
| `Native` | the most efficient, used by clients |
| `RowBinary` | binary, row by row |
| `JSONEachRow` | one JSON object per line |
| `CSVWithNames`, `TSV` | file exchange |
| `Parquet` | data lake files |

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_json (id UInt32, name String) "
               "ENGINE = MergeTree ORDER BY tuple()")

data = '{"id": 1, "name": "mug"}\n{"id": 2, "name": "pen"}\n'
client.raw_insert("demo_json", insert_block=data, fmt="JSONEachRow")
print(client.raw_query("SELECT * FROM demo_json ORDER BY id FORMAT CSVWithNames").decode(), end="")
```

```text
"id","name"
1,"mug"
2,"pen"
```

From the console a file is fed to the client:

```bash
docker exec -i clickhouse clickhouse-client -q "INSERT INTO t FORMAT CSVWithNames" < data.csv
```

## Beginner mistakes

- Forgetting to send the incomplete last batch.
- Mixing up the column order in `INSERT SELECT`.
- Building `INSERT … VALUES` by string concatenation.
- Believing row-by-row inserts "work anyway": parts pile up.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [MergeTree and parts](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: Selecting an insert strategy](https://clickhouse.com/docs/best-practices/selecting-an-insert-strategy)
- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
