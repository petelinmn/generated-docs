---
title: "OpenTelemetry: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## OTLP

Протокол на protobuf: по gRPC (порт 4317) или HTTP (порт 4318, пути `/v1/traces`, `/v1/metrics`, `/v1/logs`). Обычно приложение шлёт в [Collector](../11-collector/basics.ru.md), а не прямо в хранилище.

## Темпоральность

Счётчики могут экспортироваться **кумулятивно** (с начала) или **дельтами** (за интервал). Prometheus ожидает кумулятивные; это настраивается у экспортёра.

## Семантические соглашения

Одинаковые имена атрибутов и метрик (`http.server.request.duration`, `http.request.method`) позволяют общим дашбордам работать с разными сервисами. Соглашения развиваются: проверяйте статус стабильности.

## Справочник

| Сигнал | Провайдер | Основной объект |
|---|---|---|
| трассы | `TracerProvider` | span |
| метрики | `MeterProvider` | instrument |
| логи | `LoggerProvider` | log record |

| Инструмент | Для чего |
|---|---|
| Counter | только растёт |
| UpDownCounter | растёт и убывает |
| Histogram | распределение |
| Gauge (и observable) | текущее значение |

## Подвохи

### Подвох 1. Нет `service.name`

Данные приходят как `unknown_service`.

### Подвох 2. Атрибут с уникальными значениями в метрике

Число рядов растёт без предела.

### Подвох 3. Нет `shutdown`/flush

Короткая программа завершается раньше, чем уйдёт пакет.

## Чек-лист code review

- [ ] `service.name` и версия заданы
- [ ] Библиотеки зависят только от API
- [ ] Атрибуты метрик ограничены
- [ ] Используются семантические соглашения
- [ ] Есть flush при остановке
- [ ] Экспорт идёт через Collector

## Вопросы с собеседований

**1. Что такое OpenTelemetry?**

<details><summary>Ответ</summary>

Стандарт и библиотеки для телеметрии.

</details>

**2. API против SDK?**

<details><summary>Ответ</summary>

Интерфейс против реализации и экспорта.

</details>

**3. Что такое OTLP?**

<details><summary>Ответ</summary>

Протокол передачи телеметрии.

</details>

**4. Что такое resource?**

<details><summary>Ответ</summary>

Описание источника данных.

</details>

**5. Зачем view?**

<details><summary>Ответ</summary>

Менять агрегацию и набор атрибутов.

</details>

**6. Подвох: хранит ли OpenTelemetry данные?**

<details><summary>Ответ</summary>

Нет, это не бэкенд.

</details>

**7. Что будет без SDK?**

<details><summary>Ответ</summary>

No-op.

</details>

**8. Delta против cumulative?**

<details><summary>Ответ</summary>

За интервал или с начала.

</details>

**9. Что такое семантические соглашения?**

<details><summary>Ответ</summary>

Общие имена атрибутов.

</details>

**10. Как связать логи и трассы?**

<details><summary>Ответ</summary>

`trace_id` и `span_id` в записи.

</details>

## Шпаргалка

```text
API (libraries) + SDK (application) + OTLP + Collector
resource = who; attributes = dimensions
OTLP: gRPC 4317, HTTP 4318
no SDK -> no-op
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [What is OpenTelemetry?](https://opentelemetry.io/docs/what-is-opentelemetry/)
- [OpenTelemetry Python](https://opentelemetry.io/docs/languages/python/)
- [OTLP specification](https://opentelemetry.io/docs/specs/otlp/)
- [Semantic conventions](https://opentelemetry.io/docs/specs/semconv/)
- [SDK environment variables](https://opentelemetry.io/docs/specs/otel/configuration/sdk-environment-variables/)
