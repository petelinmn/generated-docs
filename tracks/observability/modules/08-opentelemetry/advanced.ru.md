---
title: "OpenTelemetry: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# OpenTelemetry: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Логи и трассы вместе

`correlation.py` добавляет `trace_id` текущего span в каждую запись (печатается только его наличие):

```python
import json
import logging
import sys

from opentelemetry import trace
from opentelemetry.sdk.trace import TracerProvider


class TraceContext(logging.Filter):                 # adds the current ids to every record
    def filter(self, record):
        context = trace.get_current_span().get_span_context()
        record.trace_id = f"{context.trace_id:032x}" if context.is_valid else None
        return True


class Json(logging.Formatter):
    def format(self, record):
        return json.dumps({"level": record.levelname, "msg": record.getMessage(),
                           "has_trace_id": record.trace_id is not None})


handler = logging.StreamHandler(sys.stdout)
handler.addFilter(TraceContext())
handler.setFormatter(Json())
log = logging.getLogger("shop")
log.addHandler(handler)
log.setLevel(logging.INFO)

tracer = TracerProvider().get_tracer("shop")
log.info("started")
with tracer.start_as_current_span("charge"):
    log.info("charging the card")
```

```text
{"level": "INFO", "msg": "started", "has_trace_id": false}
{"level": "INFO", "msg": "charging the card", "has_trace_id": true}
```

## Настройка без кода

| Переменная | Назначение |
|---|---|
| `OTEL_SERVICE_NAME` | имя сервиса |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | куда слать |
| `OTEL_TRACES_SAMPLER`, `OTEL_TRACES_SAMPLER_ARG` | сэмплирование |
| `OTEL_RESOURCE_ATTRIBUTES` | прочие атрибуты ресурса |

## Автоинструментирование

Готовые пакеты для веб-фреймворков, клиентов HTTP и баз данных создают span и метрики без правки кода; бизнес-смысл добавляют вручную.

> ⚠️ Проверить: переменные окружения и автоинструментирование здесь не запускались.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [What is OpenTelemetry?](https://opentelemetry.io/docs/what-is-opentelemetry/)
- [OpenTelemetry Python](https://opentelemetry.io/docs/languages/python/)
- [OTLP specification](https://opentelemetry.io/docs/specs/otlp/)
- [Semantic conventions](https://opentelemetry.io/docs/specs/semconv/)
- [SDK environment variables](https://opentelemetry.io/docs/specs/otel/configuration/sdk-environment-variables/)
