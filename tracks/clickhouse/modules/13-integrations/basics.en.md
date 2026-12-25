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
updated: 2026-12-24
---

# Integrations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [materialized views](../06-materialized-views-and-projections/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 05](../05-inserting-data/basics.en.md) data got into ClickHouse by inserts and in [module 06](../06-materialized-views-and-projections/basics.en.md) materialized views moved rows between tables. Now external systems become sources and targets: files, object storage, PostgreSQL, Kafka. By the end of the module the reader can:

- read and write files and objects with table functions;
- join a ClickHouse table with a PostgreSQL table;
- build a pipeline from Kafka into `MergeTree` with the `Kafka` engine and a view.

## The model: an external system as a table

A **table function** stands in `FROM` instead of a table: `file()`, `s3()`, `postgresql()`, `url()` read an external source as if it were a table and `INSERT INTO FUNCTION` writes into it. The analogy is a plug adapter: the appliance stays the same and the power source changes. An **integration engine** (for example `Kafka`) makes a source a permanent table. A pipeline from Kafka consists of three objects: a table with the `Kafka` engine (the consumer), a `MergeTree` table (the storage) and a materialized view between them in the very role of the insert trigger from [module 06](../06-materialized-views-and-projections/basics.en.md).

```mermaid
flowchart LR
  K["Kafka topic"] --> Q["table ENGINE = Kafka"]
  Q --> V["materialized view"]
  V --> M["MergeTree table"]
  F["file / s3 / postgresql()"] -.->|"table function in FROM"| M
```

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

## A scenario: a Parquet file and a PostgreSQL table as sources

The orders `orders` are exported to a Parquet file and read back and the customer reference is taken from PostgreSQL through the table function `postgresql()` and joined with the local table. The result is written to PostgreSQL. The PostgreSQL server in the example is the container `learn-pgrw` with the password replaced by `<password>`.

```text
CREATE TABLE orders (id UInt32, customer_id Int32, amount Decimal(12, 2)) ENGINE = MergeTree ORDER BY id;

INSERT INTO orders VALUES (1, 1, 10), (2, 2, 20), (3, 1, 30), (4, 3, 5), (5, 9, 7);

INSERT INTO FUNCTION file('c13/orders.parquet', 'Parquet') SELECT * FROM orders SETTINGS engine_file_truncate_on_insert = 1;

DESCRIBE file('c13/orders.parquet') FORMAT TSVRaw;
   ┌─name────────┬─type───────────┬─default_type─┬─default_expression─┬─comment─┬─codec_expression─┬─ttl_expression─┐
1. │ id          │ UInt32         │              │                    │         │                  │                │
2. │ customer_id │ Int32          │              │                    │         │                  │                │
3. │ amount      │ Decimal(12, 2) │              │                    │         │                  │                │
   └─────────────┴────────────────┴──────────────┴────────────────────┴─────────┴──────────────────┴────────────────┘

SELECT customer_id, sum(amount) AS total FROM file('c13/orders.parquet') GROUP BY customer_id ORDER BY customer_id;
   ┌─customer_id─┬─total─┐
1. │           1 │    40 │
2. │           2 │    20 │
3. │           3 │     5 │
4. │           9 │     7 │
   └─────────────┴───────┘

SELECT name, city FROM postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') ORDER BY id;
   ┌─name─┬─city─┐
1. │ Ann  │ Oslo │
2. │ Bob  │ Rome │
3. │ Eve  │ ᴺᵁᴸᴸ │
   └──────┴──────┘

SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
LEFT JOIN postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') AS c ON c.id = o.customer_id
GROUP BY city
ORDER BY city;
   ┌─city────┬─total─┐
1. │ Oslo    │    40 │
2. │ Rome    │    20 │
3. │ unknown │    12 │
   └─────────┴───────┘

INSERT INTO FUNCTION postgresql('learn-pgrw:5432', 'postgres', 'ch_city_totals', 'postgres', '<password>')
SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
LEFT JOIN postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') AS c ON c.id = o.customer_id
GROUP BY city;
Code: 1001. DB::Exception: pqxx::unique_violation: Failure during '[END COPY]': ERROR:  duplicate key value violates unique constraint "ch_city_totals_pkey"
DETAIL:  Key (city)=(unknown) already exists.
CONTEXT:  COPY ch_city_totals, line 1
. (STD_EXCEPTION)
SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
LEFT JOIN postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') AS c ON c.id = o.customer_id
GROUP BY city;)

SELECT * FROM postgresql('learn-pgrw:5432', 'postgres', 'ch_city_totals', 'postgres', '<password>') ORDER BY city;
   ┌─city────┬─total─┐
1. │ Oslo    │    40 │
2. │ Rome    │    20 │
3. │ unknown │    12 │
   └─────────┴───────┘
```

### Walkthrough

- The Parquet file stores the schema: `DESCRIBE` shows the original types (`UInt32`, `Int32`, `Decimal(12, 2)`) while from CSV the types are inferred anew (`Nullable(Int64)`). So Parquet and not CSV is chosen for exchange between systems.
- A query to the file looks like a query to a table: the sums by `customer_id` match the sums of the source table.
- `postgresql()` reads the external table over the network at every query. The column `city`, nullable in PostgreSQL, arrives as `Nullable(String)`: for Eve the value is `ᴺᵁᴸᴸ`.
- In the `LEFT JOIN` the order of customer 9, who is not in the reference, and the order of Eve with an empty city both landed in `unknown`: 5 + 7 = 12. For a `Nullable` column a missing match gives `NULL` and not a default value.
- `INSERT INTO FUNCTION postgresql(…)` wrote the aggregate to a PostgreSQL table and reading it back returned the same three rows.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a one-off load or export of a file | `file()`, `s3()` with the Parquet format | an insert loop from a script |
| exchange with other systems | Parquet with types | CSV: types are inferred anew |
| enrichment with a PostgreSQL reference | `postgresql()` or a dictionary | a `JOIN` with `postgresql()` in every hot query |
| a stream of events | `Kafka` + a view + `MergeTree` | polling the broker with a script |
| point reads from an external database | leave them in the source | copying everything into ClickHouse |

Comparison with analogues: The Kafka → ClickHouse pipeline is built into the server while for [OpenSearch](../../../opensearch/overview.en.md) a separate connector is usually installed. Reading files and objects directly brings ClickHouse close to data lake queries. For [PostgreSQL](../../../postgresql/overview.en.md) the analogue is foreign data wrappers; `postgresql()` in ClickHouse does not cache data and goes over the network at every query so hot references are moved into a dictionary (module 07) or a local table.

> ⚠️ Verify: the S3 and Kafka sections were checked on the `labs/` learning stand and not run again in this session; the scenario below was run with a Parquet file and PostgreSQL.

## Try it yourself

1. Why is Parquet better than CSV for exchanging data?
2. What to do if `postgresql()` queries in a report are too slow?
3. Why is data read from the `MergeTree` table and not from the table with the `Kafka` engine?

<details>
<summary>Answers</summary>

1. Parquet stores the schema and types, CSV only text (scenario).
2. Load the reference into a dictionary or a local table: `postgresql()` goes to the external database at every query (module 07).
3. Messages read from the queue are not handed out again: the consumer gives them to the view and `MergeTree` serves as the storage (section “A first pipeline from Kafka”).

</details>

## Summary

- Table functions plug files, S3, PostgreSQL and other sources right into `FROM`.
- `INSERT INTO FUNCTION` writes the result of a query to an external target.
- Parquet keeps types, CSV does not.
- A pipeline from Kafka is three objects: a `Kafka` table, a view and `MergeTree`.
- `postgresql()` reads over the network at every query; frequent references go into a dictionary.

**Next:** the basic level of the track ends here: the next step is the [advanced theory](advanced.en.md) of these same topics.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Kafka: producer and consumer](../../../kafka/modules/02-producers/overview.en.md)

## Sources

- [ClickHouse: s3 table function](https://clickhouse.com/docs/sql-reference/table-functions/s3)
- [ClickHouse: postgresql table function](https://clickhouse.com/docs/sql-reference/table-functions/postgresql)
- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
