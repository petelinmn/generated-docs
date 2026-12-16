---
title: "Распределённая трассировка: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Распределённая трассировка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сэмплирование

Хранить все трассы дорого.

`sampling.py`:

```python
import random

from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.sampling import ParentBased, TraceIdRatioBased

sampler = ParentBased(TraceIdRatioBased(0.1))
ids = random.Random(7)
kept = 0
for _ in range(10_000):
    decision = sampler.should_sample(None, ids.getrandbits(128), "request")
    kept += decision.decision.is_sampled()
print(f"kept {kept} of 10000 traces")

same = ids.getrandbits(128)                         # the decision depends only on the trace id
print({sampler.should_sample(None, same, "x").decision.name for _ in range(5)})
```

```text
kept 1017 of 10000 traces
{'DROP'}
```

- Сохранено около 10%: решение принимается по `trace_id`.
- Для одной трассы ответ всегда одинаков, поэтому сервисы не расходятся.
- `ParentBased` следует решению родителя.

## Head и tail

| Подход | Когда решает | Плюс | Минус |
|---|---|---|---|
| head | в начале трассы | дёшево | ошибки и медленные запросы могут не попасть |
| tail | после завершения, обычно в Collector | можно сохранить все ошибки | нужна память и все span на одном узле |

## Что класть в span

Атрибуты по семантическим соглашениям (`http.request.method`, `db.system.name`), события для моментов внутри операции. Не кладите секреты и персональные данные.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [OpenTelemetry: Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [OpenTelemetry: Context propagation](https://opentelemetry.io/docs/concepts/context-propagation/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [OpenTelemetry: Sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
