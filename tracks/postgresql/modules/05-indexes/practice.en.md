---
title: "Practicum: Indexes"
lang: en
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

# Practicum: Indexes

🌐 [Русский](practice.ru.md) · **English**

Query plans before and after indexes. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `pg-practice` container with no published ports, and `psql` inside it runs the commands. The `q` function passes SQL from the terminal to `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Part 1. Data for the examples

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

**Check:** 100,000 rows to experiment on.

## Part 2. The first index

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

**Check:** Without an index a `Seq Scan`, with a composite one an index read in the needed order.

## Part 3. Selectivity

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

**Check:** A common value is read sequentially, a rare one by the index.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Indexes](overview.en.md)
