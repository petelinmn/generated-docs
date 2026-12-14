---
title: "Hosting and application startup: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Hosting and application startup: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** C#, HTTP basics · **Time:** ~1 h

## Why it matters

A web application needs a server, settings, logs and a way to assemble objects. The host creates all of that, so you write only the handlers.

## The first application

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "Hello");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

```text
Hello
```

The `#:` lines are needed only by a file-based app. `app.Urls.Add("http://127.0.0.1:0")` asks for any free port; in an ordinary project the whole tail is replaced by `app.Run()`.

## Two phases

| Phase | Object | What happens |
|---|---|---|
| setup | `builder` | `builder.Services`, `builder.Configuration`, `builder.Logging` |
| running | `app` | `app.Use...`, `app.Map...`, `app.Run()` |

After `Build` the service collection is read-only.

## Environments

The environment name comes from the `ASPNETCORE_ENVIRONMENT` variable (or `DOTNET_ENVIRONMENT`). If it is not set, it is `Production`.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
Console.WriteLine(app.Environment.EnvironmentName);
Console.WriteLine(app.Environment.IsDevelopment());
```

```text
Production
False
```

`dotnet run` in a project takes the environment and addresses from `Properties/launchSettings.json`. That file is used only during development and is not deployed to the server.

## Addresses

| Way | Example |
|---|---|
| argument | `--urls http://localhost:5005` |
| variable | `ASPNETCORE_URLS=http://+:8080` |
| ports only | `ASPNETCORE_HTTP_PORTS=8080` |
| Kestrel configuration | the `Kestrel:Endpoints` section |

The official .NET container images listen on port 8080 by default.

## Beginner mistakes

- ❌ Registering a service after `Build` → ✅ before `Build`.
- ❌ Hard-coding the port → ✅ an environment setting.
- ❌ Running a server in `Development` → ✅ `Production` by default.

## Related materials

- [Configuration and host in C#](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [ASP.NET Core: Fundamentals](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/?view=aspnetcore-11.0)
- [ASP.NET Core: Environments](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/environments?view=aspnetcore-11.0)
