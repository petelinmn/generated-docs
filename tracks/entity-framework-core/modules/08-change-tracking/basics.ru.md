---
title: "Отслеживание изменений: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Отслеживание изменений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [сохранение данных](../04-saving-data/basics.ru.md) и [загрузку связанных данных](../07-loading-related-data/basics.ru.md). Код: [Ex02_Identity.cs](code/Examples/Ex02_Identity.cs), [Ex04_NoTracking.cs](code/Examples/Ex04_NoTracking.cs).

## Что хранит трекер

Каждая сущность, возвращённая запросом, добавленная или присоединённая, получает запись (`EntityEntry`) с состоянием и снимком исходных значений.

```csharp
context.Products.ToList();
context.ChangeTracker.Entries().Count();   // 6
```

С `AsNoTracking()` записей нет: `0` (проверено).

## Идентичность

В пределах одного контекста строка таблицы — один объект:

```csharp
var first  = context.Products.Single(p => p.Name == "Robot");
var second = context.Products.Single(p => p.Name == "Robot");
ReferenceEquals(first, second);   // true; in another context: false
```

Запрос идёт в базу снова, но вместо нового объекта возвращается уже отслеживаемый. Поэтому **повторный запрос не перезаписывает ваши несохранённые изменения**: после `robot.Price = 99m` повторное чтение даёт `99`, а `OriginalValue` остаётся `25`.

## Find

`Find(key)` сначала смотрит в трекер и только потом идёт в базу: два вызова `Find(1)` — одна команда (проверено).

## Состояния после правок

Загружены 6 товаров, один изменён, один удалён, один добавлен — `DetectChanges` даёт `Unchanged: 4`, `Modified: 1`, `Deleted: 1`, `Added: 1`. По этому набору `SaveChanges` строит команды ([сохранение данных](../04-saving-data/expert.ru.md)).

## AsNoTracking

```csharp
var products = context.Products.AsNoTracking().ToList();
```

Быстрее и экономнее по памяти, но изменения таких объектов `SaveChanges` не видит: `robot.Price = 99m` → `SaveChanges()` вернул `0`, в базе осталось `25`. Правило: чтение — без трекера, изменение — с ним.

Режим можно задать для контекста: `ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking`; тогда отслеживание включает `AsTracking()`: `(0, 6)`.

## Частые ошибки

- ❌ Менять сущности из `AsNoTracking` и ждать сохранения → ✅ загрузите с трекером либо используйте `Update`/`Attach`.
- ❌ Один контекст на всё приложение → ✅ контекст на единицу работы.
- ❌ Думать, что повторный запрос обновит объект → ✅ используйте `Reload`.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)

## Источники

- [Change Tracking in EF Core](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Accessing Tracked Entities](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
