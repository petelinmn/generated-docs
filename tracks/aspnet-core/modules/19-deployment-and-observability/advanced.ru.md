---
title: "Развёртывание и наблюдаемость: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Развёртывание и наблюдаемость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Структурные логи

```csharp
logger.LogInformation("Order {OrderId} paid, total {Total}", id, total);
```

Шаблон с именованными полями позволяет искать по `OrderId`. Интерполяция `$"Order {id}"` эту структуру теряет. Секреты и персональные данные не логируют.

## Метрики

Фреймворк уже измеряет запросы. Прочитать их можно `MeterListener`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Diagnostics.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/items/{id}", (int id) => "ok");

var seen = new System.Collections.Concurrent.ConcurrentQueue<string>();
using var listener = new MeterListener();
listener.InstrumentPublished = (instrument, l) =>
{
    if (instrument.Meter.Name == "Microsoft.AspNetCore.Hosting" && instrument.Name == "http.server.request.duration")
        l.EnableMeasurementEvents(instrument);
};
listener.SetMeasurementEventCallback<double>((instrument, value, tags, state) =>
{
    var map = tags.ToArray().ToDictionary(t => t.Key, t => t.Value?.ToString());
    seen.Enqueue($"{instrument.Name} route={map["http.route"]} status={map["http.response.status_code"]}");
});
listener.Start();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/items/1");
await http.GetStringAsync("/items/2");
await Task.Delay(200);
foreach (var line in seen) Console.WriteLine(line);
await app.StopAsync();
```

```text
http.server.request.duration route=/items/{id} status=200
http.server.request.duration route=/items/{id} status=200
```

В метках — шаблон маршрута, а не путь: так число рядов не растёт с числом заказов.

## Трассировки и OpenTelemetry

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package OpenTelemetry.Extensions.Hosting@1.22.0
#:package OpenTelemetry.Exporter.InMemory@1.22.0
using System.Diagnostics;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var spans = new List<Activity>();
builder.Services.AddOpenTelemetry().WithTracing(t => t.AddSource("Microsoft.AspNetCore").AddSource("Shop").AddInMemoryExporter(spans));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var source = new ActivitySource("Shop");
app.MapGet("/orders/{id}", (int id) =>
{
    using var activity = source.StartActivity("load order");
    return "ok";
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/orders/7");
await app.StopAsync();
app.Services.GetRequiredService<TracerProvider>().ForceFlush();
foreach (var span in spans.OrderBy(s => s.StartTimeUtc))
    Console.WriteLine($"{span.DisplayName} route={span.GetTagItem("http.route") ?? "-"} child={span.ParentSpanId != default}");
```

```text
GET /orders/{id} route=/orders/{id} child=False
load order route=- child=True
```

Трассировка связывает серверный спан и твой вложенный в одно дерево. Начиная с .NET 11 фреймворк сам заполняет стандартные атрибуты HTTP, поэтому достаточно `AddSource("Microsoft.AspNetCore")`. В проде вместо экспорта в память используют OTLP.

## Лучшие практики

- Корреляция логов по trace id.
- Оповещения по долям ошибок и перцентилям задержки.
- Один и тот же образ для всех окружений, различия — в конфигурации.

## Частые ошибки

- ❌ Идентификатор пользователя в метках метрики.
- ❌ Health check, выполняющий тяжёлый запрос.

## Связанные материалы

- [Логи и ошибки](../../../application-security/modules/13-logging-and-errors/overview.ru.md)

## Источники

- [.NET: Observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
- [ASP.NET Core: Metrics](https://learn.microsoft.com/en-us/aspnet/core/log-mon/metrics/metrics?view=aspnetcore-11.0)
