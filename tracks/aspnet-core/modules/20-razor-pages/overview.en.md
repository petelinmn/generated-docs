---
title: "Razor Pages"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 20-razor-pages
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Razor Pages

🌐 [Русский](overview.ru.md) · **English**

## In short

Razor Pages is a way to make HTML pages on the server: every page consists of `.cshtml` markup and a `PageModel` class with handlers. It is simpler than MVC when an application is built around pages and forms.

## Key ideas

- The file path in `Pages/` sets the address.
- `OnGet`, `OnPost` are handlers of HTTP methods.
- `[BindProperty]` connects form fields with properties.
- Forms are protected with an antiforgery token automatically.
- After a successful POST you redirect.

## Minimal example

```cshtml
@page
@model IndexModel
<h1>@Model.Title</h1>
```

## When to use it and when not

- ✅ Admin panels, sites with forms, server-rendered pages.
- ❌ A rich interactive UI: [Blazor](../../../blazor/overview.en.md) or a client framework.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a page and its model, routes |
| [2. Advanced theory](advanced.en.md) | forms, binding, validation, PRG |
| [3. Expert theory](expert.en.md) | handlers, filters, security, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 20-razor-pages level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 20-razor-pages level 6` |

## Related materials

- Prerequisites: [05 · Controllers and MVC](../05-controllers-and-mvc/overview.en.md)
- Security: [XSS](../../../application-security/modules/03-xss/overview.en.md), [CSRF](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- Interactive UI: [Blazor](../../../blazor/overview.en.md)
