---
title: "Background services: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Background services: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** `async`/`await`, cancellation · **Time:** ~1 h

## Why you need this

A request must answer quickly. Everything that can be done later is moved to the background rather than started with an unsupervised `Task.Run`.

## BackgroundService

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Ticker>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

await app.StartAsync();
await Ticker.Done.Task;
await app.StopAsync();

class Ticker : BackgroundService
{
    public static readonly TaskCompletionSource Done = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(20));
        var count = 0;
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                Console.WriteLine($"tick {++count}");
                if (count == 3) { Done.SetResult(); break; }
            }
        }
        catch (OperationCanceledException) { }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        Console.WriteLine("stopped");
    }
}
```

```text
tick 1
tick 2
tick 3
stopped
```

`PeriodicTimer` does not start the next tick until the previous one is processed.

## A scope in the background

A background service is a singleton. To take a scoped service (for example `DbContext`), create a scope for every unit of work: `await using var scope = scopeFactory.CreateAsyncScope();`.

## Beginner mistakes

- ❌ Not passing `stoppingToken` to operations.
- ❌ A scoped service in the constructor.
- ❌ `while (true)` without a delay and cancellation.

## Related materials

- [Recipe: background jobs](../../../csharp/recipes/background-jobs/basics.en.md)

## Sources

- [ASP.NET Core: Background tasks with hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-11.0)
- [.NET: BackgroundService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.backgroundservice?view=net-11.0-pp)
