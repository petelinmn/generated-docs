---
title: "Data Guard: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что готовят на основной базе

```sql
SELECT log_mode, force_logging FROM v$database;
SELECT name, value FROM v$parameter
WHERE name IN ('db_unique_name', 'log_archive_config', 'log_archive_dest_2', 'standby_file_management')
ORDER BY name;
```

```text
LOG_MODE     FORCE_LOGGING
------------ ---------------------------------------
ARCHIVELOG   YES

NAME                                          VALUE
--------------------------------------------- --------------------
db_unique_name                                FREE
log_archive_config
log_archive_dest_2
standby_file_management                       MANUAL
```

Нужны `ARCHIVELOG` и `FORCE LOGGING`, уникальные `db_unique_name`, адрес доставки redo (`log_archive_dest_2`), standby redo logs и файл паролей.

```sql
SELECT dest_name, status, target FROM v$archive_dest WHERE dest_id <= 2;
```

```text
DEST_NAME
---------------------------------------------------------------------------------------------------------------------------------------
STATUS     TARGET
---------- ----------------
LOG_ARCHIVE_DEST_1
VALID      PRIMARY

LOG_ARCHIVE_DEST_2
INACTIVE   PRIMARY
```

## Режимы защиты

| Режим | Фиксация ждёт standby | Потери при отказе | Если standby недоступен |
|---|---|---|---|
| Maximum Performance | нет | возможны последние транзакции | работа продолжается |
| Maximum Availability | да, синхронно | обычно нет | временно асинхронно |
| Maximum Protection | да | нет | основная база останавливается |

## Переключение через брокер

```text
dgmgrl sys@primary
DGMGRL> SHOW CONFIGURATION;
DGMGRL> VALIDATE DATABASE standby_db;
DGMGRL> SWITCHOVER TO standby_db;
DGMGRL> FAILOVER TO standby_db;
```

## Частые ошибки

- Переключение ни разу не репетировали.
- Приложение подключается по имени хоста, а не по сервису роли.
- Не следят за отставанием применения.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Data Guard Concepts and Administration](https://docs.oracle.com/en/database/oracle/oracle-database/26/sbydb/index.html)
- [Data Guard Broker](https://docs.oracle.com/en/database/oracle/oracle-database/26/dgbkr/index.html)
