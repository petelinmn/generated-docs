---
title: "Blazor: DI and state — advanced"
lang: en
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

# Blazor: DI and state — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## State between prerendering and interactivity

Two component instances mean two loads and flickering data. `[PersistentState]` (.NET 10+) saves a property value into the HTML and restores it in the interactive instance.

**Code:** [`Ex02_Persisted.razor`](code/Examples/Ex02_Persisted.razor)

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

The same by hand, through `PersistentComponentState`:

**Code:** [`Ex03_PersistManual.razor`](code/Examples/Ex03_PersistManual.razor)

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

- A `[PersistentState]` property must be `public`.
- The value is restored before `OnInitialized`, hence `??=`.
- The data goes into the HTML: do not persist secrets. With WebAssembly the user can read it.
- In Blazor Hybrid and without prerendering there is nothing to persist.

## `OwningComponentBase`

In Interactive Server a scoped service lives for the whole circuit. For objects like `DbContext` that is bad: they accumulate state and are not meant for concurrent use.

**Code:** [`Session.cs`](code/Examples/Session.cs), [`Ex04_Owning.razor`](code/Examples/Ex04_Owning.razor)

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

Two such components get different instances, and when a component is removed its scope and services are disposed.

## Best practices

- Keep state in a class with no UI dependencies: it is easy to check.
- Change it through methods, not by direct access to collections.
- For EF Core use `IDbContextFactory<T>` or `OwningComponentBase`.
- What must survive a page reload is stored on the server or in browser storage.

## Common mistakes

- ❌ A scoped `DbContext` in Interactive Server → ✅ a factory.
- ❌ Expecting state to survive F5 → ✅ the circuit is new.
- ❌ Loading data twice and putting up with it → ✅ `[PersistentState]`.

## Related materials

- [Expert](expert.en.md)
- [C#: EF Core](../../../csharp/modules/15-ef-core/overview.en.md)

## Sources

- [Prerendered state persistence](https://learn.microsoft.com/aspnet/core/blazor/state-management/prerendered-state-persistence?view=aspnetcore-11.0)
- [Dependency injection: OwningComponentBase](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-11.0)
