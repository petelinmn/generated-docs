---
title: "Logging: basics"
lang: en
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

# Logging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Loki 3.7.11 (the official image, a single node with local files) through the HTTP API. Records were sent with Python 3.13 and the standard library.

## Structured logs

The line "payment declined" is hard to search; a record with fields is easy (more in [01 · Observability fundamentals](../01-fundamentals/basics.en.md)). A record needs: a level, a message, identifiers (`order_id`) and a `trace_id`.

## Running Loki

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

- `auth_enabled: false` is one tenant without authentication (for learning only).
- `schema_config` describes the storage format (`tsdb`, schema `v13`); `filesystem` means local files.
- The `grafana/loki` container starts with `-config.file=...`; readiness is `GET /ready`.

## Sending records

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

- A record is a pair "timestamp in nanoseconds, string".
- A stream is defined by a set of labels (`service`, `env`); records of one stream are stored together.
- A `204` response means the push was accepted. In a real system a collector (Grafana Alloy and others) does the sending, not the application.

Checking the labels:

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

Loki itself added the label `service_name` (from `service`); in queries it behaves like an ordinary one.

## First queries

```logql
{service="api"}                       # a stream selector: all 5 lines of the api service
{service="api"} |= "failed"           # lines that contain the text
  {"level": "error", "msg": "payment failed", "order_id": 2, "reason": "card_declined", "trace_id": "aaa2"}
  {"level": "error", "msg": "payment failed", "order_id": 3, "reason": "timeout", "trace_id": "aaa3"}
{service="api"} |~ "card|timeout"     # a regular expression: the same two lines
{env="dev"} != "order"                # lines without the text: the two web lines
```

- `{service="api"}` is a stream selector; it is mandatory and must contain at least one equality condition or `=~".+"`.
- `|= "failed"` means the line contains the text; `!=` does not contain; `|~` a regular expression.
- Filters are applied to the lines of the selected streams in order.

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

## Beginner mistakes

- ❌ The selector `{service=~".*"}` → ✅ at least one condition that excludes the empty value is needed.
- ❌ Many labels with unique values (`order_id` as a label) → ✅ keep identifiers in the line.
- ❌ Searching for alerts by log text → ✅ use metrics.

## Related materials

- [Advanced](advanced.en.md)
- [01 · Observability fundamentals](../01-fundamentals/basics.en.md)

## Sources

- [Loki: Get started](https://grafana.com/docs/loki/latest/get-started/)
- [Loki: HTTP API](https://grafana.com/docs/loki/latest/reference/loki-http-api/)
- [LogQL](https://grafana.com/docs/loki/latest/query/)
- [Loki: Labels](https://grafana.com/docs/loki/latest/get-started/labels/)
