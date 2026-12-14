---
title: "Exercises: Background services"
lang: en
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

# Exercises: Background services

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 Warm-up

**Task:** a hosted service fills a cache before the application starts accepting requests.

**Expected result:**

```text
warm
```

<details><summary>Hint</summary>

Use `StartAsync`, not `ExecuteAsync`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A bad job

**Task:** a queue processor survives an error in one job.

**Expected result:**

```text
ok 1
skip x
ok 3
```

<details><summary>Hint</summary>

`try/catch` inside `await foreach`.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 A scope per job

**Task:** every job gets a new scoped service.

**Expected result:**

```text
job 1 uses 1
dispose 1
job 2 uses 2
dispose 2
```

<details><summary>Hint</summary>

`IServiceScopeFactory`.

</details>

<details><summary>Solution</summary>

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
