---
title: "Алертинг: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Алертинг: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как выглядит провал теста

`wrong.yml`:

```yaml
rule_files: [rules.yml]
evaluation_interval: 1m
tests:
  - interval: 1m
    input_series:
      - series: 'up{instance="a:9100"}'
        values: '1 1 0 0 0 0'
    alert_rule_test:
      - eval_time: 3m                          # down for one minute only
        alertname: InstanceDown
        exp_alerts:
          - exp_labels: {severity: ticket, instance: "a:9100"}
```

```bash
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint promtool prom/prometheus test rules wrong.yml 2>&1 || echo "exit code $?"
```

```text
Processing test file: wrong.yml

  FAILED:
    alertname: InstanceDown, time: 3m,
        exp:[
            0:
              Labels:{alertname="InstanceDown", instance="a:9100", severity="ticket"}
              Annotations:{}
            ],
        got:[]
exit code 1
```

На третьей минуте экземпляр лежит только минуту, `for: 2m` ещё не выполнен — и тест это показывает.

## Маршруты Alertmanager

`alertmanager.yml`:

```yaml
route:
  receiver: team-chat
  group_by: [alertname, service]
  group_wait: 30s
  group_interval: 5m
  repeat_interval: 4h
  routes:
    - matchers: ['severity="page"']
      receiver: on-call
    - matchers: ['team="data"']
      receiver: data-team
inhibit_rules:
  - source_matchers: ['alertname="DatacenterDown"']
    target_matchers: ['severity=~"page|ticket"']
    equal: [datacenter]
receivers:
  - name: team-chat
  - name: on-call
  - name: data-team
```

Проверка конфигурации и того, куда попадёт алерт с заданными метками:

```bash
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint amtool prom/alertmanager check-config alertmanager.yml
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint amtool prom/alertmanager config routes test --config.file=alertmanager.yml severity=page service=api
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint amtool prom/alertmanager config routes test --config.file=alertmanager.yml severity=ticket team=data
docker run --rm -v "$(pwd -W):/w" -w /w --entrypoint amtool prom/alertmanager config routes test --config.file=alertmanager.yml severity=ticket
```

```text
Checking 'alertmanager.yml'  SUCCESS
Found:
 - global config
 - route
 - 1 inhibit rules
 - 3 receivers
 - 0 templates

on-call
data-team
team-chat
```

Получатели здесь без интеграций: настоящие (Slack, PagerDuty, email, webhook) требуют секретов.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Prometheus: Alerting rules](https://prometheus.io/docs/prometheus/latest/configuration/alerting_rules/)
- [Prometheus: Unit testing rules](https://prometheus.io/docs/prometheus/latest/configuration/unit_testing_rules/)
- [Alertmanager](https://prometheus.io/docs/alerting/latest/alertmanager/)
- [Alertmanager configuration](https://prometheus.io/docs/alerting/latest/configuration/)
