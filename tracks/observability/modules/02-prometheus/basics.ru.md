---
title: "Prometheus: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Prometheus: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Prometheus 3.17.0, `promtool` 3.17.0, Pushgateway и `node_exporter` из официальных образов Docker. Цели — маленькие HTTP-серверы на Python.

## Конфигурация

```yaml
# prometheus.yml
global:
  scrape_interval: 2s            # how often to scrape (15s by default)
rule_files:
  - /etc/prometheus/rules.yml
scrape_configs:
  - job_name: file-sd            # targets come from a file that can change at runtime
    file_sd_configs:
      - files: ["/etc/prometheus/targets.json"]
  - job_name: hist
    static_configs:
      - targets: ["learn-exp2:8001"]
    metric_relabel_configs:      # applied to scraped samples: drop one metric
      - source_labels: [__name__]
        regex: "http_request_duration_seconds_sum"
        action: drop
```

- `global.scrape_interval` — как часто опрашивать цели (по умолчанию 1 минута; в примере 2 с, чтобы быстро увидеть данные).
- `scrape_configs` — список заданий (`job_name`), у каждого свои цели.
- `static_configs` — цели прямо в файле; `file_sd_configs` читает их из файла, который можно менять без перезапуска.
- `rule_files` — файлы с правилами.

Файл целей:

```json
[{"targets": ["learn-exp:8000"], "labels": {"team": "shop", "env": "dev"}}]
```

Метки из файла (`team`, `env`) попадают на все ряды этой цели.

## Проверка перед запуском

```console
$ promtool check config prometheus.yml
Checking prometheus.yml
  FAILED: "/etc/prometheus/rules.yml" does not point to an existing file

$ promtool check config prom2c.yml            # after fixing the path
Checking prom2c.yml
  SUCCESS: 1 rule files found
 SUCCESS: prom2c.yml is valid prometheus config file syntax

$ promtool check rules bad.yml                # a broken expression
Checking bad.yml
  FAILED:
bad.yml: 5:11: group "x", rule 1, "bad": could not parse expression: 1:18: parse error: unclosed left parenthesis
```

`promtool check config` проверяет синтаксис и существование файлов правил, `promtool check rules` — выражения в правилах.

## Состояние целей

```console
$ curl -s localhost:9090/api/v1/targets | jq -c '.data.activeTargets[] | [.labels, .health]'
[{"env":"dev","instance":"learn-exp:8000","job":"file-sd","team":"shop"},"up"]
[{"instance":"learn-exp2:8001","job":"hist"},"up"]
$ curl -s localhost:9090/api/v1/label/job/values
{"status":"success","data":["file-sd","hist"]}
$ curl -s localhost:9090/api/v1/status/buildinfo | jq -r .data.version
3.17.0
```

- `targets` показывает каждую цель с метками и здоровьем (`up` или `down`, при ошибке — `lastError`).
- Метки `job` и `instance` добавляет Prometheus; остальные пришли из конфигурации.
- Обычно ту же информацию показывает веб-интерфейс (страница Status → Targets).

## Экспортеры

Если приложение само не умеет отдавать метрики, ставят экспортер — отдельный процесс, который переводит данные системы в формат Prometheus. `node_exporter` отдаёт метрики машины: `node_cpu_seconds_total` (счётчик), `node_memory_MemAvailable_bytes` и `node_filesystem_avail_bytes` (датчики). Экспортеры есть для баз данных, брокеров и железа.

## Ошибки новичка

- ❌ Не проверить конфигурацию перед перезапуском → ✅ `promtool check config`.
- ❌ Ожидать, что изменение файла применится само → ✅ перезагрузите конфигурацию (`/-/reload` или сигнал SIGHUP); файл целей `file_sd` подхватывается сам.
- ❌ Доступность цели принять за здоровье сервиса → ✅ смотрите RED-метрики (см. [01 · Основы](../01-fundamentals/advanced.ru.md)).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы наблюдаемости](../01-fundamentals/basics.ru.md)

## Источники

- [Prometheus: Configuration](https://prometheus.io/docs/prometheus/latest/configuration/configuration/)
- [Prometheus: Getting started](https://prometheus.io/docs/prometheus/latest/getting_started/)
- [Prometheus: HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
- [Node exporter](https://prometheus.io/docs/guides/node-exporter/)
