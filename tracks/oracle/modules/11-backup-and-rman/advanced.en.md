---
title: "Backup and RMAN: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Backup and RMAN: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Losing a file and recovering

The initial state:

```text
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE USER learn IDENTIFIED BY <password> DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
CREATE TABLE learn.orders (id NUMBER PRIMARY KEY, total NUMBER);
INSERT INTO learn.orders SELECT level, level * 10 FROM dual CONNECT BY level <= 1000;
COMMIT;
SELECT log_mode FROM v$database;
```

```text
BACKUP PLUGGABLE DATABASE FREEPDB1 PLUS ARCHIVELOG;
```

New rows arrived after the backup:

```text
ALTER SESSION SET CONTAINER = FREEPDB1;

INSERT INTO learn.orders SELECT 1000 + level, 1 FROM dual CONNECT BY level <= 5;
COMMIT;
SELECT COUNT(*) AS rows_now FROM learn.orders;
```

```text
Session altered.

5 rows created.

Commit complete.

  ROWS_NOW
----------
      1005
```

A data file is deleted (only in a study container):

```text
rm /opt/oracle/oradata/FREE/FREEPDB1/users01.dbf
```

```text
ALTER SESSION SET CONTAINER = FREEPDB1;

ALTER SYSTEM FLUSH BUFFER_CACHE;
SELECT COUNT(total) FROM learn.orders;
ALTER TABLESPACE users OFFLINE IMMEDIATE;
```

```text
Session altered.

System altered.

SELECT COUNT(total) FROM learn.orders
                               *
ERROR at line 1:
ORA-01116: error in opening database file 15
ORA-01110: data file 15: '/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf'
ORA-27041: unable to open file
Linux-x86_64 Error: 2: No such file or directory
Additional information: 3
Help: https://docs.oracle.com/error-help/db/ora-01116/

Tablespace altered.
```

Recovering the tablespace without stopping the rest of the database:

```text
RESTORE TABLESPACE FREEPDB1:users;
RECOVER TABLESPACE FREEPDB1:users;
```

```text
RMAN> RESTORE TABLESPACE FREEPDB1:users;
Starting restore at 2026-12-16 14:30:18
using target database control file instead of recovery catalog
allocated channel: ORA_DISK_1
channel ORA_DISK_1: SID=42 device type=DISK

channel ORA_DISK_1: starting datafile backup set restore
channel ORA_DISK_1: specifying datafile(s) to restore from backup set
channel ORA_DISK_1: restoring datafile 00015 to /opt/oracle/oradata/FREE/FREEPDB1/users01.dbf
channel ORA_DISK_1: reading from backup piece /opt/oracle/product/26ai/dbhomeFree/dbs/02i38tfi_2_1_1
channel ORA_DISK_1: piece handle=/opt/oracle/product/26ai/dbhomeFree/dbs/02i38tfi_2_1_1 tag=TAG20261216T143010
channel ORA_DISK_1: restored backup piece 1
channel ORA_DISK_1: restore complete, elapsed time: 00:00:01
Finished restore at 2026-12-16 14:30:20

RMAN> RECOVER TABLESPACE FREEPDB1:users;
Starting recover at 2026-12-16 14:30:20
using channel ORA_DISK_1

starting media recovery
media recovery complete, elapsed time: 00:00:01

Finished recover at 2026-12-16 14:30:21
```

```text
ALTER SESSION SET CONTAINER = FREEPDB1;

ALTER TABLESPACE users ONLINE;
SELECT COUNT(*) AS rows_after_recovery FROM learn.orders;
```

```text
Session altered.

Tablespace altered.

ROWS_AFTER_RECOVERY
-------------------
               1005
```

All 1005 rows are there: `RESTORE` brought the file from the backup, `RECOVER` applied changes from the logs, including those made after the backup.

## Checking a backup

```text
RESTORE PLUGGABLE DATABASE FREEPDB1 VALIDATE;
```

```text
RMAN> RESTORE PLUGGABLE DATABASE FREEPDB1 VALIDATE;
Starting restore at 2026-12-16 14:30:22
using target database control file instead of recovery catalog
allocated channel: ORA_DISK_1
channel ORA_DISK_1: SID=44 device type=DISK

channel ORA_DISK_1: starting validation of datafile backup set
channel ORA_DISK_1: reading from backup piece /opt/oracle/product/26ai/dbhomeFree/dbs/02i38tfi_2_1_1
channel ORA_DISK_1: piece handle=/opt/oracle/product/26ai/dbhomeFree/dbs/02i38tfi_2_1_1 tag=TAG20261216T143010
channel ORA_DISK_1: restored backup piece 1
channel ORA_DISK_1: validation complete, elapsed time: 00:00:01
Finished restore at 2026-12-16 14:30:23
```

`VALIDATE` reads the backup and checks blocks without restoring anything.

## Common mistakes

- Backups on the same disk as the database.
- No check by restoring.
- Archived logs removed by hand, breaking the chain.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Backup and Recovery User's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/bradv/index.html)
- [Database Utilities: Oracle Data Pump](https://docs.oracle.com/en/database/oracle/oracle-database/26/sutil/oracle-data-pump.html)
