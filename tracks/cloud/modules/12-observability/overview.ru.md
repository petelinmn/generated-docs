---
title: "12 · Наблюдаемость"
lang: ru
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

# 12 · Наблюдаемость

🌐 **Русский** · [English](overview.en.md)

> Наблюдаемость отвечает на вопрос «почему сломалось», не меняя кода. В Azure это Azure Monitor: метрики, логи в Log Analytics и трейсы через Application Insights, который собирает данные по OpenTelemetry.

## Коротко

Настоящий экспортёр Azure Monitor отправлял телеметрию локальному слушателю вместо Azure: видно, чем становятся span. KQL-запросы и оповещения не выполнялись.

## Ключевые идеи

- Метрики — «что не так», трейсы — «где», логи — «почему».
- Приложение инструментируют по OpenTelemetry.
- Логи ресурсов Azure сами не собираются: нужна diagnostic setting.
- Среднее скрывает хвост: смотрите перцентили.
- Объём телеметрии — это деньги: сэмплирование и планы таблиц.

## Минимальный пример

```kusto
AppRequests
| where TimeGenerated > ago(1h)
| summarize failed = countif(Success == false), total = count(), p95 = percentile(DurationMs, 95) by Name
| order by failed desc
```

## Когда использовать и когда нет

| Вопрос | Инструмент |
|---|---|
| Растёт ли доля ошибок прямо сейчас? | метрики и metric alert |
| Где в цепочке сервисов задержка? | распределённый трейс |
| Что случилось с этим запросом? | логи с тем же trace id |
| Кто изменил ресурс? | Activity log |
| Что происходит внутри ресурса Azure? | resource logs через diagnostic setting |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | метрики, логи, трейсы, Application Insights |
| [2. Продвинутая теория](advanced.ru.md) | перцентили, KQL, оповещения |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 12-observability level 5` |
| 6. Тесты | пока не создан — `/learn cloud 12-observability level 6` |

## Связанные материалы

- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Наблюдаемость в Kubernetes](../../../kubernetes/modules/16-observability/overview.ru.md)
- [08 · Serverless](../../modules/08-serverless/overview.ru.md)
- [Облака: надёжность и восстановление](../13-reliability-and-disaster-recovery/overview.ru.md)
- [Облака: стоимость](../15-cost-management/overview.ru.md)
