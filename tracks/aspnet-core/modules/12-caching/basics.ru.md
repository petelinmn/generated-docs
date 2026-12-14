---
title: "Кэширование: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Кэширование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DI](../07-configuration-and-di/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Один и тот же отчёт не стоит строить для каждого из тысячи запросов.

## IMemoryCache

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddMemoryCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var builds = 0;
app.MapGet("/price/{id}", async (string id, IMemoryCache cache) => await cache.GetOrCreateAsync($"price:{id}", entry =>
{
    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
    return Task.FromResult($"{id} build {++builds}");
}));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var id in new[] { "tea", "tea", "coffee" }) Console.WriteLine(await http.GetStringAsync($"/price/{id}"));
await app.StopAsync();
```

```text
tea build 1
tea build 1
coffee build 2
```

Второй запрос за `tea` не строил значение заново. Ключ должен включать всё, от чего зависит результат.

## Output caching

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOutputCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseOutputCache();

var builds = 0;
app.MapGet("/report", () => $"report {Interlocked.Increment(ref builds)}").CacheOutput(p => p.Expire(TimeSpan.FromMinutes(5)));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/report?x=1"));
Console.WriteLine(await http.GetStringAsync("/report?x=1"));
Console.WriteLine(await http.GetStringAsync("/report?x=2"));
await app.StopAsync();
```

```text
report 1
report 1
report 2
```

Сервер сохраняет ответ целиком; по умолчанию разные строки запроса — разные записи. По умолчанию кэшируются только ответы `200` на `GET` и `HEAD` без аутентификации и без `Set-Cookie`.

## Ошибки новичка

- ❌ Кэш без срока жизни.
- ❌ Ключ без идентификатора пользователя или языка, хотя ответ от них зависит.
- ❌ Изменять объект, взятый из `IMemoryCache`: его увидят все.

## Связанные материалы

- [Рецепт: кэширование](../../../csharp/recipes/caching/basics.ru.md)

## Источники

- [ASP.NET Core: Caching overview](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/overview?view=aspnetcore-11.0)
- [ASP.NET Core: Output caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/output?view=aspnetcore-11.0)
