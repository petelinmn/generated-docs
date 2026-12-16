---
title: "SLI, SLO и бюджет ошибок: продвинутая теория"
lang: ru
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

# SLI, SLO и бюджет ошибок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Алерт по скорости сгорания

Два окна: длинное подтверждает, что проблема существенна, короткое — что она ещё идёт.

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

`slo_test.yml` проверяет два сценария: короткий всплеск и устойчивый сбой.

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

Шестиминутный всплеск с 10% ошибок не разбудил (за час доля 1% меньше порога 1.44%), а постоянные 5% — разбудили.

## Выбор SLI

| Сервис | Примеры SLI |
|---|---|
| API | доля успешных ответов, доля быстрее порога |
| конвейер | свежесть данных, доля обработанных |
| хранилище | долговечность, доступность чтения |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Google SRE Book: Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Google SRE Workbook: Implementing SLOs](https://sre.google/workbook/implementing-slos/)
- [Google SRE Workbook: Alerting on SLOs](https://sre.google/workbook/alerting-on-slos/)
- [Prometheus: Recording rules](https://prometheus.io/docs/prometheus/latest/configuration/recording_rules/)
