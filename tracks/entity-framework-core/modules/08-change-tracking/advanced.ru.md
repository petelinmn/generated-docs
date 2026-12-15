---
title: "Отслеживание изменений: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Отслеживание изменений: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_Values.cs](code/Examples/Ex03_Values.cs), [Ex04_NoTracking.cs](code/Examples/Ex04_NoTracking.cs).

## Значения свойств

```csharp
var price = context.Entry(robot).Property(p => p.Price);
price.OriginalValue;   // 25
price.CurrentValue;    // 27
price.IsModified;      // true after DetectChanges
```

Результат запуска: `(25, 27, True)`. Какие свойства изменены: `Entry(e).Properties.Where(p => p.IsModified)` → `["Price", "Stock"]`, если менялись цена и остаток.

## SetValues: DTO на сущность

```csharp
context.Entry(robot).CurrentValues.SetValues(dto);
```

`SetValues` копирует значения из объекта того же типа или словаря. Отмечаются изменёнными только действительно отличающиеся: при смене цены `IsModified` у одного столбца, и `UPDATE` содержит только `"Price"` (проверено). Это безопасный способ применить входящие данные к загруженной сущности.

## Значения в базе: GetDatabaseValues и Reload

- `GetDatabaseValues()` читает строку из базы, не трогая отслеживаемый объект: при цене `100` в базе объект хранит `25`, а `GetDatabaseValues()["Price"]` вернёт `100`. Основа обработки конфликтов ([модуль 09](../../overview.ru.md#часть-2-продвинутые-темы)).
- `Reload()` перечитывает строку в объект и сбрасывает изменения: `(99, 25, Unchanged)`.

## Идентичность без трекера

```csharp
orders.AsNoTracking().Include(o => o.Customer)   // 5 customer instances for 5 orders
orders.AsNoTrackingWithIdentityResolution().Include(o => o.Customer)   // 3
```

Без трекера один и тот же клиент материализуется заново для каждого заказа. `AsNoTrackingWithIdentityResolution` держит на время запроса внутреннюю таблицу и возвращает по объекту на строку, но результат всё равно не отслеживается.

## События

```csharp
context.ChangeTracker.Tracked += (_, e) => ...;        // an entity became tracked
context.ChangeTracker.StateChanged += (_, e) => ...;   // OldState -> NewState
```

В примере загрузка одного товара вызвала `Tracked` один раз; `SaveChanges` после правки дал переходы `Unchanged->Modified`, `Modified->Unchanged`. Загрузка запросом событие `StateChanged` не порождает — для неё есть `Tracked`.

## Лучшие практики

- Чтение — `AsNoTracking`; для отчётов с `Include` — `AsNoTrackingWithIdentityResolution`.
- Для входящих DTO — `SetValues` на загруженной сущности.
- Короткие контексты; в долгоживущих — `ChangeTracker.Clear()`.
- События — для журнала и отладки, не для бизнес-логики.

## Частые ошибки

- ❌ Использовать `Entry(e).State` для проверки изменений без понимания `DetectChanges` → ✅ см. [экспертную теорию](expert.ru.md).
- ❌ Ждать от `AsNoTracking` + `Include` общих экземпляров → ✅ нужен `...WithIdentityResolution`.
- ❌ Строить логику на событиях `StateChanged` для загрузки → ✅ используйте `Tracked`.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)

## Источники

- [Accessing Tracked Entities](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
- [Change Tracking Events](https://learn.microsoft.com/en-us/ef/core/change-tracking/events)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
