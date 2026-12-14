---
title: "Упражнения: хостинг и запуск приложения"
lang: ru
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

# Упражнения: хостинг и запуск приложения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Версия приложения

**Задача:** конечная точка `/info` возвращает имя окружения и значение настройки `App:Version` (по умолчанию `dev`). Настройку передай аргументом.

**Ожидаемый результат:**

```text
Production 1.2.3
```

<details><summary>Подсказка</summary>

`app.Configuration["App:Version"] ?? "dev"`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Готовность

**Задача:** `/ready` отвечает `503`, пока приложение не запустилось полностью, и `200` после `ApplicationStarted`. Проверь ответ после запуска, затем запроси остановку и выведи флаг готовности.

**Ожидаемый результат:**

```text
200
False
```

<details><summary>Подсказка</summary>

Флаг, который меняют обработчики `ApplicationStarted` и `ApplicationStopping`.

</details>

<details><summary>Решение</summary>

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

В настоящем приложении для этого есть health checks.

</details>

## 3. 🟡 Обязательная настройка

**Задача:** приложение не должно стартовать без `Api:Key`; выведи сообщение об ошибке.

**Ожидаемый результат:**

```text
Api:Key is required
```

<details><summary>Подсказка</summary>

`AddOptions<T>().BindConfiguration(...).Validate(...).ValidateOnStart()`.

</details>

<details><summary>Решение</summary>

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

Ошибка при старте заметнее, чем `null` в первом запросе.

</details>

## 4. 🔴 Отмена долгой операции

**Задача:** обработчик ждёт 10 секунд, но при остановке приложения должен завершиться сразу и вернуть `cancelled`.

**Ожидаемый результат:**

```text
cancelled
```

<details><summary>Подсказка</summary>

`IHostApplicationLifetime.ApplicationStopping` — это `CancellationToken`.

</details>

<details><summary>Решение</summary>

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

Без токена остановка ждала бы окончания операции или тайм-аута.

</details>
