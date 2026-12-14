---
title: "Упражнения: производительности и Native AOT"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: производительности и Native AOT

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Лимит на клиента

**Задача:** по два запроса на каждое значение `X-Client`.

**Ожидаемый результат:**

```text
a: 200
a: 200
a: 429
b: 200
```

<details><summary>Подсказка</summary>

`AddPolicy` и `RateLimitPartition.GetFixedWindowLimiter`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("per-client", c => RateLimitPartition.GetFixedWindowLimiter(c.Request.Headers["X-Client"].ToString(),
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 2, Window = TimeSpan.FromMinutes(1) }));
});
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseRateLimiter();

app.MapGet("/", () => "ok").RequireRateLimiting("per-client");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var client in new[] { "a", "a", "a", "b" })
{
    var request = new HttpRequestMessage(HttpMethod.Get, "/");
    request.Headers.Add("X-Client", client);
    Console.WriteLine($"{client}: {(int)(await http.SendAsync(request)).StatusCode}");
}
await app.StopAsync();
```

Заголовок от клиента годится только для учебного примера: настоящий ключ берут из аутентифицированной identity или адреса.

</details>

## 2. 🟡 Потоковый ответ

**Задача:** отдай 3 элемента как `IAsyncEnumerable<int>`.

**Ожидаемый результат:**

```text
[1,2,3]
```

<details><summary>Подсказка</summary>

Асинхронный итератор с `yield return`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/numbers", () => Numbers());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/numbers"));
await app.StopAsync();

static async IAsyncEnumerable<int> Numbers()
{
    for (var i = 1; i <= 3; i++)
    {
        await Task.Delay(10);
        yield return i;
    }
}
```

</details>

## 3. 🟡 Метрика длительности

**Задача:** посчитай запросы своим счётчиком `Meter` и прочитай его `MeterListener`.

**Ожидаемый результат:**

```text
orders=3
```

<details><summary>Подсказка</summary>

`listener.SetMeasurementEventCallback<long>`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Diagnostics.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var meter = new Meter("Shop");
var orders = meter.CreateCounter<long>("shop.orders");
app.MapPost("/orders", () => orders.Add(1));

long total = 0;
using var listener = new MeterListener();
listener.InstrumentPublished = (instrument, l) => { if (instrument.Meter == meter) l.EnableMeasurementEvents(instrument); };
listener.SetMeasurementEventCallback<long>((_, value, _, _) => Interlocked.Add(ref total, value));
listener.Start();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
for (var i = 0; i < 3; i++) await http.PostAsync("/orders", null);
Console.WriteLine($"orders={total}");
await app.StopAsync();
```

</details>
