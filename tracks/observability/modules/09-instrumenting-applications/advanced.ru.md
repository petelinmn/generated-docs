---
title: "Инструментирование приложений: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27, .NET 11"
status: draft
updated: 2026-12-16
---

# Инструментирование приложений: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что измерять

| Метод | Для чего | Метрики |
|---|---|---|
| RED | сервисы | rate, errors, duration |
| USE | ресурсы | utilization, saturation, errors |
| бизнес | продукт | заказы, платежи, очереди |

## Имена и метки

- единица в имени: `_seconds`, `_bytes`, `_total`;
- метки с ограниченным числом значений: статус, метод, шаблон маршрута;
- не заводите метрику на каждый объект.

## Где ставить span

Вокруг операций, которые могут быть медленными или падать: внешние вызовы, работа с очередью, крупные вычисления. Span на каждую функцию — шум и расходы.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [.NET: distributed tracing instrumentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
- [.NET: creating metrics](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics-instrumentation)
- [.NET observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel)
- [Prometheus Python client](https://prometheus.github.io/client_python/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
