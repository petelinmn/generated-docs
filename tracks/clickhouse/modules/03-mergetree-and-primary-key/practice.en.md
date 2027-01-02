---
title: "Practicum: MergeTree and the primary key"
lang: en
track: clickhouse
kind: module
doc: practice
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Practicum: MergeTree and the primary key

🌐 [Русский](practice.ru.md) · **English**

Each insert makes a part, a background merge joins parts, and the primary key decides how many rows have to be read. All of it shows in system tables.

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

## Part 1. Parts

```bash
q <<'SQL'
CREATE TABLE hits (ts DateTime, site LowCardinality(String), user_id UInt32, url String) ENGINE = MergeTree ORDER BY (site, ts);
SYSTEM STOP MERGES hits;
INSERT INTO hits VALUES ('2026-12-01 10:00:00', 'b', 1, '/x');
INSERT INTO hits VALUES ('2026-12-01 09:00:00', 'a', 2, '/y');
INSERT INTO hits VALUES ('2026-12-01 08:00:00', 'b', 3, '/z');
SELECT name, rows, level FROM system.parts WHERE table = 'hits' AND active ORDER BY name;
SQL
docker exec ch-practice sh -c 'ls /var/lib/clickhouse/data/default/hits/ | sort'
```

```text
   ┌─name──────┬─rows─┬─level─┐
1. │ all_1_1_0 │    1 │     0 │
2. │ all_2_2_0 │    1 │     0 │
3. │ all_3_3_0 │    1 │     0 │
   └───────────┴──────┴───────┘
all_1_1_0
all_2_2_0
all_3_3_0
detached
format_version.txt
```

**Check:** three inserts made three parts, and each part is a folder on disk.

## Part 2. The merge

```bash
q <<'SQL'
SYSTEM START MERGES hits;
OPTIMIZE TABLE hits FINAL;
SELECT name, rows, level FROM system.parts WHERE table = 'hits' AND active;
SELECT * FROM hits;
SQL
```

```text
   ┌─name──────┬─rows─┬─level─┐
1. │ all_1_3_1 │    3 │     1 │
   └───────────┴──────┴───────┘
   ┌──────────────────ts─┬─site─┬─user_id─┬─url─┐
1. │ 2026-12-01 09:00:00 │ a    │       2 │ /y  │
2. │ 2026-12-01 08:00:00 │ b    │       3 │ /z  │
3. │ 2026-12-01 10:00:00 │ b    │       1 │ /x  │
   └─────────────────────┴──────┴─────────┴─────┘
```

**Check:** one part of level 1 is left, and its rows are in `(site, ts)` order, not in insert order.

## Part 3. The sparse index

```bash
q <<'SQL'
INSERT INTO hits SELECT toDateTime('2026-12-01 00:00:00') + number, ['a','b','c','d','e'][1 + number % 5], cityHash64(number) % 10000, concat('/p', toString(number % 100)) FROM numbers(2000000);
OPTIMIZE TABLE hits FINAL;
SELECT rows, marks, formatReadableSize(primary_key_size) AS key_on_disk FROM system.parts WHERE table = 'hits' AND active;
SQL
```

```text
   ┌────rows─┬─marks─┬─key_on_disk─┐
1. │ 2000003 │   246 │ 517.00 B    │
   └─────────┴───────┴─────────────┘
```

Two million rows have only a couple of hundred marks, one per granule of 8192 rows.

## Part 4. Which filter helps

```bash
q <<'SQL'
SELECT 'site and ts' AS filter, rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE site = 'c' AND ts < '2026-12-02 00:00:00')
UNION ALL SELECT 'site', rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE site = 'c' AND user_id > 0)
UNION ALL SELECT 'ts only', rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE ts < '2026-12-02 00:00:00' AND user_id > 0)
UNION ALL SELECT 'user_id only', rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE user_id = 42)
ORDER BY marks;
SQL
```

```text
   ┌─filter───────┬────rows─┬─marks─┐
1. │ site and ts  │   16384 │     2 │
2. │ site         │  409600 │    50 │
3. │ ts only      │  122880 │    15 │
4. │ user_id only │ 2000003 │   245 │
   └──────────────┴─────────┴───────┘
```

**Check:** a filter on the beginning of the key reads a small part of the table, a filter on `user_id` reads all of it. Filtering on `ts` alone helps too: `site` has few values, and within each of them rows are ordered by time.

## Part 5. Another key order

```bash
q <<'SQL'
CREATE TABLE hits_bad ENGINE = MergeTree ORDER BY (user_id, ts) AS SELECT * FROM hits;
OPTIMIZE TABLE hits_bad FINAL;
SELECT table, formatReadableSize(sum(bytes_on_disk)) AS size FROM system.parts WHERE active AND table IN ('hits', 'hits_bad') GROUP BY table;
SELECT rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits_bad WHERE site = 'c' AND user_id >= 0);
SQL
```

```text
   ┌─table────┬─size──────┐
1. │ hits_bad │ 13.85 MiB │
2. │ hits     │ 15.31 MiB │
   └──────────┴───────────┘
   ┌────rows─┬─marks─┐
1. │ 2000003 │   245 │
   └─────────┴───────┘
```

**Check:** with the key `(user_id, ts)` the table is even slightly smaller, but a report by site reads all of it. The key is chosen by the filters of frequent queries, and size comes second.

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
