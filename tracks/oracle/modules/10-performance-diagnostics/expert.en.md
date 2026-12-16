---
title: "Performance diagnostics: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Performance diagnostics: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How the instrumentation works

The kernel marks the start and end of every wait and accumulates counters per session, system and statement. `STATISTICS_LEVEL` sets the collection level, `CONTROL_MANAGEMENT_PACK_ACCESS` the access to paid packs.

```sql
SELECT name, value FROM v$parameter WHERE name IN ('statistics_level', 'control_management_pack_access') ORDER BY name;
```

## Tracing one session

```sql
-- as a DBA, for the session with the given SID and SERIAL#
BEGIN DBMS_MONITOR.SESSION_TRACE_ENABLE(session_id => 42, serial_num => 1234, waits => TRUE, binds => TRUE); END;
/
-- after the problem has been reproduced
BEGIN DBMS_MONITOR.SESSION_TRACE_DISABLE(session_id => 42, serial_num => 1234); END;
/
```

The trace file is processed with `tkprof`: for every statement you see parses, executions, fetches, waits and plans. Bind values in a trace may contain personal data.

## The order of analysis

1. What exactly is slow and when.
2. Where `DB time` went in that interval: CPU or a wait class.
3. Which statements and objects give that share.
4. The plan and statistics of those statements.
5. The change and a new measurement.

## Reference

| View | What it shows |
|---|---|
| `V$SESSION` | current state, `event`, `sql_id`, blocker |
| `V$SESSION_EVENT`, `V$SYSTEM_EVENT` | accumulated waits |
| `V$SESS_TIME_MODEL`, `V$SYS_TIME_MODEL` | time model |
| `V$SQL`, `V$SQLSTATS` | statement statistics |
| `V$ACTIVE_SESSION_HISTORY` | samples of active sessions |
| `DBA_HIST_*` | AWR history |

| Wait class | Usually means |
|---|---|
| User I/O | reading tables and indexes |
| Commit | writing redo |
| Concurrency | latches, mutexes |
| Application | row locks |
| Configuration | logs, memory |
| Network | transfer to the client |

| Event | Meaning |
|---|---|
| `db file sequential read` | single-block read, usually via an index |
| `db file scattered read` | multiblock read, full scan |
| `enq: TX - row lock contention` | waiting for a row |
| `library cache lock` | conflict during parse and DDL |

## Gotchas

### Gotcha 1. Idle events at the top

`SQL*Net message from client` is waiting for the client, not a database problem.

### Gotcha 2. Averages hide spikes

A daily report can look fine with a five-minute collapse.

### Gotcha 3. AWR without a licence

Even querying `DBA_HIST_*` and ASH requires the Diagnostics Pack in Enterprise Edition.

## Code review checklist

- [ ] The problem is described: what, when, how much
- [ ] There is a `DB time` measurement for the right interval
- [ ] The main statements and waits are found
- [ ] The application sets `MODULE`/`ACTION`
- [ ] The change is verified by a new measurement
- [ ] The pack licence is considered

## Interview questions

**1. What is DB time?**

<details><summary>Answer</summary>

Time of active sessions on the server: CPU plus non-idle waits.

</details>

**2. Where to start diagnostics?**

<details><summary>Answer</summary>

With where time is spent in the problem interval.

</details>

**3. AWR against ASH?**

<details><summary>Answer</summary>

Hourly statistics snapshots against per-second session samples.

</details>

**4. What does `db file sequential read` mean?**

<details><summary>Answer</summary>

A single-block read.

</details>

**5. How to find who blocks?**

<details><summary>Answer</summary>

`V$SESSION.BLOCKING_SESSION`.

</details>

**6. Trick: is a high buffer cache hit ratio good?**

<details><summary>Answer</summary>

It is no measure: a bad query can read memory billions of times.

</details>

**7. What is `tkprof`?**

<details><summary>Answer</summary>

It formats a trace file.

</details>

**8. Why `DBMS_APPLICATION_INFO`?**

<details><summary>Answer</summary>

To tie the load to a part of the application.

</details>

**9. What to do with `enq: TX`?**

<details><summary>Answer</summary>

Find the blocking session and its transaction.

</details>

**10. What replaces AWR without a licence?**

<details><summary>Answer</summary>

Statspack and `V$` views.

</details>

## Cheat sheet

```text
DB time = CPU + non-idle waits
find the interval, then the top wait, then the SQL
V$SESSION.event / blocking_session
ASH/AWR need the Diagnostics Pack in EE
measure again after the change
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Database Performance Tuning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgdba/index.html)
- [PL/SQL Packages: DBMS_MONITOR](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_MONITOR.html)
- [PL/SQL Packages: DBMS_APPLICATION_INFO](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_APPLICATION_INFO.html)
