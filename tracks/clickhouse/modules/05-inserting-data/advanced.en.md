---
title: "Loading data: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Loading data: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Asynchronous inserts

With `async_insert = 1` (the default since 26.3) the server buffers small inserts and writes them as one part when the buffer reaches `async_insert_max_data_size` (10 MiB), collects `async_insert_max_query_number` queries (450) or the adaptive timeout expires (50 to 200 ms).

| Client setting | The response arrives | Errors |
|---|---|---|
| `wait_for_async_insert = 1` | after the part is written | returned to the client |
| `wait_for_async_insert = 0` | as soon as the data is buffered | the client never learns of them |

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_wait (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple()")

client.command("INSERT INTO demo_wait VALUES ('abc')",
               settings={"wait_for_async_insert": 0})
print("the insert returned without an error")
client.command("SYSTEM FLUSH ASYNC INSERT QUEUE")
print("rows:", client.query("SELECT count() FROM demo_wait").result_rows[0][0])
```

```text
the insert returned without an error
rows: 0
```

Errors of asynchronous inserts are recorded in `system.asynchronous_insert_log`.

## Bad and extra data

The parsing defaults are lenient: unknown JSON fields are skipped, and `null` in a non-`Nullable` column is replaced with the default.

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_lenient (id UInt32, name String, qty UInt8 DEFAULT 7) "
               "ENGINE = MergeTree ORDER BY tuple()")

data = '{"id": 1, "nmae": "typo", "qty": null}\n'
client.raw_insert("demo_lenient", insert_block=data, fmt="JSONEachRow")
print(client.query("SELECT id, name = '', qty FROM demo_lenient").result_rows[0])

try:
    client.raw_insert("demo_lenient", insert_block=data, fmt="JSONEachRow",
                      settings={"input_format_skip_unknown_fields": 0})
except Exception as error:
    print("rejected:", "Unknown field" in str(error))
```

```text
(1, 1, 7)
rejected: True
```

The opposite task is to skip a few broken rows of a large file. There are tolerances for that, `input_format_allow_errors_num` and `input_format_allow_errors_ratio` (0 by default):

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_errors (id UInt32, name String) "
               "ENGINE = MergeTree ORDER BY tuple()")

data = "id,name\n1,a\nbad,b\n3,c\n"
client.raw_insert("demo_errors", insert_block=data, fmt="CSVWithNames",
                  settings={"input_format_allow_errors_num": 1})
print(client.query("SELECT groupArray(id) FROM (SELECT id FROM demo_errors ORDER BY id)").result_rows[0][0])
```

```text
[1, 3]
```

## What is atomic

The server writes data in blocks, and only a block (of one partition) is atomic. If a large `INSERT SELECT` fails midway, the blocks already written stay:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_partial (x UInt64) "
               "ENGINE = MergeTree ORDER BY tuple()")

settings = {"max_threads": 1, "max_block_size": 100_000, "max_insert_block_size": 100_000,
            "min_insert_block_size_rows": 100_000, "min_insert_block_size_bytes": 0}
try:
    client.command("INSERT INTO demo_partial "
                   "SELECT number + throwIf(number = 900000) FROM numbers(1000000)",
                   settings=settings)
except Exception:
    print("the insert failed")
print("rows left:", client.query("SELECT count() FROM demo_partial").result_rows[0][0])
```

```text
the insert failed
rows left: 800000
```

So large moves are done in portions that can be redone whole: by partition or range, through a staging table and `ALTER TABLE … ATTACH PARTITION FROM`.

## Deduplication of retries

The client got no response and resent the batch: was the first one written? The server can remember hashes of recent blocks and drop a repeat. For `Replicated` tables this is on (a window of 10,000 blocks), for a plain `MergeTree` off until `non_replicated_deduplication_window` is set.

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_plain (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple()")
client.command("CREATE OR REPLACE TABLE demo_dedup (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple() SETTINGS non_replicated_deduplication_window = 100")

for name in ["demo_plain", "demo_dedup"]:
    client.insert(name, [[1], [2]], column_names=["x"])
    client.insert(name, [[1], [2]], column_names=["x"])  # a retry of the same batch
    print(name, client.query(f"SELECT count() FROM {name}").result_rows[0][0])
```

```text
demo_plain 4
demo_dedup 2
```

Deduplication compares a whole block: a different row order or batching makes it new data. It is more reliable to pass your own batch identifier, `insert_deduplication_token`:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_token (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple() SETTINGS non_replicated_deduplication_window = 100")

token = {"insert_deduplication_token": "orders-2026-12-08-001"}
client.insert("demo_token", [[1], [2]], column_names=["x"], settings=token)
client.insert("demo_token", [[3]], column_names=["x"], settings=token)
print(client.query("SELECT groupArray(x) FROM (SELECT x FROM demo_token ORDER BY x)").result_rows[0][0])
```

```text
[1, 2]
```

The second batch with the same token is dropped although its data differs: the sender is responsible for token uniqueness.

## Best practices

- Batch at the source, with asynchronous inserts as a safety net.
- Retry exactly the same batch with the same token.
- Turn on strict parsing where a misspelled field is unacceptable.
- Move history in portions that can be repeated.
- Monitor the number of active parts and the asynchronous insert log.

## Common mistakes

- Considering a failed `INSERT` fully rolled back.
- Retrying a batch after reshuffling rows or adding new ones.
- Using `now()` inside batch data: a retry produces a different block.
- Leaving a parsing error tolerance on and not noticing lost rows.

## Comparison with other tracks

| | ClickHouse | PostgreSQL | Kafka |
|---|---|---|---|
| Unit of atomicity | an insert block | a transaction | a batch in a partition, a transaction |
| Retry protection | block hash or token | unique key, `ON CONFLICT` | idempotent producer |
| Small writes | asynchronous inserts | normal | `linger.ms`, batches |

## Related materials

- Next: [expert theory](expert.en.md)
- [Delivery semantics in Kafka](../../../kafka/modules/05-delivery-semantics/advanced.en.md)

## Sources

- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: Deduplicating inserts on retries](https://clickhouse.com/docs/guides/developer/deduplicating-inserts-on-retries)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
