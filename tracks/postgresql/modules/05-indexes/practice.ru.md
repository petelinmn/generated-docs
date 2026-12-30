---
title: "Практикум: Индексы"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 05-indexes
part: 2
tags: [index, b-tree, gin, brin, query-plan]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Индексы

🌐 **Русский** · [English](practice.en.md)

Планы запросов до и после индексов. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Данные для примеров

```bash
q -d learn <<'SQL'
CREATE TABLE events (
    id int PRIMARY KEY, user_id int NOT NULL, status text NOT NULL,
    email text NOT NULL, created_at timestamptz NOT NULL, payload jsonb NOT NULL
);
INSERT INTO events
SELECT i, i % 1000,
       CASE WHEN i % 100 = 0 THEN 'failed' ELSE 'done' END,
       'User' || i || '@example.com',
       timestamptz '2026-01-01 00:00+00' + i * interval '1 minute',
       jsonb_build_object('kind', 'k' || (i % 50))
FROM generate_series(1, 100000) i;
VACUUM ANALYZE events;
SET max_parallel_workers_per_gather = 0;   -- simpler plans for the examples
SQL
```

```text
CREATE TABLE
INSERT 0 100000
VACUUM
SET
```

**Проверка:** 100 000 строк для опытов.

## Часть 2. Первый индекс

```bash
q -d learn <<'SQL'
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE user_id = 42;
-- Seq Scan on events
--   Filter: (user_id = 42)

CREATE INDEX events_user_created ON events (user_id, created_at);

EXPLAIN (COSTS OFF) SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;
-- Limit
--   ->  Index Scan Backward using events_user_created on events
--         Index Cond: (user_id = 42)
SQL
```

```text
        QUERY PLAN
--------------------------
 Seq Scan on events
   Filter: (user_id = 42)
(2 rows)

CREATE INDEX
                          QUERY PLAN
---------------------------------------------------------------
 Limit
   ->  Index Scan Backward using events_user_created on events
         Index Cond: (user_id = 42)
(3 rows)
```

**Проверка:** Без индекса — `Seq Scan`, с составным — чтение по индексу в нужном порядке.

## Часть 3. Селективность

```bash
q -d learn <<'SQL'
CREATE INDEX events_status ON events (status);
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'done';    -- Seq Scan: 99% of rows
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'failed';  -- Index Scan: 1% of rows
SQL
```

```text
CREATE INDEX
            QUERY PLAN
-----------------------------------
 Seq Scan on events
   Filter: (status = 'done'::text)
(2 rows)

                QUERY PLAN
------------------------------------------
 Index Scan using events_status on events
   Index Cond: (status = 'failed'::text)
(2 rows)
```

**Проверка:** Частое значение читается подряд, редкое — по индексу.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Индексы](overview.ru.md)
