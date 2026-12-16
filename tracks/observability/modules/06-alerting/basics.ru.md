---
title: "Алертинг: базовая теория"
lang: ru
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

# Алертинг: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [PromQL](../03-promql/overview.ru.md) · **Время:** ~2 ч

Модуль о правилах, их тестировании и маршрутизации уведомлений. Вывод скопирован из запуска: `promtool` и `amtool` из образов Prometheus 3.17 и Alertmanager 0.35, OpenTelemetry Python 1.46, Collector contrib 0.167, .NET SDK 11. Команды с `$(pwd -W)` записаны для Git Bash; в Linux и macOS пишите `$(pwd)`.

## Правила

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

- `expr` — условие; каждый ряд результата становится отдельным алертом.
- `for` — сколько условие должно держаться (pending), прежде чем алерт сработает (firing).
- `keep_firing_for` — не снимать алерт из-за короткого провала.
- `labels` участвуют в маршрутизации, `annotations` — текст для человека.

## Тест правил

`tests.yml` задаёт искусственные ряды и ожидания — без работающего Prometheus:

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

## Что запомнить

- Алерт — это PromQL плюс выдержка
- Правила тестируются
- Alertmanager группирует и маршрутизирует
- Будят по симптомам
- Пропажу данных проверяют отдельно

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Prometheus: Alerting rules](https://prometheus.io/docs/prometheus/latest/configuration/alerting_rules/)
- [Prometheus: Unit testing rules](https://prometheus.io/docs/prometheus/latest/configuration/unit_testing_rules/)
- [Alertmanager](https://prometheus.io/docs/alerting/latest/alertmanager/)
- [Alertmanager configuration](https://prometheus.io/docs/alerting/latest/configuration/)
