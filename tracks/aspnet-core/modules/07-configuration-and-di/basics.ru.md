---
title: "Конфигурация, DI и options в вебе: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Конфигурация, DI и options в вебе: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DI в C#](../../../csharp/modules/13-di-config-logging/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Сервер обрабатывает много запросов одновременно. Нужно понимать, какие объекты у них общие, а какие свои.

## Время жизни в запросе

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<Single>();
builder.Services.AddScoped<PerRequest>();
builder.Services.AddTransient<EveryTime>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Single s1, PerRequest p1, PerRequest p2, EveryTime t1, EveryTime t2) =>
    $"single={s1.Id} scoped={p1.Id},{p2.Id} transient={t1.Id},{t2.Id}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

static class Ids { private static int next; public static int Next() => Interlocked.Increment(ref next); }
class Single { public int Id { get; } = Ids.Next(); }
class PerRequest { public int Id { get; } = Ids.Next(); }
class EveryTime { public int Id { get; } = Ids.Next(); }
```

```text
single=1 scoped=2,2 transient=3,4
single=1 scoped=5,5 transient=6,7
```

Singleton один на приложение, scoped — один на запрос, transient новый при каждом получении.

## Настройки

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Shop:Name"] = "Books", ["Shop:PageSize"] = "20" });
builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection("Shop"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Microsoft.Extensions.Options.IOptions<ShopOptions> options) => $"{options.Value.Name} {options.Value.PageSize}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class ShopOptions { public string Name { get; set; } = ""; public int PageSize { get; set; } = 10; }
```

```text
Books 20
```

Значения берутся из `appsettings.json`, переменных окружения (`Shop__Name`) и аргументов; поздний источник перекрывает ранний. Секреты в репозиторий не кладут.

## Ошибки новичка

- ❌ Изменяемое поле в singleton без синхронизации.
- ❌ `builder.Configuration["..."]` по всему коду → ✅ options.
- ❌ `BuildServiceProvider()` во время регистрации → ✅ фабрика или `IConfigureOptions`.

## Связанные материалы

- [Хостинг и конфигурация](../01-hosting/basics.ru.md)

## Источники

- [ASP.NET Core: Dependency injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-11.0)
- [ASP.NET Core: Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-11.0)
