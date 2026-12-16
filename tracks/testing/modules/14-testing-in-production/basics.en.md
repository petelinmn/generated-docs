---
title: "Testing in production: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Load testing](../13-load-testing/overview.en.md) · **Time:** ~2 h

The module is about checking changes on a live system while limiting the damage. The output is copied from a run: Python 3.15. These are simplified models; production tools were not run.

## A flag with percentage rollout

```python
import hashlib


def bucket(user_id: str, flag: str) -> int:
    digest = hashlib.sha256(f"{flag}:{user_id}".encode()).digest()
    return int.from_bytes(digest[:4]) % 100  # stable across processes and restarts


def enabled(user_id: str, flag: str, percent: int) -> bool:
    return bucket(user_id, flag) < percent


users = [f"user-{i}" for i in range(1000)]
for percent in (1, 10, 50):
    print(percent, sum(enabled(u, "new-checkout", percent) for u in users))
at_10 = {u for u in users if enabled(u, "new-checkout", 10)}
print(at_10 <= {u for u in users if enabled(u, "new-checkout", 50)})
```

```text
1 11
10 101
50 480
True
```

A user always falls into the same bucket, so raising the percentage does not switch off those already enabled.

## Canary

A new version gets a small share of traffic and is compared with the current one:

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

With few requests there is no verdict: otherwise one random error looks like 1%.

## What to remember

- Limit the damage
- Metrics decide, not feelings
- Rollback prepared in advance
- Shadow without effects
- Remove old flags

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Martin Fowler: Canary Release](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Principles of Chaos Engineering](https://principlesofchaos.org/)
- [Google SRE Workbook: Canarying Releases](https://sre.google/workbook/canarying-releases/)
