---
title: "Практикум: Алертинг"
lang: ru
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

# Практикум: Алертинг

🌐 **Русский** · [English](practice.en.md)

Правила алертов и их тесты через `promtool`: сервер не нужен. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Docker.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
export MSYS_NO_PATHCONV=1               # Git Bash на Windows: не переписывать пути внутри контейнеров
W=$(pwd -W 2>/dev/null || pwd)          # путь к папке в виде, понятном Docker
```

## Часть 1. Правила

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

## Часть 2. Тест правил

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

**Проверка:** Алерты срабатывают в ожидаемые моменты времени.

## Убрать за собой

```bash
cd .. && rm -r obs-practice
```

## Связанные материалы

- [Алертинг](overview.ru.md)
