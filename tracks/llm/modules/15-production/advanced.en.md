---
title: "LLMs in production: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# LLMs in production: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Fallback models

If the main model is unavailable or slow, switch to a fallback (another model or provider). Retries with backoff ([module 03](../03-llm-apis/advanced.en.md#retries-and-limits)) go first, the fallback when they are exhausted:

```python
def call_with_fallback(models, request):
    errors = []
    for name, fn in models:
        try:
            return name, fn(request)
        except Exception as e:
            errors.append(f"{name}: {type(e).__name__}")
    raise RuntimeError("all models failed: " + "; ".join(errors))

def primary(_):
    raise TimeoutError()

def backup(r):
    return f"answer to {r}"

print(call_with_fallback([("primary", primary), ("backup", backup)], "q"))
try:
    call_with_fallback([("primary", primary)], "q")
except RuntimeError as e:
    print(e)
```

```text
('backup', 'answer to q')
all models failed: primary: TimeoutError
```

If all models fail, the exception collects the reasons. A fallback model may answer differently: run your eval on it ([module 10](../10-evals/overview.en.md)).

## Guardrails

Check input (length, format, disallowed content) and output (format, forbidden content, length). Personal data is redacted before sending to a provider if policy requires it:

```python
import re

EMAIL = re.compile(r"[\w.+-]+@[\w-]+\.[\w.]+")

def redact(text):
    return EMAIL.sub("[email]", text)

def check_output(text, max_len=200, banned=("password",)):
    problems = []
    if len(text) > max_len:
        problems.append("too long")
    if any(w in text.lower() for w in banned):
        problems.append("banned word")
    return problems

print(redact("Write to ann@example.com or bob.smith@corp.org"))
print(check_output("Your password is 123"))
print(check_output("All good"))
```

```text
Write to [email] or [email]
['banned word']
[]
```

Simple rules catch only the obvious: they will not fully protect against injection and leaks. Minimal tool rights and confirmation of dangerous actions are needed ([module 05](../05-tool-use/advanced.en.md#security)); security as a topic is module 16 of the track.

## Rollout

- An eval in CI blocks regressions.
- Gradual rollout (a small share of traffic), comparing metrics.
- The ability to roll back the prompt and the model.
- Versioning prompts together with code.
- Quality monitoring on live data; found errors replenish the dataset.

## Rate limits

Provider limits on requests and tokens require queues and limiting concurrency on your side; watch for 429 responses and limit headers.

## Best practices

- Budgets and limits per user and per request.
- Timeouts on everything.
- Percentiles and alerts on the tail.
- A fallback verified by an eval.

## Common mistakes

- ❌ A fallback without a quality check → ✅ an eval on the fallback model.
- ❌ Endless retries → ✅ a limit.
- ❌ Alerts only on the mean → ✅ on p95 and errors.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/)
