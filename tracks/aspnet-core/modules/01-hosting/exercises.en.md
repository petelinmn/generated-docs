---
title: "Exercises: hosting and application startup"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: hosting and application startup

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Application version

**Task:** the `/info` endpoint returns the environment name and the `App:Version` setting (`dev` by default). Pass the setting as an argument.

**Expected result:**

```text
Production 1.2.3
```

<details><summary>Hint</summary>

`app.Configuration["App:Version"] ?? "dev"`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(["--App:Version", "1.2.3"]);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/info", () => $"{app.Environment.EnvironmentName} {app.Configuration["App:Version"] ?? "dev"}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/info"));
await app.StopAsync();
```

</details>

## 2. 🟡 Readiness

**Task:** `/ready` answers `503` until the application has fully started and `200` after `ApplicationStarted`. Check the answer after start-up, then request shutdown and print the readiness flag.

**Expected result:**

```text
200
False
```

<details><summary>Hint</summary>

A flag changed by the `ApplicationStarted` and `ApplicationStopping` handlers.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var ready = false;
app.Lifetime.ApplicationStarted.Register(() => ready = true);
app.Lifetime.ApplicationStopping.Register(() => ready = false);
app.MapGet("/ready", () => ready ? Results.Ok() : Results.StatusCode(503));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/ready")).StatusCode);
app.Lifetime.StopApplication();
Console.WriteLine(ready);
await app.StopAsync();
```

A real application uses health checks for this.

</details>

## 3. 🟡 A required setting

**Task:** the application must not start without `Api:Key`; print the error message.

**Expected result:**

```text
Api:Key is required
```

<details><summary>Hint</summary>

`AddOptions<T>().BindConfiguration(...).Validate(...).ValidateOnStart()`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOptions<ApiOptions>()
    .BindConfiguration("Api")
    .Validate(o => o.Key is { Length: > 0 }, "Api:Key is required")
    .ValidateOnStart();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

try { await app.StartAsync(); }
catch (Microsoft.Extensions.Options.OptionsValidationException e) { Console.WriteLine(e.Message); }

class ApiOptions { public string? Key { get; set; } }
```

A start-up error is more visible than a `null` in the first request.

</details>

## 4. 🔴 Cancelling a long operation

**Task:** the handler waits 10 seconds, but on application shutdown it must finish at once and return `cancelled`.

**Expected result:**

```text
cancelled
```

<details><summary>Hint</summary>

`IHostApplicationLifetime.ApplicationStopping` is a `CancellationToken`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/long", async (IHostApplicationLifetime lifetime) =>
{
    try { await Task.Delay(TimeSpan.FromSeconds(10), lifetime.ApplicationStopping); return "done"; }
    catch (OperationCanceledException) { return "cancelled"; }
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var request = http.GetStringAsync("/long");
await Task.Delay(200);
var stopping = app.StopAsync();
Console.WriteLine(await request);
await stopping;
```

Without the token shutdown would wait for the operation or the timeout.

</details>
