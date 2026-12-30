---
title: "SLI, SLO and error budgets"
lang: en
track: observability
kind: module
doc: overview
slug: 10-slo
part: 2
levels: [1, 2, 3, 4]
tags: [observability, sli, slo, error-budget, burn-rate]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# SLI, SLO and error budgets

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An **SLI** is a measured indicator of quality, an **SLO** its target over a window, an **error budget** the allowed volume of failures. It is worth waking someone when the budget burns too fast (**burn rate**).

## Key ideas

- Measure user experience
- A target below 100%
- The budget drives releases
- The speed of spending wakes people
- Two windows against noise

## Minimal example

```python
SLO = 0.999                       # 99.9% of requests succeed over 30 days
requests, failed = 12_000_000, 4_800

allowed = requests * (1 - SLO)
print(f"budget: {allowed:.0f} failed requests, used {failed / allowed:.0%}")
print(f"availability: {1 - failed / requests:.4%}")

for target in (0.99, 0.999, 0.9999):
    print(f"{target:.2%} -> {30 * 24 * 60 * (1 - target):7.1f} minutes of full outage per 30 days")

for error_ratio in (0.001, 0.006, 0.0144):
    burn = error_ratio / (1 - SLO)
    print(f"error ratio {error_ratio:.2%}: burn rate {burn:4.1f}, budget gone in {30 / burn:5.1f} days")
```

```text
budget: 12000 failed requests, used 40%
availability: 99.9600%
99.00% ->   432.0 minutes of full outage per 30 days
99.90% ->    43.2 minutes of full outage per 30 days
99.99% ->     4.3 minutes of full outage per 30 days
error ratio 0.10%: burn rate  1.0, budget gone in  30.0 days
error ratio 0.60%: burn rate  6.0, budget gone in   5.0 days
error ratio 1.44%: burn rate 14.4, budget gone in   2.1 days
```

## When you need this

- **Needed:** a service with users and on-call duty.
- **Too early:** a prototype without users.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | budget and burn rate |
| [2. Advanced](advanced.en.md) | two windows and a rule test |
| [3. Expert](expert.en.md) | several thresholds, policy, latency |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Next module: the Collector](../11-collector/overview.en.md)
- [Incident response](../15-incident-response/overview.en.md)
- [Architecture and system design: reliability](../../../system-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
