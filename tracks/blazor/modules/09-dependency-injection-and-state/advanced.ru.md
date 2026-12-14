---
title: "Blazor: DI и состояние — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: DI и состояние — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Состояние между пререндерингом и интерактивностью

Два экземпляра компонента — две загрузки и мигание данных. `[PersistentState]` (.NET 10+) сохраняет значение свойства в HTML и восстанавливает его в интерактивном экземпляре.

**Код:** [`Ex02_Persisted.razor`](code/Examples/Ex02_Persisted.razor)

```razor
<p id="value">@Value</p>

@code {
    [Parameter, EditorRequired] public Func<string> Load { get; set; } = default!;

    // .NET 10+: saved at the end of prerendering and restored before OnInitialized.
    [PersistentState]
    public string? Value { get; set; }

    protected override void OnInitialized() => Value ??= Load();
}
```

То же вручную — через `PersistentComponentState`:

**Код:** [`Ex03_PersistManual.razor`](code/Examples/Ex03_PersistManual.razor)

```razor
@implements IDisposable
@inject PersistentComponentState State

<p id="value">@value</p>

@code {
    [Parameter, EditorRequired] public Func<string> Load { get; set; } = default!;

    private string? value;
    private PersistingComponentStateSubscription subscription;

    protected override void OnInitialized()
    {
        subscription = State.RegisterOnPersisting(() =>
        {
            State.PersistAsJson("forecast", value);
            return Task.CompletedTask;
        });

        if (!State.TryTakeFromJson("forecast", out value))
        {
            value = Load();
        }
    }

    public void Dispose() => subscription.Dispose();
}
```

- Свойство с `[PersistentState]` должно быть `public`.
- Значение восстанавливается до `OnInitialized`, поэтому пишут `??=`.
- Данные попадают в HTML: не сохраняйте секреты. Для WebAssembly пользователь может их прочитать.
- В Blazor Hybrid и без пререндеринга сохранять нечего.

## `OwningComponentBase`

В Interactive Server scoped-сервис живёт весь circuit. Для объектов вроде `DbContext` это плохо: они копят состояние и не рассчитаны на параллельное использование.

**Код:** [`Session.cs`](code/Examples/Session.cs), [`Ex04_Owning.razor`](code/Examples/Ex04_Owning.razor)

```csharp
namespace Examples;

public sealed class DbSession : IDisposable
{
    private static int created;

    public int Number { get; } = Interlocked.Increment(ref created);

    public bool Disposed { get; private set; }

    public void Dispose() => Disposed = true;
}
```

```razor
@inherits OwningComponentBase<DbSession>

<p class="session">@Service.Number</p>

@code {
    public DbSession Current => Service;
}
```

Два таких компонента получают разные экземпляры, а при удалении компонента его scope и сервисы освобождаются.

## Лучшие практики

- Состояние — в классе без зависимостей от UI: его легко проверять.
- Изменения — через методы, а не прямой доступ к коллекциям.
- Для EF Core используйте `IDbContextFactory<T>` или `OwningComponentBase`.
- Что должно пережить перезагрузку страницы — сохраняйте на сервере или в хранилище браузера.

## Частые ошибки

- ❌ `DbContext` как scoped в Interactive Server → ✅ фабрика.
- ❌ Ждать, что состояние переживёт F5 → ✅ circuit новый.
- ❌ Загружать данные дважды и мириться → ✅ `[PersistentState]`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [C#: EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)

## Источники

- [Prerendered state persistence](https://learn.microsoft.com/aspnet/core/blazor/state-management/prerendered-state-persistence?view=aspnetcore-11.0)
- [Dependency injection: OwningComponentBase](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-11.0)
