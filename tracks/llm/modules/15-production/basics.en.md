---
title: "LLMs in production: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# LLMs in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-llm-apis/advanced.en.md). The code was run on Python 3.15; there is no network or model.

## Cost

You pay for input and output tokens ([token economics](../01-how-llms-work/advanced.en.md#token-economics)). Techniques: short prompts, prefix caching ([module 12](../12-context-engineering/advanced.en.md#prompt-caching)), a small model for simple tasks, a `max_tokens` limit. Protection against unexpected bills is a budget that refuses **before** spending:

```python
class BudgetExceeded(Exception):
    pass

class Budget:
    def __init__(self, limit):
        self.limit, self.spent = limit, 0.0

    def charge(self, cost):
        # refuse before spending, not after
        if self.spent + cost > self.limit:
            raise BudgetExceeded(f"{self.spent + cost:.2f} > {self.limit:.2f}")
        self.spent += cost

b = Budget(1.00)
for c in (0.4, 0.4, 0.4):
    try:
        b.charge(c)
        print("ok, spent", round(b.spent, 2))
    except BudgetExceeded as e:
        print("blocked:", e)
```

```text
ok, spent 0.4
ok, spent 0.8
blocked: 1.20 > 1.00
```

## Latency

Users feel the tail: a couple of slow requests spoil the impression, while the mean hides it. Look at percentiles:

```python
import math

def percentile(values, p):
    # nearest-rank definition
    s = sorted(values)
    k = max(1, math.ceil(p / 100 * len(s)))
    return s[k - 1]

latencies = [0.8, 0.9, 1.0, 1.1, 1.2, 1.0, 0.9, 1.1, 1.0, 9.5]
print("mean", round(sum(latencies) / len(latencies), 2))
print("p50", percentile(latencies, 50), "p95", percentile(latencies, 95))
```

```text
mean 1.85
p50 1.0 p95 9.5
```

The mean of 1.85 s looks acceptable, but p95 is 9.5 s: one request in ten was many times slower. For long answers the time to first token matters: streaming ([module 03](../03-llm-apis/advanced.en.md#streaming)) improves the feeling of speed.

## Logs

Write structured records: request identifier, model, tokens, latency, status. Do not write prompt texts, answers with personal data or keys:

```python
import json

def log_record(request_id, model, tokens_in, tokens_out, latency_s, status):
    # no prompt text and no keys: store ids and numbers
    return json.dumps({"request_id": request_id, "model": model, "tokens_in": tokens_in,
                       "tokens_out": tokens_out, "latency_s": latency_s, "status": status},
                      sort_keys=True)

print(log_record("r-1", "<model>", 120, 80, 1.2, "ok"))
```

```text
{"latency_s": 1.2, "model": "<model>", "request_id": "r-1", "status": "ok", "tokens_in": 120, "tokens_out": 80}
```

## Common beginner mistakes

- ❌ Looking only at the mean → ✅ percentiles.
- ❌ No spending limit → ✅ a budget.
- ❌ Logging whole prompts → ✅ identifiers and numbers.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [14 · Fine-tuning](../14-fine-tuning/overview.en.md)

## Sources

- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [Site Reliability Engineering: Monitoring Distributed Systems — Google](https://sre.google/sre-book/monitoring-distributed-systems/)
