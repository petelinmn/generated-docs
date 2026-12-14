---
title: "Exercises: data and HTTP"
lang: en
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

# Exercises: data and HTTP

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 Request state

**Task:** a type describing a value, an error and loading.

**Expected result:** `HttpRequestException` turns into `Error`.

<details><summary>Hint</summary>

A `record` and a static `FromAsync`.

</details>

<details><summary>Solution</summary>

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

File: [`Loadable.cs`](code/Solutions/Loadable.cs).

</details>

## 2. 🟡 "Load more"

**Task:** load further pages and hide the button on the last one.

**Expected result:** 4 items by 3: two requests, the button disappears.

<details><summary>Hint</summary>

`skip = items.Count`, protection from a repeated press.

</details>

<details><summary>Solution</summary>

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

File: [`S02_LoadMore.razor`](code/Solutions/S02_LoadMore.razor).

</details>

## 3. 🟡 Errors from an API

**Task:** send a POST and show the validation errors from a 400 response.

**Expected result:** `Name is required`.

<details><summary>Hint</summary>

`HttpValidationProblemDetails.Errors`.

</details>

<details><summary>Solution</summary>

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

File: [`S03_Create.razor`](code/Solutions/S03_Create.razor).

</details>
