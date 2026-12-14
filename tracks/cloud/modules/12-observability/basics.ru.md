---
title: "12 · Наблюдаемость: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 12-observability
part: 2
tags: [observability, azure-monitor, application-insights, kql, opentelemetry]
versions: "Azure Monitor; Application Insights; Azure.Monitor.OpenTelemetry.Exporter 1.10.0; OpenTelemetry 1.21.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 12 · Наблюдаемость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Из чего состоит Azure Monitor и что делает приложение.

## Три вида данных

| Данные | Где | Для чего |
|---|---|---|
| Метрики | база временных рядов | быстрые графики и оповещения |
| Логи | Log Analytics workspace, язык KQL | поиск и разбор |
| Трейсы | Application Insights | путь запроса через сервисы |

Метрики платформы и Activity log собираются автоматически. **Логи ресурсов — нет**: пока не создана diagnostic setting, их не будет и задним числом их не получить.

## Application Insights и OpenTelemetry

Application Insights — это APM в составе Azure Monitor. Приложение пишет span, метрики и логи через OpenTelemetry, а экспортёр отправляет их по строке подключения. Для ASP.NET Core Microsoft предлагает дистрибутив:

```csharp
using Microsoft.OpenTelemetry;

builder.UseMicrosoftOpenTelemetry(options => options.Exporters = ExportTarget.AzureMonitor);
// The connection string comes from APPLICATIONINSIGHTS_CONNECTION_STRING
```

Ниже — не дистрибутив, а низкоуровневый экспортёр трейсов: он направлен на локальный слушатель, чтобы увидеть отправляемое.

Директивы `using`:

```csharp
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Azure.Monitor.OpenTelemetry.Exporter;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
```

```csharp
// A stand-in for the ingestion endpoint: a loopback listener that records what is sent.
var port = FreePort();
using var listener = new HttpListener();
listener.Prefixes.Add($"http://127.0.0.1:{port}/");
listener.Start();
var bodies = new List<string>();
var server = Task.Run(async () =>
{
    while (listener.IsListening)
    {
        HttpListenerContext http;
        try { http = await listener.GetContextAsync(); } catch (Exception) { return; }
        Stream input = http.Request.InputStream;
        if (http.Request.Headers["Content-Encoding"] == "gzip") input = new GZipStream(input, CompressionMode.Decompress);
        var body = await new StreamReader(input).ReadToEndAsync();
        var items = body.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        bodies.AddRange(items);
        var reply = Encoding.UTF8.GetBytes($$"""{"itemsReceived":{{items.Length}},"itemsAccepted":{{items.Length}},"errors":[]}""");
        http.Response.ContentType = "application/json";
        await http.Response.OutputStream.WriteAsync(reply);
        http.Response.Close();
    }
});

using var source = new ActivitySource("Shop");
using (var provider = Sdk.CreateTracerProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateEmpty().AddService("orders", autoGenerateServiceInstanceId: false, serviceInstanceId: "orders-1"))
    .AddSource("Shop")
    .AddAzureMonitorTraceExporter(o =>
    {
        o.ConnectionString = $"InstrumentationKey=00000000-0000-0000-0000-000000000000;IngestionEndpoint=http://127.0.0.1:{port}/";
        o.DisableOfflineStorage = true;
        o.SamplingRatio = 1.0f;   // keep every trace for the demo
        o.TracesPerSecond = null;
    })
    .Build())
{
    using var request = source.StartActivity("POST /orders", ActivityKind.Server);
    request!.SetTag("http.request.method", "POST");
    request.SetTag("http.response.status_code", 503);
    request.SetStatus(ActivityStatusCode.Error);

    using var call = source.StartActivity("reserve stock", ActivityKind.Client);
    call!.SetTag("order.id", "A-17");
}
listener.Stop();
await server;

foreach (var line in bodies.Order(StringComparer.Ordinal))
{
    using var json = JsonDocument.Parse(line);
    var data = json.RootElement.GetProperty("data");
    var item = data.GetProperty("baseData");
    var type = data.GetProperty("baseType").GetString();
    if (type is not ("RequestData" or "RemoteDependencyData")) continue;
    var success = item.TryGetProperty("success", out var s) ? s.GetBoolean() : true;
    var role = json.RootElement.GetProperty("tags").GetProperty("ai.cloud.role").GetString();
    var props = item.TryGetProperty("properties", out var p) && p.TryGetProperty("order.id", out var id) ? $", order.id={id}" : "";
    Console.WriteLine($"{type}: {item.GetProperty("name")}, success={success}, role={role}{props}");
}

static int FreePort()
{
    var socket = new TcpListener(IPAddress.Loopback, 0);
    socket.Start();
    var port = ((IPEndPoint)socket.LocalEndpoint).Port;
    socket.Stop();
    return port;
}
```

```text
RemoteDependencyData: reserve stock, success=True, role=orders, order.id=A-17
RequestData: POST /orders, success=False, role=orders
```

Серверный span стал записью о запросе (`RequestData`), клиентский — о зависимости (`RemoteDependencyData`). Имя сервиса (`service.name`) стало ролью, а атрибуты — свойствами. В Log Analytics это таблицы `AppRequests` и `AppDependencies`; логи приложения попадают в `AppTraces`.

> ⚠️ Проверить: 

## Связь между сервисами

Трейс складывается из span разных процессов, потому что контекст передаётся в заголовке W3C `traceparent`:

```csharp
using var listener = new ActivityListener
{
    ShouldListenTo = _ => true,
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
};
ActivitySource.AddActivityListener(listener);
using var source = new ActivitySource("Shop");

// Service A: start a span and put its context into outgoing headers.
var headers = new Dictionary<string, string>();
using (var outgoing = source.StartActivity("send", ActivityKind.Client))
{
    DistributedContextPropagator.Current.Inject(outgoing, headers, (carrier, name, value) =>
        ((Dictionary<string, string>)carrier!)[name] = value);

    // Service B: read the headers and continue the same trace.
    DistributedContextPropagator.Current.ExtractTraceIdAndState(headers,
        (object? carrier, string name, out string? value, out IEnumerable<string>? values) =>
        {
            values = null;
            ((Dictionary<string, string>)carrier!).TryGetValue(name, out value);
        }, out var traceparent, out _);

    Activity.Current = null; // B is a different process: nothing is inherited
    using var incoming = source.StartActivity("handle", ActivityKind.Server, traceparent);

    Console.WriteLine($"header sent: {string.Join(", ", headers.Keys)}");
    Console.WriteLine($"same trace: {incoming!.TraceId == outgoing!.TraceId}");
    Console.WriteLine($"B's parent is A's span: {incoming.ParentSpanId == outgoing.SpanId}");
}
```

```text
header sent: traceparent
same trace: True
B's parent is A's span: True
```

`HttpClient` и ASP.NET Core делают это сами. Для очередей и своих протоколов проверьте, что контекст передаётся вместе с сообщением.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Наблюдаемость в Kubernetes](../../../kubernetes/modules/16-observability/overview.ru.md)
- [08 · Serverless](../../modules/08-serverless/overview.ru.md)

## Источники

- [Azure Monitor data platform](https://learn.microsoft.com/en-us/azure/azure-monitor/fundamentals/data-platform)
- [Application Insights](https://learn.microsoft.com/en-us/azure/azure-monitor/app/app-insights-overview)
- [Enable OpenTelemetry](https://learn.microsoft.com/en-us/azure/azure-monitor/app/opentelemetry-enable)
- [Sampling](https://learn.microsoft.com/en-us/azure/azure-monitor/app/opentelemetry-sampling)
- [Telemetry data model](https://learn.microsoft.com/en-us/azure/azure-monitor/app/data-model-complete)
- [Retention](https://learn.microsoft.com/en-us/azure/azure-monitor/logs/data-retention-configure)
- [Table plans](https://learn.microsoft.com/en-us/azure/azure-monitor/logs/logs-table-plans)
- [Alerts](https://learn.microsoft.com/en-us/azure/azure-monitor/alerts/alerts-overview)
- [Diagnostic settings](https://learn.microsoft.com/en-us/azure/azure-monitor/platform/diagnostic-settings)
