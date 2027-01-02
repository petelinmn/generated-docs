---
title: "Practicum: Partitions, TTL and storage"
lang: en
track: clickhouse
kind: module
doc: practice
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Practicum: Partitions, TTL and storage

🌐 [Русский](practice.ru.md) · **English**

A log is split by month. An old month is detached, attached back and dropped, and then a TTL rule does the same. At the end it shows what too fine a split costs.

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

## Part 1. Partitions

```bash
q <<'SQL'
CREATE TABLE logs (ts DateTime('UTC'), level LowCardinality(String), msg String)
ENGINE = MergeTree PARTITION BY toYYYYMM(ts) ORDER BY (level, ts);
INSERT INTO logs SELECT toDateTime('2026-10-01 00:00:00', 'UTC') + number * 8, ['info','warn','error'][1 + number % 3], toString(number) FROM numbers(900000);
SELECT partition, count() AS parts, sum(rows) AS rows, formatReadableSize(sum(bytes_on_disk)) AS size
FROM system.parts WHERE table = 'logs' AND active GROUP BY partition ORDER BY partition;
SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE ts >= '2026-11-10' AND ts < '2026-11-11');
SQL
```

```text
   ┌─partition─┬─parts─┬───rows─┬─size─────┐
1. │ 202610    │     1 │ 334800 │ 2.64 MiB │
2. │ 202611    │     1 │ 324000 │ 2.54 MiB │
3. │ 202612    │     1 │ 241200 │ 1.89 MiB │
   └───────────┴───────┴────────┴──────────┘
   ┌─parts─┬──rows─┐
1. │     1 │ 49152 │
   └───────┴───────┘
```

**Check:** a query for one day opened parts of one month only.

## Part 2. Detach and attach

```bash
q <<'SQL'
ALTER TABLE logs DETACH PARTITION 202610;
SELECT min(ts) AS first_row, count() AS rows FROM logs;
SELECT partition_id, count() AS parts FROM system.detached_parts WHERE table = 'logs' GROUP BY partition_id;
ALTER TABLE logs ATTACH PARTITION 202610;
SELECT min(ts) AS first_row, count() AS rows FROM logs;
ALTER TABLE logs DROP PARTITION 202610;
SELECT min(ts) AS first_row, count() AS rows FROM logs;
SQL
```

```text
   ┌───────────first_row─┬───rows─┐
1. │ 2026-11-01 00:00:00 │ 565200 │
   └─────────────────────┴────────┘
   ┌─partition_id─┬─parts─┐
1. │ 202610       │     1 │
   └──────────────┴───────┘
   ┌───────────first_row─┬───rows─┐
1. │ 2026-10-01 00:00:00 │ 900000 │
   └─────────────────────┴────────┘
   ┌───────────first_row─┬───rows─┐
1. │ 2026-11-01 00:00:00 │ 565200 │
   └─────────────────────┴────────┘
```

**Check:** detached data stays on disk and comes back with one command; dropped data does not.

## Part 3. Retention

```bash
q <<'SQL'
CREATE TABLE sessions (started DateTime('UTC'), user_id UInt32, ip String TTL started + INTERVAL 7 DAY)
ENGINE = MergeTree ORDER BY started TTL started + INTERVAL 30 DAY;
INSERT INTO sessions VALUES (now() - INTERVAL 60 DAY, 1, '10.0.0.1'), (now() - INTERVAL 10 DAY, 2, '10.0.0.2'), (now(), 3, '10.0.0.3');
OPTIMIZE TABLE sessions FINAL;
SELECT user_id, ip FROM sessions ORDER BY user_id;
SQL
```

```text
   ┌─user_id─┬─ip───────┐
1. │       2 │          │
2. │       3 │ 10.0.0.3 │
   └─────────┴──────────┘
```

**Check:** the row older than 30 days is gone, and the ten-day-old one has an empty address: the column has its own, shorter term.

TTL is applied during merges, not by the clock, so an expired row may live longer.

## Part 4. Too fine a split

```bash
q -q "CREATE TABLE by_minute (ts DateTime('UTC'), v UInt32) ENGINE = MergeTree PARTITION BY toStartOfMinute(ts) ORDER BY ts"
q -q "INSERT INTO by_minute SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number * 60, number FROM numbers(200)" 2>&1 | grep -oE 'Code: [0-9]+|Too many partitions for single INSERT block \(more than 100\)' | sort -u
q <<'SQL'
INSERT INTO by_minute SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number * 60, number FROM numbers(200) SETTINGS max_partitions_per_insert_block = 0;
SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE table = 'by_minute' AND active;
SQL
```

```text
Code: 252
Too many partitions for single INSERT block (more than 100)
   ┌─parts─┬─rows─┐
1. │   200 │  200 │
   └───────┴──────┘
```

**Check:** 200 rows became 200 parts. Parts of different partitions never merge, so the split is usually by month.

## Part 5. Disk space

```bash
q <<'SQL'
SELECT name, path, type FROM system.disks;
SELECT table, formatReadableSize(sum(bytes_on_disk)) AS size, count() AS parts FROM system.parts WHERE active AND database = 'default' GROUP BY table ORDER BY sum(bytes_on_disk) DESC;
SQL
```

```text
   ┌─name────┬─path─────────────────┬─type──┐
1. │ default │ /var/lib/clickhouse/ │ Local │
   └─────────┴──────────────────────┴───────┘
   ┌─table─────┬─size───────┬─parts─┐
1. │ logs      │ 4.43 MiB   │     2 │
2. │ by_minute │ 141.17 KiB │   200 │
3. │ sessions  │ 1.14 KiB   │     1 │
   └───────────┴────────────┴───────┘
```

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
