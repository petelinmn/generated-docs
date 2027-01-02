---
title: "Practicum: Changing data and MergeTree engines"
lang: en
track: clickhouse
kind: module
doc: practice
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Practicum: Changing data and MergeTree engines

🌐 [Русский](practice.ru.md) · **English**

Rows are changed and deleted in several ways. For each of them it shows how much data the server rewrote on disk and when the change became visible.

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
CREATE TABLE tickets (id UInt32, state LowCardinality(String), note String) ENGINE = MergeTree ORDER BY id;
INSERT INTO tickets SELECT number, 'new', repeat('x', 100) FROM numbers(1000000);
OPTIMIZE TABLE tickets FINAL;
SELECT name, rows, formatReadableSize(bytes_on_disk) AS size FROM system.parts WHERE table = 'tickets' AND active;
SQL
```

```text
   ┌─name──────┬────rows─┬─size─────┐
1. │ all_1_1_1 │ 1000000 │ 4.25 MiB │
   └───────────┴─────────┴──────────┘
```

## Part 1. A mutation

```bash
q <<'SQL'
ALTER TABLE tickets UPDATE state = 'done' WHERE id = 2 SETTINGS mutations_sync = 2;
SELECT id, state FROM tickets WHERE id < 4 ORDER BY id;
SELECT mutation_id, command, is_done FROM system.mutations WHERE table = 'tickets';
SELECT name, rows FROM system.parts WHERE table = 'tickets' AND active;
SQL
```

```text
   ┌─id─┬─state─┐
1. │  0 │ new   │
2. │  1 │ new   │
3. │  2 │ done  │
4. │  3 │ new   │
   └────┴───────┘
   ┌─mutation_id────┬─command──────────────────────────────┬─is_done─┐
1. │ mutation_2.txt │ (UPDATE state = 'done' WHERE id = 2) │       1 │
   └────────────────┴──────────────────────────────────────┴─────────┘
   ┌─name────────┬────rows─┐
1. │ all_1_1_1_2 │ 1000000 │
   └─────────────┴─────────┘
```

**Check:** one row changed, but the part has a new name: the server wrote a new version of the whole part.

## Part 2. A lightweight delete

```bash
q <<'SQL'
DELETE FROM tickets WHERE id < 500000;
SELECT count() AS visible FROM tickets;
SELECT rows AS stored, has_lightweight_delete FROM system.parts WHERE table = 'tickets' AND active;
OPTIMIZE TABLE tickets FINAL;
SELECT rows AS stored_after_merge, has_lightweight_delete FROM system.parts WHERE table = 'tickets' AND active;
SQL
```

```text
   ┌─visible─┐
1. │  500000 │
   └─────────┘
   ┌──stored─┬─has_lightweight_delete─┐
1. │ 1000000 │                      1 │
   └─────────┴────────────────────────┘
   ┌─stored_after_merge─┬─has_lightweight_delete─┐
1. │             500000 │                      0 │
   └────────────────────┴────────────────────────┘
```

**Check:** at first the rows are only hidden; they left the disk after the merge.

## Part 3. A new version instead of a change

```bash
q <<'SQL'
CREATE TABLE profiles (id UInt32, city String, updated DateTime) ENGINE = ReplacingMergeTree(updated) ORDER BY id;
INSERT INTO profiles VALUES (1, 'Oslo', '2026-12-01 10:00:00'), (2, 'Riga', '2026-12-01 10:00:00');
INSERT INTO profiles VALUES (1, 'Rome', '2026-12-02 10:00:00');
SELECT 'plain' AS how, id, city FROM profiles ORDER BY id, city;
SELECT 'FINAL' AS how, id, city FROM profiles FINAL ORDER BY id;
SELECT 'argMax' AS how, id, argMax(city, updated) AS city FROM profiles GROUP BY id ORDER BY id;
SQL
```

```text
   ┌─how───┬─id─┬─city─┐
1. │ plain │  1 │ Oslo │
2. │ plain │  1 │ Rome │
3. │ plain │  2 │ Riga │
   └───────┴────┴──────┘
   ┌─how───┬─id─┬─city─┐
1. │ FINAL │  1 │ Rome │
2. │ FINAL │  2 │ Riga │
   └───────┴────┴──────┘
   ┌─how────┬─id─┬─city─┐
1. │ argMax │  1 │ Rome │
2. │ argMax │  2 │ Riga │
   └────────┴────┴──────┘
```

**Check:** a plain query sees both versions of customer 1. Until the merge, `FINAL` or `argMax` filter out the extra rows.

## Part 4. A counter that adds up by itself

```bash
q <<'SQL'
CREATE TABLE counters (day Date, page String, views UInt64) ENGINE = SummingMergeTree ORDER BY (day, page);
INSERT INTO counters VALUES ('2026-12-01', '/home', 10);
INSERT INTO counters VALUES ('2026-12-01', '/home', 5);
SELECT count() AS rows_before, sum(views) AS views FROM counters;
OPTIMIZE TABLE counters FINAL;
SELECT count() AS rows_after, sum(views) AS views FROM counters;
SQL
```

```text
   ┌─rows_before─┬─views─┐
1. │           2 │    15 │
   └─────────────┴───────┘
   ┌─rows_after─┬─views─┐
1. │          1 │    15 │
   └────────────┴───────┘
```

**Check:** the number of rows changed, the sum did not. That is why queries always use `sum` and do not rely on the merge.

## Part 5. Dropping a month

```bash
q <<'SQL'
CREATE TABLE metrics (ts DateTime, v UInt32) ENGINE = MergeTree PARTITION BY toYYYYMM(ts) ORDER BY ts;
INSERT INTO metrics SELECT toDateTime('2026-10-01 00:00:00') + number * 5, number FROM numbers(1500000);
SELECT partition, sum(rows) AS rows FROM system.parts WHERE table = 'metrics' AND active GROUP BY partition ORDER BY partition;
ALTER TABLE metrics DROP PARTITION 202610;
SELECT partition, sum(rows) AS rows FROM system.parts WHERE table = 'metrics' AND active GROUP BY partition ORDER BY partition;
SQL
```

```text
   ┌─partition─┬───rows─┐
1. │ 202610    │ 535680 │
2. │ 202611    │ 518400 │
3. │ 202612    │ 445920 │
   └───────────┴────────┘
   ┌─partition─┬───rows─┐
1. │ 202611    │ 518400 │
2. │ 202612    │ 445920 │
   └───────────┴────────┘
```

**Check:** the partition went away whole, without rewriting other data: the cheapest way to delete old rows.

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
