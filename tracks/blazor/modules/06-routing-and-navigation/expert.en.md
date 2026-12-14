---
title: "Blazor: routing — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: routing — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

A Blazor Web App has two levels of routes: `MapRazorComponents<App>()` registers server endpoints for every `@page`, and `Router` picks a component inside the application. With per-page interactivity transitions are done by **enhanced navigation**: a browser script fetches the new HTML and patches the changed parts. With global interactivity the interactive `Router` handles transitions without requesting a page.

## Missing pages and records

**Code:** [`Ex05_NotFound.razor`](code/Examples/Ex05_NotFound.razor), [`Ex05_Order.razor`](code/Examples/Ex05_Order.razor)

```razor
@page "/not-found"

<h1>Nothing at this address</h1>
```

```razor
@page "/orders/{Id:int}"
@inject NavigationManager Navigation

<h1>Order @Id</h1>

@code {
    [Parameter] public int Id { get; set; }

    protected override void OnParametersSet()
    {
        if (Id > 100)
        {
            Navigation.NotFound();
        }
    }
}
```

- `NotFoundPage` of `Router` is what to show for an unknown address.
- `Navigation.NotFound()` means "there is no such record": during static rendering it gives a 404 response, interactively it shows the same page.
- For the server to serve the page for unknown addresses too, the project template adds `UseStatusCodePagesWithReExecute("/not-found", …)`.

## Navigation events

**Code:** [`Ex06_Location.razor`](code/Examples/Ex06_Location.razor)

```razor
@implements IDisposable
@inject NavigationManager Navigation

<p id="location">@Navigation.ToBaseRelativePath(current)</p>

@code {
    private string current = "";

    protected override void OnInitialized()
    {
        current = Navigation.Uri;
        Navigation.LocationChanged += Changed;
    }

    private void Changed(object? sender, LocationChangedEventArgs e)
    {
        current = e.Location;
        _ = InvokeAsync(StateHasChanged);
    }

    public void Dispose() => Navigation.LocationChanged -= Changed;
}
```

`LocationChanged` is an event of a long-lived object, so unsubscribing is mandatory.

## Reference

| Tool | Purpose |
|---|---|
| `@page` | a route; a component may have several |
| `{Id:int}`, `:bool`, `:guid`, `:long`, `:datetime`, `:decimal`, `:double`, `:float`, `:nonfile` | constraints |
| `{Name?}`, `{*Path}` | optional segment, the rest of the path |
| `@layout` | the layout of a page |
| `[SupplyParameterFromQuery]` | a query parameter |
| `NavigationManager.Uri`, `BaseUri`, `ToBaseRelativePath` | the current address |
| `NavigateTo(uri, forceLoad, replace)` | a transition |
| `LocationChanged`, `RegisterLocationChangingHandler` | after and before a transition |
| `NavigationLock` | declarative blocking |
| `AdditionalAssemblies` | pages from other assemblies |

## Gotchas

### Gotcha: a lock applies to the whole application

The `NavigationLock` handler cancels **any** transition while the component is on screen, including ones started by other components. The page "hangs" if the blocking condition is never removed.

### Gotcha: a constraint is not validation

`{Id:int}` accepts `-1` and a number that does not exist. Check the value and permissions in code.

### Gotcha: pages from a library are not found

The router and `MapRazorComponents` look only at the given assemblies: add `AdditionalAssemblies` and `AddAdditionalAssemblies`.

### Gotcha: `NavigateTo` during static rendering

On the server a transition during rendering turns into an HTTP redirect, and the code after the call keeps running — do not rely on the method being interrupted.

## Trade-offs and alternatives

- **A route or the query string.** A path segment is for the identity of a resource, the query for view settings.
- **`NavigationLock` or autosave.** Drafts are often nicer than questions on leaving.

## Interview questions

**1. What does `@page` do?**

<details><summary>Answer</summary>

It adds a route attribute to the component.

</details>

**2. How do you get a query string parameter?**

<details><summary>Answer</summary>

`[SupplyParameterFromQuery]`.

</details>

**3. Is the component recreated when a route parameter changes?**

<details><summary>Answer</summary>

No, `OnParametersSet` is called.

</details>

**4. How does `forceLoad: true` differ from an ordinary transition?**

<details><summary>Answer</summary>

A full load from the server is performed, bypassing the client router.

</details>

**5. How do you warn about unsaved changes?**

<details><summary>Answer</summary>

`NavigationLock` with a handler and `ConfirmExternalNavigation`.

</details>

**6. What is enhanced navigation?**

<details><summary>Answer</summary>

A transition without a full reload: HTML is fetched and applied onto the current DOM.

</details>

**7. How do you return 404 from a component?**

<details><summary>Answer</summary>

`Navigation.NotFound()`.

</details>

**8. Why `NavLinkMatch.All`?**

<details><summary>Answer</summary>

So that a link is active only on an exact match of the address.

</details>

**9. How do you plug in pages from a Razor class library?**

<details><summary>Answer</summary>

`AdditionalAssemblies` on `Router` and `AddAdditionalAssemblies` on the server.

</details>

**10. Does the router replace permission checks?**

<details><summary>Answer</summary>

No: `[Authorize]` and server-side checks are needed.

</details>

## Related materials

- Next: [07 · Forms and validation](../07-forms-and-validation/expert.en.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [Routing](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/routing?view=aspnetcore-11.0)
- [Navigation](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-11.0)
