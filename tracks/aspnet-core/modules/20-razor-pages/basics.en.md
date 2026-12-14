---
title: "Razor Pages: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Razor Pages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTML forms, C# · **Time:** ~1.5 h

## Why you need this

Not every application needs a separate frontend. A page with a list and a form is easier to render on the server.

## A page and its model

A project: `dotnet new webapp`. Registration is `builder.Services.AddRazorPages(); app.MapRazorPages();`.

`Pages/_ViewImports.cshtml`:

```cshtml
@namespace Demo.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

`Pages/Index.cshtml`:

```cshtml
@page
@model IndexModel
<h1>Todos</h1>
<ul>
@foreach (var title in Model.Titles)
{
    <li>@title</li>
}
</ul>
<form method="post">
    <input asp-for="Input.Title" />
    <span asp-validation-for="Input.Title"></span>
    <button type="submit">Add</button>
</form>
```

`Pages/Index.cshtml.cs`:

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Demo.Pages;

public class IndexModel(TodoStore store) : PageModel
{
    public IReadOnlyList<string> Titles => store.Titles;

    [BindProperty]
    public NewTodo Input { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        store.Add(Input.Title);
        return RedirectToPage();
    }

    public class NewTodo
    {
        [Required, StringLength(50)]
        public string Title { get; set; } = "";
    }
}
```

`TodoStore` is an ordinary singleton with a list.

## Addresses

| File | Address |
|---|---|
| `Pages/Index.cshtml` | `/` |
| `Pages/About.cshtml` | `/About` |
| `Pages/Admin/Users.cshtml` | `/Admin/Users` |
| `Pages/Todo.cshtml` with `@page "{id:int}"` | `/Todo/1` |

## Beginner mistakes

- ❌ Forgetting `@page`: the file does not become a page.
- ❌ Expecting properties to be filled without `[BindProperty]`.
- ❌ Forgetting `addTagHelper`: `asp-for` stays an ordinary attribute.

## Related materials

- [Route templates](../03-routing/basics.en.md)

## Sources

- [ASP.NET Core: Introduction to Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0)
