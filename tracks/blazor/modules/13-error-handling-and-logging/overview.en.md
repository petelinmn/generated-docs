---
title: "Blazor: error handling and logging"
lang: en
track: blazor
kind: module
doc: overview
slug: 13-error-handling-and-logging
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: error handling and logging

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In Blazor Server an unhandled exception in a component terminates the circuit: the page stops responding until it is reloaded. So expected errors are handled in code, unexpected ones are contained by an error boundary (`ErrorBoundary`), and everything is logged on the server.

## Key ideas

- `try`/`catch` is for errors you can do something about: a service is down, data was rejected.
- `ErrorBoundary` replaces only the broken part of the page.
- A boundary catches errors of its descendants, not of the component whose markup declares it.
- The user sees a general message; details stay in the server log.
- Errors of background work are passed to the component with `DispatchExceptionAsync`.

## Minimal example

```razor
<ErrorBoundary>
    <ChildContent><SalesChart /></ChildContent>
    <ErrorContent>
        <p>The chart is unavailable</p>
    </ErrorContent>
</ErrorBoundary>
```

`SalesChart` here is any component of yours.

## When to use it, and when not

- ✅ A boundary around an independent part: a widget, a chart, a third-party component.
- ✅ A boundary in the layout around `@Body` as the last line for a page.
- ❌ A boundary instead of input validation.
- ❌ `catch (Exception)` that silently swallows the error.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `try`/`catch`, `ErrorBoundary`, `ILogger` |
| [2. Advanced](advanced.en.md) | boundary scope, background errors, render modes |
| [3. Expert](expert.en.md) | circuit, metrics, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 13 level 6` |

## Related materials

- Prerequisites: [05 · Component lifecycle](../05-lifecycle/overview.en.md), [08 · Render modes](../08-render-modes/overview.en.md)
- Next: [14 · Testing](../14-testing-bunit/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)
