---
title: "Blazor: component lifecycle"
lang: en
track: blazor
kind: module
doc: overview
slug: 05-lifecycle
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: component lifecycle

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A component receives parameters, initializes, renders, re-renders and is finally disposed. Every stage has its method, and choosing the wrong one is the most common Blazor mistake.

## Key ideas

- `OnInitialized[Async]` — once per instance.
- `OnParametersSet[Async]` — after every time parameters are received.
- `OnAfterRender[Async]` — when the DOM exists; not called during static rendering.
- While asynchronous initialization is not finished the component is already rendered — a loading state is needed.
- `IDisposable`/`IAsyncDisposable` for timers, subscriptions and cancellation.
- `ShouldRender` lets you skip a re-render.

## Minimal example

```razor
@if (items is null)
{
    <p>Loading...</p>
}

@code {
    private string[]? items;

    protected override async Task OnInitializedAsync() => items = await LoadAsync();
}
```

## When to use and when not

- ✅ Load data in `OnInitializedAsync` or `OnParametersSetAsync`.
- ✅ Everything that needs the DOM or JavaScript goes into `OnAfterRenderAsync`.
- ❌ `ShouldRender` without a measured performance problem.
- ❌ Overriding `SetParametersAsync` for an ordinary reaction to parameters.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the order of methods, the loading state |
| [2. Advanced](advanced.en.md) | parameter changes and cancellation, `OnAfterRender`, disposal |
| [3. Expert](expert.en.md) | `SetParametersAsync`, static rendering, `ShouldRender`, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 4 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 05 level 6` |

## Related materials

- Prerequisites: [04 · Component composition](../04-component-composition/overview.en.md)
- Next: [06 · Routing and navigation](../06-routing-and-navigation/overview.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md), [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [React: effects](../../../react/overview.en.md)
- [13 · Error handling and logging](../13-error-handling-and-logging/overview.en.md)
- [15 · Rendering performance in Blazor](../15-rendering-performance/overview.en.md)
- [Recipe: a real-time dashboard](../../recipes/realtime-dashboard/overview.en.md)
