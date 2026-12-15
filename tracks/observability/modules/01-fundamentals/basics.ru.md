---
title: "Основы наблюдаемости: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Основы наблюдаемости: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены: Prometheus 3.17.0 и `promtool` в контейнерах Docker, Python 3.13 для логов. Тестовый «сервис» — маленький HTTP-сервер на стандартной библиотеке Python, отдающий `/metrics`.

## Три сигнала

| Сигнал | Что это | Пример | Цена |
|---|---|---|---|
| Метрика | число с метками, меняющееся во времени | запросов в секунду | низкая и постоянная |
| Лог | запись о событии с контекстом | «платёж отклонён, заказ 42» | растёт с трафиком |
| Трасса | дерево операций одного запроса | HTTP → сервис заказов → БД | зависит от сэмплирования |

```mermaid
flowchart LR
    A[Приложение] -->|/metrics| M[Prometheus]
    A -->|JSON в stdout| L[Сборщик логов]
    A -->|OTLP| T[Хранилище трасс]
    M --> G[Grafana]
    L --> G
    T --> G
```

## Формат метрик

```text
# HELP http_requests_total Total HTTP requests.
# TYPE http_requests_total counter
http_requests_total{method="GET",code="200"} 9
http_requests_total{method="GET",code="500"} 1
# HELP app_queue_length Items waiting in the queue.
# TYPE app_queue_length gauge
app_queue_length 4
```

- `# HELP` — описание, `# TYPE` — тип (`counter`, `gauge`, `histogram`, `summary`).
- Счётчик (`counter`) только растёт, поэтому в имени `_total`; значение интересно через скорость (`rate`).
- Датчик (`gauge`) может расти и падать (длина очереди, память).
- Метки (`method="GET"`) разделяют метрику на ряды; каждая комбинация меток — отдельный временной ряд.

Проверить формат можно утилитой `promtool`:

```console
$ promtool check metrics < metrics.txt
$ echo $?
0
$ printf '# TYPE http_requests counter\nhttp_requests 1\n' | promtool check metrics
http_requests counter metrics should have "_total" suffix
http_requests no help text
$ echo $?
3
$ printf 'bad_metric 1\nBad-Name 2\n' | promtool check metrics
error while linting: text format parsing error in line 2: expected float as value, got "-Name"
```

`promtool check metrics` ругается на счётчик без суффикса `_total` и на метрику без `# HELP`, а на невалидный текст сообщает ошибку разбора.

## Prometheus опрашивает сервис

```yaml
# prometheus.yml
global:
  scrape_interval: 2s
scrape_configs:
  - job_name: demo
    static_configs:
      - targets: ["learn-exp:8000"]
```

После запуска `up` показывает, достижима ли цель:

```console
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=up'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"__name__":"up","instance":"learn-exp:8000","job":"demo"},"value":[1797326089.410,"1"]}]}}
$ # error ratio (RED: Errors) = 5xx rate / all requests rate
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=sum(rate(http_requests_total{code=~"5.."}[10s])) / sum(rate(http_requests_total[10s]))'
...  "value":[...,"0.1"]
```

`up` равен 1, если последний сбор удался. Доля ошибок — отношение скорости запросов с кодом 5xx к скорости всех запросов; в тестовом сервисе каждый десятый запрос с ошибкой, поэтому `0.1` (подробно о `rate` — в следующих модулях).

## Структурированные логи

Строка «платёж отклонён» трудно искать. Запись в JSON с полями — легко:

```json
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

Код, который это печатает (Python, стандартная библиотека):

```python
import json, logging, sys

class J(logging.Formatter):
    def format(self, r):
        return json.dumps({"level": r.levelname, "msg": r.getMessage(),
                           **getattr(r, "ctx", {})}, sort_keys=True)

h = logging.StreamHandler(sys.stdout)
h.setFormatter(J())
log = logging.getLogger("app")
log.addHandler(h)
log.setLevel(logging.INFO)
log.info("order created", extra={"ctx": {"order_id": 42, "user": "ann", "duration_ms": 87,
                                         "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
log.error("payment failed", extra={"ctx": {"order_id": 42, "reason": "card_declined",
                                           "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
```

Поле `trace_id` связывает лог с трассой: найдя ошибку в логе, можно открыть весь путь запроса.

## Ошибки новичка

- ❌ Писать в логи всё как текст с подстановками → ✅ пишите поля в JSON.
- ❌ Брать метки с неограниченными значениями (`user_id`, `url` с id) → ✅ метки только с небольшим конечным набором значений.
- ❌ Строить алерты по логам, когда есть метрика → ✅ алерты по метрикам, логи для разбора.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Трек Observability](../../overview.ru.md)

## Источники

- [Prometheus: Data model](https://prometheus.io/docs/concepts/data_model/)
- [Prometheus: Exposition formats](https://prometheus.io/docs/instrumenting/exposition_formats/)
- [Prometheus: promtool](https://prometheus.io/docs/prometheus/latest/command-line/promtool/)
- [OpenTelemetry: Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
