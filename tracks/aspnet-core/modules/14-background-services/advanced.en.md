---
title: "Background services: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Background services: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A queue on a Channel

An endpoint puts a job and answers `202`, a service processes the queue:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Threading.Channels;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton(Channel.CreateBounded<int>(100));
builder.Services.AddHostedService<Worker>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/jobs/{id}", (int id, Channel<int> queue) =>
    queue.Writer.TryWrite(id) ? Results.Accepted() : Results.StatusCode(503));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var id in new[] { 1, 2 }) Console.WriteLine((int)(await http.PostAsync($"/jobs/{id}", null)).StatusCode);
app.Services.GetRequiredService<Channel<int>>().Writer.Complete();
await Worker.Done.Task;
await app.StopAsync();

class Worker(Channel<int> queue) : BackgroundService
{
    public static readonly TaskCompletionSource Done = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var processed = new List<int>();
        await foreach (var id in queue.Reader.ReadAllAsync(stoppingToken))
            processed.Add(id);
        Console.WriteLine($"processed {string.Join(",", processed)}");
        Done.SetResult();
    }
}
```

```text
202
202
processed 1,2
```

A bounded queue gives backpressure: when it overflows the client learns at once.

## Errors inside the loop

Wrap the processing of one job in `try/catch` so that one bad job does not stop the whole service. Let cancellation by `stoppingToken` go out.

## Shutdown

On shutdown the host cancels `stoppingToken` and waits for services no longer than `HostOptions.ShutdownTimeout` (30 seconds). Split long work into parts so as to finish in time.

## Best practices

- Jobs are idempotent: after a failure they may run again.
- Metrics of queue length and errors.
- With several instances of the application remember: a periodic task runs in each.

## Common mistakes

- ❌ `Task.Run` from a request handler: the task is lost on shutdown.
- ❌ Long synchronous work before the first `await` in `StartAsync`.

## Related materials

- [Queue patterns](../../../rabbitmq/overview.en.md)

## Sources

- [.NET: Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
- [ASP.NET Core: Queued background tasks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-11.0#queued-background-tasks)
