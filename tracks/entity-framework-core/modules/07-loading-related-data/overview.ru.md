---
title: "Загрузка связанных данных"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 07-loading-related-data
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Загрузка связанных данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Навигационные свойства сами не заполняются: EF Core загружает связанные данные только по вашей команде. Есть три способа: жадная загрузка (`Include`), явная (`Entry().Load()`) и ленивая (прокси). Главная задача — получать нужные данные минимальным числом запросов и не словить проблему N+1.

## Ключевые идеи

- **`Include` / `ThenInclude`** — жадная загрузка одним запросом с `JOIN`.
- **Явная загрузка:** `Entry(e).Collection(...).Load()` — когда решение принимается уже после первого запроса.
- **Ленивая загрузка** требует прокси и `virtual`-навигаций и легко даёт N+1.
- **Проблема N+1:** один запрос списка плюс по запросу на элемент; лечится `Include`, проекцией или агрегатом.
- **Декартов взрыв:** несколько коллекций в одном запросе умножают строки; `AsSplitQuery` делит запрос.
- **Фильтруемый `Include`:** `Include(c => c.Orders.Where(...))`.
- **`AutoInclude`** подключает навигацию всегда, `IgnoreAutoIncludes()` отключает.

## Минимальный пример

```csharp
var ada = context.Customers
    .Include(c => c.Orders).ThenInclude(o => o.Lines)
    .Single(c => c.Name == "Ada");   // 1 command, 3 lines in 2 orders
```

## Когда использовать и когда нет

- ✅ `Include` — когда нужны сущности целиком и их связи.
- ✅ Проекция (`Select`) — когда нужны только некоторые поля: она эффективнее.
- ❌ Ленивая загрузка в циклах и в веб-запросах.
- ❌ `Include` всего подряд «на всякий случай».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `Include`, `ThenInclude`, явная загрузка, число команд |
| [2. Продвинутая](advanced.ru.md) | N+1, `AsSplitQuery`, ленивая загрузка, `AutoInclude` |
| [3. Экспертная](expert.ru.md) | как строится запрос с `Include`, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/`  |

## Связанные материалы

- Дальше: [08 · Отслеживание изменений](../08-change-tracking/overview.ru.md)
- Предыдущий модуль: [Миграции](../06-migrations/overview.ru.md)
- [SQL — соединения JOIN](../../../sql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [06 · Стратегии загрузки (SQLAlchemy)](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
