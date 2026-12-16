---
title: "Резервное копирование и RMAN: экспертная теория"
lang: ru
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

# Резервное копирование и RMAN: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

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

Data Pump работает на сервере: файлы лежат в каталоге базы (`DIRECTORY`), а не на клиенте. `remap_schema` переносит объекты в другую схему. Это логическая копия на момент выгрузки: докатить на неё журналы нельзя.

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

Удалённая таблица лежит в корзине (recycle bin). Ещё есть `FLASHBACK TABLE … TO TIMESTAMP` (по undo, нужен `ROW MOVEMENT`), Flashback Query и Flashback Database (по отдельным журналам).

## Восстановление на момент времени

```text
RUN {
  SET UNTIL TIME "TO_DATE('2026-12-16 14:00:00', 'YYYY-MM-DD HH24:MI:SS')";
  RESTORE PLUGGABLE DATABASE freepdb1;
  RECOVER PLUGGABLE DATABASE freepdb1;
}
ALTER PLUGGABLE DATABASE freepdb1 OPEN RESETLOGS;
```

> ⚠️ Проверить: восстановление на момент времени здесь не запускалось. Перед ним PDB закрывают, после открывают с `RESETLOGS`.

## Справочник

| Команда RMAN | Действие |
|---|---|
| `BACKUP DATABASE PLUS ARCHIVELOG` | база и журналы |
| `BACKUP INCREMENTAL LEVEL 1` | только изменённые блоки |
| `LIST BACKUP SUMMARY` | что есть |
| `REPORT NEED BACKUP`, `REPORT OBSOLETE` | чего не хватает, что лишнее |
| `DELETE OBSOLETE` | удалить по политике |
| `RESTORE`, `RECOVER` | вернуть файлы и докатить |
| `RESTORE … VALIDATE` | проверить копию |
| `RECOVER … BLOCK` | восстановить блок |

| Средство | От чего защищает |
|---|---|
| RMAN | потеря файлов, носителя, порча блоков |
| Data Pump | перенос, выборочный возврат объектов |
| Flashback | ошибочное удаление и изменение |
| Data Guard | отказ сервера или площадки |

| Метрика | Вопрос |
|---|---|
| RPO | сколько данных можно потерять |
| RTO | как долго можно восстанавливаться |

## Подвохи

### Подвох 1. Копия на том же диске

Здесь RMAN положил части в `$ORACLE_HOME/dbs` (FRA не настроена). В рабочей базе задают отдельное место.

### Подвох 2. `DROP` мимо корзины

`DROP TABLE … PURGE` и усечение (`TRUNCATE`) корзиной не вернуть.

### Подвох 3. Export — не backup

Изменения после выгрузки потеряны; таблицы без `FLASHBACK_SCN` выгружаются не на один момент.

## Чек-лист code review

- [ ] Заданы RPO и RTO
- [ ] Копии и архивы вне сервера базы
- [ ] Есть политика хранения и `DELETE OBSOLETE`
- [ ] Восстановление регулярно репетируется
- [ ] Мониторятся неудачные копии
- [ ] Защищены пароли и файлы дампов

## Вопросы с собеседований

**1. `RESTORE` против `RECOVER`?**

<details><summary>Ответ</summary>

Вернуть файлы из копии против применения журналов.

</details>

**2. Полная и инкрементная копия?**

<details><summary>Ответ</summary>

Все используемые блоки против изменённых с прошлой копии.

</details>

**3. Зачем `ARCHIVELOG`?**

<details><summary>Ответ</summary>

Горячие копии и восстановление на момент.

</details>

**4. Что такое `OPEN RESETLOGS`?**

<details><summary>Ответ</summary>

Открытие с новой веткой журналов после неполного восстановления.

</details>

**5. Подвох: достаточно ли `expdp` ежедневно?**

<details><summary>Ответ</summary>

Обычно нет: потери до суток и долгий импорт.

</details>

**6. Что делает `VALIDATE`?**

<details><summary>Ответ</summary>

Проверяет читаемость копии.

</details>

**7. Что такое FRA?**

<details><summary>Ответ</summary>

Fast Recovery Area: управляемое место для копий и журналов.

</details>

**8. Как вернуть удалённую таблицу?**

<details><summary>Ответ</summary>

`FLASHBACK TABLE … TO BEFORE DROP`.

</details>

**9. Где лежат файлы Data Pump?**

<details><summary>Ответ</summary>

В каталоге на сервере.

</details>

**10. Что такое RPO и RTO?**

<details><summary>Ответ</summary>

Допустимая потеря данных и время восстановления.

</details>

## Шпаргалка

```text
ARCHIVELOG
BACKUP PLUGGABLE DATABASE p PLUS ARCHIVELOG;
tablespace: offline -> RESTORE -> RECOVER -> online
RESTORE ... VALIDATE
expdp/impdp = logical, not a backup
FLASHBACK TABLE t TO BEFORE DROP
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Backup and Recovery User's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/bradv/index.html)
- [Database Utilities: Oracle Data Pump](https://docs.oracle.com/en/database/oracle/oracle-database/26/sutil/oracle-data-pump.html)
