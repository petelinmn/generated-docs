---
title: "Отслеживание изменений"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 08-change-tracking
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Отслеживание изменений

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трекер изменений (`ChangeTracker`) хранит все загруженные и добавленные сущности, их состояния и снимки исходных значений. Именно по нему `SaveChanges` решает, что записать. Трекер даёт идентичность (одна строка — один объект на контекст), но стоит памяти и времени: для чтения его отключают.

## Ключевые идеи

- **Состояния:** `Detached`, `Unchanged`, `Added`, `Modified`, `Deleted`.
- **Идентичность:** одна строка в одном контексте — один объект.
- **Снимок:** `DetectChanges` сравнивает текущие значения с исходными.
- **`AsNoTracking`** — запрос без трекера для чтения.
- **Значения:** `OriginalValue`, `CurrentValue`, `GetDatabaseValues`, `SetValues`, `Reload`.
- **События:** `Tracked` и `StateChanged`.
- **Долгоживущий контекст растёт:** `ChangeTracker.Clear()` или короткие контексты.

## Минимальный пример

```csharp
var robot = context.Products.Single(p => p.Name == "Robot");
robot.Price = 27m;
context.ChangeTracker.DetectChanges();
var price = context.Entry(robot).Property(p => p.Price);
// price.OriginalValue == 25, price.CurrentValue == 27, price.IsModified == true
```

## Когда использовать и когда нет

- ✅ Трекер — для сценариев «загрузили, изменили, сохранили».
- ✅ `AsNoTracking` — для отчётов и API на чтение.
- ❌ Один контекст на всё приложение: трекер разрастается и устаревает.
- ❌ Изменять сущности, полученные через `AsNoTracking`, и ждать сохранения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | состояния, идентичность, `Find`, `AsNoTracking` |
| [2. Продвинутая](advanced.ru.md) | значения свойств, `SetValues`, `Reload`, события, идентичность без трекера |
| [3. Экспертная](expert.ru.md) | как работает `DetectChanges`, стоимость, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/`  |

## Связанные материалы

- Дальше: [09 · Конкурентный доступ](../09-concurrency/overview.ru.md)
- Предыдущий модуль: [Загрузка связанных данных](../07-loading-related-data/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [04 · Сессия (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.ru.md)
