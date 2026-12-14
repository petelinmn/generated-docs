---
title: "Blazor: component composition — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: component composition — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## A container and its children: tabs

The container cascades **itself**, and the children register in it.

**Code:** [`Ex03_Tabs.razor`](code/Examples/Ex03_Tabs.razor), [`Ex03_Tab.razor`](code/Examples/Ex03_Tab.razor), [`Ex03_Demo.razor`](code/Examples/Ex03_Demo.razor)

```razor
<CascadingValue Value="this" IsFixed="true">
    <div role="tablist">
        @foreach (var tab in tabs)
        {
            <button role="tab" aria-selected="@(tab == active ? "true" : "false")"
                    @onclick="() => active = tab">@tab.Title</button>
        }
    </div>
    @ChildContent
    <div role="tabpanel">@active?.ChildContent</div>
</CascadingValue>

@code {
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private readonly List<Ex03_Tab> tabs = [];
    private Ex03_Tab? active;

    internal void Add(Ex03_Tab tab)
    {
        tabs.Add(tab);
        active ??= tab;
        // The header was already rendered before the child registered itself.
        StateHasChanged();
    }
}
```

```razor
@code {
    [CascadingParameter] public Ex03_Tabs Parent { get; set; } = default!;
    [Parameter] public string Title { get; set; } = "";
    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected override void OnInitialized() => Parent.Add(this);
}
```

```razor
<Ex03_Tabs>
    <Ex03_Tab Title="One"><p>first panel</p></Ex03_Tab>
    <Ex03_Tab Title="Two"><p>second panel</p></Ex03_Tab>
</Ex03_Tabs>
```

`IsFixed="true"` fits here: the `this` reference does not change. `StateHasChanged` in `Add` is needed because the headers are already rendered when a child registers.

## Updating consumers and `IsFixed`

**Code:** [`Ex02_ThemePanel.razor`](code/Examples/Ex02_ThemePanel.razor)

```razor
<CascadingValue Value="theme" IsFixed="Fixed">
    <div><Ex02_ThemeLabel /></div>
</CascadingValue>

<button @onclick='() => theme.Name = "dark"'>dark</button>

@code {
    [Parameter] public bool Fixed { get; set; }

    private readonly Theme theme = new();
}
```

The button changes a property of the same object:

| `Fixed` | what the descendant shows after the click |
|---|---|
| `false` | `dark` |
| `true` | `light` |

With `IsFixed="false"` consumers subscribe to the value and re-render together with the provider. `IsFixed="true"` removes the subscription: cheaper, but changes do not arrive.

## `DynamicComponent`

**Code:** [`Ex05_Dynamic.razor`](code/Examples/Ex05_Dynamic.razor), [`Ex05_Greeting.razor`](code/Examples/Ex05_Greeting.razor)

```razor
<DynamicComponent Type="Widgets[Kind]" Parameters="ParametersFor(Kind)" />

@code {
    private static readonly Dictionary<string, Type> Widgets = new()
    {
        ["theme"] = typeof(Ex02_ThemeLabel),
        ["toast"] = typeof(Ex04_Toast),
        ["tabs"] = typeof(Ex03_Tab),
        ["people"] = typeof(Ex01_People),
        ["greeting"] = typeof(Ex05_Greeting),
    };

    [Parameter] public string Kind { get; set; } = "greeting";

    private static Dictionary<string, object> ParametersFor(string kind) =>
        kind == "greeting" ? new() { ["Name"] = "Ann" } : [];
}
```

```razor
<p>Hello, @Name!</p>

@code {
    [Parameter] public string Name { get; set; } = "";
}
```

The type is chosen at run time, parameters are passed in a dictionary. A wrong key is found only during rendering: `does not have a property matching the name 'Nam'`.

## Sections

**Code:** [`Ex06_Sections.razor`](code/Examples/Ex06_Sections.razor)

```razor
@using Microsoft.AspNetCore.Components.Sections

<header><SectionOutlet SectionName="title" /></header>
<main>
    @if (showPage)
    {
        <SectionContent SectionName="title">Orders</SectionContent>
    }
    <button @onclick="() => showPage = !showPage">toggle</button>
</main>

@code {
    private bool showPage = true;
}
```

`SectionOutlet` usually sits in a layout, `SectionContent` on a page. When `SectionContent` leaves the tree, the region becomes empty. `SectionOutlet` has no default content: markup nested in it throws `InvalidOperationException`.

## Best practices

- Name templates by meaning: `Header`, `Row`, `Empty`.
- Cascade what many need and what changes rarely.
- Use `IsFixed="true"` for values that do not change.
- Keep the type registry of `DynamicComponent` an explicit dictionary; do not build a `Type` from user input.

## Common mistakes

- ❌ Changing a cascaded object in a descendant and expecting siblings to update → ✅ notify the provider (a method or an event).
- ❌ Two cascades of type `string` without `Name` → ✅ your own type or `Name`.
- ❌ `Type.GetType(input)` for `DynamicComponent` → ✅ a dictionary of allowed components.

## Comparison with other tracks

| Task | Blazor | React | Angular |
|---|---|---|---|
| Template with an argument | `RenderFragment<T>` | render prop | `ng-template` |
| Value for a subtree | `CascadingValue` | Context | hierarchical DI |
| Reference to a child | `@ref` | `ref` | `viewChild` |

## Related materials

- [Expert](expert.en.md)
- [React: context](../../../react/overview.en.md)

## Sources

- [Dynamically-rendered components](https://learn.microsoft.com/aspnet/core/blazor/components/dynamiccomponent?view=aspnetcore-11.0)
- [Sections](https://learn.microsoft.com/aspnet/core/blazor/components/sections?view=aspnetcore-11.0)
- [Cascading values and parameters](https://learn.microsoft.com/aspnet/core/blazor/components/cascading-values-and-parameters?view=aspnetcore-11.0)
