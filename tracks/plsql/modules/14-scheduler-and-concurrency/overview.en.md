---
title: "Scheduler and concurrency"
lang: en
track: plsql
kind: module
doc: overview
slug: 14-scheduler-and-concurrency
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Scheduler and concurrency

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`DBMS_SCHEDULER` runs jobs in the database on a schedule and records the outcome of every run. So that jobs and sessions do not get in each other's way, named `DBMS_LOCK` locks ("only one runner") and `FOR UPDATE SKIP LOCKED` (several workers draining a queue) are used. For reliable queues there are built-in Transactional Event Queues.

## Key ideas

- The scheduler lives in the database
- Read the run log
- `CREATE_JOB` commits
- `DBMS_LOCK` for a single runner
- `SKIP LOCKED` for queues
- Jobs are idempotent

## Minimal example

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

## When you need this

- **Needed:** regular processing next to the data.
- **Not needed:** if there is already an external scheduler and logic outside the database.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | job, schedule, log |
| [2. Advanced](advanced.en.md) | errors, commits, `DBMS_LOCK` |
| [3. Expert](expert.en.md) | queue, internals, message queues |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: object types](../13-object-types-and-pipelined/overview.en.md)
- [Next module: testing and code review](../15-testing-and-code-review/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)
- [Track glossary](../../glossary.en.md)
