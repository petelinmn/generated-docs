---
title: "Practicum: Query performance"
lang: en
track: clickhouse
kind: module
doc: practice
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Practicum: Query performance

🌐 [Русский](practice.ru.md) · **English**

A slow query is found in the server log and then sped up step by step. After each step the rows and bytes read are compared, not the time: they do not depend on the machine.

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

```bash
q <<'SQL'
CREATE TABLE logs (ts DateTime('UTC'), service LowCardinality(String), status UInt16, request_id UInt64, body String)
ENGINE = MergeTree ORDER BY (service, ts);
INSERT INTO logs SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number, ['api','web','job','db'][number % 4 + 1],
       if(number BETWEEN 1500000 AND 1500100, 500, 200), cityHash64(number), repeat('b', 50) FROM numbers(3000000);
OPTIMIZE TABLE logs FINAL;
SQL
last() { q -q "SYSTEM FLUSH LOGS"; q -q "SELECT log_comment, read_rows, formatReadableSize(read_bytes) AS read, formatReadableSize(memory_usage) AS memory FROM system.query_log WHERE type = 'QueryFinish' AND log_comment IN ($1) ORDER BY read_bytes DESC"; }
```

The `last` function shows how much the marked queries read: the `log_comment` mark is set in the query itself.

## Part 1. Fewer columns

```bash
q <<'SQL'
SELECT * FROM logs WHERE service = 'api' FORMAT Null SETTINGS log_comment = 'star';
SELECT ts, status FROM logs WHERE service = 'api' FORMAT Null SETTINGS log_comment = 'two columns';
SQL
last "'star', 'two columns'"
```

```text
   ┌─log_comment─┬─read_rows─┬─read──────┬─memory────┐
1. │ star        │    753664 │ 48.88 MiB │ 14.65 MiB │
2. │ two columns │    753664 │ 5.03 MiB  │ 4.36 MiB  │
   └─────────────┴───────────┴───────────┴───────────┘
```

## Part 2. The primary key

```bash
q <<'SQL'
SELECT count() FROM logs WHERE ts BETWEEN '2026-12-20 00:00:00' AND '2026-12-20 01:00:00' AND status = 200 SETTINGS log_comment = 'time only';
SELECT count() FROM logs WHERE service = 'api' AND ts BETWEEN '2026-12-20 00:00:00' AND '2026-12-20 01:00:00' AND status = 200 SETTINGS log_comment = 'service and time';
SQL
last "'time only', 'service and time'"
q -q "EXPLAIN indexes = 1 SELECT count() FROM logs WHERE service = 'api' AND ts BETWEEN '2026-12-20 00:00:00' AND '2026-12-20 01:00:00'" --format TSVRaw | grep -E 'Condition|Granules: [0-9]+/'
```

```text
   ┌─count()─┐
1. │    3601 │
   └─────────┘
   ┌─count()─┐
1. │     901 │
   └─────────┘
   ┌─log_comment──────┬─read_rows─┬─read───────┬─memory─────┐
1. │ time only        │     57344 │ 336.00 KiB │ 529.11 KiB │
2. │ service and time │      8192 │ 49.66 KiB  │ 634.76 KiB │
   └──────────────────┴───────────┴────────────┴────────────┘
          Condition: and(and((ts in (-Inf, 1797728400]), (ts in [1797724800, +Inf))), (service in ['api', 'api']))
          Granules: 1/367
```

**Check:** the plan shows the condition on both key columns and the share of granules selected.

## Part 3. A skipping index

Errors with status 500 are few and adjacent. A `minmax` index remembers the extreme values of a block and skips blocks without errors.

```bash
q <<'SQL'
SELECT count() FROM logs WHERE status = 500 SETTINGS log_comment = 'without index';
ALTER TABLE logs ADD INDEX status_idx status TYPE minmax GRANULARITY 1;
ALTER TABLE logs MATERIALIZE INDEX status_idx SETTINGS mutations_sync = 2;
SELECT count() FROM logs WHERE status = 500 SETTINGS log_comment = 'with index';
SQL
last "'without index', 'with index'"
```

```text
   ┌─count()─┐
1. │     101 │
   └─────────┘
   ┌─count()─┐
1. │     101 │
   └─────────┘
   ┌─log_comment───┬─read_rows─┬─read──────┬─memory─────┐
1. │ without index │   3000000 │ 5.72 MiB  │ 473.76 KiB │
2. │ with index    │     32768 │ 64.00 KiB │ 402.25 KiB │
   └───────────────┴───────────┴───────────┴────────────┘
```

**Check:** the answer is the same, with tens of times fewer rows read.

## Part 4. An index that did not help

```bash
q <<'SQL'
ALTER TABLE logs ADD INDEX request_minmax request_id TYPE minmax GRANULARITY 1;
ALTER TABLE logs MATERIALIZE INDEX request_minmax SETTINGS mutations_sync = 2;
SELECT count() FROM logs WHERE request_id = cityHash64(777) SETTINGS log_comment = 'minmax';
ALTER TABLE logs DROP INDEX request_minmax SETTINGS mutations_sync = 2;
ALTER TABLE logs ADD INDEX request_bloom request_id TYPE bloom_filter(0.01) GRANULARITY 1;
ALTER TABLE logs MATERIALIZE INDEX request_bloom SETTINGS mutations_sync = 2;
SELECT count() FROM logs WHERE request_id = cityHash64(777) SETTINGS log_comment = 'bloom filter';
SQL
last "'minmax', 'bloom filter'"
```

```text
   ┌─count()─┐
1. │       1 │
   └─────────┘
   ┌─count()─┐
1. │       1 │
   └─────────┘
   ┌─log_comment──┬─read_rows─┬─read───────┬─memory─────┐
1. │ minmax       │   3000000 │ 22.89 MiB  │ 642.90 KiB │
2. │ bloom filter │     24576 │ 192.00 KiB │ 534.24 KiB │
   └──────────────┴───────────┴────────────┴────────────┘
```

**Check:** for random values `minmax` is useless: every block has both small and large numbers. A Bloom filter answers the question "can this value be in the block".

## Part 5. Who loads the server

```bash
q <<'SQL'
SELECT count() AS runs, formatReadableSize(sum(read_bytes)) AS read, formatReadableSize(max(memory_usage)) AS peak, substring(any(query), 1, 60) AS example
FROM system.query_log WHERE type = 'QueryFinish' AND query_kind = 'Select' AND has(databases, 'default')
GROUP BY normalized_query_hash ORDER BY sum(read_bytes) DESC LIMIT 3;
SQL
```

```text
   ┌─runs─┬─read──────┬─peak───────┬─example──────────────────────────────────────────────────────┐
1. │    1 │ 48.88 MiB │ 14.65 MiB  │ SELECT * FROM logs WHERE service = 'api' FORMAT Null SETTING │
2. │    2 │ 23.08 MiB │ 642.90 KiB │ SELECT count() FROM logs WHERE request_id = cityHash64(777)  │
3. │    2 │ 5.78 MiB  │ 473.76 KiB │ SELECT count() FROM logs WHERE status = 500 SETTINGS log_com │
   └──────┴───────────┴────────────┴──────────────────────────────────────────────────────────────┘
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
