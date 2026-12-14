---
title: "Упражнения: архитектура Blazor"
lang: ru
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

# Упражнения: архитектура Blazor

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Модель представления списка дел

**Задача:** класс с текстом, списком, признаком `CanAdd` и методом `Add`, без Blazor.

**Ожидаемый результат:** `" a "` добавляется как `a`, поле очищается.

<details><summary>Подсказка</summary>

Проверку `CanAdd` повторите внутри `Add`.

</details>

<details><summary>Решение</summary>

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

Файл: [`S01_TodoViewModel.cs`](code/Solutions/S01_TodoViewModel.cs).

</details>

## 2. 🟡 Отмена изменений

**Задача:** обобщённая история над неизменяемым состоянием с `Apply` и `Undo`.

**Ожидаемый результат:** после `Apply` и `Undo` состояние прежнее, отменять больше нечего.

<details><summary>Подсказка</summary>

Стек прошлых состояний.

</details>

<details><summary>Решение</summary>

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

Файл: [`S02_History.cs`](code/Solutions/S02_History.cs).

</details>

## 3. 🟡 Меню из реестра фич

**Задача:** компонент строит ссылки по зарегистрированным фичам в алфавитном порядке.

**Ожидаемый результат:** «Recent orders» даёт ссылку `recent-orders`.

<details><summary>Подсказка</summary>

Внедрите `IEnumerable<Feature>`.

</details>

<details><summary>Решение</summary>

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

Файл: [`S03_Menu.razor`](code/Solutions/S03_Menu.razor).

</details>
