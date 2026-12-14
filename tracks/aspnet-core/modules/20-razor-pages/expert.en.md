---
title: "Razor Pages: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Razor Pages: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A `.cshtml` is compiled into a C# class at build time. Razor Pages are built on the MVC infrastructure: endpoint routing, model binding, filters.

```mermaid
flowchart LR
    R[Request] --> S[Select handler] --> B[Bind properties] --> V[Validate] --> H[OnPost] --> P[Render or redirect]
```

## Reference

| What | How |
|---|---|
| a route parameter | `@page "{id:int}"` |
| a named handler | `OnPostDelete` + `asp-page-handler="Delete"` |
| asynchronous | `OnGetAsync` |
| a message after a redirect | `[TempData]` |
| filters | `IPageFilter`, `IAsyncPageFilter` |
| results | `Page()`, `RedirectToPage()`, `NotFound()` |

`TempData` is stored in a cookie by default and removed after it is read.

## Gotchas

- The `[Authorize]` attribute applies to the whole page (the `PageModel` class), not to a single `OnPost` handler. Different rights for `GET` and `POST` are checked in code through `IAuthorizationService`.
- An unknown `handler` gives no error: the page runs without a matching handler, so do not rely on this for protection.
- MVC action filters (`IActionFilter`) do not apply to pages; you need `IPageFilter`.

## Trade-offs and alternatives

- Razor Pages versus MVC: everything for a page is together, fewer layers.
- Versus [Blazor](../../../blazor/overview.en.md): less interactivity, but no persistent connection or large download for the client.
- Versus an SPA: simpler, but every action is a navigation.

## Interview questions

**1. What is a `PageModel`?**

<details><summary>Answer</summary>

A class with the data and handlers of a page.

</details>

**2. How is the address of a page obtained?**

<details><summary>Answer</summary>

From the file path inside `Pages` and the template in `@page`.

</details>

**3. Why `[BindProperty]`?**

<details><summary>Answer</summary>

To fill a property from the request.

</details>

**4. What is PRG?**

<details><summary>Answer</summary>

A redirect after a POST so that the form is not sent again.

</details>

**5. How are forms protected from CSRF?**

<details><summary>Answer</summary>

An antiforgery token is added and checked automatically.

</details>

**6. How do you make two buttons with different actions?**

<details><summary>Answer</summary>

Named handlers.

</details>

**7. Where is `TempData` stored?**

<details><summary>Answer</summary>

In a cookie by default.

</details>

**8. How do Razor Pages differ from MVC?**

<details><summary>Answer</summary>

Organisation around pages instead of controllers and actions.

</details>

**9. Does Razor protect from XSS?**

<details><summary>Answer</summary>

It encodes `@` output, but not `Html.Raw` and not every context, for example `javascript:` URLs.

</details>

**10. When are pages compiled?**

<details><summary>Answer</summary>

At build time.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a new page | a `.cshtml` with `@page` |
| a form | `[BindProperty]` + `asp-for` |
| after a POST | `RedirectToPage()` |
| protecting a folder | `AuthorizeFolder` |

## Related materials

- [10 · Authorization](../10-authorization/overview.en.md)

## Sources

- [ASP.NET Core: Razor Pages route and app conventions](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/razor-pages-conventions?view=aspnetcore-11.0)
- [ASP.NET Core: Filter methods for Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/filter?view=aspnetcore-11.0)
