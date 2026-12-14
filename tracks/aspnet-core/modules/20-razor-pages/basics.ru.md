---
title: "Razor Pages: базовая теория"
lang: ru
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

# Razor Pages: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTML-формы, C# · **Время:** ~1,5 ч

## Зачем это нужно

Не каждому приложению нужен отдельный фронтенд. Страницу со списком и формой проще отрисовать на сервере.

## Страница и модель

Проект: `dotnet new webapp`. Регистрация — `builder.Services.AddRazorPages(); app.MapRazorPages();`.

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

`TodoStore` — обычный singleton со списком.

## Адреса

| Файл | Адрес |
|---|---|
| `Pages/Index.cshtml` | `/` |
| `Pages/About.cshtml` | `/About` |
| `Pages/Admin/Users.cshtml` | `/Admin/Users` |
| `Pages/Todo.cshtml` с `@page "{id:int}"` | `/Todo/1` |

## Ошибки новичка

- ❌ Забыть `@page` — файл не станет страницей.
- ❌ Ждать, что свойства заполнятся без `[BindProperty]`.
- ❌ Забыть `addTagHelper` — `asp-for` останется обычным атрибутом.

## Связанные материалы

- [Шаблоны маршрутов](../03-routing/basics.ru.md)

## Источники

- [ASP.NET Core: Introduction to Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/?view=aspnetcore-11.0)
