---
title: "Планировщик и параллельная работа: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 14-scheduler-and-concurrency
part: 3
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Планировщик и параллельная работа: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Объекты из базовой теории:

```sql
CREATE TABLE job_log (at TIMESTAMP DEFAULT SYSTIMESTAMP, who VARCHAR2(30));
CREATE TABLE queue (id NUMBER PRIMARY KEY, status VARCHAR2(10) DEFAULT 'NEW' NOT NULL);
INSERT INTO queue (id) SELECT level FROM dual CONNECT BY level <= 5;
COMMIT;
CREATE OR REPLACE PROCEDURE do_work IS
BEGIN
  INSERT INTO job_log (who) VALUES (NVL(SYS_CONTEXT('USERENV', 'MODULE'), 'session'));
  COMMIT;
END;
/
```

## Ошибка в задании

```sql
BEGIN
  DBMS_SCHEDULER.CREATE_JOB(
    job_name   => 'BROKEN_WORK',
    job_type   => 'PLSQL_BLOCK',
    job_action => 'BEGIN RAISE_APPLICATION_ERROR(-20040, ''broken''); END;',
    enabled    => TRUE);
  DBMS_SESSION.SLEEP(5);
END;
/
SELECT job_name, status, error# FROM user_scheduler_job_run_details WHERE job_name = 'BROKEN_WORK';
SELECT COUNT(*) AS jobs_left FROM user_scheduler_jobs WHERE job_name = 'BROKEN_WORK';
```

```text
PL/SQL procedure successfully completed.

JOB_NAME       STATUS         ERROR#
-------------- ---------- ----------
BROKEN_WORK    FAILED          20040

 JOBS_LEFT
----------
         0
```

Исключение не видит никто, кроме журнала: следите за статусом `FAILED`. Одноразовое задание после выполнения удалено (`auto_drop`).

## `CREATE_JOB` фиксирует

```sql
BEGIN
  DBMS_SCHEDULER.CREATE_JOB(
    job_name => 'ONCE_WORK', job_type => 'STORED_PROCEDURE', job_action => 'DO_WORK', enabled => FALSE);
  ROLLBACK;
END;
/
SELECT job_name, enabled FROM user_scheduler_jobs WHERE job_name = 'ONCE_WORK';
BEGIN
  DBMS_SCHEDULER.DROP_JOB('ONCE_WORK');
  DBMS_SCHEDULER.DROP_JOB('NIGHTLY_WORK');
END;
/
```

```text
PL/SQL procedure successfully completed.

JOB_NAME       ENABL
-------------- -----
ONCE_WORK      FALSE

PL/SQL procedure successfully completed.
```

`ROLLBACK` не отменил создание: вызов сам делает `COMMIT`, вместе с вашими незафиксированными изменениями.

## Только один исполнитель

```sql
DECLARE
  v_handle VARCHAR2(128);
  v_result INTEGER;
  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    NULL;
    COMMIT;
  END;
BEGIN
  DBMS_LOCK.ALLOCATE_UNIQUE('learn_close_day', v_handle);
  v_result := DBMS_LOCK.REQUEST(v_handle, DBMS_LOCK.X_MODE, timeout => 0, release_on_commit => FALSE);
  DBMS_OUTPUT.PUT_LINE('first request: ' || v_result);
  v_result := DBMS_LOCK.REQUEST(v_handle, DBMS_LOCK.X_MODE, timeout => 0);
  DBMS_OUTPUT.PUT_LINE('second request by the same session: ' || v_result);
  v_result := DBMS_LOCK.RELEASE(v_handle);
  DBMS_OUTPUT.PUT_LINE('release: ' || v_result);
END;
/
```

```text
first request: 0
second request by the same session: 4
release: 0

PL/SQL procedure successfully completed.
```

`REQUEST` возвращает код, а не исключение: 0 — получена, 1 — таймаут, 2 — deadlock, 3 — ошибка параметра, 4 — уже ваша, 5 — неверный handle. По умолчанию блокировка живёт до конца сеанса; `release_on_commit => TRUE` привязывает её к транзакции.

## Частые ошибки

- Задание без проверки результата.
- Два экземпляра процесса без блокировки.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Packages: DBMS_SCHEDULER](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SCHEDULER.html)
- [Administrator's Guide: Scheduling Jobs](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/scheduling-jobs-with-oracle-scheduler.html)
- [PL/SQL Packages: DBMS_LOCK](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_LOCK.html)
- [Transactional Event Queues and Advanced Queuing](https://docs.oracle.com/en/database/oracle/oracle-database/26/adque/index.html)
