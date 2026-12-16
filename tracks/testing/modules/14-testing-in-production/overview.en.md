---
title: "Testing in production"
lang: en
track: testing
kind: module
doc: overview
slug: 14-testing-in-production
part: 3
levels: [1, 2, 3, 4]
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing in production

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Some bugs show up only on real traffic and data. They are caught carefully: **feature flags**, **canary**, **shadow runs**, **synthetic checks** and **chaos engineering** — always with observability and a fast rollback.

## Key ideas

- Limit the damage
- Metrics decide, not feelings
- Rollback prepared in advance
- Shadow without effects
- Remove old flags

## Minimal example

```python
def verdict(base_errors, base_total, canary_errors, canary_total,
            max_extra=0.01, min_requests=500):
    if canary_total < min_requests:
        return "wait: not enough traffic"
    extra = canary_errors / canary_total - base_errors / base_total
    return "rollback" if extra > max_extra else "promote"


print(verdict(20, 10_000, 1, 100))
print(verdict(20, 10_000, 3, 1_000))
print(verdict(20, 10_000, 40, 1_000))
```

```text
wait: not enough traffic
promote
rollback
```

## When you need this

- **Needed:** high risk and behaviour depending on real traffic.
- **Forbidden:** without monitoring and rollback.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | flags and canary |
| [2. Advanced](advanced.en.md) | shadow, synthetic, chaos |
| [3. Expert](expert.en.md) | safety and flag debt |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: testing strategy](../15-testing-strategy/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
