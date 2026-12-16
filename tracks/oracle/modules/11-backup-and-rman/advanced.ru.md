---
title: "Резервное копирование и RMAN: продвинутая теория"
lang: ru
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

# Резервное копирование и RMAN: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Потеря файла и восстановление

Начальное состояние:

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

После копии пришли новые строки:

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

Файл данных удаляется (только в учебном контейнере):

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

Восстановление табличного пространства без остановки остальной базы:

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

Все 1005 строк на месте: `RESTORE` вернул файл из копии, `RECOVER` применил изменения из журналов, включая сделанные после копии.

## Проверка копии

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

`VALIDATE` читает копию и проверяет блоки, ничего не восстанавливая.

## Частые ошибки

- Копии на том же диске, что и база.
- Нет проверки восстановлением.
- Архивные журналы удаляются руками, и цепочка рвётся.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Backup and Recovery User's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/bradv/index.html)
- [Database Utilities: Oracle Data Pump](https://docs.oracle.com/en/database/oracle/oracle-database/26/sutil/oracle-data-pump.html)
