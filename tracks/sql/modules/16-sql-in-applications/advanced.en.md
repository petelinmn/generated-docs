---
title: "SQL in applications: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
versions: "PostgreSQL 17.5, Python 3.14 (sqlite3), SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL in applications: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## N+1 queries

The classic data access problem: one query for a list and one query for each element. A database of 100 authors and 500 books; the query counter works via `set_trace_callback`:

```python
import sqlite3
conn = sqlite3.connect(":memory:")
conn.executescript('''
CREATE TABLE authors (id INTEGER PRIMARY KEY, name TEXT);
CREATE TABLE books (id INTEGER PRIMARY KEY, author_id INT, title TEXT);
''')
conn.executemany("INSERT INTO authors VALUES (?,?)", [(i, f"author{i}") for i in range(1, 101)])
conn.executemany("INSERT INTO books VALUES (?,?,?)", [(i, (i % 100) + 1, f"book{i}") for i in range(1, 501)])

count = 0
def trace(_sql):
    global count
    count += 1
conn.set_trace_callback(trace)

def measure(label, fn):
    global count
    count = 0
    result = fn()
    print(f"{label}: {count} queries, {result} books")

def n_plus_one():
    total = 0
    for (aid,) in conn.execute("SELECT id FROM authors").fetchall():          # 1 query
        total += len(conn.execute("SELECT title FROM books WHERE author_id = ?", (aid,)).fetchall())  # N queries
    return total

def one_join():
    return len(conn.execute("SELECT a.id, b.title FROM authors a JOIN books b ON b.author_id = a.id").fetchall())

def batched():
    ids = [r[0] for r in conn.execute("SELECT id FROM authors").fetchall()]
    marks = ",".join("?" * len(ids))
    return len(conn.execute(f"SELECT title FROM books WHERE author_id IN ({marks})", ids).fetchall())

measure("N+1   ", n_plus_one)
measure("join  ", one_join)
measure("batch ", batched)
```

```text
N+1   : 101 queries, 500 books
join  : 1 queries, 500 books
batch : 2 queries, 500 books
```

The same 500 books: 101 queries versus one (JOIN) or two (batched `IN`). On a local database the difference is barely visible; over a network every query is latency. Diagnosis: count queries per application request (log, tracing, `pg_stat_statements`). Cure: JOIN, batched loading by a list of ids, `LATERAL`/JSON aggregation ([module 14](../14-advanced-queries/advanced.en.md)), and in an ORM — explicit eager loading.

## Connection pool

A PostgreSQL connection is a separate server process, and their number is limited:

```sql
SHOW plan_cache_mode;
SHOW max_connections;
SELECT count(*) AS my_backends FROM pg_stat_activity WHERE datname = current_database();
```

```text
 plan_cache_mode
-----------------
 auto
(1 row)

 max_connections
-----------------
 100
(1 row)

 my_backends
-------------
           1
(1 row)
```

Opening a connection per query is expensive, and extra connections hit `max_connections`. A pool keeps a fixed number of connections and hands them out in turn. A toy pool showing the "acquire, wait, release, reuse" behavior:

```python
import queue, sqlite3

class Pool:
    # minimal pool: a fixed set of connections handed out and returned
    def __init__(self, size):
        self.q = queue.Queue()
        self.created = 0
        for _ in range(size):
            self.q.put(sqlite3.connect(":memory:"))
            self.created += 1

    def acquire(self, timeout=0.2):
        return self.q.get(timeout=timeout)         # blocks, then raises queue.Empty

    def release(self, conn):
        self.q.put(conn)

pool = Pool(2)
a = pool.acquire(); b = pool.acquire()
try:
    pool.acquire()
except queue.Empty:
    print("third request waited and timed out; connections created:", pool.created)
pool.release(a)
c = pool.acquire()
print("reused the released connection:", c is a)
```

```text
third request waited and timed out; connections created: 2
reused the released connection: True
```

Pool size is chosen from the core count and the query profile, not "bigger is better"; with many application instances the total number of connections must fit into `max_connections`. For a large number of clients an external pooler is used (for example PgBouncer); in "transaction" pooling mode prepared statements and session state need special care.

> ⚠️ Verify: the behavior of PgBouncer and other poolers was not run; consult its documentation for your version.

## Prepared statements and plans

For a prepared statement PostgreSQL chooses between a **custom** plan (built for the specific parameters) and a **generic** plan (one for any values). A 100,000-row table, 99,000 of which have `grp = 1`:

```sql
PREPARE by_grp (int) AS SELECT count(*) FROM items WHERE grp = $1;
SET plan_cache_mode = force_generic_plan;
EXPLAIN (COSTS OFF) EXECUTE by_grp(1);
EXPLAIN (COSTS OFF) EXECUTE by_grp(100000);
SET plan_cache_mode = force_custom_plan;
EXPLAIN (COSTS OFF) EXECUTE by_grp(1);
EXPLAIN (COSTS OFF) EXECUTE by_grp(100000);
RESET plan_cache_mode;
```

```text
                     QUERY PLAN
----------------------------------------------------
 Aggregate
   ->  Index Only Scan using items_grp_idx on items
         Index Cond: (grp = $1)
(3 rows)

                     QUERY PLAN
----------------------------------------------------
 Aggregate
   ->  Index Only Scan using items_grp_idx on items
         Index Cond: (grp = $1)
(3 rows)

        QUERY PLAN
---------------------------
 Aggregate
   ->  Seq Scan on items
         Filter: (grp = 1)
(3 rows)

                     QUERY PLAN
----------------------------------------------------
 Aggregate
   ->  Index Only Scan using items_grp_idx on items
         Index Cond: (grp = 100000)
(3 rows)
```

The generic plan is the same for both values (`grp = $1`); the custom plan for the frequent value is `Seq Scan`, for the rare one it is the index. The default `plan_cache_mode = auto` decides by itself which plan to use after several executions. A skewed value distribution is a frequent cause of "slow only in the application" queries.

## Pagination in an application

`OFFSET` reads and discards the skipped rows; **keyset pagination** continues from the last key:

```sql
SELECT id, v FROM items ORDER BY id LIMIT 3 OFFSET 99990;
```

```text
  id   |   v
-------+--------
 99991 | v99991
 99992 | v99992
 99993 | v99993
(3 rows)
```

```sql
SELECT id, v FROM items WHERE id > 99992 ORDER BY id LIMIT 3;
```

```text
  id   |   v
-------+--------
 99993 | v99993
 99994 | v99994
 99995 | v99995
(3 rows)
```

The two pages match in meaning. The difference is in the work:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM items ORDER BY id LIMIT 10 OFFSET 90000;
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Index Only Scan using items_pkey on items (actual rows=90010 loops=1)
         Heap Fetches: 90010
(3 rows)
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM items WHERE id > 90000 ORDER BY id LIMIT 10;
```

```text
                                QUERY PLAN
--------------------------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Index Only Scan using items_pkey on items (actual rows=10 loops=1)
         Index Cond: (id > 90000)
         Heap Fetches: 10
(4 rows)
```

With `OFFSET 90000` the index read 90,010 rows for ten; with a key condition — ten. The cost: keyset cannot "jump to page 500" and needs a unique ordered key (for a compound order — a key of several columns).

## Schema migrations

The schema is versioned like code: a set of numbered scripts and a table of "what is already applied".

```sql
CREATE TABLE schema_migrations (version int PRIMARY KEY, name text NOT NULL, applied_at timestamptz NOT NULL DEFAULT now());
CREATE TABLE accounts (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, email text);
INSERT INTO accounts (email) SELECT 'u'||g||'@x.com' FROM generate_series(1,5) g;
INSERT INTO schema_migrations (version, name) VALUES (1, 'create accounts');
```

A change compatible with the running application follows **expand → backfill → contract**: add the column as nullable, fill it, then tighten:

```sql
BEGIN;
ALTER TABLE accounts ADD COLUMN status text;                                  -- expand: nullable, no rewrite
UPDATE accounts SET status = 'active' WHERE status IS NULL;                   -- backfill (in batches for big tables)
ALTER TABLE accounts ALTER COLUMN status SET NOT NULL;                        -- contract
INSERT INTO schema_migrations (version, name) VALUES (2, 'accounts.status');
COMMIT;
SELECT version, name FROM schema_migrations ORDER BY version;
```

```text
 version |      name
---------+-----------------
       1 | create accounts
       2 | accounts.status
(2 rows)
```

The migration is atomic because DDL in PostgreSQL is transactional ([module 06](../06-ddl-and-constraints/basics.en.md)). Make scripts idempotent where possible:

```sql
CREATE TABLE IF NOT EXISTS accounts (id int);
CREATE INDEX IF NOT EXISTS accounts_email_idx ON accounts (email);
CREATE INDEX IF NOT EXISTS accounts_email_idx ON accounts (email);
SELECT indexname FROM pg_indexes WHERE schemaname = current_schema() AND tablename = 'accounts' ORDER BY 1;
```

```text
NOTICE:  relation "accounts" already exists, skipping
NOTICE:  relation "accounts_email_idx" already exists, skipping
     indexname
--------------------
 accounts_email_idx
 accounts_pkey
(2 rows)
```

Adding a column with a constant `DEFAULT` does not rewrite the table, while a volatile one (`random()`) does (determined by the relation file changing):

```sql
SELECT pg_relation_filenode('accounts') AS before \gset
ALTER TABLE accounts ADD COLUMN plan text NOT NULL DEFAULT 'free';
SELECT pg_relation_filenode('accounts') = :before AS same_file_after_const_default;
ALTER TABLE accounts ADD COLUMN token double precision NOT NULL DEFAULT random();
SELECT pg_relation_filenode('accounts') = :before AS same_file_after_volatile_default;
```

```text
 same_file_after_const_default
-------------------------------
 t
(1 row)

 same_file_after_volatile_default
----------------------------------
 f
(1 row)
```

For large tables that is the difference between an instant migration and a lock of minutes. Create indexes `CONCURRENTLY` ([module 10](../10-indexes/advanced.en.md)) and do big updates in batches.

## ORM or SQL

An ORM ([Entity Framework Core](../../../entity-framework-core/overview.en.md) and others) gives type safety, change tracking and migrations but hides the SQL. A practical scheme: ORM for typical CRUD, explicit SQL (or views) for reports and complex queries; and in any case — **look at the SQL actually executed** and count queries (see N+1). An ORM parameterizes values itself, but "raw" strings you concatenate into it remain your responsibility.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: PREPARE](https://www.postgresql.org/docs/17/sql-prepare.html)
- [PostgreSQL: plan_cache_mode](https://www.postgresql.org/docs/17/runtime-config-query.html#GUC-PLAN-CACHE-MODE)
- [PostgreSQL: ALTER TABLE (notes on ADD COLUMN)](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL: INSERT ... ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html#SQL-ON-CONFLICT)
- [PostgreSQL: Connection settings (max_connections)](https://www.postgresql.org/docs/17/runtime-config-connection.html)
- [Python: sqlite3 — DB-API 2.0 interface](https://docs.python.org/3/library/sqlite3.html)
- [OWASP: SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [Use The Index, Luke: Fetching next page (keyset pagination)](https://use-the-index-luke.com/sql/partial-results/fetch-next-page)
