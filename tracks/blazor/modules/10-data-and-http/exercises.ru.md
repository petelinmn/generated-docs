---
title: "Упражнения: данные и HTTP"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 10-data-and-http
part: 2
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: данные и HTTP

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Состояние запроса

**Задача:** тип, описывающий значение, ошибку и загрузку.

**Ожидаемый результат:** `HttpRequestException` превращается в `Error`.

<details><summary>Подсказка</summary>

`record` и статический `FromAsync`.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public sealed record Loadable<T>(T? Value, string? Error, bool IsLoading)
{
    public static Loadable<T> Loading() => new(default, null, true);

    public static async Task<Loadable<T>> FromAsync(Func<Task<T>> load)
    {
        try
        {
            return new(await load(), null, false);
        }
        catch (HttpRequestException ex)
        {
            return new(default, ex.Message, false);
        }
    }
}
```

Файл: [`Loadable.cs`](code/Solutions/Loadable.cs).

</details>

## 2. 🟡 «Показать ещё»

**Задача:** догружать страницы и прятать кнопку на последней.

**Ожидаемый результат:** 4 записи по 3: два запроса, кнопка исчезает.

<details><summary>Подсказка</summary>

`skip = items.Count`, защита от повторного нажатия.

</details>

<details><summary>Решение</summary>

```razor
<ul>
    @foreach (var item in items)
    {
        <li @key="item">@item</li>
    }
</ul>

@if (hasMore)
{
    <button disabled="@loading" @onclick="LoadAsync">more</button>
}

@code {
    // Returns one page; a page shorter than PageSize is the last one.
    [Parameter, EditorRequired] public Func<int, int, Task<string[]>> Load { get; set; } = default!;
    [Parameter] public int PageSize { get; set; } = 3;

    private readonly List<string> items = [];
    private bool hasMore = true;
    private bool loading;

    protected override Task OnInitializedAsync() => LoadAsync();

    private async Task LoadAsync()
    {
        if (loading)
        {
            return;
        }

        loading = true;
        try
        {
            var page = await Load(items.Count, PageSize);
            items.AddRange(page);
            hasMore = page.Length == PageSize;
        }
        finally
        {
            loading = false;
        }
    }
}
```

Файл: [`S02_LoadMore.razor`](code/Solutions/S02_LoadMore.razor).

</details>

## 3. 🟡 Ошибки от API

**Задача:** отправить POST и показать ошибки проверки из ответа 400.

**Ожидаемый результат:** `Name is required`.

<details><summary>Подсказка</summary>

`HttpValidationProblemDetails.Errors`.

</details>

<details><summary>Решение</summary>

```razor
@using System.Net
@using System.Net.Http.Json
@using Microsoft.AspNetCore.Http
@inject HttpClient Http

<input @bind="name" />
<button @onclick="SaveAsync">save</button>

<ul class="errors">
    @foreach (var error in errors)
    {
        <li>@error</li>
    }
</ul>
<p id="status">@status</p>

@code {
    private string name = "";
    private string status = "";
    private string[] errors = [];

    private async Task SaveAsync()
    {
        (status, errors) = ("", []);
        using var response = await Http.PostAsJsonAsync("api/products", new { name });

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
            errors = [.. problem!.Errors.SelectMany(e => e.Value)];
        }
        else
        {
            response.EnsureSuccessStatusCode();
            status = "saved";
        }
    }
}
```

Файл: [`S03_Create.razor`](code/Solutions/S03_Create.razor).

</details>
