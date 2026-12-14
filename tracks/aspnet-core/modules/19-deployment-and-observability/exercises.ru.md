---
title: "Упражнения: развёртыванию и наблюдаемости"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: развёртыванию и наблюдаемости

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Readiness после прогрева

**Задача:** readiness отвечает `503`, пока не выставлен флаг.

**Ожидаемый результат:**

```text
503
200
```

<details><summary>Подсказка</summary>

Проверка читает singleton с флагом.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var ready = false;
builder.Services.AddHealthChecks().AddCheck("warmup", () => ready ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy());
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapHealthChecks("/ready");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/ready")).StatusCode);
ready = true;
Console.WriteLine((int)(await http.GetAsync("/ready")).StatusCode);
await app.StopAsync();
```

</details>

## 2. 🟡 Подробный ответ проверки

**Задача:** верни JSON со статусом каждой проверки.

**Ожидаемый результат:**

```text
{"database":"Healthy","cache":"Degraded"}
```

<details><summary>Подсказка</summary>

`HealthCheckOptions.ResponseWriter`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHealthChecks()
    .AddCheck("database", () => HealthCheckResult.Healthy())
    .AddCheck("cache", () => HealthCheckResult.Degraded());
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapHealthChecks("/healthz", new HealthCheckOptions
{
    ResponseWriter = (context, report) => context.Response.WriteAsJsonAsync(
        report.Entries.ToDictionary(e => e.Key, e => e.Value.Status.ToString())),
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/healthz"));
await app.StopAsync();
```

Подробный отчёт не стоит открывать наружу.

</details>

## 3. 🟡 Scope в логах

**Задача:** добавь `OrderId` ко всем записям внутри обработки заказа и проверь своим провайдером.

**Ожидаемый результат:**

```text
payment delayed [Order 42]
```

<details><summary>Подсказка</summary>

`logger.BeginScope` и провайдер с `ISupportExternalScope`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var sink = new ScopePrinter();
builder.Logging.AddProvider(sink);
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/orders/{id}", (int id, ILogger<Program> logger) =>
{
    using var scope = logger.BeginScope("Order {OrderId}", id);
    logger.LogWarning("payment delayed");
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.PostAsync("/orders/42", null);
await app.StopAsync();

class ScopePrinter : ILoggerProvider, ISupportExternalScope, ILogger
{
    private IExternalScopeProvider? scopes;
    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => scopes = scopeProvider;
    public ILogger CreateLogger(string categoryName) => this;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => scopes?.Push(state);
    public bool IsEnabled(LogLevel logLevel) => logLevel == LogLevel.Warning;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? e, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(level)) return;
        var found = new List<string>();
        scopes?.ForEachScope((s, list) => { if (s!.ToString()!.StartsWith("Order")) list.Add(s.ToString()!); }, found);
        Console.WriteLine($"{formatter(state, e)} [{string.Join("; ", found)}]");
    }
    public void Dispose() { }
}
```

</details>
