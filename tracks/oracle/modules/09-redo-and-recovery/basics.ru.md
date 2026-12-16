---
title: "Redo и восстановление: базовая теория"
lang: ru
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

# Redo и восстановление: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции и undo](../03-transactions-and-undo/basics.ru.md), [Архитектура Oracle](../01-architecture/basics.ru.md) · **Время:** ~3 ч

Модуль о журнале повтора и о том, что происходит при сбое. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Группы журналов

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

Журналы заполняются по кругу: заполнилась группа — **переключение** на следующую. `CURRENT` пишется сейчас, `ACTIVE` ещё нужна для восстановления экземпляра, `INACTIVE` свободна. В режиме `ARCHIVELOG` группу нельзя перезаписать, пока она не заархивирована. `FORCE_LOGGING` заставляет журналировать даже операции с `NOLOGGING`.

## Где лежат файлы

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

Управляющий файл хранит структуру базы и номера изменений; его копий должно быть несколько на разных дисках. То же относится к членам групп журналов (здесь по одному — для учебного стенда это нормально, для рабочего нет).

## Что запомнить

- Сначала журнал, потом данные
- `COMMIT` ждёт redo
- Восстановление: повторить, затем откатить
- `ARCHIVELOG` обязателен в бою
- Redo мультиплексируют
- Частые фиксации дороги

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Physical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/physical-storage-structures.html)
- [Administrator's Guide: Managing the Redo Log](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/managing-the-redo-log.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
