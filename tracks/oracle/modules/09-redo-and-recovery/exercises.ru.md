---
title: "Упражнения: redo и восстановление"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
status: draft
updated: 2026-12-16
---

# Упражнения: redo и восстановление

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Размер redo

Измерьте redo для вставки, изменения и удаления.

<details><summary>Подсказка</summary>

`v$mystat`, `redo size`.

</details>

<details><summary>Решение</summary>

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

## 2. Цена фиксаций

Сравните `COMMIT` на строку и один оператор.

<details><summary>Подсказка</summary>

Тот же замер.

</details>

<details><summary>Решение</summary>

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

## 3. Состояние журналов

Выведите группы, их размер и статус.

<details><summary>Подсказка</summary>

`v$log`.

</details>

<details><summary>Решение</summary>

```sql
SELECT group#, bytes / 1024 / 1024 AS mb, members, status FROM v$log ORDER BY group#;
SELECT log_mode, force_logging FROM v$database;
```

</details>
