---
title: "Планировщик и параллельная работа: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 14-scheduler-and-concurrency
part: 3
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Планировщик и параллельная работа: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции в PL/SQL](../11-transactions-in-plsql/basics.ru.md), [Процедуры и функции](../05-procedures-and-functions/basics.ru.md) · **Время:** ~3 ч

Модуль о фоновых заданиях и согласовании работы. Пользователю примеров нужны права `CREATE JOB` и `EXECUTE ON DBMS_LOCK`. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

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

```text
Table created.

Table created.

5 rows created.

Commit complete.

Procedure created.
```

## Создать задание

```sql
BEGIN
  DBMS_SCHEDULER.CREATE_JOB(
    job_name        => 'NIGHTLY_WORK',
    job_type        => 'STORED_PROCEDURE',
    job_action      => 'DO_WORK',
    repeat_interval => 'FREQ=DAILY; BYHOUR=2; BYMINUTE=0',
    enabled         => TRUE);
END;
/
SELECT job_name, state, repeat_interval FROM user_scheduler_jobs;
```

```text
PL/SQL procedure successfully completed.

JOB_NAME       STATE      REPEAT_INTERVAL
-------------- ---------- ----------------------------------
NIGHTLY_WORK   SCHEDULED  FREQ=DAILY; BYHOUR=2; BYMINUTE=0
```

## Расписание

```sql
DECLARE
  v_after TIMESTAMP := TIMESTAMP '2026-01-01 00:00:00';
  v_next  TIMESTAMP;
BEGIN
  FOR i IN 1..3 LOOP
    DBMS_SCHEDULER.EVALUATE_CALENDAR_STRING(
      'FREQ=WEEKLY; BYDAY=MON,FRI; BYHOUR=9; BYMINUTE=30; BYSECOND=0',
      TIMESTAMP '2026-01-01 00:00:00', v_after, v_next);
    DBMS_OUTPUT.PUT_LINE(TO_CHAR(v_next, 'YYYY-MM-DD HH24:MI Dy', 'NLS_DATE_LANGUAGE=AMERICAN'));
    v_after := v_next;
  END LOOP;
END;
/
```

```text
2026-01-02 09:30 Fri
2026-01-05 09:30 Mon
2026-01-09 09:30 Fri

PL/SQL procedure successfully completed.
```

Календарный синтаксис читается буквально; `EVALUATE_CALENDAR_STRING` позволяет проверить ближайшие запуски до включения задания.

## Запуск и результат

```sql
BEGIN
  DBMS_SCHEDULER.RUN_JOB('NIGHTLY_WORK', use_current_session => FALSE);
  DBMS_SESSION.SLEEP(5);
END;
/
SELECT COUNT(*) AS rows_logged FROM job_log;
SELECT job_name, status, error# FROM user_scheduler_job_run_details ORDER BY log_date;
```

```text
PL/SQL procedure successfully completed.

ROWS_LOGGED
-----------
          1

JOB_NAME       STATUS         ERROR#
-------------- ---------- ----------
NIGHTLY_WORK   SUCCEEDED           0
```

`RUN_JOB` с `use_current_session => FALSE` выполняет задание фоновым процессом; результат — в `USER_SCHEDULER_JOB_RUN_DETAILS`.

## Что запомнить

- Планировщик живёт в базе
- Смотрите журнал запусков
- `CREATE_JOB` фиксирует
- `DBMS_LOCK` для единственного исполнителя
- `SKIP LOCKED` для очередей
- Задания идемпотентны

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Packages: DBMS_SCHEDULER](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SCHEDULER.html)
- [Administrator's Guide: Scheduling Jobs](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/scheduling-jobs-with-oracle-scheduler.html)
- [PL/SQL Packages: DBMS_LOCK](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_LOCK.html)
- [Transactional Event Queues and Advanced Queuing](https://docs.oracle.com/en/database/oracle/oracle-database/26/adque/index.html)
