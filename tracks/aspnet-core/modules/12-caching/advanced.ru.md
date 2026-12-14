---
title: "Кэширование: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Кэширование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## HybridCache

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.Extensions.Caching.Hybrid@11.0.0
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHybridCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var builds = 0;
app.MapGet("/user/{id}", async (int id, HybridCache cache, CancellationToken ct) =>
    await cache.GetOrCreateAsync($"user:{id}", async token =>
    {
        await Task.Delay(200, token);
        return $"user {id} build {Interlocked.Increment(ref builds)}";
    }, tags: ["users"], cancellationToken: ct));
app.MapDelete("/cache/users", async (HybridCache cache) => await cache.RemoveByTagAsync("users"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var answers = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => http.GetStringAsync("/user/1")));
Console.WriteLine($"{answers.Distinct().Count()} distinct: {answers[0]}");
await http.DeleteAsync("/cache/users");
Console.WriteLine(await http.GetStringAsync("/user/1"));
await app.StopAsync();
```

```text
1 distinct: user 1 build 1
user 1 build 2
```

Двадцать одновременных запросов вызвали построение один раз: это защита от stampede. Если зарегистрирован `IDistributedCache` (например, [Redis](../../../redis/overview.ru.md)), он становится вторым уровнем.

## Инвалидация output cache

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.OutputCaching;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOutputCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseOutputCache();

var title = "old";
app.MapGet("/title", () => title).CacheOutput(p => p.Tag("titles"));
app.MapPut("/title/{value}", async (string value, IOutputCacheStore store, CancellationToken ct) =>
{
    title = value;
    await store.EvictByTagAsync("titles", ct);
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/title"));
await http.PutAsync("/title/new", null);
Console.WriteLine(await http.GetStringAsync("/title"));
await app.StopAsync();
```

```text
old
new
```

## Кэш клиента и прокси

`Cache-Control` управляет чужими кэшами, `ETag` и `If-None-Match` позволяют ответить `304` без тела:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/logo", () => Results.Bytes("logo-bytes"u8.ToArray(), "text/plain", entityTag: new Microsoft.Net.Http.Headers.EntityTagHeaderValue("\"v1\"")));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var first = await http.GetAsync("/logo");
Console.WriteLine($"{(int)first.StatusCode} {first.Headers.ETag}");
var request = new HttpRequestMessage(HttpMethod.Get, "/logo");
request.Headers.IfNoneMatch.Add(first.Headers.ETag!);
Console.WriteLine((int)(await http.SendAsync(request)).StatusCode);
await app.StopAsync();
```

```text
200 "v1"
304
```

## Лучшие практики

- Срок жизни плюс инвалидация по событию.
- Ограничь размер (`SizeLimit`) и измеряй долю попаданий.
- Для персонального — `Cache-Control: private` или `no-store`.

## Частые ошибки

- ❌ Локальный кэш при нескольких копиях без учёта расхождения.
- ❌ Ключ из непроверенного ввода без ограничения: память растёт.

## Связанные материалы

- [Паттерны в Redis](../../../redis/overview.ru.md)

## Источники

- [ASP.NET Core: HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid?view=aspnetcore-11.0)
- [ASP.NET Core: Response caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/response?view=aspnetcore-11.0)
