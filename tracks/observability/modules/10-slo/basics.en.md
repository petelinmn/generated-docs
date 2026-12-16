---
title: "SLI, SLO and error budgets: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# SLI, SLO and error budgets: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PromQL](../03-promql/overview.en.md), [Alerting](../06-alerting/overview.en.md) · **Time:** ~2 h

The module is about reliability targets and alerts on them. The output is copied from a run: `promtool` and `amtool` from the Prometheus 3.17 and Alertmanager 0.35 images, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Commands with `$(pwd -W)` are written for Git Bash; on Linux and macOS use `$(pwd)`.

## Budget arithmetic

`budget.py`:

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

- The SLI here is the share of successful requests.
- An SLO of 99.9% over 30 days allows 0.1% of failures.
- Each next "nine" shrinks the budget tenfold.
- A burn rate of 1 spends the budget exactly over the window; 14.4 in about two days.

## What to remember

- Measure user experience
- A target below 100%
- The budget drives releases
- The speed of spending wakes people
- Two windows against noise

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Google SRE Book: Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Google SRE Workbook: Implementing SLOs](https://sre.google/workbook/implementing-slos/)
- [Google SRE Workbook: Alerting on SLOs](https://sre.google/workbook/alerting-on-slos/)
- [Prometheus: Recording rules](https://prometheus.io/docs/prometheus/latest/configuration/recording_rules/)
