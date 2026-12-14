---
title: "Recipe: a table of 100,000 rows"
lang: en
track: blazor
kind: recipe
doc: overview
slug: data-grid-virtualization
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Recipe: a table of 100,000 rows

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Show a large set with scrolling, search and sorting without sending all of it either to the browser or into component memory. The solution: virtualization plus a provider that requests only the visible window.

## Key ideas

- `Virtualize` (or `QuickGrid` with `Virtualize="true"`) draws only visible rows.
- The provider receives a start index and a count.
- The data source sorts and filters.
- Search is delayed (debounce) and stale requests are cancelled.

## Minimal example

```razor
<div style="height: 400px; overflow-y: auto">
    <Virtualize ItemsProvider="LoadAsync" Context="product" ItemSize="30">
        <div style="height: 30px" @key="product.Id">@product.Name</div>
    </Virtualize>
</div>
```

`LoadAsync` is your method that returns a data window.

## When to use it, and when not

- ✅ Thousands of rows and scrolling as the way to browse.
- ✅ The data can return an arbitrary range.
- ❌ Dozens of rows: a plain `@foreach` is simpler.
- ❌ You need the browser's page search or printing of everything.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the minimal solution |
| [2. Advanced](advanced.en.md) | a table with sorting and search |
| [3. Expert](expert.en.md) | database, scale, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor data-grid-virtualization level 6` |

## Related materials

- [QuickGrid](../../libraries/quickgrid/overview.en.md)
- [15 · Rendering performance](../../modules/15-rendering-performance/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
