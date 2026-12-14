---
title: "Упражнения: кэшированию"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: кэшированию

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Инвалидация при записи

**Задача:** кэшируй имя и удаляй запись после изменения.

**Ожидаемый результат:**

```text
Ann
Bob
```

<details><summary>Подсказка</summary>

`cache.Remove(key)` после записи.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddMemoryCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var stored = "Ann";
app.MapGet("/name", (IMemoryCache cache) => cache.GetOrCreate("name", e => { e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1); return stored; }));
app.MapPut("/name/{value}", (string value, IMemoryCache cache) => { stored = value; cache.Remove("name"); });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/name"));
await http.PutAsync("/name/Bob", null);
Console.WriteLine(await http.GetStringAsync("/name"));
await app.StopAsync();
```

</details>

## 2. 🟡 Vary по параметру

**Задача:** кэш зависит только от `lang`, лишние параметры не создают записей.

**Ожидаемый результат:**

```text
en 1
en 1
fr 2
```

<details><summary>Подсказка</summary>

`SetVaryByQuery("lang")`.

</details>

<details><summary>Решение</summary>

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
app.MapGet("/hello", (string lang) => $"{lang} {Interlocked.Increment(ref builds)}").CacheOutput(p => p.SetVaryByQuery("lang"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var query in new[] { "lang=en", "lang=en&utm=1", "lang=fr" })
    Console.WriteLine(await http.GetStringAsync("/hello?" + query));
await app.StopAsync();
```

</details>

## 3. 🟡 ETag по содержимому

**Задача:** вычисляй `ETag` из содержимого и отвечай `304`.

**Ожидаемый результат:**

```text
304
200
```

<details><summary>Подсказка</summary>

Хеш содержимого в кавычках.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Security.Cryptography;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var content = "v1"u8.ToArray();
app.MapGet("/doc", () => Results.Bytes(content, "text/plain",
    entityTag: new EntityTagHeaderValue($"\"{Convert.ToHexString(SHA256.HashData(content))[..16]}\"")));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var first = await http.GetAsync("/doc");
var request = new HttpRequestMessage(HttpMethod.Get, "/doc");
request.Headers.IfNoneMatch.Add(first.Headers.ETag!);
Console.WriteLine((int)(await http.SendAsync(request)).StatusCode);
content = "v2"u8.ToArray();
var stale = new HttpRequestMessage(HttpMethod.Get, "/doc");
stale.Headers.IfNoneMatch.Add(first.Headers.ETag!);
Console.WriteLine((int)(await http.SendAsync(stale)).StatusCode);
await app.StopAsync();
```

</details>
