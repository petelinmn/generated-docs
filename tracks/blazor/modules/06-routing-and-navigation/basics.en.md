---
title: "Blazor: routing — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: routing — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [02 · Components and Razor](../02-components-and-razor/basics.en.md) · **Time:** ~1.5 h

## Why it matters

The user opens a link, presses "Back", shares an address. Routing ties the address to what is on the screen.

## The router and the layout

**Code:** [`Ex01_Routes.razor`](code/Examples/Ex01_Routes.razor), [`Ex01_MainLayout.razor`](code/Examples/Ex01_MainLayout.razor)

```razor
<Router AppAssembly="typeof(Ex01_Routes).Assembly" NotFoundPage="typeof(Ex05_NotFound)">
    <Found Context="routeData">
        <RouteView RouteData="routeData" DefaultLayout="typeof(Ex01_MainLayout)" />
        <FocusOnNavigate RouteData="routeData" Selector="h1" />
    </Found>
</Router>
```

```razor
@inherits LayoutComponentBase

<nav>
    <NavLink href="" Match="NavLinkMatch.All">Home</NavLink>
    <NavLink href="products/1">Product</NavLink>
    <NavLink href="search">Search</NavLink>
</nav>

<main>@Body</main>
```

- `Router` looks for components with `@page` in the `AppAssembly` assembly.
- `RouteView` renders the found page inside `DefaultLayout`; a page may choose another layout with the `@layout` directive.
- `FocusOnNavigate` moves focus to the heading after a transition — it helps screen readers.
- `NavLink` adds the `active` class and `aria-current="page"` when the address matches. The root link needs `Match="NavLinkMatch.All"`, otherwise it is always active.

## Route parameters

**Code:** [`Ex02_Product.razor`](code/Examples/Ex02_Product.razor)

```razor
@page "/products/{Id:int}"
@page "/products/{Id:int}/{Tab?}"

<h1>Product @Id, tab @(Tab ?? "info")</h1>

@code {
    [Parameter] public int Id { get; set; }
    [Parameter] public string? Tab { get; set; }
}
```

| Address | Result |
|---|---|
| `/products/5` | `Product 5, tab info` |
| `/products/5/specs` | `Product 5, tab specs` |
| `/products/abc` | the "not found" page |

The property name matches the name in the route (case-insensitive). `:int` is a constraint: a value that is not a number simply does not match. `?` makes a segment optional.

## Beginner mistakes

- ❌ `@page "products"` without `/` → ✅ a route starts with `/`.
- ❌ Expecting a new instance on `/products/1` → `/products/2` → ✅ the instance is the same, react in `OnParametersSet`.
- ❌ `NavLink href=""` without `Match="NavLinkMatch.All"` → ✅ set it.

## Related materials

- Next: [advanced](advanced.en.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [Routing](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/routing?view=aspnetcore-11.0)
- [Layouts](https://learn.microsoft.com/aspnet/core/blazor/components/layouts?view=aspnetcore-11.0)
