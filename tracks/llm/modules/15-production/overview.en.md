---
title: "LLMs in production"
lang: en
track: llm
kind: module
doc: overview
slug: 15-production
part: 3
levels: [1, 2, 3, 4]
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-07
---

# LLMs in production

🌐 [Русский](overview.ru.md) · **English**

> In production what matters is not only the model's answers but what they cost, how fast they arrive, what happens on failure and whether you can tell what went wrong.

## In short

Running an LLM feature in production adds five concerns to answer quality: **cost**, **latency**, **reliability** (retries, fallback models), **observability** (logs, metrics, tracing) and **guardrails**. The main techniques: budgets and limits, percentiles instead of means, a fallback on failure, structured logs without secrets, checking input and output.

## Key ideas

- **A budget:** refuse before spending, not after.
- **Latency is measured by percentiles:** the mean hides the tail.
- **Retries and fallback models** raise availability.
- **Logs without prompts and keys:** identifiers and numbers.
- **Checking input and output:** redacting personal data, format constraints.
- **Evals in CI and monitoring** after release ([module 10](../10-evals/overview.en.md)).
- **Gradual rollout** and the ability to roll back.

## Minimal example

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

The third request was blocked before spending: 0.4 + 0.4 is already 0.8, adding another 0.4 would exceed the 1.00 limit. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Real users and money | everything in the module |
| An internal prototype | a budget and logs at least |
| Critical actions | guardrails and a human in the loop |

- ❌ Do not release without spending limits: a bug in a loop spends the budget fast.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | cost, latency, logs |
| [2. Advanced theory](advanced.en.md) | reliability, guardrails, rollout |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 15-production level 5` |
| 6. Tests | not created yet — `/learn llm 15-production level 6` |

## Related materials

- [Inference and model serving](../14a-inference-serving/overview.en.md)
- Before: [03 · Working with the API](../03-llm-apis/overview.en.md), [05 · Tool use](../05-tool-use/overview.en.md), [10 · Evals](../10-evals/overview.en.md), [12 · Context engineering](../12-context-engineering/overview.en.md)
- In the Claude track: [Deployment and production](../../../claude/modules/17-production/overview.en.md)
- Security: [16 · LLM security](../16-security/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Recipe: an evaluation pipeline](../../recipes/llm-eval-pipeline/overview.en.md)
- [04 · Pipeline and dependency injection (.NET AI)](../../../dotnet-ai/modules/04-pipeline-and-di/overview.en.md)
