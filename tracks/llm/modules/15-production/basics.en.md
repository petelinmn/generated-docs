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
updated: 2026-12-24
---

# LLMs in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-llm-apis/advanced.en.md). The code was run on Python 3.15; there is no network or model.

## What this module is about

A prototype with a model works on ten requests. In production there is money for every token, slow requests, vendor failures and logs where personal data lands by carelessness. The module shows how to wrap a model call in a "gateway": a budget, a cache, a fallback model on timeout, a structured log without request texts and latency metrics by percentiles. The running example is the shop help desk gateway. It builds on [module 03](../03-llm-apis/basics.en.md) (retries, rate limiting and `max_tokens`), [module 12](../12-context-engineering/basics.en.md) (tokens determine cost) and [module 10](../10-evals/basics.en.md) (a model swap is checked by evaluation); dictionaries and exceptions are from the [Python track](../../../python/modules/06-exceptions-and-context-managers/basics.en.md).

By the end of the module the reader can:

- compute the cost of a request and stop spending by a budget before it happens;
- explain why latency is viewed by p95 and not by the mean;
- build a fallback path on a timeout of the main model;
- keep a log without request texts and keys;
- name the risks of caching answers.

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

## An analogy: a cash register with a limit and a backup register

A shop where customers pay for every word of a consultant puts an administrator between the customer and the consultant. The administrator keeps a spending counter and closes the register when the limit is exhausted; does not ask again a question that already has an answer in a notebook (a cache); sends the customer to a junior consultant if the senior one does not respond; writes into a log the request number, duration and outcome but not a retelling of the conversation. The administrator is the gateway.

```mermaid
flowchart TD
    R[request] --> C{in cache?}
    C -->|yes| A[answer, cost 0]
    C -->|no| B[big model]
    B -->|timeout| S[small model]
    B --> BU{budget allows?}
    S --> BU
    BU -->|no| P[service paused]
    BU -->|yes| A2[answer + cache + log]
```

## A scenario: a gateway with a budget, a cache and a fallback model

`Gateway.ask` checks the cache by the hash of the request, calls the big model, on `TimeoutError` moves to the small one, before storing the result charges the cost to `Budget` (refusal happens before the spending) and writes a JSON record without the request text. The models are deterministic stubs: the big model times out on requests longer than 300 characters and latency grows with length. The prices in `PRICE` are made up for the example. The script `gateway.py` uses only the standard library (Python 3.13):

```python
import hashlib
import json
import math

PRICE = {"big": (3.0, 15.0), "small": (0.25, 1.25)}      # dollars per million tokens (in, out), made-up

class BudgetExceeded(Exception):
    pass

class Budget:
    def __init__(self, limit):
        self.limit, self.spent = limit, 0.0
    def charge(self, cost):
        if self.spent + cost > self.limit:                 # refuse before spending
            raise BudgetExceeded(f"{self.spent + cost:.4f} > {self.limit:.4f}")
        self.spent += cost

def cost_of(model, tin, tout):
    pin, pout = PRICE[model]
    return (tin * pin + tout * pout) / 1e6

def percentile(values, p):
    s = sorted(values)
    return s[max(1, math.ceil(p / 100 * len(s))) - 1]

class FakeModel:
    """Deterministic stand-in: latency depends on the prompt, 'big' is flaky on long prompts."""
    def __init__(self, name):
        self.name = name
    def __call__(self, prompt):
        tin, tout = len(prompt) // 4, 40
        latency = (0.5 if self.name == "small" else 1.0) + tin / 100
        if self.name == "big" and len(prompt) > 300:
            raise TimeoutError("upstream timeout")
        return {"text": f"answer from {self.name}", "tin": tin, "tout": tout, "latency": round(latency, 2)}

class Gateway:
    def __init__(self, budget):
        self.budget, self.cache, self.logs, self.latencies = budget, {}, [], []
    def ask(self, request_id, prompt):
        key = hashlib.sha256(prompt.encode()).hexdigest()[:8]
        if key in self.cache:
            self._log(request_id, "cache", 0, 0, 0.0, "hit")
            return self.cache[key]
        for model in ("big", "small"):                     # fallback to the cheaper model
            try:
                r = FakeModel(model)(prompt)
            except TimeoutError:
                self._log(request_id, model, 0, 0, 0.0, "timeout")
                continue
            try:
                self.budget.charge(cost_of(model, r["tin"], r["tout"]))
            except BudgetExceeded:
                self._log(request_id, model, r["tin"], r["tout"], r["latency"], "budget")
                return "service paused: budget used up"
            self.cache[key] = r["text"]
            self.latencies.append(r["latency"])
            self._log(request_id, model, r["tin"], r["tout"], r["latency"], "ok")
            return r["text"]
        return "service unavailable"
    def _log(self, rid, model, tin, tout, lat, status):
        # ids and numbers only: no prompt text, no personal data
        self.logs.append(json.dumps({"id": rid, "model": model, "in": tin, "out": tout,
                                     "lat": lat, "status": status}, sort_keys=True))

gw = Gateway(Budget(0.0016))
requests = [("r1", "Where is my parcel?"),
            ("r2", "Where is my parcel?"),                  # same prompt: served from the cache
            ("r3", "x" * 400),                              # long prompt: big times out, small answers
            ("r4", "Refund policy? " * 20),
            ("r5", "Can I change my email?")]
for rid, prompt in requests:
    print(rid, "->", gw.ask(rid, prompt))
print()
print("\n".join(gw.logs))
print(f"spent {gw.budget.spent:.4f} of {gw.budget.limit}; "
      f"p50 {percentile(gw.latencies, 50)} p95 {percentile(gw.latencies, 95)}")
```

```text
r1 -> answer from big
r2 -> answer from big
r3 -> answer from small
r4 -> answer from big
r5 -> service paused: budget used up

{"id": "r1", "in": 4, "lat": 1.04, "model": "big", "out": 40, "status": "ok"}
{"id": "r2", "in": 0, "lat": 0.0, "model": "cache", "out": 0, "status": "hit"}
{"id": "r3", "in": 0, "lat": 0.0, "model": "big", "out": 0, "status": "timeout"}
{"id": "r3", "in": 100, "lat": 1.5, "model": "small", "out": 40, "status": "ok"}
{"id": "r4", "in": 75, "lat": 1.75, "model": "big", "out": 40, "status": "ok"}
{"id": "r5", "in": 5, "lat": 1.05, "model": "big", "out": 40, "status": "budget"}
spent 0.0015 of 0.0016; p50 1.5 p95 1.75
```

### Walkthrough

- `r2` repeats `r1`: the answer is taken from the cache, the log shows `model: cache`, `status: hit`, tokens and latency are zero and the budget is untouched. Only what does not depend on a user is cached: an answer containing the data of a specific order must not be given to another and such requests are not put into the cache.
- For `r3` the big model returned a timeout: the log has two records — `timeout` for `big` and `ok` for `small`. The user got an answer although the main model is unavailable. A model swap changes quality so the fallback model is checked by evaluation on the same dataset ([module 10](../10-evals/basics.en.md)).
- On `r5` the budget of 0.0016 is exhausted: 0.0015 is spent and the next request costs more than the remainder. The gateway returned "service paused" and wrote `status: budget`. The refusal happens before the spending so the limit is not exceeded by a cent. Without such protection a bug in an agent loop ([module 08](../08-agents/basics.en.md)) leads to an unexpected bill.
- The log has an identifier, a model, the number of tokens, latency and status but not the request text and not the answer. Dashboards are built and incidents analyzed from such records without risking a leak of personal data. If texts are needed for debugging they are stored separately with limited access and a retention period.
- Metrics: `p50` 1.5 and `p95` 1.75 are computed over successful answers. The mean hides the tail: ten fast and one slow request give an acceptable mean but a user will remember the slow one. So latency goals are set at p95 and p99.

## When to use what

| Technique | What it gives | Risk |
|---|---|---|
| a budget | a spending cap | refusal for useful users when the limit is small |
| a cache | cheaper and faster | a stale answer, a leak between users |
| a fallback model | availability | different quality |
| a small model for simple tasks | savings | errors on complex requests |
| a `max_tokens` limit | a cap on answer cost | a cut-off answer |
| a log without texts | safety | harder debugging |

Comparison: a gateway to a model is the same as a resilience layer in front of any external service: timeouts, retries, a circuit breaker, a cache, metrics. The difference is that for a model the price also depends on text volume so a budget is a mandatory part. Similar techniques for ordinary services are described in [observability](../../../observability/overview.en.md) and [microservices reliability](../../../microservices/overview.en.md).

## Try it yourself

1. Send requests of 300 and 301 characters. Which model answers each?
2. Set the budget to 1.0 and repeat the five requests. What does `r5` get?
3. Compare `cost_of("big", 1000, 1000)` and `cost_of("small", 1000, 1000)`.

<details>
<summary>Answers</summary>

1. 300 characters — `big`, 301 — `small`: the timeout threshold is set by the strict inequality `> 300`.
2. A normal answer from `big`: the budget suffices and the pause does not trigger.
3. `0.018` and `0.0015`: the big model is twelve times more expensive on the same tokens — hence the benefit of a small model for simple tasks.

</details>

## Summary

- Cost depends on tokens; a budget refuses before spending.
- Latency is viewed by percentiles and not by the mean.
- A fallback model keeps availability but changes quality — it is checked by evaluation.
- A log is identifiers and numbers without texts, personal data and keys.
- A cache is acceptable only for answers that do not depend on a user.

**Next:** the gateway protects from failures and spending but not from malicious text in the input: a document or a letter may contain commands for the model. These threats are in the module [Security](../16-security/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [14 · Fine-tuning](../14-fine-tuning/overview.en.md)

## Sources

- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [Site Reliability Engineering: Monitoring Distributed Systems — Google](https://sre.google/sre-book/monitoring-distributed-systems/)
