---
title: "Перехватчики и аудит: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Перехватчики и аудит: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [сохранение данных](../04-saving-data/basics.ru.md) и [отслеживание изменений](../08-change-tracking/basics.ru.md). Код: [Ex01_Interceptors.cs](code/Examples/Ex01_Interceptors.cs), модель — [Notes.cs](code/Examples/Notes.cs).

## Зачем перехватчики

Правила вроде «у каждой строки есть время создания» легко забыть в одном из сотни мест, где вызывается `SaveChanges`. Перехватчик (interceptor) — класс, который EF Core вызывает сам в нужный момент; его регистрируют один раз в параметрах контекста:

```csharp
optionsBuilder.AddInterceptors(new AuditStampInterceptor(TimeProvider.System));
```

Для сохранения базовый класс — `SaveChangesInterceptor`: методы `SavingChanges` (до записи) и `SavedChanges` (после), у каждого есть асинхронная пара. В `eventData.Context` лежит контекст, откуда берут `ChangeTracker`.

## Метки времени

Интерфейс `IAuditable` с `CreatedAt` и `UpdatedAt`, а перехватчик ставит их из `TimeProvider` (в тестах его заменяют управляемыми часами):

```csharp
foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
{
    if (entry.State == EntityState.Added) { entry.Entity.CreatedAt = now; entry.Entity.UpdatedAt = now; }
    else if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = now;
}
```

Проверено: после добавления в 10:00 первого января и правки на следующий день `CreatedAt` остался `2026-01-01 10:00`, `UpdatedAt` стал `2026-01-02 10:00`.

## Мягкое удаление

Вместо `DELETE` строка помечается флагом. Перехватчик превращает состояние `Deleted` в `Modified` и ставит `IsDeleted`:

```csharp
entry.State = EntityState.Modified;
entry.Entity.IsDeleted = true;
entry.Entity.DeletedAt = now;
```

Чтобы помеченные строки не попадали в запросы, на сущность вешают [глобальный фильтр](../11-advanced-modeling/basics.ru.md): `HasQueryFilter("SoftDelete", n => !n.IsDeleted)`. Проверено: после `Remove` обычный запрос вернул `["keep"]`, а запрос с `IgnoreQueryFilters(["SoftDelete"])` — `["keep", "drop"]`; у удалённой сущности `IsDeleted` равен `True`.

## Что перехватчик делает не всегда

- `SaveChangesInterceptor` не вызывается для `ExecuteUpdate` и `ExecuteDelete`: они идут мимо `SaveChanges` (подробнее — в [экспертном уровне](expert.ru.md)).
- Регистрируется он для типа контекста целиком, а не для отдельных запросов.

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md): журнал аудита, арендаторы, команды, события.
- [Сохранение данных](../04-saving-data/basics.ru.md).
- [Продвинутое моделирование](../11-advanced-modeling/basics.ru.md): глобальные фильтры.

## Источники

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [Global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
