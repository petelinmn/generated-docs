---
title: "Практикум: Логи"
lang: ru
track: observability
kind: module
doc: practice
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-30
---

# Практикум: Логи

🌐 **Русский** · [English](practice.en.md)

Один узел Loki, отправка записей и запросы LogQL. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Docker. Порт 3100 должен быть свободен.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
export MSYS_NO_PATHCONV=1               # Git Bash на Windows: не переписывать пути внутри контейнеров
W=$(pwd -W 2>/dev/null || pwd)          # путь к папке в виде, понятном Docker
```

## Часть 1. Запуск Loki

`loki.yaml`:

```bash
cat > loki.yaml <<'EOF'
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
EOF
```

```bash
docker network create learn-obs > /dev/null
docker run -d --name learn-loki --network learn-obs --network-alias loki -p 127.0.0.1:3100:3100 -v "$W/loki.yaml:/etc/loki/learn.yaml:ro" grafana/loki:3.7.11 -config.file=/etc/loki/learn.yaml > /dev/null
until curl -sf localhost:3100/ready > /dev/null; do sleep 1; done; echo ready
```

```text
ready
```

## Часть 2. Отправка записей

`push.py`:

```bash
cat > push.py <<'EOF'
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
EOF
```

```bash
docker run --rm --network learn-obs -v "$W:/w" -w /w python:3.13-slim python push.py
```

```text
204
```

**Проверка:** Ответ `204`: записи приняты.

```bash
sleep 5
curl -s localhost:3100/loki/api/v1/labels; echo
curl -s localhost:3100/loki/api/v1/label/service/values; echo
```

```text
{"status":"success","data":["env","service","service_name"]}

{"status":"success","data":["api","web"]}
```

**Проверка:** Метку `service_name` Loki добавил сам.

## Часть 3. Запросы LogQL

`query.sh`:

```bash
cat > query.sh <<'EOF'
#!/usr/bin/env bash
# Prints the log lines matched by a LogQL query over the last hour.
curl -s -G localhost:3100/loki/api/v1/query_range \
  --data-urlencode "query=$1" --data-urlencode "since=1h" |
  grep -oE '[{]\\"level[^]]*}|parse error[^"]*' | sed 's/\\"/"/g'
EOF
```

```bash
bash query.sh '{service="api"} |= "failed"'
```

```text
{"level": "error", "msg": "payment failed", "order_id": 3, "reason": "timeout", "trace_id": "aaa3"}
{"level": "error", "msg": "payment failed", "order_id": 2, "reason": "card_declined", "trace_id": "aaa2"}
```

**Проверка:** Две строки об ошибке оплаты.

```bash
bash query.sh '{env="dev"} != "order"'
```

```text
{"level": "info", "msg": "page rendered", "path": "/", "duration_ms": 12}
{"level": "warn", "msg": "slow query", "duration_ms": 800}
```

**Проверка:** Строки без слова `order`: обе от `web`.

```bash
curl -s -G localhost:3100/loki/api/v1/query_range --data-urlencode 'query={service=~".*"}'; echo
```

```text
parse error : queries require at least one regexp or equality matcher that does not have an empty-compatible value. For instance, app=~".*" does not meet this requirement, but app=~".+" will
```

**Проверка:** Селектор, допускающий пустое значение, отклоняется.

## Убрать за собой

```bash
docker rm -f -v learn-loki
docker network rm learn-obs
cd .. && rm -r obs-practice
```

## Связанные материалы

- [Логи](overview.ru.md)
