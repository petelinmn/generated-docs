---
title: "OpenTelemetry Collector: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry Collector: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Где разворачивать

| Схема | Плюс | Минус |
|---|---|---|
| без Collector | проще | настройки в каждом приложении |
| agent (рядом с приложением или на узле) | локальный приём, атрибуты узла | больше экземпляров |
| gateway (центральный) | общие правила, tail sampling | единая точка, нужно масштабировать |

## Обратное давление

У экспортёров есть очередь и повторы. Если бэкенд медленнее потока, очередь переполняется и данные теряются; следите за внутренними метриками `otelcol_exporter_*`.

## Несколько конвейеров

Свои конвейеры для traces, metrics и logs; один приёмник может питать несколько. **Connectors** соединяют конвейеры, например делают метрики из span.

## Справочник

| Раздел | Примеры |
|---|---|
| receivers | `otlp`, `prometheus`, `filelog`, `hostmetrics` |
| processors | `memory_limiter`, `attributes`, `filter`, `resource`, `tail_sampling` |
| exporters | `debug`, `otlp`, `otlphttp`, `prometheusremotewrite` |
| extensions | `health_check`, `pprof` |

| Команда | Действие |
|---|---|
| `validate --config=...` | проверить конфигурацию |
| `components` | список компонентов |

## Подвохи

### Подвох 1. Компонент объявлен, но не в конвейере

Он не работает, и ошибки нет.

### Подвох 2. `localhost` в контейнере

Приёмник на `localhost` недоступен снаружи; здесь указано `0.0.0.0` и порт опубликован только на `127.0.0.1` хоста.

### Подвох 3. Нет `memory_limiter`

Всплеск данных роняет процесс по памяти.

## Чек-лист code review

- [ ] `memory_limiter` первый
- [ ] Чувствительные атрибуты удаляются
- [ ] Конфигурация проверяется `validate` в CI
- [ ] Приём не открыт всему интернету
- [ ] Есть метрики самого Collector
- [ ] Очереди и повторы настроены

## Вопросы с собеседований

**1. Зачем Collector?**

<details><summary>Ответ</summary>

Единое место приёма, обработки и отправки.

</details>

**2. Из чего конвейер?**

<details><summary>Ответ</summary>

Receivers, processors, exporters.

</details>

**3. Agent против gateway?**

<details><summary>Ответ</summary>

Рядом с источником против центрального.

</details>

**4. Подвох: работает ли объявленный, но не включённый компонент?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Где делать tail sampling?**

<details><summary>Ответ</summary>

В gateway.

</details>

**6. Что делает `memory_limiter`?**

<details><summary>Ответ</summary>

Отклоняет данные при нехватке памяти.

</details>

**7. Как убрать секреты?**

<details><summary>Ответ</summary>

Процессоры атрибутов.

</details>

**8. Что такое contrib?**

<details><summary>Ответ</summary>

Расширенный дистрибутив.

</details>

**9. Что такое connector?**

<details><summary>Ответ</summary>

Выход одного конвейера и вход другого.

</details>

**10. Как заметить потери?**

<details><summary>Ответ</summary>

Внутренние метрики экспортёров.

</details>

## Шпаргалка

```text
receivers -> processors -> exporters, wired by service.pipelines
memory_limiter first; drop secrets early
validate --config in CI
agent (near) / gateway (central)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [OpenTelemetry Collector](https://opentelemetry.io/docs/collector/)
- [Collector configuration](https://opentelemetry.io/docs/collector/configuration/)
- [Collector deployment patterns](https://opentelemetry.io/docs/collector/deployment/)
- [opentelemetry-collector-contrib](https://github.com/open-telemetry/opentelemetry-collector-contrib)
