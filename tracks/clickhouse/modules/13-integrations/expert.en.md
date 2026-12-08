---
title: "Integrations: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Integrations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A `Kafka` table runs background tasks as long as at least one view is attached to it. They accumulate a block up to `kafka_max_block_size` rows or `kafka_flush_interval_ms`, push it into all views and only then commit the offset. So a failure between the insert and the commit gives a **repeat**, not a loss. A caveat: a part counts as written before it is guaranteed to be on disk (`fsync_after_insert = 0`), and a power cut at that moment can cost rows.

Table functions and link engines have no ClickHouse statistics or indexes: the planner cannot skip granules, and parallelism is limited by what the source gives (for S3, files and ranges inside them).

## Reference

### Sources

| What | Table function | Table or database engine |
|---|---|---|
| Local files, HTTP | `file`, `url` | `File`, `URL` |
| Object storage | `s3`, `s3Cluster`, `azureBlobStorage`, `hdfs` | `S3`, `S3Queue`, `AzureQueue` |
| Lake table formats | `iceberg`, `deltaLake` | — |
| Relational databases | `postgresql`, `mysql`, `sqlite`, `odbc`, `jdbc` | `PostgreSQL`, `MySQL` |
| NoSQL | `mongodb`, `redis` | `MongoDB`, `Redis` |
| Queues | — | `Kafka`, `RabbitMQ`, `NATS` |
| Another ClickHouse | `remote` | `Distributed` |

The `PostgreSQL` **database** engine exposes all tables of the source at once:

```sql
DROP DATABASE IF EXISTS demo_pgdb;
CREATE DATABASE demo_pgdb ENGINE = PostgreSQL('learn-postgres:5432', 'learn', 'postgres', 'learn');
SHOW TABLES FROM demo_pgdb LIKE 'ch\_%';
SELECT count() FROM demo_pgdb.ch_customers;
DROP DATABASE demo_pgdb;
```

```text
┌─name───────────┐
│ ch_city_totals │
│ ch_customers   │
└────────────────┘
┌─count()─┐
│       3 │
└─────────┘
```

### PostgreSQL connection settings

| Setting | Default |
|---|---|
| `postgresql_connection_pool_size` | 16 |
| `postgresql_connection_pool_wait_timeout` | 5000 ms |
| `postgresql_connection_pool_retries` | 2 |
| `postgresql_connection_attempt_timeout` | 2 s |

PostgreSQL 12 or newer is required. `PREWHERE` is not supported. Source replicas are listed with `|` in the address.

### S3 and S3Queue

| What | Value |
|---|---|
| Path masks | `*`, `**`, `?`, `{a,b}`, `{1..9}` |
| Virtual columns | `_path`, `_file`, `_size`, `_time`; `S3Queue` adds `_etag`, `_tags` |
| Writing an object again | an error; `s3_truncate_on_insert` or `s3_create_new_file_on_insert` |
| Queue modes | `unordered`, `ordered`, `exclusive` |
| `loading_retries` | 10 |
| `tracked_files_limit` (`unordered`) | 1000 |

Beyond `tracked_files_limit` old records are forgotten: raise the limit if files are not removed from the prefix.

### Changes from PostgreSQL (CDC)

The `MaterializedPostgreSQL` database engine takes an initial snapshot and then reads logical replication (`wal_level = logical`). It is **experimental** (enabled by `allow_experimental_database_materialized_postgresql`) and does not replicate schema changes. ClickHouse Cloud does not have it: ClickPipes serves this purpose there.

## Gotchas

### One of two views detached

```sql
CREATE TABLE queue (id UInt32)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_detach',
         kafka_group_name = 'ch_detach_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500;

CREATE TABLE a (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE b (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO queue VALUES (1);
CREATE MATERIALIZED VIEW a_mv TO a AS SELECT id FROM queue;
CREATE MATERIALIZED VIEW b_mv TO b AS SELECT id FROM queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

DETACH TABLE a_mv;
-- a block that is already being collected may still reach the view
SELECT sleep(3) FORMAT Null;
INSERT INTO queue VALUES (2);

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

ATTACH TABLE a_mv;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT (SELECT arraySort(groupArray(id)) FROM a) AS a_ids,
       (SELECT arraySort(groupArray(id)) FROM b) AS b_ids;
```

```text
┌─a_ids─┬─b_ids─┐
│ [1]   │ [1,2] │
└───────┴───────┘
```

While `b_mv` stayed attached, consumption went on, the offset was committed, and message 2 is lost for `a`. Without the pause after `DETACH`, a block that is already being collected may still reach the detached view, so the outcome depends on timing.

### Reading the queue directly is forbidden

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP TABLE IF EXISTS demo_queue")
client.command("CREATE TABLE demo_queue (id UInt32) ENGINE = Kafka SETTINGS "
               "kafka_broker_list = 'learn-kafka:19092', kafka_topic_list = 'ch_direct', "
               "kafka_group_name = 'ch_direct', kafka_format = 'JSONEachRow'")
try:
    client.query("SELECT * FROM demo_queue")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
client.command("DROP TABLE demo_queue")
```

```text
QUERY_NOT_ALLOWED
```

The `stream_like_engine_allow_direct_select` setting allows it, but messages read this way are normally gone from the queue.

### ordered skips a late file

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/ordered/002.csv', 'learn', 'learn-secret', 'CSV')
SELECT 2 SETTINGS s3_truncate_on_insert = 1;

CREATE TABLE files_queue (n UInt64)
ENGINE = S3Queue('http://learn-s3:8333/lab/ordered/*.csv', 'learn', 'learn-secret', 'CSV')
SETTINGS mode = 'ordered', processing_threads_num = 1,
         polling_max_timeout_ms = 1000, polling_backoff_ms = 0;
CREATE TABLE loaded (n UInt64) ENGINE = MergeTree ORDER BY n;
CREATE MATERIALIZED VIEW files_mv TO loaded AS SELECT n FROM files_queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/ordered/001.csv', 'learn', 'learn-secret', 'CSV')
SELECT 1 SETTINGS s3_truncate_on_insert = 1;
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/ordered/003.csv', 'learn', 'learn-secret', 'CSV')
SELECT 3 SETTINGS s3_truncate_on_insert = 1;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT n FROM loaded ORDER BY n;
```

```text
┌─n─┐
│ 2 │
│ 3 │
└───┘
```

The file `001.csv` appeared after `002.csv` had been processed and will never be loaded (the example expects an empty prefix; the lab clears the storage before a run). With several threads the greatest name is tracked separately for parts of the queue, so such a file may get through or may be lost. Use `ordered` only when names strictly grow (for example start with a timestamp).

### An S3 object is not overwritten

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
insert = ("INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/once/data.csv', "
          "'learn', 'learn-secret', 'CSV') SELECT 1")
client.command(insert + " SETTINGS s3_truncate_on_insert = 1")
try:
    client.command(insert)
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
BAD_ARGUMENTS
```

A repeated export must choose explicitly: overwrite (`s3_truncate_on_insert`) or write a new file (`s3_create_new_file_on_insert`).

## Trade-offs and alternatives

- The `Kafka` engine is simple and needs no separate service but uses server resources and is harder to observe; external loaders (Kafka Connect, your own consumer, ClickPipes in Cloud) scale on their own.
- Reading the source is always fresh and loads it; a copy is fast and may lag.
- `ordered` saves Keeper, `unordered` does not lose late files.
- The experimental CDC is convenient, but for production a scheduled export or an external replication tool is safer.

## Interview questions

**1. How does a table function differ from a table engine?**

<details><summary>Answer</summary>

A function is used in one query, an engine creates a permanent object; both read the source in place.

</details>

**2. Why does the Kafka engine need a materialized view?**

<details><summary>Answer</summary>

The engine only consumes; the view moves the blocks into a storage table.

</details>

**3. What are the delivery semantics of the Kafka engine?**

<details><summary>Answer</summary>

Commit after writing: repeats are possible; on power loss without fsync a loss is possible too.

</details>

**4. How do you handle duplicates?**

<details><summary>Answer</summary>

`ReplacingMergeTree` keyed by the message key or offset, repeat-tolerant aggregates or deduplication on read.

</details>

**5. What do you do with unparseable messages?**

<details><summary>Answer</summary>

`kafka_handle_error_mode = 'stream'` and a separate view into an error table.

</details>

**6. What runs on the PostgreSQL side?**

<details><summary>Answer</summary>

Simple comparisons and `IN`; joins, aggregation and sorting run in ClickHouse.

</details>

**7. A dictionary or the PostgreSQL engine for a lookup table?**

<details><summary>Answer</summary>

A dictionary when read often and some lag is acceptable; the engine when rare and freshness matters.

</details>

**8. Why does S3Queue need Keeper?**

<details><summary>Answer</summary>

It stores which files have been processed so that several servers do not take the same one.

</details>

**9. How do you change the target schema of a pipeline?**

<details><summary>Answer</summary>

Detach all views, change the table and the view, attach again.

</details>

**10. How do you store connection secrets?**

<details><summary>Answer</summary>

Named collections (in configuration or encrypted storage) with limited overriding and rights.

</details>

## Cheat sheet

| I want | How |
|---|---|
| To read a file in S3 | `s3(url, key, secret)` |
| The structure of a source | `DESCRIBE s3(…)` |
| A table from PostgreSQL | `postgresql(host, db, table, user, password)` |
| A stream from Kafka | a `Kafka` table + MV + `MergeTree` |
| Parse errors | `kafka_handle_error_mode = 'stream'` |
| To stop loading | `DETACH TABLE` all views |
| A stream of files | `S3Queue` + MV |
| To hide a password | a named collection |

## Related materials

- [Transactional outbox](../../../postgresql/recipes/outbox/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
- [ClickHouse: PostgreSQL table engine](https://clickhouse.com/docs/engines/table-engines/integrations/postgresql)
- [ClickHouse: s3 table function](https://clickhouse.com/docs/sql-reference/table-functions/s3)
- [ClickHouse: S3Queue table engine](https://clickhouse.com/docs/engines/table-engines/integrations/s3queue)
- [ClickHouse: Named collections](https://clickhouse.com/docs/operations/named-collections)
- [ClickHouse: MaterializedPostgreSQL](https://clickhouse.com/docs/engines/database-engines/materialized-postgresql)
