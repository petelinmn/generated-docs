---
title: "Упражнения: Razor Pages"
lang: ru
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

# Упражнения: Razor Pages

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Создай проект `dotnet new webapp` и добавляй страницы в него.

## 1. 🟢 Параметр маршрута

**Задача:** страница `/todo/{id}` отвечает `404` для неизвестного или нечислового идентификатора.

**Ожидаемый результат:**

```text
/todo/1 200
/todo/2 404
/todo/x 404
```

<details><summary>Подсказка</summary>

`@page "{id:int}"` и `return NotFound()`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Кнопка удаления

**Задача:** кнопка «Delete» вызывает отдельный обработчик и удаляет `tea` из списка `tea, coffee`.

**Ожидаемый результат** (элементы списка после отправки):

```text
<li>coffee</li>
```

<details><summary>Подсказка</summary>

`asp-page-handler="Delete"` и `OnPostDelete`.

</details>

<details><summary>Решение</summary>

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

Статический список здесь только для краткости: он не потокобезопасен.

</details>

## 3. 🟡 Сообщение один раз

**Задача:** после удаления покажи «Deleted tea» ровно один раз.

**Ожидаемый результат** (сообщение сразу после удаления и при следующем заходе):

```text
<p id="message">Deleted tea</p>
<p id="message"></p>
```

<details><summary>Подсказка</summary>

`[TempData]`.

</details>

<details><summary>Решение</summary>

Решение упражнения 2 уже это делает: значение из `TempData` переживает одно перенаправление и удаляется после чтения.

</details>
