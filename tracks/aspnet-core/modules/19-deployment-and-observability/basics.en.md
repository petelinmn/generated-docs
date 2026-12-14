---
title: "Deployment and observability: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Deployment and observability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [hosting](../01-hosting/basics.en.md), Docker basics · **Time:** ~1 h

## Why you need this

`dotnet run` is a developer's tool. On a server the published build is run.

## Publishing

```bash
dotnet publish -c Release -o out
dotnet out/Shop.dll
```

By default publishing requires an installed .NET runtime (framework-dependent). `--self-contained -r linux-x64` puts the runtime next to it. The default environment is `Production`.

## A container

The SDK can build an image without a Dockerfile:

```bash
dotnet publish --os linux --arch x64 -t:PublishContainer
```

ASP.NET Core images since .NET 8 listen on port `8080` and run as an unprivileged user.

## Health checks

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"])
    .AddCheck("database", () => HealthCheckResult.Unhealthy("no connection"), tags: ["ready"]);
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = c => c.Tags.Contains("live") });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/health/live", "/health/ready" })
{
    var r = await http.GetAsync(path);
    Console.WriteLine($"{path} {(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
}
await app.StopAsync();
```

```text
/health/live 200 Healthy
/health/ready 503 Unhealthy
```

## Beginner mistakes

- ❌ Copying the sources to the server and running `dotnet run`.
- ❌ Secrets in an image.
- ❌ Expecting a container to listen on port 80.

## Related materials

- [Dockerfile](../../../docker/overview.en.md)

## Sources

- [.NET: dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-publish)
- [.NET: Containerize with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/containers/sdk-publish)
- [ASP.NET Core: Health checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-11.0)
