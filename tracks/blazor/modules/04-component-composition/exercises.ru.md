---
title: "Упражнения: композиция компонентов"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: композиция компонентов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Список с шаблонами

**Задача:** обобщённый список с шаблоном элемента, получающим значение и номер с 1, и необязательным шаблоном пустого состояния.

**Ожидаемый результат:** для `["a","b"]` — пункты `1:a`, `2:b`.

<details><summary>Подсказка</summary>

`RenderFragment<(TItem Value, int Number)>`.

</details>

<details><summary>Решение</summary>

```razor
@typeparam TItem

@if (Items.Count == 0)
{
    @if (Empty is null)
    {
        <p class="empty">No items</p>
    }
    else
    {
        @Empty
    }
}
else
{
    <ul>
        @for (var i = 0; i < Items.Count; i++)
        {
            var index = i;
            <li>@ItemTemplate((Items[index], index + 1))</li>
        }
    </ul>
}

@code {
    [Parameter, EditorRequired] public IReadOnlyList<TItem> Items { get; set; } = [];
    [Parameter, EditorRequired] public RenderFragment<(TItem Value, int Number)> ItemTemplate { get; set; } = default!;
    [Parameter] public RenderFragment? Empty { get; set; }
}
```

Файл: [`S01_ListView.razor`](code/Solutions/S01_ListView.razor).

</details>

## 2. 🟡 Аккордеон

**Задача:** секции, из которых открыта не больше одной.

**Ожидаемый результат:** открытие `B` закрывает `A`; повторный клик закрывает `B`.

<details><summary>Подсказка</summary>

Контейнер каскадирует себя и хранит заголовок открытой секции.

</details>

<details><summary>Решение</summary>

```razor
<CascadingValue Value="this">
    @ChildContent
</CascadingValue>

@code {
    [Parameter] public RenderFragment? ChildContent { get; set; }

    internal string? Open { get; private set; }

    internal void Toggle(string title)
    {
        Open = Open == title ? null : title;
        StateHasChanged();
    }
}
```

```razor
<h3><button @onclick="() => Parent.Toggle(Title)">@Title</button></h3>
@if (Parent.Open == Title)
{
    <div class="body">@ChildContent</div>
}

@code {
    [CascadingParameter] public S02_Accordion Parent { get; set; } = default!;
    [Parameter, EditorRequired] public string Title { get; set; } = "";
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
```

Файл: [`S02_Accordion.razor`](code/Solutions/S02_Accordion.razor), [`S02_Section.razor`](code/Solutions/S02_Section.razor).

</details>

## 3. 🔴 Диалог, который можно дождаться

**Задача:** родитель пишет `if (await dialog.AskAsync("Sure?"))`.

**Ожидаемый результат:** задача завершается по кнопке, диалог исчезает.

<details><summary>Подсказка</summary>

`TaskCompletionSource<bool>` и `StateHasChanged`.

</details>

<details><summary>Решение</summary>

```razor
@if (pending is not null)
{
    <div role="dialog">
        <p>@question</p>
        <button id="yes" @onclick="() => Answer(true)">Yes</button>
        <button id="no" @onclick="() => Answer(false)">No</button>
    </div>
}

@code {
    private TaskCompletionSource<bool>? pending;
    private string question = "";

    public Task<bool> AskAsync(string text)
    {
        // A second question cancels the first one instead of leaving it waiting forever.
        pending?.TrySetResult(false);
        pending = new TaskCompletionSource<bool>();
        question = text;
        StateHasChanged();
        return pending.Task;
    }

    private void Answer(bool value)
    {
        var current = pending;
        pending = null;
        current?.TrySetResult(value);
    }
}
```

Файл: [`S03_Confirm.razor`](code/Solutions/S03_Confirm.razor).

</details>

## 4. 🟡 Хост виджетов

**Задача:** отрисовать компонент по имени из реестра, для неизвестного имени показать сообщение.

**Ожидаемый результат:** `Unknown widget: nope`.

<details><summary>Подсказка</summary>

`TryGetValue` и `DynamicComponent`.

</details>

<details><summary>Решение</summary>

```razor
@if (Registry.TryGetValue(Name, out var type))
{
    <DynamicComponent Type="type" Parameters="Parameters" />
}
else
{
    <p class="unknown">Unknown widget: @Name</p>
}

@code {
    [Parameter, EditorRequired] public IReadOnlyDictionary<string, Type> Registry { get; set; } = default!;
    [Parameter, EditorRequired] public string Name { get; set; } = "";
    [Parameter] public IDictionary<string, object>? Parameters { get; set; }
}
```

Файл: [`S04_WidgetHost.razor`](code/Solutions/S04_WidgetHost.razor).

</details>
