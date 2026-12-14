---
title: "QuickGrid: a data table for Blazor"
lang: en
track: blazor
kind: library
doc: overview
slug: quickgrid
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# QuickGrid: a data table for Blazor

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

QuickGrid is a table component from the ASP.NET Core team in a separate package, `Microsoft.AspNetCore.Components.QuickGrid`. It has columns, sorting, paging and virtualization, but does not try to do everything: there is no editing, grouping or export.

## Key ideas

- Data is given through `Items` (`IQueryable<T>`) or `ItemsProvider`.
- Columns: `PropertyColumn` and `TemplateColumn`.
- `Paginator` and `PaginationState` for pages.
- `Virtualize="true"` draws only visible rows.
- In .NET 11 sorting and pages are reflected in the URL by default and work even in static SSR.

## Minimal example

```razor
<QuickGrid Items="people">
    <PropertyColumn Property="@(p => p.Name)" Sortable="true" />
    <PropertyColumn Property="@(p => p.City)" />
</QuickGrid>
```

`people` is your `IQueryable<Person>`.

## When to use it, and when not

- ✅ Read tables with sorting and pages.
- ✅ You want a light component without a third-party vendor.
- ❌ In-cell editing, grouping, export.
- ❌ You need a ready design system: look at [MudBlazor](../mudblazor/overview.en.md).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | columns, sorting, pages |
| [2. Advanced](advanced.en.md) | templates, server data |
| [3. Expert](expert.en.md) | reference, URL, virtualization, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor quickgrid level 6` |

## Related materials

- [04 · Component composition](../../modules/04-component-composition/overview.en.md)
- [15 · Rendering performance](../../modules/15-rendering-performance/overview.en.md)
- [C#: LINQ](../../../csharp/modules/07-linq/overview.en.md)
- [Recipe: a table of 100,000 rows](../../recipes/data-grid-virtualization/overview.en.md)
