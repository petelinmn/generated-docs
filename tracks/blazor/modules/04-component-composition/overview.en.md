---
title: "Blazor: component composition"
lang: en
track: blazor
kind: module
doc: overview
slug: 04-component-composition
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: component composition

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When one `ChildContent` is not enough, components accept several templates, receive values from distant ancestors, call each other's methods and are created by type at run time.

## Key ideas

- `RenderFragment<T>` is a template with an argument: the component decides when to draw, the caller decides what.
- `@typeparam` makes a component generic.
- `CascadingValue` passes a value to a whole subtree without a parameter on every level.
- `@ref` gives a reference to a child component after the first render.
- `DynamicComponent` creates a component by `Type`; sections (`SectionOutlet`/`SectionContent`) fill a layout region from a page.

## Minimal example

```razor
<CascadingValue Value="theme">
    <Toolbar />
</CascadingValue>
```

```razor
@code {
    [CascadingParameter] public Theme? Theme { get; set; }
}
```

## When to use and when not

- ✅ Templates for tables, lists, dialogs.
- ✅ Cascading values for a theme, the user, a container such as tabs.
- ❌ Cascading values instead of ordinary parameters: the dependency becomes implicit.
- ❌ `@ref` for passing data: parameters exist for that.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | templates, generic components, cascading, `@ref` |
| [2. Advanced](advanced.en.md) | tabs, `IsFixed`, `DynamicComponent`, sections |
| [3. Expert](expert.en.md) | root-level cascading values, gotchas, interview questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 4 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 04 level 6` |

## Related materials

- Prerequisites: [03 · Data binding and events](../03-data-binding-and-events/overview.en.md)
- Next: [05 · Lifecycle](../05-lifecycle/overview.en.md)
- [C#: collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [React: props and composition](../../../react/modules/02-props-and-composition/overview.en.md)
- [QuickGrid](../../libraries/quickgrid/overview.en.md)
