---
title: "Practicum: Alerting"
lang: en
track: observability
kind: module
doc: practice
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-30
---

# Practicum: Alerting

🌐 [Русский](practice.ru.md) · **English**

Alerting rules and their tests with `promtool`: no server is needed. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Docker.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
W=$(pwd -W 2>/dev/null || pwd)          # the folder path in a form Docker understands
```

## Part 1. The rules

`rules.yml`:

```bash
cat > rules.yml <<'EOF'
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
EOF
```

```bash
docker run --rm --entrypoint promtool -v "$W:/w" -w /w prom/prometheus:v3.17.0 check rules rules.yml
```

```text
Checking rules.yml
  SUCCESS: 2 rules found
```

## Part 2. Testing the rules

`tests.yml`:

```bash
cat > tests.yml <<'EOF'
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
EOF
```

```bash
docker run --rm --entrypoint promtool -v "$W:/w" -w /w prom/prometheus:v3.17.0 test rules tests.yml
```

```text
Processing test file: tests.yml
  SUCCESS
```

**Check:** The alerts fire at the expected times.

## Cleaning up

```bash
cd .. && rm -r obs-practice
```

## Related materials

- [Alerting](overview.en.md)
