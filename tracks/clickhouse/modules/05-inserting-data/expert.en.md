---
title: "Loading data: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Loading data: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The insert path: parse data into blocks → apply default expressions → split by partition → sort by the key → compress and write a temporary part → atomically rename it to active → pass the block to dependent materialized views. Small blocks are squashed before writing up to `min_insert_block_size_rows` or `min_insert_block_size_bytes`.

A block hash is computed from its content after parsing. Hashes live in a window of recent blocks: in Keeper for replicated tables, on the table disk for plain ones. A retry after the hash left the window is written again.

## Reference

### Insert settings and their defaults

| Setting | Value | Meaning |
|---|---|---|
| `async_insert` | 1 | server-side buffering |
| `wait_for_async_insert` | 1 | wait for the write |
| `async_insert_max_data_size` | 10,485,760 | flush threshold by size |
| `async_insert_max_query_number` | 450 | threshold by query count |
| `async_insert_busy_timeout_min_ms` / `max_ms` | 50 / 200 | adaptive timeout |
| `max_insert_block_size` | 1,048,449 | rows per parsed block |
| `min_insert_block_size_rows` | 1,048,449 | squashing of small blocks |
| `deduplicate_insert` | `enable` | insert deduplication |
| `input_format_skip_unknown_fields` | 1 | skip extra fields |
| `input_format_null_as_default` | 1 | `null` → default |
| `input_format_allow_errors_num` | 0 | tolerated broken rows |
| `date_time_input_format` | `best_effort` | parse varied time notations |

### Where data can come from

| Source | How |
|---|---|
| A file on the server | `file('path', format)` |
| URL | `url('http://…', format)` |
| Object storage | `s3(…)`, `azureBlobStorage(…)` |
| Another DBMS | `postgresql(…)`, `mysql(…)` |
| Another ClickHouse | `remote(…)` |
| Kafka | the `Kafka` engine plus a materialized view, connectors |

## Gotchas

### insert_deduplicate = 0 no longer turns it off

Many guides turn deduplication off this way. In 26.8 the `deduplicate_insert` setting is in charge and overrides the old one:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
for settings in [{"insert_deduplicate": 0}, {"deduplicate_insert": "disable"}]:
    client.command("CREATE OR REPLACE TABLE demo_off (x UInt8) ENGINE = MergeTree "
                   "ORDER BY x SETTINGS non_replicated_deduplication_window = 100")
    client.insert("demo_off", [[1]], column_names=["x"], settings=settings)
    client.insert("demo_off", [[1]], column_names=["x"], settings=settings)
    print(settings, client.query("SELECT count() FROM demo_off").result_rows[0][0])
```

```text
{'insert_deduplicate': 0} 1
{'deduplicate_insert': 'disable'} 2
```

The old setting counts only when `deduplicate_insert = 'backward_compatible_choice'`. It matters when identical batches are genuinely different events: unless disabled, they vanish.

### INSERT SELECT columns go by position

```sql
CREATE TABLE people (first String, last String) ENGINE = MergeTree ORDER BY last;
INSERT INTO people SELECT 'Smith' AS last, 'Ann' AS first;
SELECT first, last FROM people;
```

```text
┌─first─┬─last─┐
│ Smith │ Ann  │
└───────┴──────┘
```

Aliases play no part in the matching. List the columns: `INSERT INTO people (last, first) SELECT …`.

### A repeat after another insert is still dropped

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_window (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple() SETTINGS non_replicated_deduplication_window = 100")

for value in [1, 2, 1]:
    client.insert("demo_window", [[value]], column_names=["x"])
print(client.query("SELECT count() FROM demo_window").result_rows[0][0])
```

```text
2
```

The comparison covers all blocks in the window, not just the previous one. A stream of identical events needs distinguishing fields (time, identifier).

## Trade-offs and alternatives

- Large batches are more efficient but take longer to fill: data appears later.
- Asynchronous inserts move batching to the server at the cost of memory and response latency.
- A deduplication window protects against retries but can drop genuinely identical data.
- Strict parsing catches mistakes earlier, lenient parsing does not stop the stream for one row.

## Interview questions

**1. How large should batches be?**

<details><summary>Answer</summary>

At least a thousand rows, usually 10,000–100,000 or more.

</details>

**2. When is the asynchronous insert buffer flushed?**

<details><summary>Answer</summary>

By size (10 MiB), query count (450) or the adaptive 50–200 ms timeout.

</details>

**3. What is dangerous about `wait_for_async_insert = 0`?**

<details><summary>Answer</summary>

The client gets success before the write and never learns of errors; the buffer is lost if the server crashes.

</details>

**4. Is `INSERT` atomic?**

<details><summary>Answer</summary>

A block within a partition is atomic. A multi-block insert can be partially written.

</details>

**5. How does insert deduplication work?**

<details><summary>Answer</summary>

The server keeps hashes (or tokens) of recent blocks and drops a matching one. It is on for `Replicated` tables and needs a window for a plain `MergeTree`.

</details>

**6. What is `insert_deduplication_token` for?**

<details><summary>Answer</summary>

To define the identity of a batch yourself, independent of its exact content and splitting.

</details>

**7. What happens to an unknown field in `JSONEachRow`?**

<details><summary>Answer</summary>

By default it is skipped without an error.

</details>

**8. How do you load a file with a few broken rows?**

<details><summary>Answer</summary>

Set `input_format_allow_errors_num` or `_ratio` and check how many rows were skipped.

</details>

**9. How do you make a history move repeatable?**

<details><summary>Answer</summary>

Load a portion into an empty staging table, verify it and attach the partition; on error empty it and retry.

</details>

**10. What happens to parts when a batch spans many partitions?**

<details><summary>Answer</summary>

A part is created per partition; above 100 partitions in a block the insert is rejected.

</details>

## Cheat sheet

| I want | How |
|---|---|
| Retry protection | `non_replicated_deduplication_window` + `insert_deduplication_token` |
| Turn deduplication off | `deduplicate_insert = 'disable'` |
| Strict JSON | `input_format_skip_unknown_fields = 0` |
| Tolerate broken rows | `input_format_allow_errors_num = N` |
| Flush the buffer | `SYSTEM FLUSH ASYNC INSERT QUEUE` |
| Asynchronous insert errors | `system.asynchronous_insert_log` |

## Related materials

- [Materialized views](../06-materialized-views-and-projections/overview.en.md): where a block goes next
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: Deduplicating inserts on retries](https://clickhouse.com/docs/guides/developer/deduplicating-inserts-on-retries)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: file table function](https://clickhouse.com/docs/sql-reference/table-functions/file)
