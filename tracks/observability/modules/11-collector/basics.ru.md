---
title: "OpenTelemetry Collector: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry Collector: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [OpenTelemetry](../08-opentelemetry/overview.ru.md) · **Время:** ~2 ч

Модуль о конвейерах, обработке и развёртывании Collector. Вывод скопирован из запуска: `promtool` и `amtool` из образов Prometheus 3.17 и Alertmanager 0.35, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Команды с `$(pwd -W)` записаны для Git Bash; в Linux и macOS пишите `$(pwd)`.

## Конфигурация

`collector.yaml`:

```yaml
receivers:
  otlp:
    protocols:
      http:
        endpoint: 0.0.0.0:4318

processors:
  memory_limiter:
    check_interval: 1s
    limit_mib: 200
  filter/health:
    error_mode: ignore
    traces:
      span:
        - attributes["url.path"] == "/health"
  attributes/secrets:
    actions:
      - key: user.email
        action: delete

exporters:
  debug:
    verbosity: detailed

service:
  pipelines:
    traces:
      receivers: [otlp]
      processors: [memory_limiter, filter/health, attributes/secrets]
      exporters: [debug]
```

Приём OTLP по HTTP, защита памяти, отбрасывание span проверки здоровья, удаление email, вывод в журнал. Компонент объявляется в своём разделе и включается только через `pipelines`.

## Проверка на деле

`send.py` отправляет два span:

```python
from opentelemetry.exporter.otlp.proto.http.trace_exporter import OTLPSpanExporter
from opentelemetry.sdk.resources import Resource
from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.export import BatchSpanProcessor

provider = TracerProvider(resource=Resource.create({"service.name": "shop"}))
provider.add_span_processor(BatchSpanProcessor(OTLPSpanExporter("http://127.0.0.1:14318/v1/traces")))
tracer = provider.get_tracer("demo")

with tracer.start_as_current_span("GET /orders", attributes={"url.path": "/orders", "user.email": "ann@example.com"}):
    pass
with tracer.start_as_current_span("GET /health", attributes={"url.path": "/health"}):
    pass
provider.shutdown()                      # flushes the batch
print("sent 2 spans")
```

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

До экспортёра дошёл один span: `/health` отфильтрован, `user.email` удалён.

## Что запомнить

- Конвейер из трёх видов компонентов
- Объявление без pipeline не работает
- Фильтруйте и чистите данные здесь
- Память ограничивают
- Конфигурацию проверяют

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [OpenTelemetry Collector](https://opentelemetry.io/docs/collector/)
- [Collector configuration](https://opentelemetry.io/docs/collector/configuration/)
- [Collector deployment patterns](https://opentelemetry.io/docs/collector/deployment/)
- [opentelemetry-collector-contrib](https://github.com/open-telemetry/opentelemetry-collector-contrib)
