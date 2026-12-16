---
title: "Scheduler and concurrency: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 14-scheduler-and-concurrency
part: 3
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Scheduler and concurrency: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## A queue on a table

```sql
CREATE TABLE queue (id NUMBER PRIMARY KEY, status VARCHAR2(10) DEFAULT 'NEW' NOT NULL);
INSERT INTO queue (id) SELECT level FROM dual CONNECT BY level <= 5;
COMMIT;
```

```sql
CREATE OR REPLACE FUNCTION take_task RETURN NUMBER IS
  CURSOR c IS SELECT id FROM queue WHERE status = 'NEW' ORDER BY id FOR UPDATE SKIP LOCKED;
  v_id queue.id%TYPE;
BEGIN
  OPEN c;
  FETCH c INTO v_id;
  IF c%FOUND THEN
    UPDATE queue SET status = 'DONE' WHERE CURRENT OF c;
  END IF;
  CLOSE c;
  RETURN v_id;
END;
/
UPDATE queue SET status = status WHERE id = 1;
DECLARE
  PROCEDURE worker IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    DBMS_OUTPUT.PUT_LINE('the second worker got task ' || take_task);
    COMMIT;
  END;
BEGIN
  worker;
END;
/
ROLLBACK;
SELECT id, status FROM queue ORDER BY id;
```

```text
Function created.

1 row updated.

the second worker got task 2

PL/SQL procedure successfully completed.

Rollback complete.

        ID STATUS
---------- ----------
         1 NEW
         2 DONE
         3 NEW
         4 NEW
         5 NEW
```

The first session holds task 1, the second took the next one. If a worker crashes, the rollback returns the task to the queue. Fetching one row matters: with `SKIP LOCKED`, `FOR UPDATE` locks rows as they are fetched.

## How the scheduler works

A coordinator (`CJQ0`) starts `Jnnn` worker processes; the limit is `JOB_QUEUE_PROCESSES`. A job can be split into a program, a schedule and a class; chains (`CHAIN`) link steps by their results. `DBMS_JOB` is the old interface.

## Message queues

Transactional Event Queues (and the older Advanced Queuing) give enqueue and dequeue inside a transaction, subscribers and delays, and access via JMS and a Kafka-compatible API.

> ⚠️ Verify: the message queue examples were not run here.

## Reference

| `DBMS_SCHEDULER` | Purpose |
|---|---|
| `CREATE_JOB` | create |
| `ENABLE`, `DISABLE` | switch on, off |
| `RUN_JOB`, `STOP_JOB` | start, stop |
| `DROP_JOB` | remove |
| `CREATE_PROGRAM`, `CREATE_SCHEDULE` | reusable parts |
| `EVALUATE_CALENDAR_STRING` | check a schedule |

| Schedule | Meaning |
|---|---|
| `FREQ=MINUTELY; INTERVAL=5` | every 5 minutes |
| `FREQ=DAILY; BYHOUR=2` | daily at 2 o'clock |
| `FREQ=WEEKLY; BYDAY=MON,FRI` | Monday and Friday |
| `FREQ=MONTHLY; BYMONTHDAY=-1` | the last day of the month |

| Coordination | When |
|---|---|
| a row lock | specific data |
| `SKIP LOCKED` | a queue |
| `DBMS_LOCK` | a whole process |
| message queues | passing between systems |

## Gotchas

### Gotcha 1. The time zone of a schedule

A job scheduled without an explicit zone can shift at a daylight saving change; set `start_date` with a region name.

### Gotcha 2. `ROWNUM` with `FOR UPDATE SKIP LOCKED`

The row limit is applied before busy rows are skipped: you may get nothing. Fetch one by one with a cursor.

### Gotcha 3. The lock survives `COMMIT`

Without `release_on_commit` a forgotten `RELEASE` holds it to the end of the session, which shows with a connection pool.

## Code review checklist

- [ ] Job results are monitored
- [ ] A rerun is safe (idempotence)
- [ ] There is protection against parallel runs
- [ ] Locks are released on errors too
- [ ] The schedule is checked and the zone is set
- [ ] `CREATE_JOB` does not commit anything extra

## Interview questions

**1. `DBMS_SCHEDULER` against `DBMS_JOB`?**

<details><summary>Answer</summary>

The new one with schedules, logs and privileges; the old one is obsolete.

</details>

**2. Where to see job errors?**

<details><summary>Answer</summary>

`*_SCHEDULER_JOB_RUN_DETAILS`.

</details>

**3. How not to run a process twice?**

<details><summary>Answer</summary>

A named `DBMS_LOCK` lock.

</details>

**4. How to drain a queue with several workers?**

<details><summary>Answer</summary>

`FOR UPDATE SKIP LOCKED`.

</details>

**5. Trick: can `CREATE_JOB` be rolled back?**

<details><summary>Answer</summary>

No, it commits.

</details>

**6. What does a repeated `REQUEST` return?**

<details><summary>Answer</summary>

4: the lock is already yours.

</details>

**7. What is `auto_drop`?**

<details><summary>Answer</summary>

Removal of a one-off job after it runs.

</details>

**8. How to check a schedule?**

<details><summary>Answer</summary>

`EVALUATE_CALENDAR_STRING`.

</details>

**9. What happens to the task if a worker crashes?**

<details><summary>Answer</summary>

The rollback returns it to the queue.

</details>

**10. When are message queues needed instead of a table?**

<details><summary>Answer</summary>

Subscribers, delays, system integration.

</details>

## Cheat sheet

```text
DBMS_SCHEDULER.CREATE_JOB (commits!)
check user_scheduler_job_run_details
single runner: DBMS_LOCK.ALLOCATE_UNIQUE + REQUEST
queue: FOR UPDATE SKIP LOCKED, fetch one
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Packages: DBMS_SCHEDULER](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SCHEDULER.html)
- [Administrator's Guide: Scheduling Jobs](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/scheduling-jobs-with-oracle-scheduler.html)
- [PL/SQL Packages: DBMS_LOCK](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_LOCK.html)
- [Transactional Event Queues and Advanced Queuing](https://docs.oracle.com/en/database/oracle/oracle-database/26/adque/index.html)
