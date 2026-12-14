---
title: "Упражнения: конфигурации, DI и options"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: конфигурации, DI и options

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Счётчик на запрос и на приложение

**Задача:** покажи, что общий счётчик растёт между запросами, а счётчик запроса всегда 1.

**Ожидаемый результат:**

```text
total=1 local=1
total=2 local=1
```

<details><summary>Подсказка</summary>

Один класс зарегистрируй дважды через два разных типа.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<Total>();
builder.Services.AddScoped<Local>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Total total, Local local) => $"total={total.Add()} local={local.Add()}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
for (var i = 0; i < 2; i++) Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class Counter { private int value; public int Add() => Interlocked.Increment(ref value); }
class Total : Counter;
class Local : Counter;
```

</details>

## 2. 🟡 Декоратор

**Задача:** оберни сервис цен кэширующим декоратором средствами встроенного контейнера.

**Ожидаемый результат:**

```text
load tea
3
3
```

<details><summary>Подсказка</summary>

Зарегистрируй конкретный класс, а интерфейс — фабрикой.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<SlowPrices>();
builder.Services.AddSingleton<IPrices>(sp => new CachedPrices(sp.GetRequiredService<SlowPrices>()));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/price/{id}", (string id, IPrices prices) => prices.Get(id));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/price/tea"));
Console.WriteLine(await http.GetStringAsync("/price/tea"));
await app.StopAsync();

interface IPrices { int Get(string id); }
class SlowPrices : IPrices { public int Get(string id) { Console.WriteLine($"load {id}"); return id.Length; } }
class CachedPrices(IPrices inner) : IPrices
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> cache = new();
    public int Get(string id) => cache.GetOrAdd(id, inner.Get);
}
```

Это учебный кэш без ограничения размера; настоящий кэш разобран в [модуле 12](../12-caching/overview.ru.md).

</details>

## 3. 🟡 Настройки, меняющиеся на ходу

**Задача:** измени значение конфигурации во время работы и покажи разницу `IOptions` и `IOptionsMonitor`.

**Ожидаемый результат:**

```text
options=old monitor=old
options=old monitor=new
```

<details><summary>Подсказка</summary>

Присвой `app.Configuration["Feature:Name"]` и вызови `((IConfigurationRoot)app.Configuration).Reload()`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Feature:Name"] = "old" });
builder.Services.Configure<Feature>(builder.Configuration.GetSection("Feature"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Microsoft.Extensions.Options.IOptions<Feature> once, Microsoft.Extensions.Options.IOptionsMonitor<Feature> live) =>
    $"options={once.Value.Name} monitor={live.CurrentValue.Name}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
app.Configuration["Feature:Name"] = "new";
((IConfigurationRoot)app.Configuration).Reload();
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class Feature { public string Name { get; set; } = ""; }
```

</details>
