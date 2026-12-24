---
title: "Operations: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-postgresql-basics/basics.en.md), [performance](../09-performance-explain/basics.en.md) · **Time:** ~2 h

## What this module is about

Privileges are set ([module 13](../13-security/basics.en.md)) and copies are taken, now the server must be kept in working condition: change settings without harm, see what is running and clean up dead rows. In [module 09](../09-performance-explain/basics.en.md) plans were read on ready data; here the attention is on the server itself. By the end of the module the reader can:

- look at a parameter value, its source and the moment it takes effect (`pg_settings`);
- change parameters with `ALTER SYSTEM` and apply them without a restart where possible;
- find long queries in `pg_stat_activity` and cancel them;
- explain the difference between `VACUUM` and `VACUUM FULL`;
- know which basic metrics to watch: disk, connections, dead rows.

## The model: a dashboard

A **setting** is a server configuration (`work_mem`, `shared_buffers`). A **stats view** is a system table with counters, for example `pg_stat_activity` (who is running what now) and `pg_stat_user_tables` (live and dead rows). A **dead tuple** is an outdated version of a row that stays in the file after an `UPDATE` or `DELETE` until `VACUUM` removes it (more about row versions is in [module 06](../06-transactions/basics.en.md)). An analogy: a car dashboard shows what happens and hints what to change but the wheel and pedals remain separate.

```mermaid
flowchart LR
  CFG[postgresql.conf + postgresql.auto.conf] -->|reload or restart| SRV[server]
  SRV --> ST[(pg_settings, pg_stat_activity, pg_stat_user_tables)]
  ST -->|you read| OP[operator]
  OP -->|ALTER SYSTEM, pg_cancel_backend, VACUUM| SRV
```

## Why it matters

A production server has to be configured, observed and maintained: know where a setting's value comes from, what is running now, whether the disk is enough and whether `autovacuum` works.

## Settings

Values are visible in `pg_settings`. The `context` column says when a change takes effect:

| `context` | How to apply |
|---|---|
| `postmaster` | restart only |
| `sighup` | reload the configuration |
| `superuser`, `user` | can be changed in a session |

`ALTER SYSTEM` writes to `postgresql.auto.conf`, and `pg_reload_conf()` rereads the files:

```sql
ALTER SYSTEM SET work_mem = '8MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SHOW work_mem;

ALTER SYSTEM SET shared_buffers = '256MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SELECT name, setting, pending_restart FROM pg_settings WHERE name = 'shared_buffers';
```

```text
 work_mem
----------
 8MB

      name      | setting | pending_restart
----------------+---------+-----------------
 shared_buffers | 16384   | t
```

`shared_buffers` did not change (16384 pages of 8 kB = 128 MB) and waits for a restart. Undo the trial changes:

```sql
ALTER SYSTEM RESET shared_buffers;
ALTER SYSTEM RESET work_mem;
SELECT pg_reload_conf();
```

## What is happening now

```sql
SELECT pid, state, wait_event_type, wait_event, now() - query_start AS runs, left(query, 60) AS query
FROM pg_stat_activity
WHERE backend_type = 'client backend' AND pid <> pg_backend_pid();

SELECT pg_size_pretty(pg_database_size(current_database()));
```

`pg_cancel_backend(pid)` cancels a query, `pg_terminate_backend(pid)` closes the connection. Try the first one first.

## Logs

In Docker the server logs to stderr: `docker logs learn-postgres`. It is useful to enable `log_min_duration_statement` (default `-1`, off) and `log_lock_waits` (`off`).

## A scenario: a setting, a long query and dead rows

The script talks to a PostgreSQL container (in the example `learn-pgrw`, database `learn`; substitute your own) so the setting changes are rolled back at the end by the same script. It looks at parameters, changes `work_mem` and `shared_buffers`, starts a long `pg_sleep(60)` in a second session, finds it in `pg_stat_activity` and cancels it, then creates a table of 100,000 rows, deletes half and compares the size after `VACUUM` and `VACUUM FULL`. The results were obtained on PostgreSQL 17.12; sizes depend on the environment:

`ops.sh`:

```bash
#!/usr/bin/env bash
# Configuration, activity and maintenance in a throwaway PostgreSQL container.
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
C=learn-pgrw
q() { docker exec "$C" psql -U postgres -d learn -X -c "$1"; }

echo "--- where a parameter comes from and when it applies"
q "SELECT name, setting, unit, context, source FROM pg_settings WHERE name IN ('work_mem','shared_buffers','log_min_duration_statement') ORDER BY name"

echo "--- change work_mem for the whole server"
q "ALTER SYSTEM SET work_mem = '8MB'"
q "SELECT pg_reload_conf()"
sleep 1
q "SHOW work_mem"
q "SELECT name, setting, source, pending_restart FROM pg_settings WHERE name = 'work_mem'"

echo "--- a parameter that needs a restart"
q "ALTER SYSTEM SET shared_buffers = '256MB'"
q "SELECT pg_reload_conf()"
sleep 1
q "SELECT name, setting, pending_restart FROM pg_settings WHERE name = 'shared_buffers'"

echo "--- undo the experiments"
q "ALTER SYSTEM RESET shared_buffers"
q "ALTER SYSTEM RESET work_mem"
q "SELECT pg_reload_conf()"
sleep 1
q "SHOW work_mem"

echo "--- a long query in another session"
docker exec -d "$C" psql -U postgres -d learn -X -c "SELECT pg_sleep(60) /* long job */" 
sleep 2
q "SELECT state, wait_event_type, wait_event, left(query, 40) AS query FROM pg_stat_activity WHERE query LIKE '%long job%' AND pid <> pg_backend_pid()"
q "SELECT pg_cancel_backend(pid) AS cancelled FROM pg_stat_activity WHERE query LIKE '%long job%' AND pid <> pg_backend_pid()"
sleep 1
q "SELECT count(*) AS still_running FROM pg_stat_activity WHERE query LIKE '%long job%' AND pid <> pg_backend_pid() AND state = 'active'"

echo "--- dead rows and VACUUM"
q "DROP TABLE IF EXISTS m14_t" >/dev/null 2>&1
q "CREATE TABLE m14_t AS SELECT i AS id FROM generate_series(1, 100000) i"
q "DELETE FROM m14_t WHERE id <= 50000"
q "SELECT pg_stat_force_next_flush()" >/dev/null
q "SELECT n_live_tup, n_dead_tup FROM pg_stat_user_tables WHERE relname = 'm14_t'"
q "SELECT pg_size_pretty(pg_table_size('m14_t')) AS size_before"
q "VACUUM m14_t"
q "SELECT pg_size_pretty(pg_table_size('m14_t')) AS size_after_vacuum"
q "VACUUM FULL m14_t"
q "SELECT pg_size_pretty(pg_table_size('m14_t')) AS size_after_full"
q "DROP TABLE m14_t"
```

```text
--- where a parameter comes from and when it applies
            name            | setting | unit |  context   |       source       
----------------------------+---------+------+------------+--------------------
 log_min_duration_statement | -1      | ms   | superuser  | default
 shared_buffers             | 16384   | 8kB  | postmaster | configuration file
 work_mem                   | 4096    | kB   | user       | default
(3 rows)

--- change work_mem for the whole server
ALTER SYSTEM
 pg_reload_conf 
----------------
 t
(1 row)

 work_mem 
----------
 8MB
(1 row)

   name   | setting |       source       | pending_restart 
----------+---------+--------------------+-----------------
 work_mem | 8192    | configuration file | f
(1 row)

--- a parameter that needs a restart
ALTER SYSTEM
 pg_reload_conf 
----------------
 t
(1 row)

      name      | setting | pending_restart 
----------------+---------+-----------------
 shared_buffers | 16384   | t
(1 row)

--- undo the experiments
ALTER SYSTEM
ALTER SYSTEM
 pg_reload_conf 
----------------
 t
(1 row)

 work_mem 
----------
 4MB
(1 row)

--- a long query in another session
 state  | wait_event_type | wait_event |               query                
--------+-----------------+------------+------------------------------------
 active | Timeout         | PgSleep    | SELECT pg_sleep(60) /* long job */
(1 row)

 cancelled 
-----------
 t
(1 row)

 still_running 
---------------
             0
(1 row)

--- dead rows and VACUUM
SELECT 100000
DELETE 50000
 n_live_tup | n_dead_tup 
------------+------------
      50000 |      50000
(1 row)

 size_before 
-------------
 3584 kB
(1 row)

VACUUM
 size_after_vacuum 
-------------------
 3616 kB
(1 row)

VACUUM
 size_after_full 
-----------------
 1776 kB
(1 row)

DROP TABLE
```

### Walkthrough

- `pg_settings` shows the value (`work_mem` is 4096 kB), the source (`default` or `configuration file`) and `context`: `user` is changed in a session and `postmaster` only by a restart.
- After `ALTER SYSTEM SET work_mem = '8MB'` and `pg_reload_conf()` `SHOW work_mem` returns `8MB` and the source is `configuration file`: the value is written to `postgresql.auto.conf`. A restart is not needed.
- `shared_buffers` did not change after the reload (`16384`) and `pending_restart = t`: the new value will take effect only after a restart. `ALTER SYSTEM RESET` removes the trial records and `work_mem` is `4MB` again.
- The long query is visible in `pg_stat_activity`: `state = active`, `wait_event = PgSleep`. `pg_cancel_backend` returned `t` and after it no active queries remained. The connection stays; `pg_terminate_backend` would close it.
- After deleting half of the rows `n_dead_tup` is 50,000. The size after `VACUUM` barely changed (3584 → 3616 kB): the freed space stays in the file for new rows. `VACUUM FULL` rewrote the table and returned the space to the system (1776 kB) but locks the table while it works.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| change a setting permanently | `ALTER SYSTEM` + `pg_reload_conf()` (or a restart for `postmaster`) | editing the file by hand on several servers |
| change a setting for one session | `SET work_mem = …` | changing the whole server |
| a query hung or runs long | `pg_cancel_backend`, then if needed `pg_terminate_backend` | stopping the server at once |
| many dead rows, space is needed for new data | `VACUUM` (and tuning `autovacuum`) | `VACUUM FULL` on a working table |
| space must be returned to the system | `VACUUM FULL` in a maintenance window | a constant `VACUUM FULL` |

Comparison with analogues: PostgreSQL metrics are collected by [observability](../../../observability/overview.en.md) systems (an exporter reads the same stats views) and in Kubernetes the server usually runs under an operator that handles restarts ([Kubernetes](../../../kubernetes/overview.en.md)).

## Try it yourself

1. In a session run `SET work_mem = '1MB'; SHOW work_mem;` and open a second session. What value does the second see?
2. Replace `pg_cancel_backend` with `pg_terminate_backend` in the scenario. What changes for the client that ran the query?
3. Run `VACUUM FULL` on a table in one session and `SELECT` in another. What happens to the second?

<details>
<summary>Answers</summary>

1. The second sees `4MB`: `SET` acts only in its session and `ALTER SYSTEM` changes the default for all new sessions.
2. The client loses the connection (`FATAL: terminating connection due to administrator command`) instead of getting only the statement cancellation error (`canceling statement due to user request`). The wordings are taken from the server documentation; the scenario checks the cancel variant.
3. `VACUUM FULL` takes an `ACCESS EXCLUSIVE` lock and `SELECT` waits for it to end (per the documentation); so it is run in a maintenance window.

</details>

## Beginner mistakes

- ❌ Changing settings without measuring → ✅ find the bottleneck first.
- ❌ Turning `autovacuum` off → ✅ tune it.
- ❌ Not watching the disk → ✅ a full disk stops the server.

## Summary

- `pg_settings` shows the value, the source and `context`: it determines whether a reload is enough or a restart is needed.
- `ALTER SYSTEM` writes to `postgresql.auto.conf`; `pg_reload_conf()` applies parameters except the `postmaster` level.
- `pg_stat_activity` shows running queries; `pg_cancel_backend` cancels a query and `pg_terminate_backend` closes a connection.
- `VACUUM` frees space inside the file for new rows and `VACUUM FULL` returns it to the system but locks the table.
- Disk, connections and dead rows are the basic set of metrics for constant watching.

**Next:** this module completes the basic part of the PostgreSQL track. Details of tuning, `autovacuum` and diagnostics are in the [advanced theory](advanced.en.md) of this module.

## Related materials

- [Performance and EXPLAIN](../09-performance-explain/overview.en.md)
- [Observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md)

## Sources

- [Setting Parameters](https://www.postgresql.org/docs/17/config-setting.html)
- [Monitoring Database Activity](https://www.postgresql.org/docs/17/monitoring-stats.html)
