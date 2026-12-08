---
title: "12 · Observability: basics"
lang: en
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

# 12 · Observability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

What Azure Monitor consists of and what the application does.

## Three kinds of data

| Data | Where | For |
|---|---|---|
| Metrics | a time-series database | fast charts and alerts |
| Logs | a Log Analytics workspace, queried with KQL | search and investigation |
| Traces | Application Insights | a request's path across services |

Platform metrics and the Activity log are collected automatically. **Resource logs are not**: until a diagnostic setting exists there are none, and they cannot be obtained afterwards.

## Application Insights and OpenTelemetry

Application Insights is the APM part of Azure Monitor. The application records spans, metrics and logs through OpenTelemetry, and an exporter sends them using a connection string. For ASP.NET Core Microsoft offers a distribution:

```csharp
using Microsoft.OpenTelemetry;

builder.UseMicrosoftOpenTelemetry(options => options.Exporters = ExportTarget.AzureMonitor);
// The connection string comes from APPLICATIONINSIGHTS_CONNECTION_STRING
```

Below is not the distribution but the low-level trace exporter: it is pointed at a local listener so you can see what is sent.

The `using` directives:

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

The server span became a request record (`RequestData`), the client span a dependency (`RemoteDependencyData`). The service name (`service.name`) became the role, and attributes became properties. In Log Analytics these are the `AppRequests` and `AppDependencies` tables; application logs go to `AppTraces`.

> ⚠️ Check: The `Microsoft.OpenTelemetry` distribution fragment was not run. Only the exporter was executed, against a local listener rather than Azure.

## Linking services

A trace is assembled from spans of different processes because the context travels in the W3C `traceparent` header:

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

`HttpClient` and ASP.NET Core do this themselves. For queues and custom protocols make sure the context travels with the message.

## Related materials

- [Advanced theory](advanced.en.md)
- [Observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md)
- [.NET observability](../../../csharp/modules/22-observability/overview.en.md)
- [Kubernetes observability](../../../kubernetes/modules/16-observability/overview.en.md)
- [08 · Serverless](../../modules/08-serverless/overview.en.md)

## Sources

- [Azure Monitor data platform](https://learn.microsoft.com/en-us/azure/azure-monitor/fundamentals/data-platform)
- [Application Insights](https://learn.microsoft.com/en-us/azure/azure-monitor/app/app-insights-overview)
- [Enable OpenTelemetry](https://learn.microsoft.com/en-us/azure/azure-monitor/app/opentelemetry-enable)
- [Sampling](https://learn.microsoft.com/en-us/azure/azure-monitor/app/opentelemetry-sampling)
- [Telemetry data model](https://learn.microsoft.com/en-us/azure/azure-monitor/app/data-model-complete)
- [Retention](https://learn.microsoft.com/en-us/azure/azure-monitor/logs/data-retention-configure)
- [Table plans](https://learn.microsoft.com/en-us/azure/azure-monitor/logs/logs-table-plans)
- [Alerts](https://learn.microsoft.com/en-us/azure/azure-monitor/alerts/alerts-overview)
- [Diagnostic settings](https://learn.microsoft.com/en-us/azure/azure-monitor/platform/diagnostic-settings)
