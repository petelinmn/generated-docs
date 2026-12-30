---
title: "Практикум: Секционирование"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Секционирование

🌐 **Русский** · [English](practice.en.md)

Секционирование по диапазону дат. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер запускается в отдельном контейнере `pg-practice` без открытых портов, а команды выполняет `psql` внутри него. Функция `q` передаёт SQL из терминала в `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash на Windows: не переписывать пути внутри контейнеров
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Часть 1. Первая секционированная таблица

```bash
q -d learn <<'SQL'
SET timezone = 'UTC';

CREATE TABLE events (
    id         bigint GENERATED ALWAYS AS IDENTITY,
    created_at timestamptz NOT NULL,
    kind       text NOT NULL,
    PRIMARY KEY (id, created_at)
) PARTITION BY RANGE (created_at);

CREATE TABLE events_2026_01 PARTITION OF events
    FOR VALUES FROM ('2026-01-01 00:00+00') TO ('2026-02-01 00:00+00');
CREATE TABLE events_2026_02 PARTITION OF events
    FOR VALUES FROM ('2026-02-01 00:00+00') TO ('2026-03-01 00:00+00');

INSERT INTO events (created_at, kind) VALUES
    ('2026-01-15 10:00+00', 'click'),
    ('2026-02-01 00:00+00', 'view');

SELECT tableoid::regclass AS partition, id, created_at, kind FROM events ORDER BY id;
SQL
```

```text
SET
CREATE TABLE
CREATE TABLE
CREATE TABLE
INSERT 0 2
   partition    | id |       created_at       | kind
----------------+----+------------------------+-------
 events_2026_01 |  1 | 2026-01-15 10:00:00+00 | click
 events_2026_02 |  2 | 2026-02-01 00:00:00+00 | view
(2 rows)
```

**Проверка:** Строки разошлись по секциям.

```bash
q -d learn <<'SQL'
INSERT INTO events (created_at, kind) VALUES ('2026-03-05 00:00+00', 'click');
SQL
```

```text
ERROR:  no partition of relation "events" found for row
DETAIL:  Partition key of the failing row contains (created_at) = (2026-03-05 00:00:00+00).
```

**Проверка:** Для марта секции нет.

## Часть 2. Отсечение секций

```bash
q -d learn <<'SQL'
EXPLAIN (COSTS OFF) SELECT * FROM events
WHERE created_at >= '2026-02-10 00:00+00' AND created_at < '2026-02-11 00:00+00';
SQL
```

```text
                                                                      QUERY PLAN
------------------------------------------------------------------------------------------------------------------------------------------------------
 Seq Scan on events_2026_02 events
   Filter: ((created_at >= '2026-02-10 00:00:00+00'::timestamp with time zone) AND (created_at < '2026-02-11 00:00:00+00'::timestamp with time zone))
(2 rows)
```

**Проверка:** Читается одна секция.

```bash
q -d learn <<'SQL'
EXPLAIN (COSTS OFF) SELECT * FROM events
WHERE date_trunc('month', created_at) = '2026-02-01 00:00+00';
SQL
```

```text
                                                  QUERY PLAN
--------------------------------------------------------------------------------------------------------------
 Append
   ->  Seq Scan on events_2026_01 events_1
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
   ->  Seq Scan on events_2026_02 events_2
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
(5 rows)
```

**Проверка:** Функция над ключом мешает отсечению секций.

## Часть 3. Ключи и индексы

```bash
q -d learn <<'SQL'
CREATE INDEX events_kind_idx ON events (kind);

SELECT indexrelid::regclass AS index, indrelid::regclass AS table
FROM pg_index WHERE indrelid IN ('events_2026_01'::regclass, 'events_2026_02'::regclass)
ORDER BY indexrelid::regclass::text;
SQL
```

```text
CREATE INDEX
          index          |     table
-------------------------+----------------
 events_2026_01_kind_idx | events_2026_01
 events_2026_01_pkey     | events_2026_01
 events_2026_02_kind_idx | events_2026_02
 events_2026_02_pkey     | events_2026_02
(4 rows)
```

**Проверка:** Индекс создан в каждой секции.

```bash
q -d learn <<'SQL'
CREATE TABLE bad (id int PRIMARY KEY, d date) PARTITION BY RANGE (d);
SQL
```

```text
ERROR:  unique constraint on partitioned table must include all partitioning columns
DETAIL:  PRIMARY KEY constraint on table "bad" lacks column "d" which is part of the partition key.
```

**Проверка:** Первичный ключ должен включать ключ секционирования.

## Часть 4. Удаление старых данных

```bash
q -d learn <<'SQL'
DROP TABLE events_2026_01;
SELECT count(*) FROM events;
SQL
```

```text
DROP TABLE
 count
-------
     1
(1 row)
```

**Проверка:** Удаление секции удаляет её данные.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Секционирование](overview.ru.md)
