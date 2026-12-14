---
title: "Hosting and application startup: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Hosting and application startup: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Configuration order

The same keys come from different places. Whatever is added later wins:

1. `appsettings.json`;
2. `appsettings.{Environment}.json`;
3. user secrets (only in `Development`);
4. environment variables;
5. command-line arguments.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

Environment.SetEnvironmentVariable("Greeting", "from environment");
Environment.SetEnvironmentVariable("Db__Host", "db.local");

var fromEnv = WebApplication.CreateBuilder([]);
var fromArgs = WebApplication.CreateBuilder(["--Greeting", "from command line"]);
Console.WriteLine(fromEnv.Configuration["Greeting"]);
Console.WriteLine(fromArgs.Configuration["Greeting"]);
Console.WriteLine(fromEnv.Configuration["Db:Host"]);
```

```text
from environment
from command line
db.local
```

A double underscore in a variable name means nesting: `Db__Host` is the key `Db:Host`.

## Lifetime

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Worker>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Lifetime.ApplicationStarted.Register(() => Console.WriteLine("ApplicationStarted"));
app.Lifetime.ApplicationStopping.Register(() => Console.WriteLine("ApplicationStopping"));
app.Lifetime.ApplicationStopped.Register(() => Console.WriteLine("ApplicationStopped"));

await app.StartAsync();
await app.StopAsync();

class Worker : IHostedService
{
    public Task StartAsync(CancellationToken token) { Console.WriteLine("Worker.StartAsync"); return Task.CompletedTask; }
    public Task StopAsync(CancellationToken token) { Console.WriteLine("Worker.StopAsync"); return Task.CompletedTask; }
}
```

```text
Worker.StartAsync
ApplicationStarted
ApplicationStopping
Worker.StopAsync
ApplicationStopped
```

Hosted services start before the application declares itself started and stop after the `ApplicationStopping` signal.

## Graceful shutdown

On `Ctrl+C` or `SIGTERM` the server stops accepting new connections and lets current requests finish:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/slow", async () => { await Task.Delay(500); return "finished"; });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var request = http.GetStringAsync("/slow");
await Task.Delay(100);
await app.StopAsync();
Console.WriteLine(await request);
```

```text
finished
```

The time for this is limited (`HostOptions.ShutdownTimeout`, 30 seconds by default). Long operations must watch a `CancellationToken`.

## Best practices

- Move registration into extension methods (`AddOrders(this IServiceCollection)`).
- Check required settings at start-up (`ValidateOnStart`).
- In a container write logs to standard output.

## Common mistakes

- ❌ Thinking `appsettings.json` overrides environment variables — it is the other way round.
- ❌ Blocking `ApplicationStarted` with long work.
- ❌ `app.Run()` before the endpoints are registered: the code after it runs only at shutdown.

## Related materials

- [14 · Background services](../14-background-services/overview.en.md)

## Sources

- [ASP.NET Core: Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-11.0)
- [.NET: Generic Host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host)
