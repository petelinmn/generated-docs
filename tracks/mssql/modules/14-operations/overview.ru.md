---
title: "Эксплуатация"
lang: ru
track: mssql
kind: module
doc: overview
slug: 14-operations
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Эксплуатация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Регулярное обслуживание, наблюдение через DMV и спокойный разбор инцидентов.

## Ключевые идеи

- Копии и `CHECKDB`.
- DMV показывают текущее состояние.
- `tempdb` общая для всех.
- Не перезапускать, не собрав данные.

## Минимальный пример

```sql
SELECT session_id, blocking_session_id, wait_type FROM sys.dm_exec_requests;
```

## Когда применять, а когда нет

- ✅ Для любого сервера, за который вы отвечаете.
- ❌ В управляемых облачных сервисах часть задач берёт провайдер.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | регулярные задачи |
| [2. Продвинутая теория](advanced.ru.md) | DMV, tempdb, журнал ошибок |
| [3. Экспертная теория](expert.ru.md) | настройки, подвохи, инциденты |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 14 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [резервные копии](../12-backups-and-recovery/overview.ru.md)
- Рядом: [производительность](../09-performance-plans/overview.ru.md), [высокая доступность](../11-high-availability/overview.ru.md)
- Аналог: [PostgreSQL: эксплуатация](../../../postgresql/modules/14-operations/overview.ru.md)
