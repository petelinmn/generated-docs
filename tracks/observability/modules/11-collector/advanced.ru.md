---
title: "OpenTelemetry Collector: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry Collector: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Проверка конфигурации

`broken.yaml` ссылается на необъявленный процессор:

```yaml
receivers:
  otlp:
    protocols:
      http:
exporters:
  debug:
service:
  pipelines:
    traces:
      receivers: [otlp]
      processors: [batch]
      exporters: [debug]
```

```bash
docker run --rm -v "$(pwd -W):/w" otel/opentelemetry-collector-contrib validate --config=/w/collector.yaml && echo "collector.yaml is valid"
docker run --rm -v "$(pwd -W):/w" otel/opentelemetry-collector-contrib validate --config=/w/broken.yaml 2>&1 || echo "exit code $?"
```

```text
collector.yaml is valid
Error: service::pipelines::traces: references processor "batch" which is not configured
exit code 1
```

## Порядок процессоров

Они выполняются в указанном порядке: `memory_limiter` первым, затем фильтрация и удаление данных, чтобы не тратить ресурсы на лишнее.

## Пакетирование

Процессор `batch`, который встречается во многих примерах, в версии 0.167 объявлен устаревшим (при запуске печатается предупреждение): пакетирование настраивается в очереди экспортёра (`sending_queue`).

## Дистрибутивы

`core` содержит минимум, `contrib` — много компонентов. Для продакшена собирают свой набор инструментом `ocb`.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [OpenTelemetry Collector](https://opentelemetry.io/docs/collector/)
- [Collector configuration](https://opentelemetry.io/docs/collector/configuration/)
- [Collector deployment patterns](https://opentelemetry.io/docs/collector/deployment/)
- [opentelemetry-collector-contrib](https://github.com/open-telemetry/opentelemetry-collector-contrib)
