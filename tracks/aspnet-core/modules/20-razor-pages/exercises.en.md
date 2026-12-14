---
title: "Exercises: Razor Pages"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 20-razor-pages
part: 3
tags: [aspnet-core, razor-pages, razor, tag-helpers, forms]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Razor Pages

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers. Create a `dotnet new webapp` project and add pages to it.

## 1. 🟢 A route parameter

**Task:** the page `/todo/{id}` answers `404` for an unknown or non-numeric identifier.

**Expected result:**

```text
/todo/1 200
/todo/2 404
/todo/x 404
```

<details><summary>Hint</summary>

`@page "{id:int}"` and `return NotFound()`.

</details>

<details><summary>Solution</summary>

```cshtml
@page "{id:int}"
@model TodoModel
<h1>@Model.Title</h1>
```

```csharp
public class TodoModel : PageModel
{
    public string Title { get; private set; } = "";

    public IActionResult OnGet(int id)
    {
        if (id != 1) return NotFound();
        Title = "learn";
        return Page();
    }
}
```

</details>

## 2. 🟡 A delete button

**Task:** a "Delete" button calls a separate handler and removes `tea` from the list `tea, coffee`.

**Expected result** (list items after submission):

```text
<li>coffee</li>
```

<details><summary>Hint</summary>

`asp-page-handler="Delete"` and `OnPostDelete`.

</details>

<details><summary>Solution</summary>

```cshtml
@page
@model ListModel
<p id="message">@Model.Message</p>
<ul>
@foreach (var item in Model.Items)
{
    <li>@item</li>
}
</ul>
<form method="post" asp-page-handler="Delete">
    <input type="hidden" name="item" value="tea" />
    <button type="submit">Delete</button>
</form>
```

```csharp
public class ListModel : PageModel
{
    private static readonly List<string> store = ["tea", "coffee"];
    public IReadOnlyList<string> Items => store;

    [TempData]
    public string? Message { get; set; }

    public IActionResult OnPostDelete(string item)
    {
        store.Remove(item);
        Message = $"Deleted {item}";
        return RedirectToPage();
    }
}
```

The static list is here only for brevity: it is not thread-safe.

</details>

## 3. 🟡 A message once

**Task:** after deleting, show "Deleted tea" exactly once.

**Expected result** (the message right after deleting and on the next visit):

```text
<p id="message">Deleted tea</p>
<p id="message"></p>
```

<details><summary>Hint</summary>

`[TempData]`.

</details>

<details><summary>Solution</summary>

The solution of exercise 2 already does this: a value from `TempData` survives one redirect and is removed after it is read.

</details>
