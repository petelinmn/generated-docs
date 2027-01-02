---
title: "Практикум: Партиции, TTL и хранение"
lang: ru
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

# Практикум: Партиции, TTL и хранение

🌐 **Русский** · [English](practice.en.md)

Журнал делится на месяцы. Старый месяц отсоединяется, возвращается и удаляется, затем то же самое делает правило TTL. В конце видно, чем вредит слишком мелкое деление.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер работает в отдельном контейнере `ch-practice` без открытых портов. Функция `q` передаёт SQL из терминала в `clickhouse-client` внутри контейнера.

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

## Часть 1. Партиции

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

**Проверка:** запрос за один день открыл части только одного месяца.

## Часть 2. Отсоединить и вернуть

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

**Проверка:** отсоединённые данные лежат на диске и возвращаются одной командой, удалённые — нет.

## Часть 3. Срок хранения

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

**Проверка:** строка старше 30 дней исчезла, у десятидневной пуст адрес: для столбца задан свой, более короткий срок.

TTL применяется при слияниях, а не по часам, поэтому просроченная строка может прожить дольше.

## Часть 4. Слишком мелкое деление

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

**Проверка:** 200 строк превратились в 200 частей. Части разных партиций никогда не сливаются, поэтому делят обычно по месяцам.

## Часть 5. Место на диске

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

## Убрать за собой

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
