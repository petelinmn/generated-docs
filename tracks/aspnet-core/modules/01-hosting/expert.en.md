---
title: "Hosting and application startup: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Hosting and application startup: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`WebApplication` is at once the host (`IHost`), the pipeline builder (`IApplicationBuilder`) and the route builder (`IEndpointRouteBuilder`). At start-up it wraps your middleware in its own: the developer exception page in `Development` and routing at the beginning, endpoint execution at the end.

```mermaid
flowchart LR
    B[CreateBuilder] --> S[Services and configuration] --> Bd[Build] --> P[Pipeline and endpoints] --> R[Start hosted services] --> K[Kestrel listens]
```

## Reference

### Three builders

| Method | What is inside | When |
|---|---|---|
| `CreateBuilder` | all the defaults | ordinary applications |
| `CreateSlimBuilder` | a minimum, without some providers and HTTPS by default | Native AOT, small services |
| `CreateEmptyBuilder` | almost nothing, not even a server | full control |

### Host environment variables

| Variable | Meaning |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | environment name |
| `ASPNETCORE_URLS` | full addresses |
| `ASPNETCORE_HTTP_PORTS`, `ASPNETCORE_HTTPS_PORTS` | ports only |
| `DOTNET_ENVIRONMENT` | the same for any .NET host |

`ASPNETCORE_URLS` and `--urls` take priority over `*_PORTS`.

## Gotchas

### The environment cannot be changed after creation

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
try { builder.WebHost.UseEnvironment("Staging"); }
catch (NotSupportedException e) { Console.WriteLine(e.GetType().Name); }

var staged = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Staging" });
Console.WriteLine(staged.Environment.EnvironmentName);
```

```text
NotSupportedException
Staging
```

The environment name affects which configuration files have already been read, so it is set only in `WebApplicationOptions` or from outside.

### Configuration keys are case-insensitive

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(["--Feature:Enabled", "true"]);
Console.WriteLine(builder.Configuration["feature:enabled"]);
Console.WriteLine(builder.Configuration["missing"] is null);
```

```text
true
True
```

A missing key gives `null`, not an error: a typo in the name passes silently.

### A failing hosted service

By default an unhandled exception in a `BackgroundService` stops the whole application, and since .NET 11 the host's `RunAsync` and `StopAsync` also throw that exception.

## Trade-offs and alternatives

- A file-based app is handy for experiments and small tools; a service needs a project with tests.
- `CreateSlimBuilder` reduces size, but some features have to be added by hand.
- Settings through environment variables suit containers, files suit long structures.

## Interview questions

**1. What does `CreateBuilder` do?**

<details><summary>Answer</summary>

It sets up configuration, logging, the dependency container and Kestrel with default values.

</details>

**2. What is the default environment?**

<details><summary>Answer</summary>

`Production`.

</details>

**3. Which wins: `appsettings.json` or an environment variable?**

<details><summary>Answer</summary>

The environment variable: it is added later.

</details>

**4. How do you set a nested key with an environment variable?**

<details><summary>Answer</summary>

With a double underscore: `Db__Host`.

</details>

**5. How is `CreateSlimBuilder` different?**

<details><summary>Answer</summary>

It includes a minimum of features for the sake of size and AOT compatibility.

</details>

**6. What happens on `SIGTERM`?**

<details><summary>Answer</summary>

The application stops accepting connections, waits for current requests and stops services within the timeout.

</details>

**7. Where are services registered?**

<details><summary>Answer</summary>

In `builder.Services` before calling `Build`.

</details>

**8. What is `launchSettings.json` for?**

<details><summary>Answer</summary>

Launch profiles for development; it plays no part in a deployed application.

</details>

**9. What is `IHostApplicationLifetime`?**

<details><summary>Answer</summary>

Signals about start and stop, and a way to request shutdown.

</details>

**10. How do you learn the real port with `:0`?**

<details><summary>Answer</summary>

Read `app.Urls` after start-up.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| environment | `ASPNETCORE_ENVIRONMENT` |
| addresses | `ASPNETCORE_HTTP_PORTS` or `--urls` |
| nested key | `Section__Key` |
| reacting to shutdown | `ApplicationStopping` |

## Related materials

- [16 · Kestrel and protocols](../16-kestrel-and-protocols/overview.en.md)
- [19 · Deployment and observability](../19-deployment-and-observability/overview.en.md)

## Sources

- [ASP.NET Core: WebApplication and WebApplicationBuilder](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/webapplication?view=aspnetcore-11.0)
- [ASP.NET Core: Web host and hosting settings](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/web-host?view=aspnetcore-11.0)
