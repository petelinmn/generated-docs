---
title: "Prometheus"
lang: ru
track: observability
kind: module
doc: overview
slug: 02-prometheus
part: 1
levels: [1, 2, 3, 4]
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-30
---

# Prometheus

🌐 **Русский** · [English](overview.en.md)

> Модуль: как устроен Prometheus: сбор метрик, хранение, конфигурация, экспортеры и правила.

## Коротко

Prometheus — система мониторинга с базой временных рядов (TSDB). Он по расписанию **опрашивает** цели по HTTP (`/metrics`), сохраняет значения, вычисляет правила и отвечает на запросы на языке PromQL. Цели находятся через конфигурацию или механизмы обнаружения сервисов (service discovery). Метрики приложений отдают сами приложения или экспортеры (`node_exporter` для машины).

## Ключевые идеи

- Конфигурация — один YAML: `global`, `scrape_configs`, `rule_files`, `alerting`.
- Ряд определяется именем метрики и метками; к ним добавляются `job` и `instance`.
- Цели задаёт `static_configs`, файл (`file_sd_configs`) или обнаружение сервисов (Kubernetes, Consul и др.).
- `relabel_configs` меняют цели до сбора, `metric_relabel_configs` — метрики после сбора (можно отбросить лишнее).
- Записывающие правила (recording rules) заранее считают тяжёлые запросы и сохраняют результат как новый ряд.
- Для коротких заданий есть Pushgateway; для машин — `node_exporter`.
- Данные хранятся локально, срок хранения по умолчанию — 15 дней.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Метрики сервисов и инфраструктуры | Prometheus |
| Долговременное хранилище и многие кластеры | Prometheus + удалённая запись (Mimir, Thanos, VictoriaMetrics) |
| Подробные события и поиск по тексту | логи (Loki, OpenSearch) |
| Бизнес-отчёты и точный учёт | база данных, а не Prometheus |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | конфигурация, цели, проверка, экспортеры |
| [2. Продвинутая теория](advanced.ru.md) | relabeling, обнаружение сервисов, правила записи, Pushgateway, гистограммы |
| [3. Экспертная теория](expert.ru.md) | справочник, хранилище, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn observability 02-prometheus level 5` |
| 6. Тесты | пока не созданы — `/learn observability 02-prometheus level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [01 · Основы наблюдаемости](../01-fundamentals/overview.ru.md)
- Трек: [Observability](../../overview.ru.md)
- Окружение: [Docker](../../../docker/overview.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md)
- Дальше: [03 · PromQL](../03-promql/overview.ru.md)
