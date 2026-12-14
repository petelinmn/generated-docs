---
title: "Exercises: Blazor architecture"
lang: en
track: blazor
kind: module
doc: exercises
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Blazor architecture

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A view model for a todo list

**Task:** a class with a text, a list, a `CanAdd` flag and an `Add` method, without Blazor.

**Expected result:** `" a "` is added as `a`, the field is cleared.

<details><summary>Hint</summary>

Repeat the `CanAdd` check inside `Add`.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class S01_TodoViewModel
{
    private readonly List<string> items = [];

    public IReadOnlyList<string> Items => items;
    public string Text { get; set; } = "";
    public bool CanAdd => !string.IsNullOrWhiteSpace(Text);

    public void Add()
    {
        if (!CanAdd)
        {
            return;
        }
        items.Add(Text.Trim());
        Text = "";
    }
}
```

File: [`S01_TodoViewModel.cs`](code/Solutions/S01_TodoViewModel.cs).

</details>

## 2. 🟡 Undo

**Task:** a generic history over immutable state with `Apply` and `Undo`.

**Expected result:** after `Apply` and `Undo` the state is as before, with nothing more to undo.

<details><summary>Hint</summary>

A stack of past states.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class S02_History<TState>(TState initial)
{
    private readonly Stack<TState> past = new();

    public TState State { get; private set; } = initial;
    public bool CanUndo => past.Count > 0;

    public void Apply(Func<TState, TState> change)
    {
        past.Push(State);
        State = change(State);
    }

    public void Undo()
    {
        if (past.TryPop(out var previous))
        {
            State = previous;
        }
    }
}
```

File: [`S02_History.cs`](code/Solutions/S02_History.cs).

</details>

## 3. 🟡 A menu from the feature registry

**Task:** a component builds links from the registered features in alphabetical order.

**Expected result:** "Recent orders" gives the link `recent-orders`.

<details><summary>Hint</summary>

Inject `IEnumerable<Feature>`.

</details>

<details><summary>Solution</summary>

```razor
@inject IEnumerable<Examples.Feature> Features

<nav>
    @foreach (var feature in Features.OrderBy(f => f.Title))
    {
        <a @key="feature.Title" href="@Slug(feature.Title)">@feature.Title</a>
    }
</nav>

@code {
    private static string Slug(string title) => title.ToLowerInvariant().Replace(' ', '-');
}
```

File: [`S03_Menu.razor`](code/Solutions/S03_Menu.razor).

</details>
