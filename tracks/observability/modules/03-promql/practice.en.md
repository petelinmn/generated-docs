---
title: "Practicum: PromQL"
lang: en
track: observability
kind: module
doc: practice
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# Practicum: PromQL

🌐 [Русский](practice.ru.md) · **English**

PromQL queries are checked with `promtool` tests on given series: no server is needed. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Docker.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
W=$(pwd -W 2>/dev/null || pwd)          # the folder path in a form Docker understands
```

## Part 1. Series and expected values

`promql_test.yml`:

```bash
cat > promql_test.yml <<'EOF'
evaluation_interval: 15s
tests:
  - interval: 15s
    input_series:
      - series: 'http_requests_total{service="api",code="200"}'
        values: '0+90x40'
      - series: 'http_requests_total{service="api",code="500"}'
        values: '0+10x40'
      - series: 'http_requests_total{service="web",code="200"}'
        values: '0+45x40'
      - series: 'http_requests_total{service="web",code="500"}'
        values: '0+5x40'
      - series: 'jobs_total{queue="mail"}'
        values: '0 10 20 30 40 0 10 20 30 40 50'
      - series: 'temperature{room="a"}'
        values: '21x40'
      - series: 'temperature{room="b"}'
        values: '25x40'
      - series: 'temperature{room="c"}'
        values: '19x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="0.1"}'
        values: '0+60x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="0.5"}'
        values: '0+90x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="1"}'
        values: '0+100x40'
      - series: 'http_request_duration_seconds_bucket{service="api",le="+Inf"}'
        values: '0+100x40'
    promql_expr_test:
      - expr: temperature > 20
        eval_time: 5m
        exp_samples:
          - labels: 'temperature{room="a"}'
            value: 21
          - labels: 'temperature{room="b"}'
            value: 25
      - expr: sum by (service) (rate(http_requests_total[1m]))
        eval_time: 5m
        exp_samples:
          - labels: '{service="api"}'
            value: 6.666666666666666
          - labels: '{service="web"}'
            value: 3.333333333333333
      - expr: sum by (service) (rate(http_requests_total{code="500"}[1m])) / sum by (service) (rate(http_requests_total[1m]))
        eval_time: 5m
        exp_samples:
          - labels: '{service="api"}'
            value: 0.1
          - labels: '{service="web"}'
            value: 0.1
      - expr: increase(jobs_total[2m])
        eval_time: 2m
        exp_samples:
          - labels: '{queue="mail"}'
            value: 68.57142857142857
      - expr: histogram_quantile(0.95, sum by (le) (rate(http_request_duration_seconds_bucket[1m])))
        eval_time: 5m
        exp_samples:
          - value: 0.7499999999999997
      - expr: avg(temperature)
        eval_time: 5m
        exp_samples:
          - value: 21.666666666666668
      - expr: absent(nonexistent_metric)
        eval_time: 5m
        exp_samples:
          - labels: '{}'
            value: 1
EOF
```

```bash
docker run --rm --entrypoint promtool -v "$W:/w" -w /w prom/prometheus:v3.17.0 test rules promql_test.yml
```

```text
Processing test file: promql_test.yml
  SUCCESS
```

**Check:** All expressions gave the expected values.

## Part 2. What a failure looks like

```bash
sed 's/value: 21.666666666666668/value: 22/' promql_test.yml > promql_bad.yml
docker run --rm --entrypoint promtool -v "$W:/w" -w /w prom/prometheus:v3.17.0 test rules promql_bad.yml; echo "exit=$?"
```

```text
Processing test file: promql_bad.yml


  FAILED:
    expr: "avg(temperature)", time: 5m,
        exp: {} 2.2E+01
        got: {} 2.1666666666666668E+01
exit=1
```

**Check:** The test shows the expected and the obtained values.

## Cleaning up

```bash
cd .. && rm -r obs-practice
```

## Related materials

- [PromQL](overview.en.md)
