---
title: "Blazor: данные и HTTP — базовая теория"
lang: ru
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

# Blazor: данные и HTTP — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [05 · Жизненный цикл](../05-lifecycle/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Почти каждый экран берёт данные извне — и может не получить их.

## Клиент за интерфейсом

**Код:** [`ProductClient.cs`](code/Examples/ProductClient.cs)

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

В проекте WebAssembly базовый адрес обычно берут из `builder.HostEnvironment.BaseAddress`.

## Четыре состояния экрана

**Код:** [`Ex01_Products.razor`](code/Examples/Ex01_Products.razor)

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

- `null` означает «ещё грузится», пустой массив — «ничего нет»: это разные сообщения.
- Ошибку показывайте с возможностью повторить.
- Токен отменяется в `Dispose`, чтобы запрос не работал для ушедшей страницы.

## Ошибки новичка

- ❌ Одна ветка «Loading» и для пустого списка → ✅ различайте.
- ❌ Не ловить `HttpRequestException` → ✅ необработанная ошибка обрывает circuit.
- ❌ `new HttpClient()` в `OnInitialized` → ✅ фабрика или DI.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Устойчивость HTTP-клиента](../../../csharp/recipes/http-client-resilience/overview.ru.md)

## Источники

- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
