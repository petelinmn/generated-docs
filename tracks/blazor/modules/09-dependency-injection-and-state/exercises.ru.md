---
title: "Упражнения: DI и состояние"
lang: ru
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

# Упражнения: DI и состояние

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Тема оформления

**Задача:** переключатель и подпись, согласованные через сервис.

**Ожидаемый результат:** клик меняет `light` на `dark` у всех подписчиков.

<details><summary>Подсказка</summary>

Событие `Changed` и отписка.

</details>

<details><summary>Решение</summary>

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

Файл: [`ThemeState.cs`](code/Solutions/ThemeState.cs), [`S01_Theme.razor`](code/Solutions/S01_Theme.razor).

</details>

## 2. 🟡 Отмена действий

**Задача:** счётчик с кнопкой отмены.

**Ожидаемый результат:** два увеличения и отмена дают `1`.

<details><summary>Подсказка</summary>

Стек прошлых значений в отдельном классе.

</details>

<details><summary>Решение</summary>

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

Файл: [`History.cs`](code/Solutions/History.cs), [`S02_UndoCounter.razor`](code/Solutions/S02_UndoCounter.razor).

</details>

## 3. 🟢 Одна загрузка

**Задача:** не повторять загрузку после пререндеринга.

**Ожидаемый результат:** `Load` вызывается только при отсутствии сохранённого значения.

<details><summary>Подсказка</summary>

`[PersistentState]` и `??=`.

</details>

<details><summary>Решение</summary>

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

Файл: [`S03_Once.razor`](code/Solutions/S03_Once.razor).

</details>
