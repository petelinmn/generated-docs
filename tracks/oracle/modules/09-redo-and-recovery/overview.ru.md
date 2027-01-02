---
title: "Redo и восстановление"
lang: ru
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

# Redo и восстановление

🌐 **Русский** · [English](overview.en.md)

## Коротко

Любое изменение сначала записывается в **redo log**; `COMMIT` завершается, когда redo на диске. После сбоя экземпляр повторяет изменения из журнала и откатывает незафиксированные по undo. В режиме `ARCHIVELOG` заполненные журналы копируются и позволяют восстановить базу на любой момент.

## Ключевые идеи

- Сначала журнал, потом данные
- `COMMIT` ждёт redo
- Восстановление: повторить, затем откатить
- `ARCHIVELOG` обязателен в бою
- Redo мультиплексируют
- Частые фиксации дороги

## Минимальный пример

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

## Когда это нужно

- **Нужно:** понимать цену записи и план восстановления.
- **Обязательно:** администраторам и авторам пакетных загрузок.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | группы журналов, режим архива, файлы |
| [2. Продвинутая](advanced.ru.md) | объём redo, фиксации, восстановление экземпляра |
| [3. Экспертная](expert.ru.md) | путь изменения, `NOLOGGING`, ожидания |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: секционирование](../08-partitioning/overview.ru.md)
- [Следующий модуль: диагностика](../10-performance-diagnostics/overview.ru.md)
- [Резервное копирование и RMAN](../11-backup-and-rman/overview.ru.md)
- [Устройство баз данных: WAL и восстановление](../../../databases-internals/modules/04-wal-and-recovery/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
