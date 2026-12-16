---
title: "Redo and recovery: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Redo and recovery: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How much redo an operation produces

```sql
CREATE TABLE t (id NUMBER, pad VARCHAR2(200));
CREATE OR REPLACE FUNCTION redo_bytes RETURN NUMBER IS
  v NUMBER;
BEGIN
  SELECT s.value INTO v FROM v$mystat s JOIN v$statname n ON n.statistic# = s.statistic# WHERE n.name = 'redo size';
  RETURN v;
END;
/
DECLARE
  v NUMBER := redo_bytes;
BEGIN
  INSERT INTO t SELECT level, RPAD('x', 200, 'x') FROM dual CONNECT BY level <= 50000;
  DBMS_OUTPUT.PUT_LINE('insert: ' || ROUND((redo_bytes - v) / 1024 / 1024) || ' MB of redo');
  COMMIT;
  v := redo_bytes;
  UPDATE t SET pad = LOWER(pad);
  DBMS_OUTPUT.PUT_LINE('update: ' || ROUND((redo_bytes - v) / 1024 / 1024) || ' MB of redo');
  ROLLBACK;
  v := redo_bytes;
  DELETE FROM t;
  DBMS_OUTPUT.PUT_LINE('delete: ' || ROUND((redo_bytes - v) / 1024 / 1024) || ' MB of redo');
  ROLLBACK;
END;
/
```

```text
Table created.

Function created.

insert: 11 MB of redo
update: 18 MB of redo
delete: 11 MB of redo

PL/SQL procedure successfully completed.
```

`UPDATE` writes more: both new values and undo for the old ones go to the log.

## Frequent `COMMIT`

```sql
CREATE TABLE c (id NUMBER);
DECLARE
  v NUMBER;
  FUNCTION commits RETURN NUMBER IS
    n NUMBER;
  BEGIN
    SELECT s.value INTO n FROM v$mystat s JOIN v$statname n ON n.statistic# = s.statistic# WHERE n.name = 'redo entries';
    RETURN n;
  END;
BEGIN
  v := redo_bytes;
  FOR i IN 1..10000 LOOP
    INSERT INTO c VALUES (i);
    COMMIT;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('commit per row: ' || ROUND((redo_bytes - v) / 1024) || ' KB');
  v := redo_bytes;
  INSERT INTO c SELECT level FROM dual CONNECT BY level <= 10000;
  COMMIT;
  DBMS_OUTPUT.PUT_LINE('one statement: ' || ROUND((redo_bytes - v) / 1024) || ' KB');
END;
/
```

```text
Table created.

commit per row: 5114 KB
one statement: 152 KB

PL/SQL procedure successfully completed.
```

A commit in every iteration produced tens of times more redo than one statement, and makes you wait for `LGWR` each time (PL/SQL defers part of the waits, a client over the network does not).

## Instance recovery

After a crash, on open:

1. **Roll forward**: replay from redo everything since the last checkpoint, uncommitted changes included.
2. Open the database.
3. **Roll back** uncommitted transactions using undo.

The rarer the checkpoints, the longer the first step; the goal is set by `FAST_START_MTTR_TARGET`.

```sql
SELECT name, value FROM v$parameter WHERE name IN ('fast_start_mttr_target', 'log_buffer', 'archive_lag_target') ORDER BY name;
```

```text
NAME                                          VALUE
--------------------------------------------- --------------------
archive_lag_target                            0
fast_start_mttr_target                        0
log_buffer                                    4292608
```

## Common mistakes

- Small redo logs: constant switches and `log file switch` waits.
- `ARCHIVELOG` off in a production database: recovery only to the moment of a backup.
- A full archive disk: the database stops changes.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Concepts: Physical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/physical-storage-structures.html)
- [Administrator's Guide: Managing the Redo Log](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/managing-the-redo-log.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
