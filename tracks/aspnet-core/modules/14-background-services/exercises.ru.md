---
title: "Упражнения: фоновым сервисам"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: фоновым сервисам

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Прогрев

**Задача:** hosted service заполняет кэш до того, как приложение начнёт принимать запросы.

**Ожидаемый результат:**

```text
warm
```

<details><summary>Подсказка</summary>

Используй `StartAsync`, а не `ExecuteAsync`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<Store>();
builder.Services.AddHostedService<Warmup>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Store store) => store.Value);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class Store { public string Value { get; set; } = "empty"; }

class Warmup(Store store) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(50, cancellationToken);
        store.Value = "warm";
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
```

</details>

## 2. 🟡 Плохое задание

**Задача:** обработчик очереди переживает ошибку в одном задании.

**Ожидаемый результат:**

```text
ok 1
skip x
ok 3
```

<details><summary>Подсказка</summary>

`try/catch` внутри `await foreach`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Threading.Channels;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var queue = Channel.CreateUnbounded<string>();
builder.Services.AddSingleton(queue.Reader);
builder.Services.AddHostedService<Parser>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var item in new[] { "1", "x", "3" }) queue.Writer.TryWrite(item);
queue.Writer.Complete();
await Parser.Done.Task;
await app.StopAsync();

class Parser(ChannelReader<string> reader) : BackgroundService
{
    public static readonly TaskCompletionSource Done = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var item in reader.ReadAllAsync(stoppingToken))
        {
            try { Console.WriteLine($"ok {int.Parse(item)}"); }
            catch (FormatException) { Console.WriteLine($"skip {item}"); }
        }
        Done.SetResult();
    }
}
```

</details>

## 3. 🟡 Scope на задание

**Задача:** каждое задание получает новый scoped-сервис.

**Ожидаемый результат:**

```text
job 1 uses 1
dispose 1
job 2 uses 2
dispose 2
```

<details><summary>Подсказка</summary>

`IServiceScopeFactory`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddScoped<Unit>();
builder.Services.AddHostedService<Jobs>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await Jobs.Done.Task;
await app.StopAsync();

class Unit : IDisposable
{
    private static int next;
    public int Id { get; } = Interlocked.Increment(ref next);
    public void Dispose() => Console.WriteLine($"dispose {Id}");
}

class Jobs(IServiceScopeFactory scopes) : BackgroundService
{
    public static readonly TaskCompletionSource Done = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();
        for (var job = 1; job <= 2; job++)
        {
            await using var scope = scopes.CreateAsyncScope();
            Console.WriteLine($"job {job} uses {scope.ServiceProvider.GetRequiredService<Unit>().Id}");
        }
        Done.SetResult();
    }
}
```

</details>
