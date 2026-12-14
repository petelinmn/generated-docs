---
title: "Развёртывание и наблюдаемость: базовая теория"
lang: ru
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

# Развёртывание и наблюдаемость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [хостинг](../01-hosting/basics.ru.md), основы Docker · **Время:** ~1 ч

## Зачем это нужно

`dotnet run` — инструмент разработчика. На сервере запускают опубликованную сборку.

## Публикация

```bash
dotnet publish -c Release -o out
dotnet out/Shop.dll
```

По умолчанию публикация требует установленного .NET runtime (framework-dependent). `--self-contained -r linux-x64` кладёт runtime рядом. Окружение по умолчанию — `Production`.

## Контейнер

SDK умеет собрать образ без Dockerfile:

```bash
dotnet publish --os linux --arch x64 -t:PublishContainer
```

Образы ASP.NET Core с .NET 8 слушают порт `8080` и запускаются от непривилегированного пользователя.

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

## Ошибки новичка

- ❌ Копировать на сервер исходники и запускать `dotnet run`.
- ❌ Секреты в образе.
- ❌ Ждать, что контейнер слушает порт 80.

## Связанные материалы

- [Dockerfile](../../../docker/overview.ru.md)

## Источники

- [.NET: dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-publish)
- [.NET: Containerize with dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/containers/sdk-publish)
- [ASP.NET Core: Health checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-11.0)
