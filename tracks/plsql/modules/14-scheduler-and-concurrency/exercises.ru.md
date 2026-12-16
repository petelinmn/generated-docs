---
title: "Упражнения: планировщик и параллельная работа"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 14-scheduler-and-concurrency
part: 3
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
status: draft
updated: 2026-12-16
---

# Упражнения: планировщик и параллельная работа

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Расписание

Выведите три ближайших запуска по понедельникам и пятницам.

<details><summary>Подсказка</summary>

`EVALUATE_CALENDAR_STRING`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. Задание

Создайте ежедневное задание и запустите вручную.

<details><summary>Подсказка</summary>

`RUN_JOB`.

</details>

<details><summary>Решение</summary>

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

```sql
BEGIN
  DBMS_SCHEDULER.RUN_JOB('NIGHTLY_WORK', use_current_session => FALSE);
  DBMS_SESSION.SLEEP(5);
END;
/
SELECT COUNT(*) AS rows_logged FROM job_log;
SELECT job_name, status, error# FROM user_scheduler_job_run_details ORDER BY log_date;
```

</details>

## 3. Один исполнитель

Возьмите именованную блокировку и освободите.

<details><summary>Подсказка</summary>

`ALLOCATE_UNIQUE`.

</details>

<details><summary>Решение</summary>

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

</details>
