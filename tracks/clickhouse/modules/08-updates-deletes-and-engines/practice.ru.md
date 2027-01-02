---
title: "Практикум: Изменение данных и движки семейства MergeTree"
lang: ru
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

# Практикум: Изменение данных и движки семейства MergeTree

🌐 **Русский** · [English](practice.en.md)

Строки меняются и удаляются несколькими способами. Для каждого видно, сколько данных сервер переписал на диске и когда изменение стало заметно.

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

## Часть 1. Мутация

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

**Проверка:** изменилась одна строка, а часть получила новое имя: сервер записал новую версию всей части.

## Часть 2. Легковесное удаление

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

**Проверка:** строки сначала только скрыты, с диска они ушли после слияния.

## Часть 3. Новая версия вместо изменения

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

**Проверка:** обычный запрос видит обе версии клиента 1. До слияния лишние строки отсеивают `FINAL` или `argMax`.

## Часть 4. Счётчик, который складывается сам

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

**Проверка:** число строк изменилось, сумма — нет. Поэтому в запросах всегда пишут `sum`, не надеясь на слияние.

## Часть 5. Удалить месяц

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

**Проверка:** партиция удалена целиком без перезаписи остальных данных: это самый дешёвый способ удалять старое.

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
