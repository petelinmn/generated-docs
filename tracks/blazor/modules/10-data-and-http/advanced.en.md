---
title: "Blazor: data and HTTP — advanced"
lang: en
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

# Blazor: data and HTTP — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Search as you type

**Code:** [`Ex02_Search.razor`](code/Examples/Ex02_Search.razor)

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

A pause (debounce) reduces the number of requests, cancellation stops an old answer from overwriting a new one.

## Streaming rendering

**Code:** [`Ex03_Streaming.razor`](code/Examples/Ex03_Streaming.razor)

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

Without the attribute the server would wait for the data and return a complete page. With `[StreamRendering]` the response arrives in two parts:

```text
<!--bl:4--><p>Loading...</p><!--/bl:4-->
…
<blazor-ssr><template blazor-component-id="4"><p>data is here</p></template>…</blazor-ssr>
```

The `blazor.web.js` script puts the second part in place of the first. No interactivity is needed for this.

## The server for the examples

**Code:** [`Ex04_App.razor`](code/Examples/Ex04_App.razor), [`Ex04_Host.cs`](code/Examples/Ex04_Host.cs)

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

## Best practices

- A component depends on an interface, not on `HttpClient`.
- Fetch lists page by page.
- Configure retries and timeouts on the client, not in components.
- `[StreamRendering]` is for slow data on static pages.

## Common mistakes

- ❌ A request on every keystroke → ✅ a pause and cancellation.
- ❌ `EnsureSuccessStatusCode` for a 404 "not found" too → ✅ handle it separately.
- ❌ Loading a whole table → ✅ a paged API.

## Related materials

- [Expert](expert.en.md)
- [Pagination and filtering](../../../csharp/recipes/pagination-filtering/overview.en.md)

## Sources

- [Streaming rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0#streaming-rendering)
- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
