---
title: "12 · Наблюдаемость: экспертная теория"
lang: ru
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

# 12 · Наблюдаемость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Сэмплирование

Хранить каждый трейс дорого. В дистрибутиве Microsoft OpenTelemetry для .NET по умолчанию включено ограничение **5 трейсов в секунду**; другой способ — фиксированная доля. Логи по умолчанию сэмплируются вместе с трейсом, **метрики не сэмплируются**. Отсюда:

- не считайте точные количества простым `count()` по сэмплированным записям — используйте метрики или учитывайте `ItemCount`;
- «трейса этого запроса нет» может означать, что он не попал в выборку;
- сэмплирование на стороне приёма Microsoft не рекомендует.

В примере выше выборка отключена явно, чтобы вывод был повторяемым.

## Удержание и планы таблиц

- Интерактивное хранение по умолчанию 30 дней, максимум 730; общее вместе с долгосрочным — до 12 лет.
- Таблицы Application Insights (`AppRequests`, `AppTraces` и другие), `AzureActivity` и `Usage` хранятся 90 дней без доплаты.
- План **Analytics** — мониторинг и оповещения; **Basic** — разбор инцидентов, окно запросов 30 дней; **Auxiliary** — дешёвое хранение больших объёмов. Перевод таблицы в Auxiliary ломает оповещения по ней; менять план можно раз в неделю.
- У ресурса не более пяти diagnostic settings; назначения — Log Analytics, Storage, Event Hubs, партнёрские решения.

## Частые ошибки и соответствия

- Diagnostic settings создали после инцидента.
- Идентификатор пользователя или заказа в измерении метрики: взрыв кардинальности и счёт.
- Секреты и персональные данные в логах и атрибутах span.
- Два дистрибутива OpenTelemetry в одном приложении.
- Нет оповещения о том, что телеметрия перестала приходить.

| Azure | AWS | Google Cloud |
|---|---|---|
| Azure Monitor metrics | CloudWatch Metrics | Cloud Monitoring |
| Log Analytics (KQL) | CloudWatch Logs (Logs Insights) | Cloud Logging (Log Analytics) |
| Application Insights | X-Ray, Application Signals | Cloud Trace |
| Activity log | CloudTrail | Cloud Audit Logs |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какие три вида данных?</summary>

Метрики, логи, трейсы.

→ [основы](basics.ru.md#три-вида-данных)

</details>

<details><summary>2. Собираются ли логи ресурсов сами?</summary>

Нет, нужна diagnostic setting.

→ [основы](basics.ru.md#три-вида-данных)

</details>

<details><summary>3. Во что превращается серверный span?</summary>

В запись о запросе.

→ [основы](basics.ru.md#application-insights-и-opentelemetry)

</details>

<details><summary>4. Что связывает span разных сервисов?</summary>

Контекст в заголовке `traceparent`.

→ [основы](basics.ru.md#связь-между-сервисами)

</details>

<details><summary>5. Почему не среднее?</summary>

Оно скрывает медленный хвост.

→ [продвинутая](advanced.ru.md#перцентили)

</details>

<details><summary>6. Как найти всё по одной операции?</summary>

По `OperationId`.

→ [продвинутая](advanced.ru.md#kql)

</details>

<details><summary>7. Что такое action group?</summary>

Кому и как сообщить при оповещении.

→ [продвинутая](advanced.ru.md#оповещения)

</details>

<details><summary>8. Сэмплируются ли метрики?</summary>

Нет.

→ [эксперт](expert.ru.md#сэмплирование)

</details>

<details><summary>9. Чем рискуете, переводя таблицу в Auxiliary?</summary>

Оповещения по ней перестанут работать.

→ [эксперт](expert.ru.md#удержание-и-планы-таблиц)

</details>

<details><summary>10. Почему id пользователя не измерение метрики?</summary>

Кардинальность и стоимость.

→ [эксперт](expert.ru.md#частые-ошибки-и-соответствия)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
