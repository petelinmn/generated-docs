---
title: "Redo and recovery"
lang: en
track: oracle
kind: module
doc: overview
slug: 09-redo-and-recovery
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Redo and recovery

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Every change is first written to the **redo log**; `COMMIT` completes when the redo is on disk. After a failure the instance replays changes from the log and rolls back uncommitted ones using undo. In `ARCHIVELOG` mode filled logs are copied and let you recover the database to any point in time.

## Key ideas

- The log first, then the data
- `COMMIT` waits for redo
- Recovery: replay, then roll back
- `ARCHIVELOG` is a must in production
- Redo is multiplexed
- Frequent commits are expensive

## Minimal example

```sql
SELECT group#, bytes / 1024 / 1024 AS mb, members, status FROM v$log ORDER BY group#;
SELECT log_mode, force_logging FROM v$database;
```

```text
    GROUP#         MB    MEMBERS STATUS
---------- ---------- ---------- ----------------
         1        200          1 INACTIVE
         2        200          1 INACTIVE
         3        200          1 CURRENT

LOG_MODE     FORCE_LOGGING
------------ ---------------------------------------
ARCHIVELOG   YES
```

## When you need this

- **Needed:** to understand the price of writing and the recovery plan.
- **A must:** for administrators and authors of batch loads.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | log groups, archive mode, files |
| [2. Advanced](advanced.en.md) | redo volume, commits, instance recovery |
| [3. Expert](expert.en.md) | the path of a change, `NOLOGGING`, waits |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: partitioning](../08-partitioning/overview.en.md)
- [Next module: diagnostics](../10-performance-diagnostics/overview.en.md)
- [Backup and RMAN](../11-backup-and-rman/overview.en.md)
- [Database internals: WAL and recovery](../../../databases-internals/modules/04-wal-and-recovery/overview.en.md)
- [Track glossary](../../glossary.en.md)
