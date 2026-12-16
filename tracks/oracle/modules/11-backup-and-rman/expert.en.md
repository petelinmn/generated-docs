---
title: "Backup and RMAN: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Backup and RMAN: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Data Pump

```sql
CREATE OR REPLACE DIRECTORY dp_dir AS '/tmp';
```

```text
expdp system@//localhost:1521/FREEPDB1 schemas=learn directory=dp_dir dumpfile=learn.dmp logfile=exp.log reuse_dumpfiles=yes
```

```text
Export: Release 23.26.4.0.0 - Production on Wed Dec 16 14:30:24 2026
Version 23.26.4.0.0

Copyright (c) 1982, 2026, Oracle and/or its affiliates.  All rights reserved.

Connected to: Oracle AI Database 26ai Free Release 23.26.4.0.0 - Develop, Learn, and Run for Free
Starting "SYSTEM"."SYS_EXPORT_SCHEMA_01":  system/********@//localhost:1521/FREEPDB1 schemas=learn directory=dp_dir dumpfile=learn.dmp logfile=exp.log reuse_dumpfiles=yes
Processing object type SCHEMA_EXPORT/TABLE/TABLE_DATA
Processing object type SCHEMA_EXPORT/TABLE/INDEX/STATISTICS/INDEX_STATISTICS
Processing object type SCHEMA_EXPORT/TABLE/STATISTICS/TABLE_STATISTICS
Processing object type SCHEMA_EXPORT/USER
Processing object type SCHEMA_EXPORT/DEFAULT_ROLE
Processing object type SCHEMA_EXPORT/TABLESPACE_QUOTA
Processing object type SCHEMA_EXPORT/PRE_SCHEMA/PROCACT_SCHEMA/LOGREP
Processing object type SCHEMA_EXPORT/TABLE/TABLE
Processing object type SCHEMA_EXPORT/TABLE/CONSTRAINT/CONSTRAINT
. . exported "LEARN"."ORDERS"                             17.1 KB    1005 rows
Master table "SYSTEM"."SYS_EXPORT_SCHEMA_01" successfully loaded/unloaded
******************************************************************************
Dump file set for SYSTEM.SYS_EXPORT_SCHEMA_01 is:
  /tmp/learn.dmp
Job "SYSTEM"."SYS_EXPORT_SCHEMA_01" successfully completed at Wed Dec 16 14:31:00 2026 elapsed 0 00:00:33
```

```text
impdp system@//localhost:1521/FREEPDB1 directory=dp_dir dumpfile=learn.dmp logfile=imp.log remap_schema=learn:learn_copy
```

```text
Import: Release 23.26.4.0.0 - Production on Wed Dec 16 14:31:02 2026
Version 23.26.4.0.0

Copyright (c) 1982, 2026, Oracle and/or its affiliates.  All rights reserved.

Connected to: Oracle AI Database 26ai Free Release 23.26.4.0.0 - Develop, Learn, and Run for Free
Master table "SYSTEM"."SYS_IMPORT_FULL_01" successfully loaded/unloaded
Starting "SYSTEM"."SYS_IMPORT_FULL_01":  system/********@//localhost:1521/FREEPDB1 directory=dp_dir dumpfile=learn.dmp logfile=imp.log remap_schema=learn:learn_copy
Processing object type SCHEMA_EXPORT/USER
Processing object type SCHEMA_EXPORT/DEFAULT_ROLE
Processing object type SCHEMA_EXPORT/TABLESPACE_QUOTA
Processing object type SCHEMA_EXPORT/PRE_SCHEMA/PROCACT_SCHEMA/LOGREP
Processing object type SCHEMA_EXPORT/TABLE/TABLE
Processing object type SCHEMA_EXPORT/TABLE/TABLE_DATA
. . imported "LEARN_COPY"."ORDERS"                        17.1 KB    1005 rows
Processing object type SCHEMA_EXPORT/TABLE/CONSTRAINT/CONSTRAINT
Processing object type SCHEMA_EXPORT/TABLE/INDEX/STATISTICS/INDEX_STATISTICS
Processing object type SCHEMA_EXPORT/TABLE/STATISTICS/TABLE_STATISTICS
Job "SYSTEM"."SYS_IMPORT_FULL_01" successfully completed at Wed Dec 16 14:31:28 2026 elapsed 0 00:00:23
```

```text
ALTER SESSION SET CONTAINER = FREEPDB1;

SELECT COUNT(*) AS rows_in_copy FROM learn_copy.orders;
```

```text
Session altered.

ROWS_IN_COPY
------------
        1005
```

Data Pump works on the server: the files are in a database directory (`DIRECTORY`), not on the client. `remap_schema` moves objects into another schema. It is a logical copy at the moment of export: logs cannot be rolled onto it.

## Flashback

```text
ALTER SESSION SET CONTAINER = FREEPDB1;

DROP TABLE learn.orders;
FLASHBACK TABLE learn.orders TO BEFORE DROP;
SELECT COUNT(*) AS rows_back FROM learn.orders;
```

```text
Session altered.

Table dropped.

Flashback complete.

 ROWS_BACK
----------
      1005
```

A dropped table is in the recycle bin. There are also `FLASHBACK TABLE … TO TIMESTAMP` (from undo, needs `ROW MOVEMENT`), Flashback Query and Flashback Database (from separate logs).

## Point-in-time recovery

```text
RUN {
  SET UNTIL TIME "TO_DATE('2026-12-16 14:00:00', 'YYYY-MM-DD HH24:MI:SS')";
  RESTORE PLUGGABLE DATABASE freepdb1;
  RECOVER PLUGGABLE DATABASE freepdb1;
}
ALTER PLUGGABLE DATABASE freepdb1 OPEN RESETLOGS;
```

> ⚠️ Verify: point-in-time recovery was not run here. The PDB is closed before it and opened with `RESETLOGS` after it.

## Reference

| RMAN command | Action |
|---|---|
| `BACKUP DATABASE PLUS ARCHIVELOG` | the database and logs |
| `BACKUP INCREMENTAL LEVEL 1` | changed blocks only |
| `LIST BACKUP SUMMARY` | what exists |
| `REPORT NEED BACKUP`, `REPORT OBSOLETE` | what is missing, what is extra |
| `DELETE OBSOLETE` | delete by the policy |
| `RESTORE`, `RECOVER` | bring files back and roll forward |
| `RESTORE … VALIDATE` | check a backup |
| `RECOVER … BLOCK` | recover a block |

| Means | Protects from |
|---|---|
| RMAN | loss of files or media, corrupt blocks |
| Data Pump | moving, returning selected objects |
| Flashback | wrong deletes and changes |
| Data Guard | failure of a server or a site |

| Metric | Question |
|---|---|
| RPO | how much data may be lost |
| RTO | how long recovery may take |

## Gotchas

### Gotcha 1. A backup on the same disk

Here RMAN put pieces into `$ORACLE_HOME/dbs` (no FRA configured). A production database sets a separate place.

### Gotcha 2. `DROP` past the recycle bin

`DROP TABLE … PURGE` and `TRUNCATE` cannot be undone with the recycle bin.

### Gotcha 3. An export is not a backup

Changes after the export are lost; without `FLASHBACK_SCN` tables are not exported as of one moment.

## Code review checklist

- [ ] RPO and RTO are set
- [ ] Backups and archives are off the database server
- [ ] There is a retention policy and `DELETE OBSOLETE`
- [ ] Recovery is rehearsed regularly
- [ ] Failed backups are monitored
- [ ] Passwords and dump files are protected

## Interview questions

**1. `RESTORE` against `RECOVER`?**

<details><summary>Answer</summary>

Bringing files from a backup against applying logs.

</details>

**2. A full and an incremental backup?**

<details><summary>Answer</summary>

All used blocks against those changed since the last one.

</details>

**3. Why `ARCHIVELOG`?**

<details><summary>Answer</summary>

Hot backups and point-in-time recovery.

</details>

**4. What is `OPEN RESETLOGS`?**

<details><summary>Answer</summary>

Opening with a new log branch after incomplete recovery.

</details>

**5. Trick: is a daily `expdp` enough?**

<details><summary>Answer</summary>

Usually not: up to a day lost and a long import.

</details>

**6. What does `VALIDATE` do?**

<details><summary>Answer</summary>

Checks that the backup is readable.

</details>

**7. What is the FRA?**

<details><summary>Answer</summary>

Fast Recovery Area: managed space for backups and logs.

</details>

**8. How to get a dropped table back?**

<details><summary>Answer</summary>

`FLASHBACK TABLE … TO BEFORE DROP`.

</details>

**9. Where are Data Pump files?**

<details><summary>Answer</summary>

In a directory on the server.

</details>

**10. What are RPO and RTO?**

<details><summary>Answer</summary>

The acceptable data loss and recovery time.

</details>

## Cheat sheet

```text
ARCHIVELOG
BACKUP PLUGGABLE DATABASE p PLUS ARCHIVELOG;
tablespace: offline -> RESTORE -> RECOVER -> online
RESTORE ... VALIDATE
expdp/impdp = logical, not a backup
FLASHBACK TABLE t TO BEFORE DROP
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Backup and Recovery User's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/bradv/index.html)
- [Database Utilities: Oracle Data Pump](https://docs.oracle.com/en/database/oracle/oracle-database/26/sutil/oracle-data-pump.html)
