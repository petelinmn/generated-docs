---
title: "Alerting: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Alerting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PromQL](../03-promql/overview.en.md) · **Time:** ~2 h

The module is about rules, testing them and routing notifications. The output is copied from a run: `promtool` and `amtool` from the Prometheus 3.17 and Alertmanager 0.35 images, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Commands with `$(pwd -W)` are written for Git Bash; on Linux and macOS use `$(pwd)`.

## Rules

`rules.yml`:

```yaml
groups:
  - name: api
    rules:
      - alert: HighErrorRate
        expr: |
          sum by (service) (rate(http_requests_total{code=~"5.."}[5m]))
            / sum by (service) (rate(http_requests_total[5m])) > 0.05
        for: 5m
        keep_firing_for: 2m
        labels:
          severity: page
        annotations:
          summary: "{{ $labels.service }}: {{ $value | humanizePercentage }} of requests fail"
      - alert: InstanceDown
        expr: up == 0
        for: 2m
        labels:
          severity: ticket
```

- `expr` is the condition; each series of the result becomes a separate alert.
- `for` is how long the condition must hold (pending) before the alert fires (firing).
- `keep_firing_for` keeps the alert from resolving because of a short gap.
- `labels` take part in routing, `annotations` are text for a person.

## Testing rules

`tests.yml` sets artificial series and expectations without a running Prometheus:

```yaml
rule_files: [rules.yml]
evaluation_interval: 1m
tests:
  - interval: 1m
    input_series:
      - series: 'http_requests_total{service="api",code="200"}'
        values: '0+90x20'
      - series: 'http_requests_total{service="api",code="500"}'
        values: '0+10x20'                      # 10% of requests fail from the start
    alert_rule_test:
      - eval_time: 3m                          # the expression is true, but "for" is not over
        alertname: HighErrorRate
        exp_alerts: []
      - eval_time: 10m
        alertname: HighErrorRate
        exp_alerts:
          - exp_labels: {severity: page, service: api}
            exp_annotations:
              summary: "api: 10% of requests fail"
```

```bash
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus check rules rules.yml
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus test rules tests.yml
```

```text
Checking rules.yml
  SUCCESS: 2 rules found

Processing test file: tests.yml
  SUCCESS
```

## What to remember

- An alert is PromQL plus a duration
- Rules are tested
- Alertmanager groups and routes
- Wake people on symptoms
- Missing data is checked separately

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Prometheus: Alerting rules](https://prometheus.io/docs/prometheus/latest/configuration/alerting_rules/)
- [Prometheus: Unit testing rules](https://prometheus.io/docs/prometheus/latest/configuration/unit_testing_rules/)
- [Alertmanager](https://prometheus.io/docs/alerting/latest/alertmanager/)
- [Alertmanager configuration](https://prometheus.io/docs/alerting/latest/configuration/)
