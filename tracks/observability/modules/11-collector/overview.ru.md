---
title: "OpenTelemetry Collector"
lang: ru
track: observability
kind: module
doc: overview
slug: 11-collector
part: 3
levels: [1, 2, 3, 4]
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# OpenTelemetry Collector

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Collector** принимает телеметрию, обрабатывает и отправляет дальше. Конфигурация — это **receivers**, **processors**, **exporters** и **pipelines**, которые их соединяют.

## Ключевые идеи

- Конвейер из трёх видов компонентов
- Объявление без pipeline не работает
- Фильтруйте и чистите данные здесь
- Память ограничивают
- Конфигурацию проверяют

## Минимальный пример

```bash
docker run -d --rm --name learn-otelcol -p 127.0.0.1:14318:4318 -v "$(pwd -W)/collector.yaml:/etc/otelcol-contrib/config.yaml:ro" otel/opentelemetry-collector-contrib >/dev/null
sleep 3
python send.py
sleep 3
docker logs learn-otelcol 2>&1 | grep -E "^ +(Name +:|-> )"
docker stop learn-otelcol >/dev/null
```

```text
sent 2 spans
     -> telemetry.sdk.language: Str(python)
     -> telemetry.sdk.name: Str(opentelemetry)
     -> telemetry.sdk.version: Str(1.46.1)
     -> service.instance.id: Str(36344fce-3fb8-4090-bd43-9da730374e07)
     -> service.name: Str(shop)
    Name           : GET /orders
     -> url.path: Str(/orders)
```

## Когда это нужно

- **Нужно:** несколько сервисов, общие правила обработки.
- **Можно без него:** один эксперимент с одним бэкендом.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | конфигурация и проверка на деле |
| [2. Продвинутая](advanced.ru.md) | validate, порядок, пакетирование |
| [3. Экспертная](expert.ru.md) | схемы развёртывания, очереди, connectors |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: мониторинг Kubernetes](../12-kubernetes-monitoring/overview.ru.md)
- [Масштаб и стоимость](../13-scaling-and-cost/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
