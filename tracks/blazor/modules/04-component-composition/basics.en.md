---
title: "Blazor: component composition — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: component composition — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [02 · Components and Razor](../02-components-and-razor/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A table, a dialog or a panel have the same structure but different content. Composition lets you write the structure once.

## Templates and generic components

**Code:** [`Ex01_Table.razor`](code/Examples/Ex01_Table.razor), [`Ex01_People.razor`](code/Examples/Ex01_People.razor)

```razor
@typeparam TItem

<table>
    <thead><tr>@Header</tr></thead>
    <tbody>
        @foreach (var item in Items)
        {
            <tr @key="item">@Row(item)</tr>
        }
    </tbody>
</table>

@code {
    [Parameter, EditorRequired] public IReadOnlyList<TItem> Items { get; set; } = [];
    [Parameter] public RenderFragment? Header { get; set; }
    [Parameter, EditorRequired] public RenderFragment<TItem> Row { get; set; } = default!;
}
```

```razor
<Ex01_Table Items="people">
    <Header><th>Name</th><th>Age</th></Header>
    <Row Context="person"><td>@person.Name</td><td>@person.Age</td></Row>
</Ex01_Table>

@code {
    private record Person(string Name, int Age);

    private readonly Person[] people = [new("Ann", 31), new("Bob", 45)];
}
```

- `RenderFragment` is a piece of markup; `RenderFragment<T>` is markup that depends on a value of `T`.
- `Context="person"` names the template variable (`context` by default).
- `@typeparam TItem` declares a type parameter. The compiler infers it from `Items`; explicitly — `TItem="Person"`.

## Cascading values

**Code:** [`Theme.cs`](code/Examples/Theme.cs), [`Ex02_ThemeLabel.razor`](code/Examples/Ex02_ThemeLabel.razor)

```csharp
namespace Examples;

public sealed class Theme
{
    public string Name { get; set; } = "light";
}
```

```razor
<span class="theme">@(Theme?.Name ?? "none")</span>

@code {
    [CascadingParameter] public Theme? Theme { get; set; }
}
```

An ancestor wraps the subtree in `<CascadingValue Value="theme">`, and any descendant at any depth receives the value in a property with `[CascadingParameter]`. Matching is **by type**; several values of one type are told apart by `Name`.

## A reference to a component: `@ref`

**Code:** [`Ex04_Toast.razor`](code/Examples/Ex04_Toast.razor), [`Ex04_Parent.razor`](code/Examples/Ex04_Parent.razor)

```razor
@if (message is not null)
{
    <div class="toast">@message</div>
}

@code {
    private string? message;

    public void Show(string text)
    {
        message = text;
        // Nothing else tells this component that it has to render.
        StateHasChanged();
    }
}
```

```razor
<Ex04_Toast @ref="toast" />
<button @onclick='() => toast!.Show("saved")'>save</button>
<p id="log">@log</p>
<button id="report" @onclick="() => {}">report</button>

@code {
    private Ex04_Toast? toast;
    private string log = "";

    protected override void OnInitialized() => log += $"init:{toast is not null} ";

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            log += $"rendered:{toast is not null}";
        }
    }
}
```

- The field is filled only after the first render: it is `null` in `OnInitialized` and set in `OnAfterRender(firstRender: true)`.
- A method called from outside changes state silently, so it calls `StateHasChanged` itself.

## Beginner mistakes

- ❌ Using `@ref` in `OnInitialized` → ✅ use it in `OnAfterRender`.
- ❌ Assigning parameters through the reference (`toast.Title = "x"`) → ✅ the analyzer reports `BL0005`; pass parameters in markup.
- ❌ Two templates sharing `context` → ✅ give them different `Context` names.

## Related materials

- Next: [advanced](advanced.en.md)
- [C#: generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)

## Sources

- [Templated components](https://learn.microsoft.com/aspnet/core/blazor/components/templated-components?view=aspnetcore-11.0)
- [Cascading values and parameters](https://learn.microsoft.com/aspnet/core/blazor/components/cascading-values-and-parameters?view=aspnetcore-11.0)
