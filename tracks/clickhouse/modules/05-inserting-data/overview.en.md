---
title: "Loading data"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 05-inserting-data
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Loading data

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How data is loaded into ClickHouse decides the health of the whole cluster: batches of the right size give few parts, while careless retries give duplicates. The module covers batched and asynchronous inserts, formats, bad rows, atomicity and deduplication of retries. Some defaults are not obvious: extra JSON fields are silently dropped, and a large `INSERT` can be half written.

## Key ideas

- One batch is one part (per partition): insert in bulk.
- Asynchronous inserts collect small batches on the server side.
- One block is atomic, not a whole large `INSERT`.
- Retrying the same batch can be made safe with deduplication.
- Check the parsing settings: many errors are not errors by default.

## Minimal example

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_events (id UInt32, level String) "
               "ENGINE = MergeTree ORDER BY tuple()")

rows = [[i, "info" if i % 10 else "error"] for i in range(10_000)]
summary = client.insert("demo_events", rows, column_names=["id", "level"])
print("written:", summary.written_rows)
print("errors:", client.query("SELECT countIf(level = 'error') FROM demo_events").result_rows[0][0])
```

```text
written: 10000
errors: 1000
```

## When to use and when not

- ✅ Batches of thousands of rows sent by the application or a queue.
- ✅ Asynchronous inserts when there are many sources each sending little.
- ❌ Row-by-row inserts in a loop waiting for each response.
- ❌ `wait_for_async_insert = 0` where losing data is unacceptable.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | batches, `INSERT SELECT`, formats, files |
| [2. Advanced](advanced.en.md) | asynchronous inserts, parsing errors, atomicity, deduplication |
| [3. Expert](expert.en.md) | the insert path, settings reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 05-inserting-data level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 05-inserting-data level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [ClickHouse basics](../01-clickhouse-basics/overview.en.md), [MergeTree](../03-mergetree-and-primary-key/overview.en.md)
- Next: [06 · Materialized views and projections](../06-materialized-views-and-projections/overview.en.md)
- [Delivery semantics in Kafka](../../../kafka/modules/05-delivery-semantics/overview.en.md): retries and idempotence
- [Kafka producers](../../../kafka/modules/02-producers/overview.en.md): batching at the source
- [clickhouse-client — the ClickHouse command-line client](../../tools/clickhouse-client/overview.en.md)
- [clickhouse-connect — the Python ClickHouse client](../../libraries/clickhouse-connect/overview.en.md)
- [ClickHouse.Driver — the .NET ClickHouse client](../../libraries/clickhouse-driver-dotnet/overview.en.md)
