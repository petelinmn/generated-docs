---
title: "Blazor: routing and navigation"
lang: en
track: blazor
kind: module
doc: overview
slug: 06-routing-and-navigation
part: 1
levels: [1, 2, 3, 4, 5]
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: routing and navigation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A page is a component with the `@page` directive. The router finds the page by the address, fills its parameters and renders it inside a layout. Transitions are controlled by `NavigationManager`.

## Key ideas

- `@page "/products/{Id:int}"` is a route with a parameter and a constraint.
- `Router` + `RouteView` + a layout (`LayoutComponentBase`, `@Body`).
- `[SupplyParameterFromQuery]` for query string parameters.
- `NavLink` highlights the active item.
- `NavigationLock` keeps the user on a page with unsaved changes.
- `NotFoundPage` and `Navigation.NotFound()` for what does not exist.

## Minimal example

```razor
@page "/products/{Id:int}"

<h1>Product @Id</h1>

@code {
    [Parameter] public int Id { get; set; }
}
```

## When to use and when not

- ✅ Put into the address everything that should be shareable as a link.
- ✅ Filters and the page number go into the query string.
- ❌ Secrets and personal data in the address.
- ❌ Route constraints instead of permission checks.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `@page`, parameters, layouts, `NavLink` |
| [2. Advanced](advanced.en.md) | query string, catch-all, blocking a transition |
| [3. Expert](expert.en.md) | "not found", navigation events, reference, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 4 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 06 level 6` |

## Related materials

- Prerequisites: [05 · Lifecycle](../05-lifecycle/overview.en.md)
- Next: [07 · Forms and validation](../07-forms-and-validation/overview.en.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md) — routing on the server
- [React Router](../../../react/overview.en.md)
