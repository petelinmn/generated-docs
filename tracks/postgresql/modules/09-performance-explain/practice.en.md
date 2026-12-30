---
title: "Practicum: Performance and EXPLAIN"
lang: en
track: postgresql
kind: module
doc: practice
slug: 09-performance-explain
part: 2
tags: [explain, query-plan, statistics, vacuum, performance]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Performance and EXPLAIN

🌐 [Русский](practice.ru.md) · **English**

`EXPLAIN` and `EXPLAIN ANALYZE`. Timings differ on another machine. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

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
CREATE TABLE orders (
    id int PRIMARY KEY, customer_id int NOT NULL, status text NOT NULL,
    city text NOT NULL, country text NOT NULL,
    amount numeric(10,2) NOT NULL, created_at timestamptz NOT NULL
);
INSERT INTO orders
SELECT i, i % 5000,
       CASE WHEN i % 50 = 0 THEN 'new' ELSE 'done' END,
       'city' || (i % 100), 'country' || (i % 100 / 10),
       (i % 1000) / 10.0,
       timestamptz '2026-01-01 00:00+00' + i * interval '30 seconds'
FROM generate_series(1, 200000) i;
CREATE INDEX orders_customer ON orders (customer_id);
VACUUM ANALYZE orders;
SET max_parallel_workers_per_gather = 0;   -- simpler plans for the examples
SQL
```

```text
CREATE TABLE
INSERT 0 200000
CREATE INDEX
VACUUM
SET
```

**Check:** 200,000 rows and an index.

## Part 2. Reading EXPLAIN

```bash
q -d learn <<'SQL'
EXPLAIN SELECT * FROM orders WHERE customer_id = 42;
SQL
```

```text
                                  QUERY PLAN
-------------------------------------------------------------------------------
 Bitmap Heap Scan on orders  (cost=4.60..147.55 rows=40 width=41)
   Recheck Cond: (customer_id = 42)
   ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.59 rows=40 width=0)
         Index Cond: (customer_id = 42)
(4 rows)
```

**Check:** The planner estimate without execution.

## Part 3. EXPLAIN ANALYZE

```bash
q -d learn <<'SQL'
EXPLAIN (ANALYZE, BUFFERS, TIMING OFF) SELECT * FROM orders WHERE customer_id = 42;
SQL
```

```text
                                               QUERY PLAN
--------------------------------------------------------------------------------------------------------
 Bitmap Heap Scan on orders  (cost=4.60..147.55 rows=40 width=41) (actual rows=40 loops=1)
   Recheck Cond: (customer_id = 42)
   Heap Blocks: exact=40
   Buffers: shared hit=40 read=2
   ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.59 rows=40 width=0) (actual rows=40 loops=1)
         Index Cond: (customer_id = 42)
         Buffers: shared read=2
 Planning:
   Buffers: shared hit=95
 Planning Time: 0.909 ms
 Execution Time: 0.437 ms
(11 rows)
```

**Check:** Actual rows and buffers.

## Part 4. ANALYZE really runs the statement

```bash
q -d learn <<'SQL'
BEGIN;
EXPLAIN (ANALYZE, COSTS OFF) DELETE FROM orders WHERE id = 1;   -- the row is really deleted
ROLLBACK;                                                       -- and comes back
SQL
```

```text
BEGIN
                                       QUERY PLAN
----------------------------------------------------------------------------------------
 Delete on orders (actual time=0.058..0.058 rows=0 loops=1)
   ->  Index Scan using orders_pkey on orders (actual time=0.034..0.035 rows=1 loops=1)
         Index Cond: (id = 1)
 Planning Time: 0.688 ms
 Execution Time: 0.215 ms
(5 rows)

ROLLBACK
```

**Check:** `ANALYZE` really runs the `DELETE`, so it is wrapped in a rollback.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Performance and EXPLAIN](overview.en.md)
