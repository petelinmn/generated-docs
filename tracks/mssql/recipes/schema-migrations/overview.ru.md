---
title: "Миграции схемы"
lang: ru
track: mssql
kind: recipe
doc: overview
slug: schema-migrations
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Миграции схемы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Изменения схемы как код: по порядку, один раз и без остановки приложения.

## Ключевые идеи

- Версии в таблице.
- Блокировка от одновременного запуска.
- Расширить, перевести, сузить.

## Минимальный пример

```sql
EXEC sp_getapplock @Resource = 'migrations', @LockMode = 'Exclusive';
```

## Когда применять, а когда нет

- ✅ Любая база, живущая дольше одного запуска.
- ❌ Ручные правки production.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | таблица версий |
| [2. Production](advanced.ru.md) | без простоя, подвохи DDL |
| [3. Масштаб](expert.ru.md) | инструменты и блокировки |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql schema-migrations level 6` |

## Связанные материалы

- Пререквизиты: [DDL](../../modules/03-data-modeling-ddl/overview.ru.md)
- Рядом: [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
