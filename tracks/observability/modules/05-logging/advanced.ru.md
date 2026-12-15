---
title: "Логи: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Логи: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Разборщики

После селектора и фильтров строку можно разобрать и фильтровать по полям:

```logql
{service="api"} | json | level="error"
  # the fields became labels: level, msg, order_id, reason, trace_id
{service="api"} | json | duration_ms > 50
  # numeric comparison: order 3 (60) and order 2 (95)
{service="api"} | json | level="error" | line_format "{{.order_id}} {{.reason}}"
  2 card_declined
  3 timeout
{service="api"} | json | trace_id="aaa2"
  # both lines of one request: "order created" and "payment failed"
```

- `| json` извлекает поля JSON в метки запроса (`level`, `order_id`, `trace_id`, …); значения — строки, но числовое сравнение (`duration_ms > 50`) работает.
- `| line_format "{{.order_id}} {{.reason}}"` меняет вывод строки.
- Другие разборщики: `logfmt`, `pattern`, `regexp`. Для JSON и logfmt они проще всего.
- Фильтр по `trace_id` находит все записи одного запроса: «созданный заказ» и «платёж отклонён» с `aaa2`.

## Метрики из логов

```logql
sum by (service) (count_over_time({env="dev"}[10m]))
  {service="api"} 5     {service="web"} 2
sum by (level) (count_over_time({service="api"} | json [10m]))
  {level="error"} 2     {level="info"} 3
rate({service="api"} |= "failed" [5m])
  0.00667                # 2 lines per 300 seconds
avg_over_time({service="api"} | json | unwrap duration_ms [10m])
  # one value per stream after parsing: 40, 95, 60 (the fields are labels, so each line is its own series)
```

- `count_over_time(... [10m])` — число записей за окно; `rate(...)` — в секунду.
- `sum by (...)` агрегирует как в PromQL (см. [03 · PromQL](../03-promql/basics.ru.md)).
- `unwrap` берёт число из поля (`duration_ms`) для `avg_over_time`, `quantile_over_time`.
- Такие запросы читают все записи окна, поэтому они **дорогие**: для постоянных графиков и алертов заводите метрики (или правила записи в Loki).

## Метки и кардинальность

Каждая уникальная комбинация меток — отдельный поток. Тысячи потоков с короткими записями делают индекс и хранение неэффективными.

| Хорошая метка | Плохая метка |
|---|---|
| `service`, `env`, `cluster`, `namespace` | `order_id`, `user_id`, `trace_id` |
| ограниченное известное множество | уникальное значение на запись |

Метка — для «где»; поля внутри строки — для «что».

## Доставка логов

Приложение пишет JSON в stdout. Контейнерная платформа складывает вывод в файлы; **сборщик** читает их, добавляет метки (`service`, `namespace`, `pod`) и отправляет в Loki.

> ⚠️ Проверить: Promtail объявлен устаревшим в пользу Grafana Alloy; настройка Alloy в этой лаборатории не запускалась, сверьтесь с документацией Grafana Alloy.

## Лучшие практики

- JSON в stdout, один объект на строку, `trace_id` в каждой записи.
- Уровни (`debug`, `info`, `warn`, `error`) используйте единообразно; `debug` в продакшене выключайте.
- Не логируйте секреты и персональные данные; маскируйте на стороне приложения.
- Ограничивайте число меток (обычно 5–10) и держите их значения ограниченными.
- Для известных вопросов (ошибок в минуту) заведите метрику.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Grafana](../04-grafana/advanced.ru.md)

## Источники

- [LogQL: Log queries](https://grafana.com/docs/loki/latest/query/log_queries/)
- [LogQL: Metric queries](https://grafana.com/docs/loki/latest/query/metric_queries/)
- [Loki: Best practices](https://grafana.com/docs/loki/latest/get-started/labels/bp-labels/)
- [Grafana Alloy](https://grafana.com/docs/alloy/latest/)
