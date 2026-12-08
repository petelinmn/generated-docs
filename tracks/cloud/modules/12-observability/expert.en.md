---
title: "12 · Observability: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 12-observability
part: 2
tags: [observability, azure-monitor, application-insights, kql, opentelemetry]
versions: "Azure Monitor; Application Insights; Azure.Monitor.OpenTelemetry.Exporter 1.10.0; OpenTelemetry 1.21.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 12 · Observability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Volume, retention and pitfalls.

## Sampling

Keeping every trace is expensive. The Microsoft OpenTelemetry Distro for .NET defaults to a limit of **5 traces per second**; the alternative is a fixed ratio. Logs are sampled along with their trace by default, **metrics are not sampled**. Hence:

- do not compute exact counts with a plain `count()` over sampled records — use metrics or account for `ItemCount`;
- "there is no trace for this request" may mean it was not sampled;
- Microsoft does not recommend ingestion-side sampling.

The example above turns sampling off explicitly so the output is repeatable.

## Retention and table plans

- Interactive retention is 30 days by default, 730 at most; total including long-term goes up to 12 years.
- Application Insights tables (`AppRequests`, `AppTraces` and others), `AzureActivity` and `Usage` are kept 90 days at no charge.
- The **Analytics** plan is for monitoring and alerting; **Basic** for incident investigation, with a 30-day query window; **Auxiliary** for cheap storage of large volumes. Moving a table to Auxiliary breaks alerts on it; the plan can change once a week.
- A resource has at most five diagnostic settings; destinations are Log Analytics, Storage, Event Hubs and partner solutions.

## Common mistakes and equivalents

- Diagnostic settings created after the incident.
- A user or order id as a metric dimension: cardinality explodes, and so does the bill.
- Secrets and personal data in logs and span attributes.
- Two OpenTelemetry distributions in one application.
- No alert for telemetry having stopped arriving.

| Azure | AWS | Google Cloud |
|---|---|---|
| Azure Monitor metrics | CloudWatch Metrics | Cloud Monitoring |
| Log Analytics (KQL) | CloudWatch Logs (Logs Insights) | Cloud Logging (Log Analytics) |
| Application Insights | X-Ray, Application Signals | Cloud Trace |
| Activity log | CloudTrail | Cloud Audit Logs |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. What are the three kinds of data?</summary>

Metrics, logs, traces.

→ [basics](basics.en.md#three-kinds-of-data)

</details>

<details><summary>2. Are resource logs collected by themselves?</summary>

No, a diagnostic setting is needed.

→ [basics](basics.en.md#three-kinds-of-data)

</details>

<details><summary>3. What does a server span turn into?</summary>

A request record.

→ [basics](basics.en.md#application-insights-and-opentelemetry)

</details>

<details><summary>4. What links spans of different services?</summary>

Context in the `traceparent` header.

→ [basics](basics.en.md#linking-services)

</details>

<details><summary>5. Why not the average?</summary>

It hides the slow tail.

→ [advanced](advanced.en.md#percentiles)

</details>

<details><summary>6. How to find everything about one operation?</summary>

By `OperationId`.

→ [advanced](advanced.en.md#kql)

</details>

<details><summary>7. What is an action group?</summary>

Whom and how to notify on an alert.

→ [advanced](advanced.en.md#alerts)

</details>

<details><summary>8. Are metrics sampled?</summary>

No.

→ [expert](expert.en.md#sampling)

</details>

<details><summary>9. What do you risk moving a table to Auxiliary?</summary>

Alerts on it stop working.

→ [expert](expert.en.md#retention-and-table-plans)

</details>

<details><summary>10. Why not a user id as a metric dimension?</summary>

Cardinality and cost.

→ [expert](expert.en.md#common-mistakes-and-equivalents)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
