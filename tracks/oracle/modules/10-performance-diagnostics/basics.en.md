---
title: "Performance diagnostics: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Performance diagnostics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Execution plans](../05-execution-plans/basics.en.md), [Cursors and the Shared Pool](../07-cursors-and-shared-pool/basics.en.md) · **Time:** ~4 h

The module is about finding the cause of slowness. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Waits of a session

```sql
BEGIN
  DBMS_SESSION.SLEEP(2);
END;
/
SELECT event, wait_class, total_waits, ROUND(time_waited / 100) AS seconds FROM v$session_event
WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND event = 'PL/SQL lock timer';
```

```text
PL/SQL procedure successfully completed.

EVENT                              WAIT_CLASS     TOTAL_WAITS    SECONDS
---------------------------------- -------------- ----------- ----------
PL/SQL lock timer                  Idle                     1          2
```

Every wait has a name and a class. `Idle` means the session has nothing to do and is discarded in diagnostics.

```sql
SELECT wait_class, COUNT(*) AS events FROM v$event_name GROUP BY wait_class ORDER BY events DESC FETCH FIRST 6 ROWS ONLY;
```

```text
WAIT_CLASS         EVENTS
-------------- ----------
Other                1725
Idle                  174
Cluster                89
User I/O               82
Concurrency            79
Administrative         61

6 rows selected.
```

## Heavy statements

```sql
CREATE TABLE t AS SELECT level AS id, MOD(level, 10) AS g FROM dual CONNECT BY level <= 200000;
SELECT /* heavy */ COUNT(*) FROM t a WHERE EXISTS (SELECT 1 FROM t b WHERE b.g = a.g AND b.id = a.id);
SELECT sql_text, executions, buffer_gets, rows_processed FROM v$sql
WHERE sql_text LIKE 'SELECT /* heavy */%' AND parsing_schema_name = 'LEARN';
```

```text
Table created.

  COUNT(*)
----------
    200000

SQL_TEXT                         EXECUTIONS BUFFER_GETS ROWS_PROCESSED
-------------------------------- ---------- ----------- --------------
SELECT /* heavy */ COUNT(*) FROM          1         744              1
 t a WHERE EXISTS (SELECT 1 FROM
 t b WHERE b.g = a.g AND b.id =
a.id)
```

`V$SQL` shows executions, reads from the cache (`buffer_gets`) and rows. Many buffers per returned row are a candidate for an index or a rewrite.

## What to remember

- Look for where the time goes
- DB time = CPU + waits
- Idle is discarded
- Label sessions
- AWR/ASH are paid in EE
- Measure before and after

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Performance Tuning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgdba/index.html)
- [PL/SQL Packages: DBMS_MONITOR](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_MONITOR.html)
- [PL/SQL Packages: DBMS_APPLICATION_INFO](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_APPLICATION_INFO.html)
