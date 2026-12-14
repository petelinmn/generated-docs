---
title: "Exercises: component composition"
lang: en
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

# Exercises: component composition

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A list with templates

**Task:** a generic list with an item template that receives the value and a number starting at 1, and an optional empty-state template.

**Expected result:** items `1:a`, `2:b` for `["a","b"]`.

<details><summary>Hint</summary>

`RenderFragment<(TItem Value, int Number)>`.

</details>

<details><summary>Solution</summary>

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

File: [`S01_ListView.razor`](code/Solutions/S01_ListView.razor).

</details>

## 2. 🟡 An accordion

**Task:** sections of which at most one is open.

**Expected result:** opening `B` closes `A`; a second click closes `B`.

<details><summary>Hint</summary>

The container cascades itself and stores the title of the open section.

</details>

<details><summary>Solution</summary>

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

File: [`S02_Accordion.razor`](code/Solutions/S02_Accordion.razor), [`S02_Section.razor`](code/Solutions/S02_Section.razor).

</details>

## 3. 🔴 An awaitable dialog

**Task:** the parent writes `if (await dialog.AskAsync("Sure?"))`.

**Expected result:** the task completes on a button, the dialog disappears.

<details><summary>Hint</summary>

`TaskCompletionSource<bool>` and `StateHasChanged`.

</details>

<details><summary>Solution</summary>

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

File: [`S03_Confirm.razor`](code/Solutions/S03_Confirm.razor).

</details>

## 4. 🟡 A widget host

**Task:** render a component by its name from a registry, show a message for an unknown name.

**Expected result:** `Unknown widget: nope`.

<details><summary>Hint</summary>

`TryGetValue` and `DynamicComponent`.

</details>

<details><summary>Solution</summary>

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

File: [`S04_WidgetHost.razor`](code/Solutions/S04_WidgetHost.razor).

</details>
