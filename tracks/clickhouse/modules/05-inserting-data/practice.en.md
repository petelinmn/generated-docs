---
title: "Practicum: Loading data"
lang: en
track: clickhouse
kind: module
doc: practice
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Practicum: Loading data

🌐 [Русский](practice.ru.md) · **English**

A thousand small inserts are compared with one big one, and then the server batches small inserts itself. After that come files of different formats and repeating an insert after a failure.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `ch-practice` container with no published ports. The `q` function passes SQL from the terminal to `clickhouse-client` inside the container.

```bash
docker run -d --name ch-practice --ulimit nofile=262144:262144 clickhouse/clickhouse-server:26.8 >/dev/null
until docker exec ch-practice clickhouse-client -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
q() { docker exec -i ch-practice clickhouse-client --default_format PrettyCompactMonoBlock "$@"; }
q -q "SELECT version()"
```

```text
   ┌─version()─┐
1. │ 26.8.76.5 │
   └───────────┘
```

## Part 1. Small inserts

```bash
q -q "CREATE TABLE log_small (id UInt32, msg String) ENGINE = MergeTree ORDER BY id"
q -q "CREATE TABLE log_batch AS log_small"
q -q "SYSTEM STOP MERGES"                                    # keep the parts visible
docker exec ch-practice bash -c 'for i in $(seq 1 200); do echo "INSERT INTO log_small VALUES ($i, '"'m'"');"; done | clickhouse-client'
docker exec ch-practice bash -c 'seq 1 200 | sed "s/$/\tm/" | clickhouse-client -q "INSERT INTO log_batch FORMAT TSV"'
q -q "SELECT table, count() AS parts, sum(rows) AS rows, formatReadableSize(sum(bytes_on_disk)) AS size FROM system.parts WHERE active AND table LIKE 'log_%' GROUP BY table ORDER BY table"
q -q "SYSTEM START MERGES"
```

```text
   ┌─table─────┬─parts─┬─rows─┬─size───────┐
1. │ log_batch │     1 │  200 │ 2.32 KiB   │
2. │ log_small │   200 │  200 │ 138.23 KiB │
   └───────────┴───────┴──────┴────────────┘
```

**Check:** the same 200 rows: 200 parts against one. With too many parts the server starts refusing inserts with a `Too many parts` error.

## Part 2. A buffer on the server

`async_insert` collects small inserts in memory and writes them as one part.

```bash
q -q "CREATE TABLE log_async AS log_small"
docker exec ch-practice bash -c 'for i in $(seq 1 200); do echo "INSERT INTO log_async SETTINGS async_insert=1, wait_for_async_insert=0, async_insert_busy_timeout_max_ms=1000 VALUES ($i, '"'m'"');"; done | clickhouse-client'
sleep 2
q -q "SELECT count() AS rows, (SELECT count() FROM system.parts WHERE table = 'log_async' AND level = 0) AS inserted_parts FROM log_async"
```

```text
   ┌─rows─┬─inserted_parts─┐
1. │  200 │              4 │
   └──────┴────────────────┘
```

**Check:** a few parts appeared, not 200. With `wait_for_async_insert=0` the client does not learn about a write error, so important data keeps the value 1.

## Part 3. Files

```bash
cd /tmp
printf 'id,name,price\n1,mug,12.5\n2,pen,1.2\n' > ch05.csv
printf '{"id":3,"name":"bag","price":40}\n{"id":4,"name":"cup","extra":"x"}\n' > ch05.ndjson
q -q "CREATE TABLE goods (id UInt32, name String, price Decimal(10,2) DEFAULT 9.99) ENGINE = MergeTree ORDER BY id"
q -q "INSERT INTO goods FORMAT CSVWithNames" < ch05.csv
q -q "INSERT INTO goods FORMAT JSONEachRow" < ch05.ndjson
q -q "SELECT * FROM goods ORDER BY id"
```

```text
   ┌─id─┬─name─┬─price─┐
1. │  1 │ mug  │  12.5 │
2. │  2 │ pen  │   1.2 │
3. │  3 │ bag  │    40 │
4. │  4 │ cup  │  9.99 │
   └────┴──────┴───────┘
```

**Check:** `cup` had no price in the file, so the default was used. The extra field `extra` was skipped.

## Part 4. A bad row

```bash
printf '5,ok,1\n6,broken,abc\n7,ok,2\n' > ch05bad.csv
q -q "INSERT INTO goods FORMAT CSV" < ch05bad.csv 2>&1 | grep -oE 'Code: [0-9]+|CANNOT_[A-Z_]+' | sort -u
q -q "SELECT count() AS rows FROM goods"                     # nothing from the bad file
q --input_format_allow_errors_num=1 -q "INSERT INTO goods FORMAT CSV" < ch05bad.csv
q -q "SELECT count() AS rows FROM goods"
rm ch05.csv ch05.ndjson ch05bad.csv
```

```text
Code: 117
   ┌─rows─┐
1. │    4 │
   └──────┘
   ┌─rows─┐
1. │    6 │
   └──────┘
```

**Check:** first the whole file was refused, then with one error allowed the two good rows went in.

## Part 5. A retry after a failure

The client does not know whether the insert arrived and repeats it. With a token the server recognizes the repeat.

```bash
q <<'SQL'
CREATE TABLE payments (id UInt32, amount UInt32) ENGINE = MergeTree ORDER BY id SETTINGS non_replicated_deduplication_window = 100;
INSERT INTO payments SETTINGS insert_deduplication_token = 'batch-1' VALUES (1, 100);
INSERT INTO payments SETTINGS insert_deduplication_token = 'batch-1' VALUES (1, 100);
SELECT count() AS rows, sum(amount) AS total FROM payments;
SQL
```

```text
   ┌─rows─┬─total─┐
1. │    1 │   100 │
   └──────┴───────┘
```

**Check:** two inserts but one row.

## Cleaning up

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
