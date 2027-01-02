---
title: "Performance diagnostics"
lang: en
track: oracle
kind: module
doc: overview
slug: 10-performance-diagnostics
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Performance diagnostics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Oracle measures where time goes: **DB time** = CPU + waits. Diagnostics starts with the question "where is the time", not with tuning parameters. The tools are `V$` views about sessions and statements, AWR and ASH (history reports) and SQL tracing. AWR and ASH require the Diagnostics Pack licence in Enterprise Edition.

## Key ideas

- Look for where the time goes
- DB time = CPU + waits
- Idle is discarded
- Label sessions
- AWR/ASH are paid in EE
- Measure before and after

## Minimal example

```sql
BEGIN
  DBMS_SESSION.SLEEP(2);
END;
/
SELECT event, wait_class, total_waits, ROUND(time_waited / 100) AS seconds FROM v$session_event
WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND event = 'PL/SQL lock timer';
```

```text
PL/SQL procedure successfully completed.

EVENT                              WAIT_CLASS     TOTAL_WAITS    SECONDS
---------------------------------- -------------- ----------- ----------
PL/SQL lock timer                  Idle                     1          2
```

## When you need this

- **Needed:** on any complaint about speed.
- **Measure first, change later.**

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | waits, heavy statements |
| [2. Advanced](advanced.en.md) | DB time, labelling sessions, ASH and AWR |
| [3. Expert](expert.en.md) | instrumentation, tracing, order of analysis |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: redo](../09-redo-and-recovery/overview.en.md)
- [Next module: RMAN](../11-backup-and-rman/overview.en.md)
- [PostgreSQL: performance](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [PL/SQL: performance](../../../plsql/modules/12-performance/overview.en.md)
- [Track glossary](../../glossary.en.md)
