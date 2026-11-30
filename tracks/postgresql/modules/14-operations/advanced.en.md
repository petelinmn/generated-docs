---
title: "Operations: advanced"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Operations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Levels of configuration

A setting can be set for the server, a database, a role or a session; the narrower level wins. Database and role settings apply from a new connection (`\c` reconnects `psql`):

```sql
ALTER DATABASE postgres SET statement_timeout = '5s';
\c
SELECT pg_sleep(6);
ALTER DATABASE postgres RESET statement_timeout;
\c
```

```text
ERROR:  canceling statement due to statement timeout
```

For an application set `statement_timeout`, `lock_timeout` and `idle_in_transaction_session_timeout` (all default to `0`), preferably on the role rather than globally.

## pg_stat_statements

The extension accumulates statistics per normalized query. Its library is loaded at start: run the container with `-c shared_preload_libraries=pg_stat_statements`.

```sql
CREATE EXTENSION pg_stat_statements;
CREATE TABLE t AS SELECT g AS id, g % 10 AS k FROM generate_series(1, 100000) g;
SELECT pg_stat_statements_reset() IS NOT NULL;
SELECT count(*) FROM t WHERE k = 1;
SELECT count(*) FROM t WHERE k = 2;
SELECT calls, rows, query FROM pg_stat_statements WHERE query LIKE 'SELECT count%';
```

```text
 calls | rows |               query
-------+------+-----------------------------------
     2 |    2 | SELECT count(*) FROM t WHERE k = $1
```

The two queries merged into one with `$1`. Sort by `total_exec_time` to find the most expensive in total. More in [module 09](../09-performance-explain/expert.en.md).

## VACUUM and autovacuum

`UPDATE` and `DELETE` leave dead row versions (MVCC, see [Transactions](../06-transactions/overview.en.md)).

```sql
UPDATE t SET k = k + 1 WHERE id <= 20000;
SELECT pg_stat_force_next_flush();
SELECT pg_sleep(1);
SELECT n_live_tup, n_dead_tup FROM pg_stat_user_tables WHERE relname = 't';
VACUUM t;
SELECT pg_stat_force_next_flush();
SELECT pg_sleep(1);
SELECT n_dead_tup, last_vacuum IS NOT NULL AS vacuumed FROM pg_stat_user_tables WHERE relname = 't';
```

```text
 n_live_tup | n_dead_tup
------------+------------
     100000 |      20000

 n_dead_tup | vacuumed
------------+----------
          0 | t
```

Autovacuum starts when dead rows exceed `autovacuum_vacuum_threshold` (50) plus `autovacuum_vacuum_scale_factor` (0.2) of the row count; for `ANALYZE` the factor is 0.1. On a big table 20% is a lot, so lower it for that table:

```sql
ALTER TABLE t SET (autovacuum_vacuum_scale_factor = 0.01);
```

A plain `VACUUM` makes space reusable but usually does not shrink the file; `VACUUM FULL` rewrites the table and takes `ACCESS EXCLUSIVE`.

## Connections

Each connection is a process; `max_connections` defaults to 100. `work_mem` (4 MB) is allocated for **each** sort or hash operation, so many connections with a large `work_mem` exhaust memory. With many clients, use a pooler (PgBouncer) or an application pool.

## Best practices

- Alerts: free disk, replica lag, age of `datfrozenxid`, long transactions, failed archiving, share of used connections.
- Keep configuration in the repository.
- Apply minor releases; do major ones with `pg_upgrade`, a dump or logical replication.

## Common mistakes

- ❌ A long open transaction → ✅ a timeout: it holds back `VACUUM`.
- ❌ Scheduled `VACUUM FULL` → ✅ tune autovacuum.
- ❌ Thousands of direct connections → ✅ a pool.

## Comparison with other tracks

In [Kubernetes](../../../kubernetes/overview.en.md) an operator takes on these tasks, while metrics and alerts are general [observability](../../../system-design/modules/14-observability-and-slo/overview.en.md).

## Related materials

- [Transactions and MVCC](../06-transactions/overview.en.md)
- [Replication](../11-replication/overview.en.md)

## Sources

- [pg_stat_statements](https://www.postgresql.org/docs/17/pgstatstatements.html)
- [Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [Resource Consumption](https://www.postgresql.org/docs/17/runtime-config-resource.html)
