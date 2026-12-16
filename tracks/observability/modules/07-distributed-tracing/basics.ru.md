---
title: "Распределённая трассировка: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Распределённая трассировка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы наблюдаемости](../01-fundamentals/overview.ru.md) · **Время:** ~2 ч

Модуль о span, передаче контекста и выборке. Вывод скопирован из запуска: `promtool` и `amtool` из образов Prometheus 3.17 и Alertmanager 0.35, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Команды с `$(pwd -W)` записаны для Git Bash; в Linux и macOS пишите `$(pwd)`.

## Span и контекст

Два «сервиса» в одном скрипте: второй получает только заголовки, как по сети.

`tracing.py`:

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

- `traceparent` — это `версия-trace_id-span_id-флаги`.
- Все span одной трассы имеют общий `trace_id`, а родитель задаёт дерево.
- Статус `ERROR` ставят явно; `UNSET` — обычное успешное завершение.

## Что запомнить

- Трасса — дерево span
- Контекст в `traceparent`
- Решение о выборке согласовано
- Имена с низкой кардинальностью
- `trace_id` связывает сигналы

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [OpenTelemetry: Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [OpenTelemetry: Context propagation](https://opentelemetry.io/docs/concepts/context-propagation/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [OpenTelemetry: Sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
