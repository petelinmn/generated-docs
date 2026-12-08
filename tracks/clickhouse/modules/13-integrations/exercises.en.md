---
title: "Exercises: integrations"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Exercises: integrations

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Orders and customers from PostgreSQL

**Task:** Compute the order total of every customer (names from PostgreSQL), largest first.

**Expected result:**

```text
┌─name─┬─total─┐
│ Ann  │    40 │
│ Bob  │    20 │
│ Eve  │     5 │
└──────┴───────┘
```

<details><summary>Hint</summary>

`INNER JOIN postgresql(…)`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE orders (customer_id Int32, amount UInt32) ENGINE = MergeTree ORDER BY customer_id;
INSERT INTO orders VALUES (1, 10), (2, 20), (1, 30), (3, 5);

SELECT c.name, sum(o.amount) AS total
FROM orders AS o
INNER JOIN postgresql('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn') AS c ON c.id = o.customer_id
GROUP BY c.name
ORDER BY total DESC;
```

```text
┌─name─┬─total─┐
│ Ann  │    40 │
│ Bob  │    20 │
│ Eve  │     5 │
└──────┴───────┘
```

For frequent reports take the customer from a dictionary instead of reading PostgreSQL each time.

</details>

## 2. 🟡 An export by month

**Task:** Export two months of data into two Parquet files and count the rows per file with one query.

**Expected result:**

```text
┌─_file───────┬─rows─┬──────first─┬───────last─┐
│ m10.parquet │   31 │ 2026-10-01 │ 2026-10-31 │
│ m11.parquet │   30 │ 2026-11-01 │ 2026-11-30 │
└─────────────┴──────┴────────────┴────────────┘
```

<details><summary>Hint</summary>

The `{10,11}` mask or `*`, and the `_file` column.

</details>

<details><summary>Solution</summary>

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/exercise/m10.parquet', 'learn', 'learn-secret')
SELECT toDate('2026-10-01') + number AS day FROM numbers(31)
SETTINGS s3_truncate_on_insert = 1;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/exercise/m11.parquet', 'learn', 'learn-secret')
SELECT toDate('2026-11-01') + number AS day FROM numbers(30)
SETTINGS s3_truncate_on_insert = 1;

SELECT _file, count() AS rows, min(day) AS first, max(day) AS last
FROM s3('http://learn-s3:8333/lab/exercise/m{10,11}.parquet', 'learn', 'learn-secret')
GROUP BY _file
ORDER BY _file;
```

```text
┌─_file───────┬─rows─┬──────first─┬───────last─┐
│ m10.parquet │   31 │ 2026-10-01 │ 2026-10-31 │
│ m11.parquet │   30 │ 2026-11-01 │ 2026-11-30 │
└─────────────┴──────┴────────────┴────────────┘
```

Parquet keeps types, so `day` is read back as a date without declaring a structure.

</details>

## 3. 🔴 A stream with an error table

**Task:** Build a pipeline where good events go to one table and unparseable ones to another. Send two good messages and one bad one.

**Expected result:**

```text
┌─good─┬─dead─┐
│    2 │    1 │
└──────┴──────┘
```

<details><summary>Hint</summary>

`kafka_handle_error_mode = 'stream'` and a producer table in the `RawBLOB` format.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE raw_out (line String)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092', kafka_topic_list = 'ch_exercise',
         kafka_group_name = 'ch_producer_only', kafka_format = 'RawBLOB';

INSERT INTO raw_out VALUES ('{"id": 1}');
INSERT INTO raw_out VALUES ('{"id": "x"}');
INSERT INTO raw_out VALUES ('{"id": 2}');

CREATE TABLE queue (id UInt32)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_exercise',
         kafka_group_name = 'ch_exercise_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500,
         kafka_handle_error_mode = 'stream';
CREATE TABLE good (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE dead (raw String) ENGINE = MergeTree ORDER BY raw;
CREATE MATERIALIZED VIEW good_mv TO good AS SELECT id FROM queue WHERE _error = '';
CREATE MATERIALIZED VIEW dead_mv TO dead AS SELECT _raw_message AS raw FROM queue WHERE _error != '';

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT (SELECT count() FROM good) AS good, (SELECT count() FROM dead) AS dead;
```

```text
┌─good─┬─dead─┐
│    2 │    1 │
└──────┴──────┘
```

The stored `_raw_message` lets you find the cause and send the message again.

</details>
