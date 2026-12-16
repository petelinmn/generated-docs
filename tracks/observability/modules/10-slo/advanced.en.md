---
title: "SLI, SLO and error budgets: advanced theory"
lang: en
track: observability
kind: module
doc: advanced
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# SLI, SLO and error budgets: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Alerting on the burn rate

Two windows: the long one confirms that the problem is significant, the short one that it is still going on.

`slo.yml`:

```yaml
groups:
  - name: slo
    rules:
      - record: job:slo_errors:ratio_rate5m
        expr: sum by (job) (rate(requests_total{code="500"}[5m])) / sum by (job) (rate(requests_total[5m]))
      - record: job:slo_errors:ratio_rate1h
        expr: sum by (job) (rate(requests_total{code="500"}[1h])) / sum by (job) (rate(requests_total[1h]))
      - alert: ErrorBudgetBurn
        expr: job:slo_errors:ratio_rate1h > 14.4 * 0.001 and job:slo_errors:ratio_rate5m > 14.4 * 0.001
        labels:
          severity: page
```

`slo_test.yml` checks two scenarios: a short spike and a lasting failure.

```yaml
rule_files: [slo.yml]
evaluation_interval: 1m
tests:
  - name: a short spike does not page
    interval: 1m
    input_series:
      - series: 'requests_total{job="api",code="200"}'
        values: '0+1000x60 61000+900x5 65500+1000x55'
      - series: 'requests_total{job="api",code="500"}'
        values: '0x60 100+100x5 600x55'
    alert_rule_test:
      - eval_time: 65m
        alertname: ErrorBudgetBurn
        exp_alerts: []
  - name: a lasting failure pages
    interval: 1m
    input_series:
      - series: 'requests_total{job="api",code="200"}'
        values: '0+950x90'
      - series: 'requests_total{job="api",code="500"}'
        values: '0+50x90'
    alert_rule_test:
      - eval_time: 90m
        alertname: ErrorBudgetBurn
        exp_alerts:
          - exp_labels: {severity: page, job: api}
```

```bash
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus test rules slo_test.yml
```

```text
Processing test file: slo_test.yml
  SUCCESS
```

A six-minute spike with 10% of errors did not page (over an hour the share of 1% is below the 1.44% threshold), while a constant 5% did.

## Choosing an SLI

| Service | Example SLIs |
|---|---|
| API | share of successful replies, share faster than a threshold |
| pipeline | data freshness, share processed |
| storage | durability, read availability |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Google SRE Book: Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Google SRE Workbook: Implementing SLOs](https://sre.google/workbook/implementing-slos/)
- [Google SRE Workbook: Alerting on SLOs](https://sre.google/workbook/alerting-on-slos/)
- [Prometheus: Recording rules](https://prometheus.io/docs/prometheus/latest/configuration/recording_rules/)
