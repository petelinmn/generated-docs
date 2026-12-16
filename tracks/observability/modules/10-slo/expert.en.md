---
title: "SLI, SLO and error budgets: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# SLI, SLO and error budgets: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Several thresholds

The SRE Workbook suggests, for example: a page at burn rate 14.4 over 1 hour (and 5 minutes) and at 6 over 6 hours (and 30 minutes); a ticket at 1 over 3 days (and 6 hours).

## The budget policy

While there is budget, changes are released; when it is exhausted, reliability gets priority. Without an agreed policy an SLO is just a graph.

## Latency as an SLI

It is better to count the share of requests faster than a threshold (from a histogram bucket) than to average percentiles: shares add up across instances and windows.

## SLA

An SLA is a contract with consequences; the internal SLO is stricter so that there is a margin.

## Reference

| Target over 30 days | Full outage |
|---|---|
| 99% | 7 h 12 min |
| 99.9% | 43.2 min |
| 99.99% | 4.3 min |

| Formula | Meaning |
|---|---|
| budget = 1 − SLO | the allowed share of failures |
| burn rate = error share / budget | the speed of spending |
| time to exhaustion = window / burn rate | how long is left with a full budget |

## Gotchas

### Gotcha 1. An SLO of 100%

There is no budget: any release and any error is a violation.

### Gotcha 2. A server-side SLI with an unavailable entry point

Requests that did not reach the service are not counted.

### Gotcha 3. An alert on the long window only

It keeps firing long after everything is fixed.

## Code review checklist

- [ ] The SLI reflects user experience
- [ ] The target is agreed and not 100%
- [ ] The window is defined
- [ ] Burn rate alerts with two windows
- [ ] There is a budget policy
- [ ] Rules are covered by tests

## Interview questions

**1. SLI, SLO, SLA?**

<details><summary>Answer</summary>

A measurement, a target, a contract.

</details>

**2. What is an error budget?**

<details><summary>Answer</summary>

The allowed volume of failures.

</details>

**3. What is a burn rate?**

<details><summary>Answer</summary>

How many times faster than normal the budget is spent.

</details>

**4. Why two windows?**

<details><summary>Answer</summary>

Significance and currency.

</details>

**5. Trick: the higher the SLO the better?**

<details><summary>Answer</summary>

No: it is more expensive and slows changes.

</details>

**6. How much downtime does 99.9% over 30 days give?**

<details><summary>Answer</summary>

About 43 minutes.

</details>

**7. Which SLI for latency?**

<details><summary>Answer</summary>

The share of fast requests.

</details>

**8. What to do on exhaustion?**

<details><summary>Answer</summary>

By the policy: freeze risky changes.

</details>

**9. Why not alert on each error?**

<details><summary>Answer</summary>

It is noise.

</details>

**10. Who sets the target?**

<details><summary>Answer</summary>

The team together with the product, by user expectations.

</details>

## Cheat sheet

```text
SLI = good / total; SLO = target over a window; budget = 1 - SLO
burn = error ratio / budget
page: 14.4 over 1h and 5m; 6 over 6h and 30m
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Google SRE Book: Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Google SRE Workbook: Implementing SLOs](https://sre.google/workbook/implementing-slos/)
- [Google SRE Workbook: Alerting on SLOs](https://sre.google/workbook/alerting-on-slos/)
- [Prometheus: Recording rules](https://prometheus.io/docs/prometheus/latest/configuration/recording_rules/)
