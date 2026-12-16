---
title: "Redo and recovery: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Redo and recovery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Transactions and undo](../03-transactions-and-undo/basics.en.md), [Oracle architecture](../01-architecture/basics.en.md) · **Time:** ~3 h

The module is about the redo log and what happens on a failure. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Log groups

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

Logs are filled in a circle: when a group is full there is a **log switch** to the next one. `CURRENT` is being written, `ACTIVE` is still needed for instance recovery, `INACTIVE` is free. In `ARCHIVELOG` mode a group cannot be overwritten until it has been archived. `FORCE_LOGGING` forces logging even for `NOLOGGING` operations.

## Where the files are

```sql
SELECT name FROM v$controlfile;
SELECT member FROM v$logfile ORDER BY group#;
SELECT COUNT(*) AS archived_logs FROM v$archived_log;
```

```text
NAME
---------------------------------------------
/opt/oracle/oradata/FREE/control01.ctl
/opt/oracle/oradata/FREE/control02.ctl

MEMBER
--------------------------------------------------
/opt/oracle/oradata/FREE/redo01.log
/opt/oracle/oradata/FREE/redo02.log
/opt/oracle/oradata/FREE/redo03.log

ARCHIVED_LOGS
-------------
            3
```

The control file keeps the structure of the database and change numbers; there must be several copies on different disks. The same goes for members of log groups (one each here: fine for a study server, not for production).

## What to remember

- The log first, then the data
- `COMMIT` waits for redo
- Recovery: replay, then roll back
- `ARCHIVELOG` is a must in production
- Redo is multiplexed
- Frequent commits are expensive

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Concepts: Physical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/physical-storage-structures.html)
- [Administrator's Guide: Managing the Redo Log](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/managing-the-redo-log.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
