---
title: "Blazor: данные и HTTP — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 10-data-and-http
part: 2
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: данные и HTTP — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Поиск по мере ввода

**Код:** [`Ex02_Search.razor`](code/Examples/Ex02_Search.razor)

```razor
@implements IDisposable
@inject IProductSource Source

<input @bind="text" @bind:event="oninput" @bind:after="SearchAsync" />

<ul>
    @foreach (var product in found)
    {
        <li @key="product.Id">@product.Name</li>
    }
</ul>

@code {
    [Parameter] public TimeSpan Delay { get; set; } = TimeSpan.FromMilliseconds(300);

    private string text = "";
    private Product[] found = [];
    private CancellationTokenSource? cts;

    private async Task SearchAsync()
    {
        cts?.Cancel();
        cts?.Dispose();
        var current = cts = new CancellationTokenSource();
        try
        {
            await Task.Delay(Delay, current.Token);
            var result = await Source.ListAsync(text, current.Token);
            current.Token.ThrowIfCancellationRequested();
            found = result;
        }
        catch (OperationCanceledException)
        {
            // A newer keystroke replaced this search.
        }
    }

    public void Dispose()
    {
        cts?.Cancel();
        cts?.Dispose();
    }
}
```

Пауза (debounce) сокращает число запросов, отмена не даёт старому ответу перезаписать новый.

## Потоковая отрисовка

**Код:** [`Ex03_Streaming.razor`](code/Examples/Ex03_Streaming.razor)

```razor
@page "/streaming"
@attribute [StreamRendering]

@if (value is null)
{
    <p>Loading...</p>
}
else
{
    <p>@value</p>
}

@code {
    private string? value;

    protected override async Task OnInitializedAsync()
    {
        await Task.Delay(200);
        value = "data is here";
    }
}
```

Без атрибута сервер ждал бы данные и отдал готовую страницу. С `[StreamRendering]` ответ приходит двумя частями:

```text
<!--bl:4--><p>Loading...</p><!--/bl:4-->
…
<blazor-ssr><template blazor-component-id="4"><p>data is here</p></template>…</blazor-ssr>
```

Скрипт `blazor.web.js` подставляет вторую часть на место первой. Интерактивность для этого не нужна.

## Сервер для примеров

**Код:** [`Ex04_App.razor`](code/Examples/Ex04_App.razor), [`Ex04_Host.cs`](code/Examples/Ex04_Host.cs)

```razor
<!DOCTYPE html>
<html lang="en">
<body>
    <Router AppAssembly="typeof(Ex04_App).Assembly">
        <Found Context="routeData">
            <RouteView RouteData="routeData" />
        </Found>
    </Router>
    <script src="_framework/blazor.web.js"></script>
</body>
</html>
```

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Ex04_Host
{
    private static readonly Product[] Products = [new(1, "Pen"), new(2, "Pencil"), new(3, "Cup")];

    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRazorComponents();

        var app = builder.Build();
        app.MapGet("/api/products", (string? search) =>
            Products.Where(p => p.Name.Contains(search ?? "", StringComparison.OrdinalIgnoreCase)));
        app.MapGet("/api/products/{id:int}", (int id) =>
            Products.FirstOrDefault(p => p.Id == id) is { } product
                ? Results.Ok(product)
                : Results.NotFound());
        app.MapRazorComponents<Ex04_App>();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
```

## Лучшие практики

- Компонент зависит от интерфейса, а не от `HttpClient`.
- Списки получайте страницами.
- Повторы и таймауты настраивайте на клиенте, а не в компонентах.
- `[StreamRendering]` — для медленных данных на статических страницах.

## Частые ошибки

- ❌ Запрос на каждое нажатие → ✅ пауза и отмена.
- ❌ `EnsureSuccessStatusCode` и на 404 «не найдено» → ✅ обработайте отдельно.
- ❌ Загрузить таблицу целиком → ✅ постраничный API.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Пагинация и фильтрация](../../../csharp/recipes/pagination-filtering/overview.ru.md)

## Источники

- [Streaming rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0#streaming-rendering)
- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
