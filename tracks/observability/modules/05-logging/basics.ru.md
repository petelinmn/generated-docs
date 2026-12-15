---
title: "Логи: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Логи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Loki 3.7.11 (официальный образ, один узел с локальными файлами) через HTTP API. Для отправки записей использован Python 3.13 и стандартная библиотека.

## Структурированные логи

Строку «платёж отклонён» тяжело искать; запись с полями — легко (подробнее — в [01 · Основы наблюдаемости](../01-fundamentals/basics.ru.md)). В записи нужны: уровень, сообщение, идентификаторы (`order_id`) и `trace_id`.

## Запуск Loki

```yaml
# loki.yaml: a single-node Loki with local files (for learning)
auth_enabled: false
server:
  http_listen_port: 3100
common:
  instance_addr: 127.0.0.1
  path_prefix: /loki
  storage:
    filesystem:
      chunks_directory: /loki/chunks
      rules_directory: /loki/rules
  replication_factor: 1
  ring:
    kvstore:
      store: inmemory
schema_config:
  configs:
    - from: 2024-04-01
      store: tsdb
      object_store: filesystem
      schema: v13
      index:
        prefix: index_
        period: 24h
limits_config:
  allow_structured_metadata: true
```

- `auth_enabled: false` — один арендатор без аутентификации (только для обучения).
- `schema_config` описывает формат хранения (`tsdb`, схема `v13`); `filesystem` — локальные файлы.
- Контейнер `grafana/loki` запускается с `-config.file=...`; готовность — `GET /ready`.

## Отправка записей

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

- Запись — пара «метка времени в наносекундах, строка».
- Поток определяется набором меток (`service`, `env`); записи одного потока лежат вместе.
- Ответ `204` означает успешный приём. В реальной системе отправку делает сборщик (Grafana Alloy и др.), а не приложение.

Проверка меток:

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

Loki сам добавил метку `service_name` (из `service`); в запросах она ведёт себя как обычная.

## Первые запросы

```logql
{service="api"}                       # a stream selector: all 5 lines of the api service
{service="api"} |= "failed"           # lines that contain the text
  {"level": "error", "msg": "payment failed", "order_id": 2, "reason": "card_declined", "trace_id": "aaa2"}
  {"level": "error", "msg": "payment failed", "order_id": 3, "reason": "timeout", "trace_id": "aaa3"}
{service="api"} |~ "card|timeout"     # a regular expression: the same two lines
{env="dev"} != "order"                # lines without the text: the two web lines
```

- `{service="api"}` — селектор потока; он обязателен и должен содержать хотя бы одно условие равенства или `=~".+"`.
- `|= "failed"` — строка содержит текст; `!=` — не содержит; `|~` — регулярное выражение.
- Фильтры применяются к строкам выбранных потоков по порядку.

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

## Ошибки новичка

- ❌ Селектор `{service=~".*"}` → ✅ нужно хотя бы одно условие, исключающее пустое значение.
- ❌ Много меток с уникальными значениями (`order_id` как метка) → ✅ идентификаторы оставляйте в строке.
- ❌ Искать алерты по тексту логов → ✅ используйте метрики.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы наблюдаемости](../01-fundamentals/basics.ru.md)

## Источники

- [Loki: Get started](https://grafana.com/docs/loki/latest/get-started/)
- [Loki: HTTP API](https://grafana.com/docs/loki/latest/reference/loki-http-api/)
- [LogQL](https://grafana.com/docs/loki/latest/query/)
- [Loki: Labels](https://grafana.com/docs/loki/latest/get-started/labels/)
