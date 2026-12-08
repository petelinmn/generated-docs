---
title: "12 · Наблюдаемость: продвинутая теория"
lang: ru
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

# 12 · Наблюдаемость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Перцентили

Модель: 97 быстрых запросов и 3 очень медленных.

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

Среднее выглядит терпимо и не описывает никого: большинство получили 40 мс, а часть ждала 3 секунды. Здесь даже p95 не видит хвост из 3% — его показывает p99.

## KQL

Запрос — это конвейер: таблица, фильтр, агрегация, сортировка. Сначала фильтруйте по времени.

```kusto
AppDependencies
| where TimeGenerated > ago(30m) and Success == false
| summarize failures = count() by Target, ResultCode
| top 10 by failures
```

Всё, что относится к одной операции, связано общим `OperationId`:

```kusto
union AppRequests, AppDependencies, AppExceptions, AppTraces
| where OperationId == "<id>"
| order by TimeGenerated asc
```

В разделе Logs самого ресурса Application Insights те же таблицы называются по-старому: `requests`, `dependencies`, `traces`, `exceptions`.

> ⚠️ Проверить: 

## Оповещения

Основные виды: по метрикам, по поиску в логах, по Activity log, smart detection и Prometheus. Получателей описывает **action group**: письмо, SMS, push, webhook, функция, Logic App и другое. Оповещения с состоянием срабатывают один раз до разрешения, без состояния — при каждом выполнении условия.

Будите людей только тем, что требует действия: симптомы у пользователей (ошибки, задержка, расход бюджета ошибок), а не загрузку CPU сама по себе. Подробнее — [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
