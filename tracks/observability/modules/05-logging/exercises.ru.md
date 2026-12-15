---
title: "Упражнения: Логи"
lang: ru
track: observability
kind: module
doc: exercises
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Упражнения: Логи

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Отправить логи

**Задача:** отправьте несколько JSON-записей в Loki и убедитесь, что метки появились.

**Ожидаемый результат:** `204` и метки `service`, `env` в `/labels`.

<details><summary>Подсказка</summary>

`POST /loki/api/v1/push`.

</details>

<details><summary>Решение</summary>

```python
import json, time, urllib.request

now = int(time.time() * 1e9)

def line(i, level, msg, **kw):
    # a log entry is [nanosecond timestamp, text]
    return [str(now - (100 - i) * 10**9), json.dumps({"level": level, "msg": msg, **kw})]

streams = [
  {"stream": {"service": "api", "env": "dev"}, "values": [      # labels identify the stream
     line(1, "info", "order created", order_id=1, duration_ms=40, trace_id="aaa1"),
     line(2, "info", "order created", order_id=2, duration_ms=95, trace_id="aaa2"),
     line(3, "error", "payment failed", order_id=2, reason="card_declined", trace_id="aaa2"),
     line(4, "info", "order created", order_id=3, duration_ms=60, trace_id="aaa3"),
     line(5, "error", "payment failed", order_id=3, reason="timeout", trace_id="aaa3"),
  ]},
  {"stream": {"service": "web", "env": "dev"}, "values": [
     line(6, "info", "page rendered", path="/", duration_ms=12),
     line(7, "warn", "slow query", duration_ms=800),
  ]},
]
req = urllib.request.Request("http://loki:3100/loki/api/v1/push",
    data=json.dumps({"streams": streams}).encode(),
    headers={"Content-Type": "application/json"}, method="POST")
print(urllib.request.urlopen(req).status)        # 204
```

```console
$ curl -s localhost:3100/ready
ready
$ curl -s localhost:3100/loki/api/v1/labels
{"status":"success","data":["env","service","service_name"]}
$ curl -s localhost:3100/loki/api/v1/label/service/values
{"status":"success","data":["api","web"]}
$ curl -s -G localhost:3100/loki/api/v1/series --data-urlencode 'match[]={env="dev"}'
{'env': 'dev', 'service': 'web', 'service_name': 'web'}
{'service': 'api', 'service_name': 'api', 'env': 'dev'}
```

</details>

## 2. 🟡 Найти ошибки

**Задача:** найдите записи с ошибкой платежа тремя способами: подстрока, регулярное выражение, поле JSON.

**Ожидаемый результат:** две записи (заказы 2 и 3).

<details><summary>Подсказка</summary>

`|=`, `|~`, `| json | level="error"`.

</details>

<details><summary>Решение</summary>

```logql
{service="api"}                       # a stream selector: all 5 lines of the api service
{service="api"} |= "failed"           # lines that contain the text
  {"level": "error", "msg": "payment failed", "order_id": 2, "reason": "card_declined", "trace_id": "aaa2"}
  {"level": "error", "msg": "payment failed", "order_id": 3, "reason": "timeout", "trace_id": "aaa3"}
{service="api"} |~ "card|timeout"     # a regular expression: the same two lines
{env="dev"} != "order"                # lines without the text: the two web lines
```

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

</details>

## 3. 🟡 Реконструировать запрос

**Задача:** найдите все записи заказа с `trace_id="aaa2"` и выведите только `order_id` и причину.

**Ожидаемый результат:** две записи одного запроса; для ошибки — `2 card_declined`.

<details><summary>Подсказка</summary>

`| json | trace_id="..."` и `line_format`.

</details>

<details><summary>Решение</summary>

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

</details>

## 4. 🔴 Метрики из логов

**Задача:** посчитайте записи по сервисам и по уровням, а также скорость ошибок платежей.

**Ожидаемый результат:** api 5, web 2; error 2, info 3; скорость 2 записи на 300 с.

<details><summary>Подсказка</summary>

`count_over_time`, `sum by`, `rate`.

</details>

<details><summary>Решение</summary>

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

</details>

## 5. 🔴 Разобрать ошибки запросов

**Задача:** объясните три ошибки разбора и пустой результат.

**Ожидаемый результат:** причины: пустое условие селектора, фильтр без селектора, значение без кавычек, неизвестный поток.

<details><summary>Подсказка</summary>

Читайте сообщения об ошибках.

</details>

<details><summary>Решение</summary>

```console
$ {service=~".*"}
parse error : queries require at least one regexp or equality matcher that does not have an empty-compatible value. For instance, app=~".*" does not meet this requirement, but app=~".+" will
$ |= "failed"
parse error at line 0, col 1: syntax error: unexpected |=
$ {service="api"} | json | level=error
parse error at line 1, col 32: syntax error: unexpected IDENTIFIER
$ {service="nonexistent"}          # an unknown stream is not an error
{"status":"success","data":{"resultType":"streams","result":[], ...
```

</details>
