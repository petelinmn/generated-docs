---
title: "Blazor: rendering performance"
lang: en
track: blazor
kind: module
doc: overview
slug: 15-rendering-performance
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: rendering performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Blazor is fast while components render rarely and draw little. It gets slow when there are thousands of elements on screen, when a parent needlessly updates its whole subtree, or when an event fires dozens of times a second.

## Key ideas

- A render builds a tree and compares it with the previous one; only the differences go to the DOM, but building is not free.
- A child component with a complex parameter is updated on every render of the parent.
- `ShouldRender` lets you skip a render.
- `@key` ties a list element to its data.
- `Virtualize` draws only the visible rows.
- Measure first, optimize second.

## Minimal example

```razor
<div style="height: 400px; overflow-y: auto">
    <Virtualize Items="orders" Context="order">
        <div @key="order.Id">@order.Number</div>
    </Virtualize>
</div>
```

`orders` here is your collection.

## When to use it, and when not

- ✅ Virtualization for long lists.
- ✅ `ShouldRender` for components repeated many times.
- ❌ `ShouldRender` on every component "just in case".
- ❌ Optimizing without measuring.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | when components render |
| [2. Advanced](advanced.en.md) | `ShouldRender`, `@key`, `Virtualize` |
| [3. Expert](expert.en.md) | events, the render tree, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 15 level 6` |

## Related materials

- Prerequisites: [05 · Component lifecycle](../05-lifecycle/overview.en.md), [04 · Component composition](../04-component-composition/overview.en.md)
- Next: [16 · WebAssembly in depth](../16-webassembly-in-depth/overview.en.md)
- [C#: performance](../../../csharp/modules/19-performance/overview.en.md)
- [QuickGrid](../../libraries/quickgrid/overview.en.md)
- [Recipe: a table of 100,000 rows](../../recipes/data-grid-virtualization/overview.en.md)
- [Recipe: a real-time dashboard](../../recipes/realtime-dashboard/overview.en.md)
