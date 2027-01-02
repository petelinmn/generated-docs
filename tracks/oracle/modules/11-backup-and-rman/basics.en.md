---
title: "Backup and RMAN: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Backup and RMAN: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Redo and recovery](../09-redo-and-recovery/basics.en.md) · **Time:** ~4 h

The module is about backups and recovery. The `latest-lite` image has neither RMAN nor Data Pump, so the examples were run in the full image `container-registry.oracle.com/database/free:latest`, in a throwaway container. **One of the steps deletes a data file: run it only in such a container.** The output is copied from a run on Oracle AI Database 26ai Free 23.26. The steps run in order: each one relies on the result of the previous ones.

## Preparation

The smaller `latest-lite` image has no `rman` program: this module needs the full image `container-registry.oracle.com/database/free:latest` (about 7 GB on disk). The whole path step by step is in the [practicum](practice.en.md).

SQL commands run in SQL\*Plus as `SYSDBA`, RMAN commands after `rman target /` inside the container.

```text
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE USER learn IDENTIFIED BY <password> DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
CREATE TABLE learn.orders (id NUMBER PRIMARY KEY, total NUMBER);
INSERT INTO learn.orders SELECT level, level * 10 FROM dual CONNECT BY level <= 1000;
COMMIT;
SELECT log_mode FROM v$database;
```

```text
Session altered.

User created.

Table created.

1000 rows created.

Commit complete.

LOG_MODE
------------
ARCHIVELOG
```

`ARCHIVELOG` mode is needed, otherwise an open database cannot be backed up.

## A backup

```text
BACKUP PLUGGABLE DATABASE FREEPDB1 PLUS ARCHIVELOG;
```

```text
RMAN> BACKUP PLUGGABLE DATABASE FREEPDB1 PLUS ARCHIVELOG;

Starting backup at 2026-12-16 14:30:08
current log archived
using target database control file instead of recovery catalog
allocated channel: ORA_DISK_1
channel ORA_DISK_1: SID=64 device type=DISK
channel ORA_DISK_1: starting archived log backup set
channel ORA_DISK_1: specifying archived log(s) in backup set
input archived log thread=1 sequence=1 RECID=1 STAMP=1252161008
channel ORA_DISK_1: starting piece 1 at 2026-12-16 14:30:09
channel ORA_DISK_1: finished piece 1 at 2026-12-16 14:30:10
piece handle=/opt/oracle/product/26ai/dbhomeFree/dbs/01h38tfh_1_1_1 tag=TAG20261216T143009 comment=NONE
channel ORA_DISK_1: backup set complete, elapsed time: 00:00:01
Finished backup at 2026-12-16 14:30:10

Starting backup at 2026-12-16 14:30:10
using channel ORA_DISK_1
channel ORA_DISK_1: starting full datafile backup set
channel ORA_DISK_1: specifying datafile(s) in backup set
input datafile file number=00013 name=/opt/oracle/oradata/FREE/FREEPDB1/sysaux01.dbf
input datafile file number=00012 name=/opt/oracle/oradata/FREE/FREEPDB1/system01.dbf
input datafile file number=00014 name=/opt/oracle/oradata/FREE/FREEPDB1/undotbs01.dbf
input datafile file number=00015 name=/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf
channel ORA_DISK_1: starting piece 1 at 2026-12-16 14:30:10
channel ORA_DISK_1: finished piece 1 at 2026-12-16 14:30:13
piece handle=/opt/oracle/product/26ai/dbhomeFree/dbs/02i38tfi_2_1_1 tag=TAG20261216T143010 comment=NONE
channel ORA_DISK_1: backup set complete, elapsed time: 00:00:03
Finished backup at 2026-12-16 14:30:13

Starting backup at 2026-12-16 14:30:13
current log archived
using channel ORA_DISK_1
channel ORA_DISK_1: starting archived log backup set
channel ORA_DISK_1: specifying archived log(s) in backup set
input archived log thread=1 sequence=2 RECID=2 STAMP=1252161013
channel ORA_DISK_1: starting piece 1 at 2026-12-16 14:30:13
channel ORA_DISK_1: finished piece 1 at 2026-12-16 14:30:14
piece handle=/opt/oracle/product/26ai/dbhomeFree/dbs/03l38tfl_3_1_1 tag=TAG20261216T143013 comment=NONE
channel ORA_DISK_1: backup set complete, elapsed time: 00:00:01
Finished backup at 2026-12-16 14:30:14

Starting Control File and SPFILE Autobackup at 2026-12-16 14:30:14
piece handle=/opt/oracle/product/26ai/dbhomeFree/dbs/c-1518998245-20261216-00 comment=NONE
Finished Control File and SPFILE Autobackup at 2026-12-16 14:30:15
```

The files of the PDB, the archived logs before and after, and the control file with the `spfile` (autobackup) were copied.

```text
LIST BACKUP SUMMARY;
```

```text
RMAN> LIST BACKUP SUMMARY;
using target database control file instead of recovery catalog

List of Backups
===============
Key     TY LV S Device Type Completion Time     #Pieces #Copies Compressed Tag
------- -- -- - ----------- ------------------- ------- ------- ---------- ---
1       B  A  A DISK        2026-12-16 14:30:09 1       1       NO         TAG20261216T143009
2       B  F  A DISK        2026-12-16 14:30:11 1       1       NO         TAG20261216T143010
3       B  A  A DISK        2026-12-16 14:30:13 1       1       NO         TAG20261216T143013
4       B  F  A DISK        2026-12-16 14:30:15 1       1       NO         TAG20261216T143014
```

`B` is a backup set, `F` a full backup, `A` in the `LV` column archived logs.

## What to remember

- RMAN makes physical backups
- `ARCHIVELOG` is a must
- `RESTORE`, then `RECOVER`
- Data Pump moves logically
- Flashback against human errors
- Rehearse recovery

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Backup and Recovery User's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/bradv/index.html)
- [Database Utilities: Oracle Data Pump](https://docs.oracle.com/en/database/oracle/oracle-database/26/sutil/oracle-data-pump.html)
