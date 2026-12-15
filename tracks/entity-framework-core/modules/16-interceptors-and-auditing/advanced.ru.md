---
title: "Перехватчики и аудит: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Перехватчики и аудит: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Код: [Ex01_Interceptors.cs](code/Examples/Ex01_Interceptors.cs), [Ex02_CommandsAndEvents.cs](code/Examples/Ex02_CommandsAndEvents.cs), [Interceptors.cs](code/Examples/Interceptors.cs).

## Журнал аудита в той же транзакции

Перехватчик может добавить в контекст новые сущности: они сохранятся тем же `SaveChanges`, то есть данные и запись аудита появятся вместе или не появятся вовсе:

```csharp
foreach (var entry in context.ChangeTracker.Entries<Note>())
{
    string changes = entry.State switch
    {
        EntityState.Added => $"Title={entry.Property(n => n.Title).CurrentValue}",
        EntityState.Deleted => $"Title={entry.Property(n => n.Title).OriginalValue}",
        _ => string.Join(", ", entry.Properties.Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue))
                 .Select(p => $"{p.Metadata.Name}: {p.OriginalValue} -> {p.CurrentValue}")),
    };
    entries.Add(new AuditEntry { Entity = nameof(Note), Key = ..., Action = entry.State.ToString(), Changes = changes });
}
context.Set<AuditEntry>().AddRange(entries);
```

Результат для «добавить, переименовать, удалить» с перехватчиками `SoftDelete → AuditStamp → AuditLog` (в таком порядке):

```text
Added - Title=draft
Modified 1 Title: draft -> final, UpdatedAt: 01/01/2026 10:00:00 -> 01/01/2026 11:00:00
Modified 1 DeletedAt: null -> 01/01/2026 11:00:00, IsDeleted: False -> True
```

Ключ добавленной строки не известен до записи (его выдаёт база), поэтому у `Added` он пуст. Удаление записано как `Modified`: мягкое удаление отработало раньше аудита. Порядок регистрации — порядок выполнения.

## Мультиарендность: фильтр и подстановка

Два шага. Читающая сторона — глобальный фильтр, который берёт арендатора из свойства контекста: `HasQueryFilter("Tenant", n => n.TenantId == TenantId)`. Пишущая — перехватчик, который ставит `TenantId` у `Added`-сущностей из контекста, чтобы прикладной код не мог забыть:

```csharp
if (eventData.Context is ITenantContext tenant)
    foreach (var e in eventData.Context.ChangeTracker.Entries<ITenantOwned>().Where(e => e.State == EntityState.Added))
        e.Entity.TenantId = tenant.TenantId;
```

Проверено на двух контекстах одной базы: арендатор `t1` видит `["a1", "a2"]`, `t2` — `["b1"]`, а `IgnoreQueryFilters(["Tenant"])` — все три. В одном и том же контексте значение арендатора перечитывается при каждом запросе (после смены `TenantId` второй запрос вернул строки другого арендатора). Подробнее о фильтрах — в [модуле о моделировании](../11-advanced-modeling/advanced.ru.md).

## Перехватчик команд

`DbCommandInterceptor` видит команду до отправки в базу. Например, дописать к тексту комментарий с источником:

```csharp
public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
{
    command.CommandText = $"-- source: {tag}{Environment.NewLine}{command.CommandText}";
    return result;
}
```

Для запроса `Count()` получена команда, начинающаяся со строки `-- source: learn-app` (проверено). Для одного запроса есть встроенный `TagWith("dashboard: recent notes")`: в тексте `ToQueryString()` появляется строка `-- dashboard: recent notes`.

## События контекста

Когда вмешиваться не нужно, хватит событий: `SavingChanges`, `SavedChanges`, `SaveChangesFailed` на контексте и `Tracked`, `StateChanged` на `ChangeTracker`. Реальный порядок для «загрузить, изменить, сохранить»:

```text
Tracked(Unchanged, fromQuery=True)
SavingChanges
StateChanged(Unchanged->Modified)
StateChanged(Modified->Unchanged)
SavedChanges(1)
```

`StateChanged(Unchanged->Modified)` приходит уже после `SavingChanges`: изменение обнаруживается при сохранении ([внутреннее устройство](../15-internals/expert.ru.md)). При ошибке записи срабатывает `SaveChangesFailed`, исключение при этом всё равно выбрасывается.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Отслеживание изменений](../08-change-tracking/advanced.ru.md), [транзакции](../10-transactions/advanced.ru.md).

## Источники

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [.NET events in EF Core](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/events)
- [Query tags](https://learn.microsoft.com/en-us/ef/core/querying/tags)
- [Multi-tenancy](https://learn.microsoft.com/en-us/ef/core/miscellaneous/multitenancy)
