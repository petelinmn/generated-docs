---
title: "Outgoing HTTP calls: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Outgoing HTTP calls: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP, `async`/`await` · **Time:** ~1 h

## Why you need this

Every new `HttpClient` with its own handler opens its own connections and leaves them behind: under load the ports run out. One eternal client, on the contrary, may not notice DNS changes. The factory solves both problems.

In the examples the application calls itself over loopback on port 5187, so they work without a network.

## A typed client

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("http://127.0.0.1:5187/"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:5187");

app.MapGet("/catalog/{id}", (int id) => new Product(id, "tea"));
app.MapGet("/order/{id}", async (int id, CatalogClient catalog, CancellationToken ct) =>
    $"ordered {(await catalog.GetAsync(id, ct))?.Name}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/order/1"));
await app.StopAsync();

record Product(int Id, string Name);

class CatalogClient(HttpClient http)
{
    public Task<Product?> GetAsync(int id, CancellationToken ct) => http.GetFromJsonAsync<Product>($"catalog/{id}", ct);
}
```

```text
ordered tea
```

A typed client is registered as transient. A named client is `AddHttpClient("catalog", …)` and `factory.CreateClient("catalog")`.

## Beginner mistakes

- ❌ `new HttpClient()` in every handler.
- ❌ `.Result` instead of `await`.
- ❌ Not checking the status code: `GetAsync` does not throw on `404`.

## Related materials

- [Recipe: HTTP client](../../../csharp/recipes/http-client-resilience/basics.en.md)

## Sources

- [ASP.NET Core: IHttpClientFactory](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-11.0)
- [.NET: HttpClient guidelines](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines)
