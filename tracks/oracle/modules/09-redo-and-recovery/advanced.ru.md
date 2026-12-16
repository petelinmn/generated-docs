---
title: "Redo и восстановление: продвинутая теория"
lang: ru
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

# Redo и восстановление: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сколько redo даёт операция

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

`UPDATE` пишет больше: в журнал идут и новые значения, и undo для старых.

## Частый `COMMIT`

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

Фиксация в каждой итерации дала в десятки раз больше redo, чем один оператор, и заставляет каждый раз ждать `LGWR` (PL/SQL откладывает часть ожиданий, клиент по сети — нет).

## Восстановление экземпляра

После аварийной остановки при открытии:

1. **Roll forward** — повторить по redo всё с последней контрольной точки, включая незафиксированное.
2. Открыть базу.
3. **Roll back** — откатить незафиксированные транзакции по undo.

Чем реже контрольные точки, тем дольше первый шаг; цель задаёт `FAST_START_MTTR_TARGET`.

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

## Частые ошибки

- Маленькие redo-журналы: постоянные переключения и ожидания `log file switch`.
- `ARCHIVELOG` выключен в рабочей базе: восстановление только на момент копии.
- Переполненный диск архивов: база останавливает изменения.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Physical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/physical-storage-structures.html)
- [Administrator's Guide: Managing the Redo Log](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/managing-the-redo-log.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
