---
title: "Резервное копирование и RMAN: базовая теория"
lang: ru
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

# Резервное копирование и RMAN: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Redo и восстановление](../09-redo-and-recovery/basics.ru.md) · **Время:** ~4 ч

Модуль о копиях и восстановлении. RMAN и Data Pump нет в образе `latest-lite`, поэтому примеры выполнены в полном образе `container-registry.oracle.com/database/free:latest`, в одноразовом контейнере. **Один из шагов удаляет файл данных — выполняйте его только в таком контейнере.** Вывод скопирован из запуска на Oracle AI Database 26ai Free 23.26. Шаги выполняются по порядку: следующий опирается на результат предыдущих.

## Подготовка

Программы `rman` нет в облегчённом образе `latest-lite`: для этого модуля нужен полный образ `container-registry.oracle.com/database/free:latest` (около 7 ГБ на диске). Весь путь по шагам — в [практикуме](practice.ru.md).

Команды SQL выполняются в SQL\*Plus под `SYSDBA`, команды RMAN — после `rman target /` внутри контейнера.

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

Нужен режим `ARCHIVELOG`, иначе копировать открытую базу нельзя.

## Копия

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

Скопированы файлы PDB, архивные журналы до и после, а также управляющий файл и `spfile` (autobackup).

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

`B` — backup set, `F` — полная копия, `A` в столбце `LV` — архивные журналы.

## Что запомнить

- RMAN — физические копии
- `ARCHIVELOG` обязателен
- `RESTORE`, затем `RECOVER`
- Data Pump — логический перенос
- Flashback от человеческих ошибок
- Репетируйте восстановление

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Backup and Recovery User's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/bradv/index.html)
- [Database Utilities: Oracle Data Pump](https://docs.oracle.com/en/database/oracle/oracle-database/26/sutil/oracle-data-pump.html)
