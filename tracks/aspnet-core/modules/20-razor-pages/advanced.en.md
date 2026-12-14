---
title: "Razor Pages: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Razor Pages: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Submitting a form

Requests to the application from the example above (the token is taken from the page HTML):

```text
token in form: True
400
200 True
302 -> /
<li>&lt;b&gt;learn&lt;/b&gt;</li>
```

What is visible here:

1. The form received a hidden field with an antiforgery token.
2. A `POST` without a token was rejected with `400`.
3. An empty `Title` returned the same page (`200`) with an error message.
4. Valid data gave `302`: this is Post/Redirect/Get, refreshing the page will not send the form again.
5. The entered HTML is output as text: Razor encodes values.

## Binding

`[BindProperty]` by default works only for `POST`; for `GET` you need `SupportsGet = true`. Do not bind database entities: a client can send extra fields.

## Layouts and partial views

Shared markup goes into `Pages/Shared/_Layout.cshtml`, repeated pieces into partial views or view components.

## Best practices

- A separate class for input data.
- Business logic in services, not in the `PageModel`.
- Authorization of pages and folders: `options.Conventions.AuthorizeFolder("/Admin")`.

## Common mistakes

- ❌ `return Page()` after a successful change → a repeated submission on refresh.
- ❌ `Html.Raw` on user data → [XSS](../../../application-security/modules/03-xss/overview.en.md).

## Related materials

- [06 · Binding and validation](../06-binding-and-validation/overview.en.md)

## Sources

- [ASP.NET Core: Razor Pages with forms](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0)
- [ASP.NET Core: Razor Pages authorization conventions](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/razor-pages-authorization?view=aspnetcore-11.0)
