---
title: "Перехватчики и аудит"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 16-interceptors-and-auditing
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Перехватчики и аудит

🌐 **Русский** · [English](overview.en.md)

## Коротко

Перехватчики (interceptors) встраиваются в работу EF Core: они видят и могут изменить команды SQL, сохранение, соединения и транзакции. На них строят то, что должно происходить при каждом сохранении независимо от прикладного кода: метки времени, мягкое удаление, журнал аудита, подстановку арендатора. События контекста (`SavingChanges`, `Tracked`, `StateChanged`) проще, но только наблюдают.

## Ключевые идеи

- **`SaveChangesInterceptor`** вызывается до и после `SaveChanges`; в нём доступны `ChangeTracker` и контекст.
- **Порядок регистрации — порядок выполнения:** перехватчик мягкого удаления должен идти раньше аудита, иначе аудит увидит `Deleted`, а не `Modified`.
- **Синхронный и асинхронный методы — разные:** если переопределить только `SavingChanges`, вызов `SaveChangesAsync` не перехвачен.
- **`DbCommandInterceptor`** меняет текст команды и параметры, замеряет время, пишет в лог.
- **`SuppressWithResult`** отменяет операцию без исключения.
- **Глобальные фильтры запросов** скрывают мягко удалённые строки и чужих арендаторов; значение арендатора берётся из контекста при каждом запросе.
- **События** (`SavingChanges`, `SavedChanges`, `SaveChangesFailed`, `ChangeTracker.Tracked`/`StateChanged`) — лёгкая альтернатива, но без права вмешательства.

## Минимальный пример

```csharp
public sealed class AuditStampInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        foreach (var e in eventData.Context!.ChangeTracker.Entries<IAuditable>().Where(e => e.State == EntityState.Added))
            e.Entity.CreatedAt = clock.GetUtcNow().UtcDateTime;
        return result;
    }
}
// options.AddInterceptors(new AuditStampInterceptor(TimeProvider.System));
```

## Когда использовать и когда нет

- ✅ Сквозные правила сохранения: метки времени, мягкое удаление, аудит, мультиарендность.
- ✅ Диагностика: тег и время каждой команды.
- ❌ Бизнес-логика: перехватчик невидим в вызывающем коде и её трудно читать и тестировать.
- ❌ Когда достаточно значения по умолчанию в базе (`HasDefaultValueSql`) или переопределения `SaveChanges` в одном контексте.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | перехватчик сохранения, метки времени, мягкое удаление |
| [2. Продвинутая](advanced.ru.md) | журнал аудита, мультиарендность, перехватчик команд, события |
| [3. Экспертная](expert.ru.md) | порядок и асинхронность, подавление операции, подвохи, вопросы с собеседований, чек-лист code review |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Предыдущий модуль: [Внутреннее устройство](../15-internals/overview.ru.md)
- Следующий модуль: [Паттерны и архитектура](../17-patterns-and-architecture/overview.ru.md)
- [Продвинутое моделирование: глобальные фильтры](../11-advanced-modeling/overview.ru.md)
- [Отслеживание изменений](../08-change-tracking/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
