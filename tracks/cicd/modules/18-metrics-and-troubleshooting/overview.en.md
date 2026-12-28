---
title: "Metrics and troubleshooting"
lang: en
track: cicd
kind: module
doc: overview
slug: 18-metrics-and-troubleshooting
part: 3
levels: [1, 2, 3, 4]
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-28
---

# Metrics and troubleshooting

🌐 [Русский](overview.ru.md) · **English**

> How to tell whether delivery and the pipeline work well, and how to quickly find out why a run failed: DORA metrics, pipeline health metrics, logs, annotations, debug mode and reruns.

## In short

**DORA metrics** describe delivery to production: three are about throughput, two about instability. **Pipeline metrics** — success, duration, queue, reruns, the time main is "red" — show where CI gets in the way. Triaging a failure starts with the first error and its class; **annotations** and **summaries** bring the essentials from the logs onto the run page, and **debug logs** and `gh run` help dig deeper.

## Key ideas

- The five DORA metrics are looked at together: improving one at the cost of another is not an improvement.
- Duration — the median and p90, not the mean.
- "Green after a rerun" is a separate instability metric.
- The time main was red matters more than an individual failure.
- First the class of cause: test, dependency, network, timeout, configuration.
- A rerun helps only with an external failure.

## Minimal example

```bash
gh run list --status failure -L 10
gh run view <run-id> --log-failed
```

The latest failed runs and the logs of only the failed steps. Details are in the [advanced theory](advanced.en.md#triaging-failed-runs).

## When it is needed and when not

| Situation | What to do |
|---|---|
| The team wants to know whether delivery is improving | DORA metrics over months |
| Developers complain about slow CI | the median and p90 of duration, the queue |
| Tests "sometimes fail" | count greens after a rerun |
| A specific run failed | `--log-failed`, the class of cause, debug if needed |
| A small project, rare releases | metrics can be skipped |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | DORA metrics, pipeline health, reading logs, annotations and summaries |
| [2. Advanced theory](advanced.en.md) | metrics from the API and gh, triaging failed runs, debug logs, reruns |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 18-metrics-and-troubleshooting level 5` |
| 6. Tests | not created yet — `/learn cicd 18-metrics-and-troubleshooting level 6` |

## Related materials

- Before: [01 · What is CI/CD](../01-what-is-cicd/overview.en.md), [17 · Performance and monorepos](../17-performance-and-monorepos/overview.en.md)
- Observability: [System design: observability and SLO](../../../system-design/modules/14-observability-and-slo/overview.en.md)
- Troubleshooting: [Kubernetes: troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.en.md), [Docker: troubleshooting](../../../docker/modules/14-troubleshooting/overview.en.md)
- [act](../../tools/act/overview.en.md)
