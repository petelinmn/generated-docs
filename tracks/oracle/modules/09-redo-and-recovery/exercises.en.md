---
title: "Exercises: redo and recovery"
lang: en
track: oracle
kind: module
doc: exercises
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
status: draft
updated: 2026-12-16
---

# Exercises: redo and recovery

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Redo size

Measure redo for an insert, an update and a delete.

<details><summary>Hint</summary>

`v$mystat`, `redo size`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. The price of commits

Compare a `COMMIT` per row with one statement.

<details><summary>Hint</summary>

The same measurement.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. State of the logs

Show the groups, their size and status.

<details><summary>Hint</summary>

`v$log`.

</details>

<details><summary>Solution</summary>

```sql
SELECT group#, bytes / 1024 / 1024 AS mb, members, status FROM v$log ORDER BY group#;
SELECT log_mode, force_logging FROM v$database;
```

</details>
