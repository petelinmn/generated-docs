---
title: "Integrations: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Integrations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [materialized views](../06-materialized-views-and-projections/basics.en.md) · **Time:** ~1 h

## The stand and the data

The examples expect the lab stand: `python labs/lab.py up clickhouse 13` starts ClickHouse, PostgreSQL, Kafka and S3-compatible storage in one Docker network, which is why the queries use the names `learn-postgres`, `learn-kafka` and `learn-s3`. The keys and passwords are for learning only.

The PostgreSQL tables used by the examples (the lab creates them for you):

```bash
docker exec -i learn-postgres psql -U postgres -d learn <<'SQL'
DROP TABLE IF EXISTS ch_customers, ch_city_totals;
CREATE TABLE ch_customers (id int PRIMARY KEY, name text NOT NULL, city text);
INSERT INTO ch_customers VALUES (1, 'Ann', 'Oslo'), (2, 'Bob', 'Rome'), (3, 'Eve', NULL);
CREATE TABLE ch_city_totals (city text PRIMARY KEY, total numeric(12, 2) NOT NULL);
SQL
```

## Table functions

A **table function** stands in `FROM` instead of a table. The simplest is `file()`: it reads and writes files in the server's `user_files` directory. `DESCRIBE` shows the structure inferred from the file.

```sql
INSERT INTO FUNCTION file('ch13/orders.csv', 'CSVWithNames')
SELECT number AS id, number % 3 + 1 AS customer_id, (number + 1) * 10 AS amount
FROM numbers(6)
SETTINGS engine_file_truncate_on_insert = 1;

DESCRIBE file('ch13/orders.csv');
```

```text
┌─name────────┬─type────────────┬─default_type─┬─default_expression─┬─comment─┬─codec_expression─┬─ttl_expression─┐
│ id          │ Nullable(Int64) │              │                    │         │                  │                │
│ customer_id │ Nullable(Int64) │              │                    │         │                  │                │
│ amount      │ Nullable(Int64) │              │                    │         │                  │                │
└─────────────┴─────────────────┴──────────────┴────────────────────┴─────────┴──────────────────┴────────────────┘
```

The same shape applies to `url()`, `s3()`, `postgresql()`, `mysql()`, `remote()` and others.

## Files in S3

`s3(url, key, secret, format)` reads objects from S3-compatible storage. A write produces one object per insert; the `*` mask reads several at once, and the virtual column `_file` tells where a row came from. The `s3_truncate_on_insert` setting allows overwriting an object so that the example can be rerun.

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/basics/2026-10.parquet', 'learn', 'learn-secret')
SELECT number AS id, 'oct' AS month FROM numbers(3)
SETTINGS s3_truncate_on_insert = 1;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/basics/2026-11.parquet', 'learn', 'learn-secret')
SELECT number AS id, 'nov' AS month FROM numbers(2)
SETTINGS s3_truncate_on_insert = 1;

SELECT _file, month, count() AS rows
FROM s3('http://learn-s3:8333/lab/basics/*.parquet', 'learn', 'learn-secret')
GROUP BY _file, month
ORDER BY _file;
```

```text
┌─_file───────────┬─month─┬─rows─┐
│ 2026-10.parquet │ oct   │    3 │
│ 2026-11.parquet │ nov   │    2 │
└─────────────────┴───────┴──────┘
```

Explicit keys are required here: by default user queries may not use the server's own credentials. For a public bucket write `NOSIGN` instead of keys.

## Reading and writing PostgreSQL

`postgresql('host:port', database, table, user, password)` lets you join an external table with a local one and write the result back.

```sql
CREATE TABLE orders (id UInt32, customer_id Int32, amount Decimal(12, 2))
ENGINE = MergeTree ORDER BY id;

INSERT INTO orders VALUES (1, 1, 10), (2, 2, 20), (3, 1, 30), (4, 3, 5);

INSERT INTO FUNCTION postgresql('learn-postgres:5432', 'learn', 'ch_city_totals', 'postgres', 'learn')
SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
INNER JOIN postgresql('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn') AS c ON c.id = o.customer_id
GROUP BY city;

SELECT * FROM postgresql('learn-postgres:5432', 'learn', 'ch_city_totals', 'postgres', 'learn')
ORDER BY city;
```

```text
┌─city────┬─total─┐
│ Oslo    │    40 │
│ Rome    │    20 │
│ unknown │     5 │
└─────────┴───────┘
```

The `city` column, nullable in PostgreSQL, arrives as `Nullable(String)`.

## A first pipeline from Kafka

A pipeline consists of three objects: a **`Kafka` table** (the consumer), a **`MergeTree` table** (the storage) and a **materialized view** that moves rows from the first into the second. An `INSERT` into the `Kafka` table produces messages to the topic, which is handy for testing.

```sql
CREATE TABLE events_queue (id UInt32, kind String)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_basics',
         kafka_group_name = 'ch_basics_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500;

INSERT INTO events_queue VALUES (1, 'view'), (2, 'buy'), (3, 'view');

CREATE TABLE events (id UInt32, kind String) ENGINE = MergeTree ORDER BY id;
CREATE MATERIALIZED VIEW events_mv TO events AS SELECT id, kind FROM events_queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT kind, count() FROM events GROUP BY kind ORDER BY kind;
```

```text
┌─kind─┬─count()─┐
│ buy  │       1 │
│ view │       2 │
└──────┴─────────┘
```

Look at the data in `events`, not in `events_queue`: what has been read from the queue is not handed out again. `{uuid}` in the settings is replaced with the table identifier. It is in the group name only for repeated runs: on the stand a recreated consumer in the old group received data only after about 45 seconds. In production give the group a stable name, otherwise a recreated table starts reading the topic from the beginning. For the same reason a manual rerun also gets the old messages of the topic; the lab deletes the topics before running a file.

## Beginner mistakes

- Running `SELECT` on the `Kafka` table to "see the data".
- Forgetting the view: nobody takes the messages.
- Writing passwords into every query and view.
- Expecting a `postgresql()` query to be as fast as one on a local table.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Kafka: producer and consumer](../../../kafka/modules/02-producers/overview.en.md)

## Sources

- [ClickHouse: s3 table function](https://clickhouse.com/docs/sql-reference/table-functions/s3)
- [ClickHouse: postgresql table function](https://clickhouse.com/docs/sql-reference/table-functions/postgresql)
- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
