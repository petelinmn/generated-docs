---
title: "Data Guard"
lang: ru
track: oracle
kind: module
doc: overview
slug: 12-data-guard
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Data Guard** держит резервную базу (standby), получающую redo основной и применяющую его. При отказе или обслуживании роль переносится: **switchover** — плановый обмен без потерь, **failover** — аварийный. Режим защиты определяет, чем платить за сохранность: задержкой фиксации или риском потерять последние транзакции. Data Guard входит в Enterprise Edition; в Free его нет.

## Ключевые идеи

- Standby применяет redo основной
- Switchover плановый, failover аварийный
- Режим защиты — компромисс
- `FORCE LOGGING` обязателен
- Репетируйте переключение
- Не заменяет backup

## Минимальный пример

```sql
SELECT database_role, open_mode, protection_mode, switchover_status FROM v$database;
```

```text
DATABASE_ROLE    OPEN_MODE    PROTECTION_MODE      SWITCHOVER_STATUS
---------------- ------------ -------------------- --------------------
PRIMARY          READ WRITE   MAXIMUM PERFORMANCE  NOT ALLOWED
```

## Когда это нужно

- **Нужно:** когда отказ сервера или площадки недопустим.
- **Не заменяет:** резервные копии.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | идея, виды standby, роль базы |
| [2. Продвинутая](advanced.ru.md) | подготовка, режимы, брокер |
| [3. Экспертная](expert.ru.md) | транспорт, наблюдение, возврат после failover |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: RMAN](../11-backup-and-rman/overview.ru.md)
- [Следующий модуль: RAC и доступность](../13-rac-and-availability/overview.ru.md)
- [PostgreSQL: репликация](../../../postgresql/modules/11-replication-ha/overview.ru.md)
- [Распределённые системы: репликация](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
