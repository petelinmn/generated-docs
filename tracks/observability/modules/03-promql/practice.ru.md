---
title: "Практикум: PromQL"
lang: ru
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

# Практикум: PromQL

🌐 **Русский** · [English](practice.en.md)

Запросы PromQL проверяются тестами `promtool` на заданных рядах: сервер не нужен. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Docker.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
export MSYS_NO_PATHCONV=1               # Git Bash на Windows: не переписывать пути внутри контейнеров
W=$(pwd -W 2>/dev/null || pwd)          # путь к папке в виде, понятном Docker
```

## Часть 1. Ряды и ожидаемые значения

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

**Проверка:** Все выражения дали ожидаемые значения.

## Часть 2. Как выглядит провал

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

**Проверка:** Тест показывает ожидаемое и полученное значения.

## Убрать за собой

```bash
cd .. && rm -r obs-practice
```

## Связанные материалы

- [PromQL](overview.ru.md)
