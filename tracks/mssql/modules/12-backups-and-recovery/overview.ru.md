---
title: "Резервные копии и восстановление"
lang: ru
track: mssql
kind: module
doc: overview
slug: 12-backups-and-recovery
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Резервные копии и восстановление

🌐 **Русский** · [English](overview.en.md)

## Коротко

Полные, разностные и копии журнала позволяют вернуть базу, в том числе на заданный момент.

## Ключевые идеи

- Модель восстановления определяет возможности.
- Копия без проверки восстановлением — не копия.
- Журнал в `FULL` надо копировать.

## Минимальный пример

```sql
BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/full.bak' WITH INIT, CHECKSUM;
```

## Когда применять, а когда нет

- ✅ Всегда для данных, которые жалко.
- ❌ `SIMPLE` там, где потеря за период между копиями недопустима.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модели и первая копия |
| [2. Продвинутая теория](advanced.ru.md) | цепочка и восстановление на момент |
| [3. Экспертная теория](expert.ru.md) | параметры, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 12 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [транзакции](../06-transactions/overview.ru.md)
- Дальше: [высокая доступность](../11-high-availability/overview.ru.md), [безопасность](../13-security/overview.ru.md)
- Аналог: [PostgreSQL: резервные копии](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)
