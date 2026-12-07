---
title: "12 · Observability"
lang: en
track: cloud
kind: module
doc: overview
slug: 12-observability
part: 2
levels: [1, 2, 3, 4]
tags: [observability, azure-monitor, application-insights, kql, opentelemetry]
versions: "Azure Monitor; Application Insights; Azure.Monitor.OpenTelemetry.Exporter 1.10.0; OpenTelemetry 1.21.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 12 · Observability

🌐 [Русский](overview.ru.md) · **English**

> Observability answers "why did it break" without changing code. In Azure that is Azure Monitor: metrics, logs in Log Analytics, and traces through Application Insights, which collects data with OpenTelemetry.

## In short

The real Azure Monitor exporter sent telemetry to a local listener instead of Azure, showing what spans turn into. KQL queries and alerts were not executed.

## Key ideas

- Metrics say what is wrong, traces where, logs why.
- Applications are instrumented with OpenTelemetry.
- Azure resource logs are not collected by themselves: a diagnostic setting is needed.
- An average hides the tail: look at percentiles.
- Telemetry volume is money: sampling and table plans.

## Minimal example

```kusto
AppRequests
| where TimeGenerated > ago(1h)
| summarize failed = countif(Success == false), total = count(), p95 = percentile(DurationMs, 95) by Name
| order by failed desc
```

## When to use and when not

| Question | Tool |
|---|---|
| Is the error rate rising right now? | metrics and a metric alert |
| Where in the service chain is the delay? | a distributed trace |
| What happened to this request? | logs with the same trace id |
| Who changed a resource? | the Activity log |
| What happens inside an Azure resource? | resource logs via a diagnostic setting |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | metrics, logs, traces, Application Insights |
| [2. Advanced theory](advanced.en.md) | percentiles, KQL, alerts |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 12-observability level 5` |
| 6. Tests | not created yet — `/learn cloud 12-observability level 6` |

## Related materials

- [Observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md)
- [.NET observability](../../../csharp/modules/22-observability/overview.en.md)
- [Kubernetes observability](../../../kubernetes/modules/16-observability/overview.en.md)
- [08 · Serverless](../../modules/08-serverless/overview.en.md)
- [Cloud: reliability and disaster recovery](../13-reliability-and-disaster-recovery/overview.en.md)
- [Cloud: cost management](../15-cost-management/overview.en.md)
