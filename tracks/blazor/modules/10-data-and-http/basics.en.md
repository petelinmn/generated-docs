---
title: "Blazor: data and HTTP — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 10-data-and-http
part: 2
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: data and HTTP — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [05 · Lifecycle](../05-lifecycle/basics.en.md) · **Time:** ~1.5 h

## Why it matters

Almost every screen takes data from outside — and may fail to get it.

## A client behind an interface

**Code:** [`ProductClient.cs`](code/Examples/ProductClient.cs)

```csharp
using System.Net;
using System.Net.Http.Json;

namespace Examples;

public sealed record Product(int Id, string Name);

public interface IProductSource
{
    Task<Product[]> ListAsync(string search, CancellationToken cancellationToken);

    Task<Product?> FindAsync(int id, CancellationToken cancellationToken);
}

public sealed class ProductClient(HttpClient http) : IProductSource
{
    public async Task<Product[]> ListAsync(string search, CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<Product[]>(
            $"api/products?search={Uri.EscapeDataString(search)}", cancellationToken) ?? [];

    public async Task<Product?> FindAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync($"api/products/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;                        // "no such record" is not an error
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>(cancellationToken);
    }
}
```

```csharp
builder.Services.AddHttpClient<IProductSource, ProductClient>(c =>
    c.BaseAddress = new Uri("https://api.example.com/"));
```

In a WebAssembly project the base address is usually taken from `builder.HostEnvironment.BaseAddress`.

## Four states of a screen

**Code:** [`Ex01_Products.razor`](code/Examples/Ex01_Products.razor)

```razor
@implements IDisposable
@inject IProductSource Source

@if (error is not null)
{
    <p class="error">@error</p>
    <button @onclick="LoadAsync">retry</button>
}
else if (products is null)
{
    <p class="loading">Loading...</p>
}
else if (products.Length == 0)
{
    <p class="empty">No products</p>
}
else
{
    <ul>
        @foreach (var product in products)
        {
            <li @key="product.Id">@product.Name</li>
        }
    </ul>
}

@code {
    private readonly CancellationTokenSource cts = new();
    private Product[]? products;
    private string? error;

    protected override Task OnInitializedAsync() => LoadAsync();

    private async Task LoadAsync()
    {
        (products, error) = (null, null);
        try
        {
            products = await Source.ListAsync("", cts.Token);
        }
        catch (HttpRequestException ex)
        {
            error = $"Could not load: {ex.StatusCode?.ToString() ?? ex.Message}";
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // The component is gone, nothing to show.
        }
    }

    public void Dispose()
    {
        cts.Cancel();
        cts.Dispose();
    }
}
```

- `null` means "still loading", an empty array means "there is nothing": these are different messages.
- Show an error with a way to retry.
- The token is cancelled in `Dispose` so that a request does not work for a page that is gone.

## Beginner mistakes

- ❌ One "Loading" branch for an empty list too → ✅ tell them apart.
- ❌ Not catching `HttpRequestException` → ✅ an unhandled error tears the circuit down.
- ❌ `new HttpClient()` in `OnInitialized` → ✅ a factory or DI.

## Related materials

- Next: [advanced](advanced.en.md)
- [HTTP client resilience](../../../csharp/recipes/http-client-resilience/overview.en.md)

## Sources

- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
