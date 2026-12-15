---
title: "Упражнения: Основы наблюдаемости"
lang: ru
track: observability
kind: module
doc: exercises
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Упражнения: Основы наблюдаемости

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Прочитать метрики

**Задача:** запустите любой HTTP-сервис с `/metrics` (или используйте текст из примера) и определите, какие метрики — счётчики, а какие — датчики.

**Ожидаемый результат:** `http_requests_total` — счётчик, `app_queue_length` — датчик.

<details><summary>Подсказка</summary>

Смотрите строки `# TYPE`.

</details>

<details><summary>Решение</summary>

```text
# HELP http_requests_total Total HTTP requests.
# TYPE http_requests_total counter
http_requests_total{method="GET",code="200"} 9
http_requests_total{method="GET",code="500"} 1
# HELP app_queue_length Items waiting in the queue.
# TYPE app_queue_length gauge
app_queue_length 4
```

</details>

## 2. 🟡 Проверить формат

**Задача:** проверьте файл метрик с помощью `promtool` и найдите проблемы в метрике-счётчике без суффикса.

**Ожидаемый результат:** предупреждение про `_total` и отсутствие `# HELP`.

<details><summary>Подсказка</summary>

`promtool check metrics`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🟡 Структурированный лог

**Задача:** напишите на Python функцию, которая печатает лог в JSON с `trace_id`.

**Ожидаемый результат:** две строки JSON с полями `level`, `msg`, `order_id`, `trace_id`.

<details><summary>Подсказка</summary>

Переопределите `logging.Formatter.format`.

</details>

<details><summary>Решение</summary>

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

Вывод:

```json
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

</details>

## 4. 🔴 Подключить сбор

**Задача:** опишите сбор метрик с вашей цели в `prometheus.yml` и убедитесь, что `up` равен 1.

**Ожидаемый результат:** ответ API с `"1"`.

<details><summary>Подсказка</summary>

`scrape_configs` и `static_configs.targets`.

</details>

<details><summary>Решение</summary>

```yaml
# prometheus.yml
global:
  scrape_interval: 2s
scrape_configs:
  - job_name: demo
    static_configs:
      - targets: ["learn-exp:8000"]
```

```console
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=up'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"__name__":"up","instance":"learn-exp:8000","job":"demo"},"value":[1797326089.410,"1"]}]}}
$ # error ratio (RED: Errors) = 5xx rate / all requests rate
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=sum(rate(http_requests_total{code=~"5.."}[10s])) / sum(rate(http_requests_total[10s]))'
...  "value":[...,"0.1"]
```

</details>

## 5. 🔴 Оценить кардинальность

**Задача:** метрика имеет метки `method` (4 значения), `code` (6 значений) и `path` (200 значений). Сколько рядов в худшем случае, и что изменится при добавлении `user_id` с 100 000 значений?

**Ожидаемый результат:** 4 × 6 × 200 = 4800; с `user_id` — 480 000 000.

<details><summary>Подсказка</summary>

Перемножьте число значений каждой метки.

</details>

<details><summary>Решение</summary>

Худший случай — произведение: 4 × 6 × 200 = 4800 рядов. С `user_id`: 4800 × 100 000 = 480 000 000. Поэтому такие метки недопустимы: идентификаторы пользователей оставляют в логах и трассах.

</details>
