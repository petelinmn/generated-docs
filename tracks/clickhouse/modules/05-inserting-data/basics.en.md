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
updated: 2026-12-24
---

# Loading data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md), Python · **Time:** ~1 h

## What this module is about

In [module 03](../03-mergetree-and-primary-key/basics.en.md) every insert created a part that is merged later. The module explains how to insert data so that there are not too many parts. By the end of the module the reader can:

- insert data in batches from the console and from Python;
- move data inside the server with `INSERT … SELECT`;
- load data in different formats and understand the role of async insert.

## The model: an insert is writing a part

Every `INSERT` writes a separate part to disk and the smaller the batch, the more parts and the more work for merges. The analogy is delivery to a shop: one truck with a thousand boxes beats a thousand couriers with one box. So data is collected into a **batch** on the client side or **async insert** is enabled: the server itself collects small inserts into a buffer and writes them as one part. If merges lag behind, the server first slows inserts down and then answers with the error `TOO_MANY_PARTS`.

```mermaid
flowchart LR
  C1["client: small inserts"] --> B["server buffer (async insert)"]
  C2["client: one big batch"] --> P["one part"]
  B --> P
  P --> M["merges"]
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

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

## A scenario: too many tiny parts

The table gets a low parts threshold (`parts_to_throw_insert = 5`), merges are stopped and six values are inserted one row at a time. Then merges are started, a large batch is inserted and the parts are merged. At the end the position-based column matching in `INSERT … SELECT`.

```sql
CREATE TABLE small (x UInt32) ENGINE = MergeTree ORDER BY x SETTINGS parts_to_throw_insert = 5, parts_to_delay_insert = 4;

SYSTEM STOP MERGES small;

INSERT INTO small VALUES (1);

INSERT INTO small VALUES (2);

INSERT INTO small VALUES (3);

INSERT INTO small VALUES (4);

INSERT INTO small VALUES (5);

INSERT INTO small VALUES (6);

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;

SYSTEM START MERGES small;

INSERT INTO small SELECT number + 100 FROM numbers(50000);

OPTIMIZE TABLE small FINAL;

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;

CREATE TABLE sq (n UInt32, s UInt64) ENGINE = MergeTree ORDER BY n;

INSERT INTO sq (s, n) SELECT number, number * 10 FROM numbers(3);

SELECT * FROM sq ORDER BY n;

INSERT INTO sq SELECT number AS s, number * 10 AS n FROM numbers(3);

SELECT * FROM sq ORDER BY n, s;
```

```text
CREATE TABLE small (x UInt32) ENGINE = MergeTree ORDER BY x SETTINGS parts_to_throw_insert = 5, parts_to_delay_insert = 4;

SYSTEM STOP MERGES small;

INSERT INTO small VALUES (1);

INSERT INTO small VALUES (2);

INSERT INTO small VALUES (3);

INSERT INTO small VALUES (4);

INSERT INTO small VALUES (5);

INSERT INTO small VALUES (6);
Code: 252. DB::Exception: Too many parts (5 with average size of 457.00 B) in table 'learn05.small (de627399-e0af-4462-b2ed-1ffe185b8cb3)'. Merges are processing significantly slower than inserts: While executing WaitForAsyncInsert. (TOO_MANY_PARTS)

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;
   ┌─parts─┬─rows─┐
1. │     5 │    5 │
   └───────┴──────┘

SYSTEM START MERGES small;

INSERT INTO small SELECT number + 100 FROM numbers(50000);

OPTIMIZE TABLE small FINAL;

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;
   ┌─parts─┬──rows─┐
1. │     1 │ 50005 │
   └───────┴───────┘

CREATE TABLE sq (n UInt32, s UInt64) ENGINE = MergeTree ORDER BY n;

INSERT INTO sq (s, n) SELECT number, number * 10 FROM numbers(3);

SELECT * FROM sq ORDER BY n;
   ┌──n─┬─s─┐
1. │  0 │ 0 │
2. │ 10 │ 1 │
3. │ 20 │ 2 │
   └────┴───┘

INSERT INTO sq SELECT number AS s, number * 10 AS n FROM numbers(3);

SELECT * FROM sq ORDER BY n, s;
   ┌──n─┬──s─┐
1. │  0 │  0 │
2. │  0 │  0 │
3. │  1 │ 10 │
4. │  2 │ 20 │
5. │ 10 │  1 │
6. │ 20 │  2 │
   └────┴────┘
```

### Walkthrough

- Five single-row inserts gave five parts; the sixth failed with `TOO_MANY_PARTS` (“Merges are processing significantly slower than inserts”): the server protects itself when merges cannot keep up with a stream of tiny inserts. In a real table the default threshold is much higher but the principle is the same.
- The message mentions `WaitForAsyncInsert`: in this version the `async_insert` setting is 1 by default (with `wait_for_async_insert = 1` the client waits for the write). The server accumulates small inserts in a buffer and flushes them as a batch but every single-row insert from a sequential client still waits for the flush.
- After `SYSTEM START MERGES`, an insert of 50,000 rows in one statement and `OPTIMIZE … FINAL` one part remained with 50,005 rows (5 earlier plus 50,000).
- In `INSERT … SELECT` columns are matched by position: the query with aliases `AS s`, `AS n` wrote the first value into `n` and not into `s`. An explicit column list `INSERT INTO sq (s, n)` sets the order and the first insert landed in the right places.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| loading a file or a migration | one big insert, `INSERT … SELECT` | row-by-row inserts |
| a stream of events from many clients | async insert or a buffer in the application | synchronous single-row inserts |
| moving data inside a cluster | `INSERT … SELECT` | export through a client |
| exchanging files | `CSV`, `JSONEachRow`, `Parquet` | formats the client does not understand |
| an event queue | streaming ingestion from [Kafka](../../../kafka/overview.en.md) (module 13) | a hand-made insert loop |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) a single-row insert is cheap and safe inside a transaction; in ClickHouse the same habit creates many parts and slows the server. For a stream of events a queue ([Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md)) is often put in front of ClickHouse to collect batches. Search engines ([OpenSearch](../../../opensearch/overview.en.md)) accept data through bulk requests on the same principle: in batches.

## Try it yourself

1. What happens if rows are inserted one at a time with merges stopped and a low parts threshold?
2. In what order does `INSERT … SELECT` match columns?
3. Which format suits a file with one JSON object per line?

<details>
<summary>Answers</summary>

1. After the threshold is reached the server returns `TOO_MANY_PARTS` (scenario).
2. By position and not by name; the order can be set with a column list (scenario).
3. `JSONEachRow` (section “Formats”).

</details>

## Summary

- Every insert creates a part: insert in batches (from thousands of rows).
- Too frequent tiny inserts lead to `TOO_MANY_PARTS`.
- Async insert collects small inserts into a buffer on the server.
- `INSERT … SELECT` moves data without a client and matches columns by position.
- The data format (`JSONEachRow`, `CSV`, `Native`) is set after `FORMAT`.

**Next:** how to compute aggregates in advance at insert time and not recompute them in every query is in [module 06](../06-materialized-views-and-projections/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [MergeTree and parts](../03-mergetree-and-primary-key/basics.en.md)

## Sources

- [ClickHouse: Selecting an insert strategy](https://clickhouse.com/docs/best-practices/selecting-an-insert-strategy)
- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
