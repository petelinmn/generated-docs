---
title: "Blazor: routing — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: routing — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Catch-all

**Code:** [`Ex02_Docs.razor`](code/Examples/Ex02_Docs.razor)

```razor
@page "/docs/{*Path}"

<h1>Docs: @(Path ?? "index")</h1>

@code {
    [Parameter] public string? Path { get; set; }
}
```

`/docs/a/b` gives `Path = "a/b"`, `/docs` gives `null`.

## The query string

**Code:** [`Ex03_Search.razor`](code/Examples/Ex03_Search.razor)

```razor
@page "/search"
@inject NavigationManager Navigation

<h1>Search: @(Query ?? "-"), page @(PageNumber ?? 1)</h1>

<button id="next" @onclick="Next">next page</button>

@code {
    [SupplyParameterFromQuery(Name = "q")] public string? Query { get; set; }
    [SupplyParameterFromQuery(Name = "page")] public int? PageNumber { get; set; }

    private void Next() => Navigation.NavigateTo(
        Navigation.GetUriWithQueryParameter("page", (PageNumber ?? 1) + 1));
}
```

- `[SupplyParameterFromQuery]` fills a property from the address; the name is set with `Name`.
- `GetUriWithQueryParameter` changes one parameter and keeps the others; values are encoded: `q=a%20b`.
- A transition to the same component with another query string calls `OnParametersSet` again.

## Programmatic navigation

```csharp
Navigation.NavigateTo("products/5");                    // new history entry
Navigation.NavigateTo("search?q=x", replace: true);     // replaces the current one
Navigation.NavigateTo("/login", forceLoad: true);       // full page load from the server
```

Relative addresses are resolved against `<base href>`.

## Protecting unsaved changes

**Code:** [`Ex04_Guard.razor`](code/Examples/Ex04_Guard.razor)

```razor
@page "/edit"

<h1>Edit</h1>
<input @bind="text" />
<p id="blocked">blocked: @blocked</p>

<NavigationLock OnBeforeInternalNavigation="Check" ConfirmExternalNavigation="Dirty" />

@code {
    private string text = "";
    private int blocked;

    private bool Dirty => text.Length > 0;

    private void Check(LocationChangingContext context)
    {
        if (Dirty)
        {
            blocked++;
            context.PreventNavigation();
        }
    }
}
```

`OnBeforeInternalNavigation` intercepts transitions inside the application and may cancel them; `ConfirmExternalNavigation` turns on the browser's standard question when the tab is closed or the user leaves for an external site. The handler may be asynchronous — to show a dialog, for example. An interactive mode is required.

## Best practices

- Keep filter state in the address, not only in fields.
- Validate values from the address: they are user input.
- Use `replace: true` when switching tabs so as not to clutter history.
- Block leaving only when there is really something to lose.

## Common mistakes

- ❌ Gluing URLs from strings → ✅ `GetUriWithQueryParameter(s)`.
- ❌ Reading query parameters only in `OnInitialized` → ✅ `OnParametersSet`.
- ❌ Two routes matching one address → ✅ it is an ambiguity error at run time.

## Related materials

- [Expert](expert.en.md)
- [React Router](../../../react/overview.en.md)

## Sources

- [Navigation](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-11.0)
- [Query strings](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-11.0#query-strings)
