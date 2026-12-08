---
title: "12 · Observability: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 12-observability
part: 2
tags: [observability, azure-monitor, application-insights, kql, opentelemetry]
versions: "Azure Monitor; Application Insights; Azure.Monitor.OpenTelemetry.Exporter 1.10.0; OpenTelemetry 1.21.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 12 · Observability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). What to look at, how to search, and when to wake someone.

## Percentiles

A model: 97 fast requests and 3 very slow ones.

```csharp
var latencies = Enumerable.Repeat(40, 97).Concat(Enumerable.Repeat(3000, 3)).Order().ToArray();

Console.WriteLine($"average: {latencies.Average():F0} ms");
foreach (var p in new[] { 50, 95, 99 })
    Console.WriteLine($"p{p}: {latencies[(int)Math.Ceiling(p / 100.0 * latencies.Length) - 1]} ms");
```

```text
average: 129 ms
p50: 40 ms
p95: 40 ms
p99: 3000 ms
```

The average looks tolerable and describes nobody: most got 40 ms while some waited 3 seconds. Here even p95 misses a 3% tail — p99 shows it.

## KQL

A query is a pipeline: table, filter, aggregate, sort. Filter by time first.

```kusto
AppDependencies
| where TimeGenerated > ago(30m) and Success == false
| summarize failures = count() by Target, ResultCode
| top 10 by failures
```

Everything belonging to one operation shares an `OperationId`:

```kusto
union AppRequests, AppDependencies, AppExceptions, AppTraces
| where OperationId == "<id>"
| order by TimeGenerated asc
```

In the Logs blade of the Application Insights resource itself the same tables have their old names: `requests`, `dependencies`, `traces`, `exceptions`.

> ⚠️ Check: The KQL queries were not executed: no KQL engine was available. Column names were not separately checked against the table schemas.

## Alerts

The main kinds: metric, log search, Activity log, smart detection and Prometheus alerts. Recipients are described by an **action group**: email, SMS, push, webhook, function, Logic App and more. Stateful alerts fire once until resolved; stateless ones fire every time the condition is met.

Wake people only for what needs action: symptoms users feel (errors, latency, error-budget burn), not CPU load by itself. More in [Observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md).

## Related materials

- [Expert theory](expert.en.md)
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
