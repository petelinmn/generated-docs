---
title: "Упражнения: Prometheus"
lang: ru
track: observability
kind: module
doc: exercises
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Упражнения: Prometheus

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Написать конфигурацию

**Задача:** опишите сбор метрик с одной цели и проверьте файл.

**Ожидаемый результат:** `promtool` сообщает `SUCCESS`.

<details><summary>Подсказка</summary>

`scrape_configs` и `static_configs`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Цели из файла

**Задача:** вынесите цели в файл с метками `team` и `env`.

**Ожидаемый результат:** в `targets` у цели есть обе метки.

<details><summary>Подсказка</summary>

`file_sd_configs`.

</details>

<details><summary>Решение</summary>

```json
[{"targets": ["learn-exp:8000"], "labels": {"team": "shop", "env": "dev"}}]
```

```console
$ curl -s localhost:9090/api/v1/targets | jq -c '.data.activeTargets[] | [.labels, .health]'
[{"env":"dev","instance":"learn-exp:8000","job":"file-sd","team":"shop"},"up"]
[{"instance":"learn-exp2:8001","job":"hist"},"up"]
$ curl -s localhost:9090/api/v1/label/job/values
{"status":"success","data":["file-sd","hist"]}
$ curl -s localhost:9090/api/v1/status/buildinfo | jq -r .data.version
3.17.0
```

</details>

## 3. 🟡 Записывающее правило

**Задача:** создайте правило, которое считает суммарную скорость запросов по заданию.

**Ожидаемый результат:** ряд `job:http_requests:rate10s`, `promtool check rules` проходит.

<details><summary>Подсказка</summary>

`record` и `expr`.

</details>

<details><summary>Решение</summary>

```yaml
groups:
  - name: demo
    interval: 2s
    rules:
      - record: job:http_requests:rate10s     # the name follows level:metric:operations
        expr: sum by (job) (rate(http_requests_total[10s]))
```

</details>

## 4. 🔴 Отбросить метрику

**Задача:** уберите ряд `_sum` гистограммы, не меняя приложение.

**Ожидаемый результат:** запрос возвращает пустой результат.

<details><summary>Подсказка</summary>

`metric_relabel_configs` с `action: drop`.

</details>

<details><summary>Решение</summary>

```console
$ # 90th percentile of latency from histogram buckets
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))'
... "value":[...,"0.5"]
$ # the dropped series is really gone
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=http_request_duration_seconds_sum'
... "result":[]
```

</details>

## 5. 🔴 Задание-однодневка

**Задача:** отправьте метку времени успешной резервной копии в Pushgateway и прочитайте её.

**Ожидаемый результат:** строка `backup_last_success_timestamp_seconds{...}`.

<details><summary>Подсказка</summary>

`PUT /metrics/job/<имя>`.

</details>

<details><summary>Решение</summary>

```console
$ curl -s -X PUT --data-binary @metrics.txt http://pushgateway:9091/metrics/job/nightly_backup
$ curl -s http://pushgateway:9091/metrics | grep ^backup
backup_last_success_timestamp_seconds{instance="",job="nightly_backup"} 1.797326e+09
```

</details>
