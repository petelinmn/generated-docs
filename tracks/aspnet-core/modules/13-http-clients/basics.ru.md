---
title: "Исходящие HTTP-вызовы: базовая теория"
lang: ru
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

# Исходящие HTTP-вызовы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP, `async`/`await` · **Время:** ~1 ч

## Зачем это нужно

Каждый новый `HttpClient` с собственным обработчиком открывает свои соединения и оставляет их после себя: под нагрузкой кончаются порты. Один вечный клиент, наоборот, может не замечать смены DNS. Фабрика решает обе проблемы.

В примерах приложение вызывает само себя по loopback на порту 5187 — так они работают без сети.

## Типизированный клиент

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

Типизированный клиент регистрируется как transient. Именованный клиент — `AddHttpClient("catalog", …)` и `factory.CreateClient("catalog")`.

## Ошибки новичка

- ❌ `new HttpClient()` в каждом обработчике.
- ❌ `.Result` вместо `await`.
- ❌ Не проверять код ответа: `GetAsync` не бросает исключение на `404`.

## Связанные материалы

- [Рецепт: HTTP-клиент](../../../csharp/recipes/http-client-resilience/basics.ru.md)

## Источники

- [ASP.NET Core: IHttpClientFactory](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-11.0)
- [.NET: HttpClient guidelines](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines)
