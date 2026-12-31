---
title: "Observability"
lang: ru
track: observability
kind: track
doc: overview
slug: observability
tags: [observability, monitoring, metrics, logging, tracing]
versions: "Prometheus 3, Grafana 13, OpenTelemetry"
default_level: 4
status: draft
updated: 2026-12-28
---

# Observability

🌐 **Русский** · [English](overview.en.md)

## Коротко

Observability (наблюдаемость) — способность понять, что происходит внутри системы, по тем данным, которые она отдаёт наружу. Основные виды данных — метрики, логи и трассировки. Типичный открытый стек: Prometheus собирает метрики, Loki хранит логи, Tempo — трассы, Grafana показывает всё это, а OpenTelemetry даёт единый способ инструментировать приложения.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Где практиковаться | Docker и Docker Compose на своей машине |
| Сборщики и хранилища | контейнеры Prometheus, Grafana, Loki, Tempo, OpenTelemetry Collector |
| Приложения | небольшие сервисы на C# и Python |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы наблюдаемости](modules/01-fundamentals/overview.ru.md) — метрики, логи, трассы; RED и USE
- [02 · Prometheus](modules/02-prometheus/overview.ru.md) — сбор метрик, типы метрик, экспортеры
- [03 · PromQL](modules/03-promql/overview.ru.md) — запросы, rate, агрегации, гистограммы
- [04 · Grafana](modules/04-grafana/overview.ru.md) — дашборды, переменные, источники данных
- [05 · Логи](modules/05-logging/overview.ru.md) — структурированные логи, Loki и LogQL

### Часть 2. Продвинутые темы

- [06 · Алертинг](modules/06-alerting/overview.ru.md) — правила, Alertmanager, шум и маршрутизация
- [07 · Распределённая трассировка](modules/07-distributed-tracing/overview.ru.md) — span, контекст, сэмплирование, Tempo
- [08 · OpenTelemetry](modules/08-opentelemetry/overview.ru.md) — API и SDK, OTLP, семантические соглашения
- [09 · Инструментирование приложений](modules/09-instrumenting-applications/overview.ru.md) — .NET и Python, свои метрики и span
- [10 · SLI, SLO и бюджет ошибок](modules/10-slo/overview.ru.md) — что измерять и когда будить людей

### Часть 3. Темы для опытных

- [11 · OpenTelemetry Collector](modules/11-collector/overview.ru.md) — конвейеры, обработка, развёртывание
- [12 · Мониторинг Kubernetes](modules/12-kubernetes-monitoring/overview.ru.md) — метрики кластера, Operator, service discovery
- [13 · Масштаб и стоимость](modules/13-scaling-and-cost/overview.ru.md) — кардинальность, удержание, долгое хранение
- [14 · Непрерывное профилирование](modules/14-profiling/overview.ru.md) — где тратятся процессор и память
- [15 · Расследование инцидентов](modules/15-incident-response/overview.ru.md) — от алерта до причины, постмортем

## Связанные треки

- [Микросервисы](../microservices/modules/09-observability/overview.ru.md) — наблюдаемость распределённой системы (correlation id, трассировка, SLO)
- [Linux](../linux/overview.ru.md) — метрики и логи самой машины
- [Kubernetes](../kubernetes/overview.ru.md) — главная среда, где всё это разворачивают
- [System design](../system-design/overview.ru.md) — надёжность и целевые показатели
- [Безопасность инфраструктуры: обнаружение и мониторинг](../infrastructure-security/modules/11-detection-and-monitoring/overview.ru.md)
- [Тестирование](../testing/overview.ru.md)
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Unity](../unity/overview.ru.md)
- [Внутреннее устройство .NET](../dotnet-internals/overview.ru.md)

## Источники

- [OpenTelemetry documentation](https://opentelemetry.io/docs/)
- [Prometheus documentation](https://prometheus.io/docs/introduction/overview/)
- [Grafana documentation](https://grafana.com/docs/)
