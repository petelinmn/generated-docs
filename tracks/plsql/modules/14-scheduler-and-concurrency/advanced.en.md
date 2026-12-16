---
title: "Scheduler and concurrency: advanced theory"
lang: en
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

# Scheduler and concurrency: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The objects from the basics:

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

## An error in a job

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

Nobody sees the exception except the log: watch for the `FAILED` status. A one-off job is dropped after running (`auto_drop`).

## `CREATE_JOB` commits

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

`ROLLBACK` did not undo the creation: the call commits by itself, along with your uncommitted changes.

## Only one runner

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

`REQUEST` returns a code, not an exception: 0 is success, 1 timeout, 2 deadlock, 3 parameter error, 4 already yours, 5 illegal handle. By default the lock lives until the end of the session; `release_on_commit => TRUE` ties it to the transaction.

## Common mistakes

- A job whose result nobody checks.
- Two copies of a process without a lock.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Packages: DBMS_SCHEDULER](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SCHEDULER.html)
- [Administrator's Guide: Scheduling Jobs](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/scheduling-jobs-with-oracle-scheduler.html)
- [PL/SQL Packages: DBMS_LOCK](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_LOCK.html)
- [Transactional Event Queues and Advanced Queuing](https://docs.oracle.com/en/database/oracle/oracle-database/26/adque/index.html)
