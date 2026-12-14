---
title: "Exercises: DI and state"
lang: en
track: blazor
kind: module
doc: exercises
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: DI and state

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A theme

**Task:** a switch and a label kept in step through a service.

**Expected result:** a click changes `light` to `dark` for all subscribers.

<details><summary>Hint</summary>

A `Changed` event and unsubscription.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class ThemeState
{
    public bool Dark { get; private set; }

    public event Action? Changed;

    public void Toggle()
    {
        Dark = !Dark;
        Changed?.Invoke();
    }
}
```

```razor
@implements IDisposable
@inject ThemeState Theme

<button @onclick="Theme.Toggle">@(Theme.Dark ? "dark" : "light")</button>

@code {
    protected override void OnInitialized() => Theme.Changed += Refresh;

    private void Refresh() => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Theme.Changed -= Refresh;
}
```

File: [`ThemeState.cs`](code/Solutions/ThemeState.cs), [`S01_Theme.razor`](code/Solutions/S01_Theme.razor).

</details>

## 2. 🟡 Undo

**Task:** a counter with an undo button.

**Expected result:** two increments and an undo give `1`.

<details><summary>Hint</summary>

A stack of past values in a separate class.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class History<T>(T initial)
{
    private readonly Stack<T> past = [];

    public T Current { get; private set; } = initial;

    public bool CanUndo => past.Count > 0;

    public void Set(T next)
    {
        past.Push(Current);
        Current = next;
    }

    public void Undo()
    {
        if (past.TryPop(out var previous))
        {
            Current = previous;
        }
    }
}
```

```razor
<button id="add" @onclick="() => history.Set(history.Current + 1)">@history.Current</button>
<button id="undo" disabled="@(!history.CanUndo)" @onclick="history.Undo">undo</button>

@code {
    private readonly History<int> history = new(0);
}
```

File: [`History.cs`](code/Solutions/History.cs), [`S02_UndoCounter.razor`](code/Solutions/S02_UndoCounter.razor).

</details>

## 3. 🟢 One load

**Task:** do not repeat the load after prerendering.

**Expected result:** `Load` is called only when there is no saved value.

<details><summary>Hint</summary>

`[PersistentState]` and `??=`.

</details>

<details><summary>Solution</summary>

```razor
@if (Items is null)
{
    <p>Loading...</p>
}
else
{
    <p>@string.Join(", ", Items)</p>
}

@code {
    [Parameter, EditorRequired] public Func<Task<string[]>> Load { get; set; } = default!;

    [PersistentState]
    public string[]? Items { get; set; }

    protected override async Task OnInitializedAsync() => Items ??= await Load();
}
```

File: [`S03_Once.razor`](code/Solutions/S03_Once.razor).

</details>
