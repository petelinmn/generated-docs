---
title: "Distributed tracing: advanced theory"
lang: en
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

# Distributed tracing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Sampling

Keeping all traces is expensive.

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

- About 10% is kept: the decision is made by `trace_id`.
- For one trace the answer is always the same, so services do not diverge.
- `ParentBased` follows the parent's decision.

## Head and tail

| Approach | When it decides | Plus | Minus |
|---|---|---|---|
| head | at the start of a trace | cheap | errors and slow requests may be missed |
| tail | after completion, usually in the Collector | all errors can be kept | needs memory and all spans on one node |

## What to put in a span

Attributes by the semantic conventions (`http.request.method`, `db.system.name`), events for moments inside an operation. Do not put secrets and personal data.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [OpenTelemetry: Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [OpenTelemetry: Context propagation](https://opentelemetry.io/docs/concepts/context-propagation/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [OpenTelemetry: Sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
