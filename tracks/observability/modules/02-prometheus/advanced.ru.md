---
title: "Prometheus: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Prometheus: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Relabeling

Relabeling работает в двух местах:

| Где | Когда | Для чего |
|---|---|---|
| `relabel_configs` | до сбора, над метками цели | выбрать цели, переименовать метки, изменить адрес |
| `metric_relabel_configs` | после сбора, над каждым значением | отбросить метрики, убрать метки |

В примере `metric_relabel_configs` с `action: drop` убирает ряд `http_request_duration_seconds_sum`:

```console
$ # 90th percentile of latency from histogram buckets
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=histogram_quantile(0.9, sum by (le) (rate(http_request_duration_seconds_bucket[10s])))'
... "value":[...,"0.5"]
$ # the dropped series is really gone
$ curl -s localhost:9090/api/v1/query --data-urlencode 'query=http_request_duration_seconds_sum'
... "result":[]
```

Ряд исчез из базы, хотя цель его отдаёт. Основные действия: `keep`, `drop`, `replace`, `labelmap`, `labeldrop`, `labelkeep`.

## Обнаружение сервисов

Статический список неудобен там, где экземпляры появляются и исчезают. Prometheus умеет находить цели через Kubernetes, Consul, DNS, облака и файлы (`file_sd`). Файл с целями перечитывается при изменении; это самый простой способ подключить собственную систему (скрипт или менеджер конфигураций генерирует JSON).

## Правила записи

Тяжёлый запрос, который нужен многим дашбордам, считают заранее:

```yaml
groups:
  - name: demo
    interval: 2s
    rules:
      - record: job:http_requests:rate10s     # the name follows level:metric:operations
        expr: sum by (job) (rate(http_requests_total[10s]))
```

- Результат — новый ряд `job:http_requests:rate10s`. Имя принято строить по схеме `уровень:метрика:операции`.
- `interval` — как часто вычислять группу.
- Правила проверяет `promtool check rules` (см. выше).

## Гистограммы

```text
# HELP http_request_duration_seconds Request latency.
# TYPE http_request_duration_seconds histogram
http_request_duration_seconds_bucket{le="0.1"} 6
http_request_duration_seconds_bucket{le="0.5"} 9
http_request_duration_seconds_bucket{le="1"} 10
http_request_duration_seconds_bucket{le="+Inf"} 10
http_request_duration_seconds_sum 2.5
http_request_duration_seconds_count 10
```

Гистограмма хранит накопленные счётчики по корзинам (`le` — «меньше или равно»), сумму и количество. Квантиль считается запросом `histogram_quantile` из скорости роста корзин; для данных примера 90-й процентиль — 0,5 с, потому что девятое из десяти значений попадает в корзину до 0,5 с. Точность зависит от границ корзин: выбирайте их вокруг целевой задержки.

## Pushgateway

```console
$ curl -s -X PUT --data-binary @metrics.txt http://pushgateway:9091/metrics/job/nightly_backup
$ curl -s http://pushgateway:9091/metrics | grep ^backup
backup_last_success_timestamp_seconds{instance="",job="nightly_backup"} 1.797326e+09
```

Pushgateway хранит последнее отправленное значение и отдаёт его Prometheus. Он подходит для заданий, которые завершаются раньше, чем их успеют опросить (резервные копии, миграции). Для долгих сервисов его не используют: данные не исчезают сами, а `up` показывает доступность шлюза, а не задания.

## Эксплуатация

```console
$ curl -s localhost:9090/api/v1/status/flags | jq -c '.data | {retention: ."storage.tsdb.retention.time", path: ."storage.tsdb.path", lifecycle: ."web.enable-lifecycle"}'
{"retention":"15d","path":"/prometheus","lifecycle":"true"}
$ curl -s -X POST localhost:9090/-/reload -w '%{http_code}\n'      # needs --web.enable-lifecycle
200
$ curl -s localhost:9090/-/healthy
Prometheus Server is Healthy.
$ curl -s localhost:9090/-/ready
Prometheus Server is Ready.
```

- Срок хранения по умолчанию 15 дней (`--storage.tsdb.retention.time`), данные лежат в `--storage.tsdb.path`.
- `POST /-/reload` перечитывает конфигурацию без перезапуска, если включён `--web.enable-lifecycle`.
- `/-/healthy` и `/-/ready` — для проб Kubernetes и балансировщиков.

## Лучшие практики

- Одно задание на тип целей; общие метки задавайте через `external_labels` и обнаружение.
- Отбрасывайте ненужные метрики через `metric_relabel_configs`, а не храните «на всякий случай».
- Для долгого хранения используйте удалённую запись.
- Храните конфигурацию в Git и проверяйте её `promtool` в CI.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы наблюдаемости](../01-fundamentals/advanced.ru.md)

## Источники

- [Prometheus: relabel_config](https://prometheus.io/docs/prometheus/latest/configuration/configuration/#relabel_config)
- [Prometheus: Recording rules](https://prometheus.io/docs/prometheus/latest/configuration/recording_rules/)
- [Prometheus: Histograms and summaries](https://prometheus.io/docs/practices/histograms/)
- [Pushgateway](https://github.com/prometheus/pushgateway)
- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
