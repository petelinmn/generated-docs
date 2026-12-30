---
title: "Распределённая трассировка"
lang: ru
track: observability
kind: module
doc: overview
slug: 07-distributed-tracing
part: 2
levels: [1, 2, 3, 4]
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Распределённая трассировка

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Трасса** — путь одного запроса через сервисы, собранный из **span** с общим `trace_id`. Контекст переходит между процессами в заголовке `traceparent`, а **сэмплирование** решает, какие трассы хранить.

## Ключевые идеи

- Трасса — дерево span
- Контекст в `traceparent`
- Решение о выборке согласовано
- Имена с низкой кардинальностью
- `trace_id` связывает сигналы

## Минимальный пример

```python
from opentelemetry import trace
from opentelemetry.propagate import extract, inject
from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.export import SimpleSpanProcessor
from opentelemetry.sdk.trace.export.in_memory_span_exporter import InMemorySpanExporter
from opentelemetry.sdk.trace.id_generator import IdGenerator
from opentelemetry.trace import SpanKind, Status, StatusCode
import random


class SeededIds(IdGenerator):                      # repeatable ids, only for the example
    def __init__(self):
        self.random = random.Random(1)

    def generate_span_id(self):
        return self.random.getrandbits(64)

    def generate_trace_id(self):
        return self.random.getrandbits(128)


exporter = InMemorySpanExporter()
provider = TracerProvider(id_generator=SeededIds())
provider.add_span_processor(SimpleSpanProcessor(exporter))
tracer = provider.get_tracer("shop")


def payment_service(headers):                      # "another process": only headers arrive
    context = extract(headers)
    with tracer.start_as_current_span("POST /pay", context=context, kind=SpanKind.SERVER) as span:
        span.set_attribute("payment.method", "card")
        span.set_status(Status(StatusCode.ERROR, "card declined"))


with tracer.start_as_current_span("POST /orders", kind=SpanKind.SERVER):
    with tracer.start_as_current_span("call payment", kind=SpanKind.CLIENT):
        headers = {}
        inject(headers)
        print("traceparent:", headers["traceparent"])
        payment_service(headers)

spans = {s.context.span_id: s for s in exporter.get_finished_spans()}
def show(parent=None, depth=0):
    for s in spans.values():
        if (s.parent.span_id if s.parent else None) == parent:
            print("  " * depth + f"{s.name} [{s.kind.name}] {s.status.status_code.name} trace={s.context.trace_id:032x}"[:90])
            show(s.context.span_id, depth + 1)
show()
```

```text
traceparent: 00-cd613e30d8f16adf91b7584a2265b1f5-1e2feb89414c343c-01
POST /orders [SERVER] UNSET trace=cd613e30d8f16adf91b7584a2265b1f5
  call payment [CLIENT] UNSET trace=cd613e30d8f16adf91b7584a2265b1f5
    POST /pay [SERVER] ERROR trace=cd613e30d8f16adf91b7584a2265b1f5
```

## Когда это нужно

- **Нужно:** несколько сервисов и непонятные задержки.
- **Меньше пользы:** один монолит без внешних вызовов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | span, дерево, `traceparent` |
| [2. Продвинутая](advanced.ru.md) | сэмплирование, атрибуты |
| [3. Экспертная](expert.ru.md) | границы контекста, хранилища, связь сигналов |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: OpenTelemetry](../08-opentelemetry/overview.ru.md)
- [Логи](../05-logging/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [gRPC: метаданные](../../../grpc-and-protobuf/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
