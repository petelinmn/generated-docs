---
title: "Integrations: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Integrations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What is sent to PostgreSQL

ClickHouse reads PostgreSQL with `COPY (SELECT …) TO STDOUT` and puts only part of the query into it. The comparisons `=`, `!=`, `>`, `>=`, `<`, `<=` and `IN` run in PostgreSQL; the rest, as well as joins, aggregation and sorting, runs in ClickHouse. Checked against the PostgreSQL log: for `WHERE id > 1 AND name LIKE 'A%'` the server received:

```text
COPY (SELECT "id", "name" FROM "ch_customers" WHERE "id" > 1) TO STDOUT
```

The `LIKE` filter was applied in ClickHouse. `ORDER BY id LIMIT 1` is not sent either: PostgreSQL returns the whole table. `LIMIT` is pushed down only with `external_storage_push_down_limit`. Since 26.7 a query can be passed instead of a table name, and it then runs in PostgreSQL as written.

```sql
SELECT * FROM postgresql('learn-postgres:5432', 'learn',
    query('SELECT name FROM ch_customers WHERE name LIKE ''A%'' ORDER BY id LIMIT 1'),
    'postgres', 'learn');
```

```text
┌─name─┐
│ Ann  │
└──────┘
```

## Named collections

A **named collection** stores connection parameters on the server. Queries keep only the name, and `NOT OVERRIDABLE` forbids replacing a value. Creating collections requires the `named_collection_control` privilege.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP NAMED COLLECTION IF EXISTS demo_pg")
client.command("CREATE NAMED COLLECTION demo_pg AS host = 'learn-postgres', port = 5432, "
               "database = 'learn', user = 'postgres', password = 'learn' NOT OVERRIDABLE")

print(client.command("SELECT count() FROM postgresql(demo_pg, table = 'ch_customers')"))
try:
    client.query("SELECT count() FROM postgresql(demo_pg, table = 'ch_customers', password = 'x')")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
client.command("DROP NAMED COLLECTION demo_pg")
```

```text
3
BAD_ARGUMENTS
```

A table with the `PostgreSQL` engine copies the collection values when it is created: changing the collection later does not affect it.

## Permanent links and dictionaries

The `PostgreSQL` engine gives a table that stores nothing: every read goes to the source. When a lookup is needed by every query, a [dictionary](../07-joins-and-dictionaries/basics.en.md) pays off: it keeps a copy in memory and refreshes it on the `LIFETIME` schedule.

```sql
CREATE TABLE customers_link (id Int32, name String, city Nullable(String))
ENGINE = PostgreSQL('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn');

CREATE DICTIONARY customers (id UInt64, name String, city Nullable(String))
PRIMARY KEY id
SOURCE(POSTGRESQL(host 'learn-postgres' port 5432 db 'learn' table 'ch_customers'
                  user 'postgres' password 'learn'))
LIFETIME(MIN 60 MAX 120)
LAYOUT(HASHED());

SELECT name FROM customers_link WHERE id = 2;
SELECT dictGet('customers', 'city', 1);
```

```text
┌─name─┐
│ Bob  │
└──────┘
┌─dictGet('cus⋯ 'city', 1)─┐
│ Oslo                     │
└──────────────────────────┘
```

## Parse errors in Kafka

By default a message that cannot be parsed stops the pipeline: the consumer reads it again and again. With `kafka_handle_error_mode = 'stream'` such messages arrive with the `_error` and `_raw_message` columns filled, and a second view stores them in a separate table.

```sql
-- a producer-only table sends any text to the same topic
CREATE TABLE raw_out (line String)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092', kafka_topic_list = 'ch_errors',
         kafka_group_name = 'ch_producer_only', kafka_format = 'RawBLOB';

INSERT INTO raw_out VALUES ('{"id": 1}');
INSERT INTO raw_out VALUES ('oops');
INSERT INTO raw_out VALUES ('{"id": 2}');

CREATE TABLE queue (id UInt32)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_errors',
         kafka_group_name = 'ch_errors_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500,
         kafka_handle_error_mode = 'stream';

CREATE TABLE good (id UInt32, offset UInt64) ENGINE = MergeTree ORDER BY id;
CREATE TABLE dead (raw String) ENGINE = MergeTree ORDER BY raw;
CREATE MATERIALIZED VIEW good_mv TO good AS
    SELECT id, _offset AS offset FROM queue WHERE _error = '';
CREATE MATERIALIZED VIEW dead_mv TO dead AS
    SELECT _raw_message AS raw FROM queue WHERE _error != '';

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT id, offset FROM good ORDER BY id;
SELECT raw FROM dead;
```

```text
┌─id─┬─offset─┐
│  1 │      0 │
│  2 │      2 │
└────┴────────┘
┌─raw──┐
│ oops │
└──────┘
```

Other options: `kafka_skip_broken_messages = N` skips up to N bad messages per block, and the `dead_letter_queue` mode puts them into `system.dead_letter_queue`. The virtual columns `_topic`, `_partition`, `_offset`, `_key`, `_timestamp` let you keep where a row came from.

## Stopping and tuning consumption

To change the target table or to stop loading, detach the views (`DETACH TABLE name`) and then attach them again (`ATTACH TABLE name`): reading continues from the committed offset. **All** views of the queue must be detached (see the gotchas).

| Setting | Default | Purpose |
|---|---|---|
| `kafka_num_consumers` | 1 | parallelism; at most the number of partitions |
| `kafka_max_block_size` | `max_insert_block_size` | the block, hence part, size |
| `kafka_flush_interval_ms` | 7500 | how long a block is accumulated |
| `kafka_commit_every_batch` | 0 | commit after every polled batch |
| `kafka_thread_per_consumer` | 0 | a thread of its own per consumer |

Consumer state is in `system.kafka_consumers`: assigned partitions, messages read, recent exceptions.

## A stream of files: S3Queue

`S3Queue` watches a prefix and hands new files to a view, remembering the processed ones in Keeper (so Keeper is required; the stand has it). The mode is mandatory: `unordered` remembers every file, `ordered` only the greatest name.

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/queue/a.csv', 'learn', 'learn-secret', 'CSV')
SELECT number FROM numbers(3) SETTINGS s3_truncate_on_insert = 1;

CREATE TABLE files_queue (n UInt64)
ENGINE = S3Queue('http://learn-s3:8333/lab/queue/*.csv', 'learn', 'learn-secret', 'CSV')
SETTINGS mode = 'unordered', polling_max_timeout_ms = 1000, polling_backoff_ms = 0;

CREATE TABLE loaded (n UInt64, file String) ENGINE = MergeTree ORDER BY (file, n);
CREATE MATERIALIZED VIEW files_mv TO loaded AS SELECT n, _file AS file FROM files_queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/queue/b.csv', 'learn', 'learn-secret', 'CSV')
SELECT number FROM numbers(2) SETTINGS s3_truncate_on_insert = 1;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT file, count() FROM loaded GROUP BY file ORDER BY file;
```

```text
┌─file──┬─count()─┐
│ a.csv │       3 │
│ b.csv │       2 │
└───────┴─────────┘
```

The `after_processing` setting (`keep` by default, `delete`, `move`, `tag`) decides what happens to a processed file.

## Best practices

- Secrets in named collections; minimal rights for the source user.
- Keep `_topic`, `_partition`, `_offset` or `_file` with the data: duplicates and gaps are found by them.
- Always provide a path for messages that cannot be parsed.
- To survive power loss, enable `fsync_after_insert` and `fsync_part_directory` on the target table.
- Monitor the consumer group lag.

## Common mistakes

- Setting `kafka_num_consumers` above the partition count.
- Expecting exactly-once delivery and not removing duplicates.
- Putting complex transformations into the view over the queue: its error stops the stream.
- Reading a large PostgreSQL table in full on every query.

## Comparison with other tracks

| | Table function | Link engine | Dictionary | Pipeline (Kafka, S3Queue) |
|---|---|---|---|---|
| Where the data is | in the source | in the source | a copy in memory | a copy in `MergeTree` |
| Freshness | as of the query | as of the query | per `LIFETIME` | seconds |
| Load on the source | every query | every query | periodic | once per record |
| Suits | one-off tasks | rare reads | lookups | constant loading |

## Related materials

- Next: [expert theory](expert.en.md)
- [Kafka: delivery semantics](../../../kafka/modules/05-delivery-semantics/overview.en.md)

## Sources

- [ClickHouse: PostgreSQL table engine](https://clickhouse.com/docs/engines/table-engines/integrations/postgresql)
- [ClickHouse: postgresql table function](https://clickhouse.com/docs/sql-reference/table-functions/postgresql)
- [ClickHouse: Named collections](https://clickhouse.com/docs/operations/named-collections)
- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
- [ClickHouse: S3Queue table engine](https://clickhouse.com/docs/engines/table-engines/integrations/s3queue)
