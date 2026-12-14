---
title: "Background services: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Background services: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The host calls `StartAsync` on all `IHostedService` in registration order, then starts accepting requests. It stops them in reverse order. `BackgroundService.StartAsync` starts `ExecuteAsync` and does not wait for it.

```mermaid
sequenceDiagram
    Host->>Service: StartAsync
    Service-->>Host: returns, ExecuteAsync keeps running
    Note over Host: server accepts requests
    Host->>Service: StopAsync, cancels stoppingToken
    Service-->>Host: ExecuteAsync finished or timeout
```

## Reference

| `HostOptions` setting | Default |
|---|---|
| `ShutdownTimeout` | 30 s |
| `StartupTimeout` | unlimited |
| `ServicesStartConcurrently` / `ServicesStopConcurrently` | `false` |
| `BackgroundServiceExceptionBehavior` | `StopHost` |

`IHostedLifecycleService` adds `StartingAsync`, `StartedAsync`, `StoppingAsync`, `StoppedAsync`.

## Gotchas

### An exception stops the application

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Broken>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

try
{
    await app.RunAsync();
    Console.WriteLine("stopped normally");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"RunAsync threw: {e.Message}");
}

class Broken : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(50, stoppingToken);
        throw new InvalidOperationException("boom");
    }
}
```

```text
RunAsync threw: boom
```

This behaviour changed in .NET 11: before, `RunAsync` finished without an exception and the process exited with a success code. Now the exception reaches the calling code.

### The order of stopping

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<First>();
builder.Services.AddHostedService<Second>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await app.StopAsync();

class Named(string name) : IHostedService
{
    public Task StartAsync(CancellationToken ct) { Console.WriteLine($"start {name}"); return Task.CompletedTask; }
    public Task StopAsync(CancellationToken ct) { Console.WriteLine($"stop {name}"); return Task.CompletedTask; }
}

class First() : Named("first");
class Second() : Named("second");
```

```text
start first
start second
stop second
stop first
```

## Trade-offs and alternatives

- A background service is simple but lives in one process with the API: its load affects requests.
- A separate worker service scales independently.
- Hangfire and Quartz.NET give storage, schedules and retries.

## Interview questions

**1. `IHostedService` and `BackgroundService`?**

<details><summary>Answer</summary>

An interface of start and stop versus a base class for a long loop.

</details>

**2. What is the lifetime of a hosted service?**

<details><summary>Answer</summary>

Singleton.

</details>

**3. How do you use a `DbContext`?**

<details><summary>Answer</summary>

Through your own scope.

</details>

**4. What happens on an unhandled exception?**

<details><summary>Answer</summary>

The host stops.

</details>

**5. How do you stop correctly?**

<details><summary>Answer</summary>

React to `stoppingToken` and fit within `ShutdownTimeout`.

</details>

**6. Why not `Task.Run`?**

<details><summary>Answer</summary>

The host does not know about it and will not wait.

</details>

**7. What is backpressure?**

<details><summary>Answer</summary>

Limiting intake when processing cannot keep up.

</details>

**8. A periodic task with three instances?**

<details><summary>Answer</summary>

It runs three times without a distributed lock or a dedicated executor.

</details>

**9. Will an in-memory queue survive a restart?**

<details><summary>Answer</summary>

No.

</details>

**10. Why idempotency?**

<details><summary>Answer</summary>

A job may run again.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| on a schedule | `PeriodicTimer` |
| a queue | `Channel` |
| scoped in the background | `CreateAsyncScope` |
| reliability | a broker or storage |

## Related materials

- [19 · Deployment](../19-deployment-and-observability/overview.en.md)

## Sources

- [.NET: Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
