---
title: "Performance diagnostics: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Performance diagnostics: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Session time

```sql
CREATE TABLE t AS SELECT level AS id, MOD(level, 10) AS g FROM dual CONNECT BY level <= 200000;
SELECT /* heavy */ COUNT(*) FROM t a WHERE EXISTS (SELECT 1 FROM t b WHERE b.g = a.g AND b.id = a.id);
SELECT sql_text, executions, buffer_gets, rows_processed FROM v$sql
WHERE sql_text LIKE 'SELECT /* heavy */%' AND parsing_schema_name = 'LEARN';
```

```sql
SELECT stat_name, ROUND(value / 1000) AS milliseconds FROM v$sess_time_model
WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND stat_name IN ('DB time', 'DB CPU', 'sql execute elapsed time')
ORDER BY value DESC;
```

```text
STAT_NAME                                MILLISECONDS
---------------------------------------- ------------
DB CPU                                            255
DB time                                           254
sql execute elapsed time                          221
```

`DB time` is the time of work on the server: CPU plus waits. If `DB CPU` is almost all of `DB time`, the session is busy computing and reading from memory.

## Label your sessions

```sql
BEGIN
  DBMS_APPLICATION_INFO.SET_MODULE(module_name => 'billing', action_name => 'close-day');
END;
/
SELECT module, action FROM v$session WHERE sid = SYS_CONTEXT('USERENV', 'SID');
```

```text
PL/SQL procedure successfully completed.

MODULE       ACTION
------------ ------------
billing      close-day
```

`DBMS_APPLICATION_INFO` (and driver properties) show in `V$SESSION` and in reports which part of an application loads the database.

## History: ASH and AWR

```sql
SELECT COUNT(*) AS samples_exist FROM v$active_session_history WHERE ROWNUM <= 1;
```

```text
SAMPLES_EXIST
-------------
            1
```

```sql
SELECT name, value FROM v$parameter WHERE name IN ('statistics_level', 'control_management_pack_access') ORDER BY name;
```

```text
NAME                                          VALUE
--------------------------------------------- --------------------
control_management_pack_access                DIAGNOSTIC+TUNING
statistics_level                              TYPICAL
```

ASH saves once a second what every active session is doing; AWR takes statistics snapshots hourly. An AWR report is built with `@?/rdbms/admin/awrrpt.sql` and compares two snapshots. Without the licence Statspack is used.

## Common mistakes

- Changing parameters without measuring where the time is.
- Judging by the "buffer cache hit ratio".
- Looking at totals since startup instead of the interval of the problem.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Performance Tuning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgdba/index.html)
- [PL/SQL Packages: DBMS_MONITOR](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_MONITOR.html)
- [PL/SQL Packages: DBMS_APPLICATION_INFO](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_APPLICATION_INFO.html)
