---
title: "OpenSearch Dashboards: basics"
lang: en
track: opensearch
kind: library
doc: basics
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# OpenSearch Dashboards: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Running it and the main sections.

## Running and checking

The run commands are in the [overview](overview.en.md). For local learning only: security is disabled.

```python
import json
import urllib.request

BASE = "http://localhost:5601"


def call(method, path, body=None):
    request = urllib.request.Request(BASE + path, method=method,
                                     data=None if body is None else json.dumps(body).encode(),
                                     headers={"osd-xsrf": "true", "Content-Type": "application/json"})
    with urllib.request.urlopen(request) as response:
        return response.read().decode()


status = json.loads(call("GET", "/api/status"))
print(status["version"]["number"], status["status"]["overall"]["state"])
```

```text
3.10.0 green
```

The state is at `/api/status`; the interface at `http://localhost:5601`.

## Dev Tools

The console accepts the same requests used throughout the track:

```console
GET web-logs/_search
{"query": {"range": {"status": {"gte": 500}}}}
```

Ctrl+Enter (Cmd+Enter on macOS) runs the request under the cursor; there is completion and formatting. Underneath, the console forwards the request through the Dashboards server:

```python
print(call("POST", "/api/console/proxy?path=web-logs/_count&method=GET"))
```

```text
{"count":4,"_shards":{"total":1,"successful":1,"skipped":0,"failed":0}}
```

So rights in the console are those of the signed-in user.

> ⚠️ Check: keyboard shortcuts and console features were not checked in a browser.

## Index patterns and Discover

An index pattern (under Dashboards Management in the interface) says which indices to read and which field is the time. It can also be created through the API:

```python
created = json.loads(call("POST", "/api/saved_objects/index-pattern/web?overwrite=true",
                          {"attributes": {"title": "web-*", "timeFieldName": "@timestamp"}}))
print(created["type"], created["id"], created["attributes"]["title"])
```

```text
index-pattern web web-*
```

In Discover you pick the pattern and a time range, filter with DQL (`status >= 500 and path: "/api/orders"`) and choose columns. An empty Discover most often means too narrow a time range.

> ⚠️ Check: the Discover actions and the DQL syntax were not checked in the interface.

## Visualisations and dashboards

| What to see | Visualisation | Aggregation underneath |
|---|---|---|
| Errors over time | line or bars | `date_histogram` |
| Most frequent paths | table or horizontal bars | `terms` |
| A single number | Metric | `count`, `avg`, `cardinality` |
| Status shares | pie | `terms` |

A dashboard gathers visualisations and saved searches and applies a shared filter and time range to them.

> ⚠️ Check: the visualisation builder was not checked.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [04 · Aggregations](../../modules/04-aggregations/overview.en.md)
- [11 · Security](../../modules/11-security/overview.en.md)
- [Log analytics](../../recipes/log-analytics/overview.en.md)

## Sources

- [OpenSearch Dashboards quickstart](https://docs.opensearch.org/latest/dashboards/quickstart/)
- [Docker installation of Dashboards](https://docs.opensearch.org/latest/install-and-configure/install-dashboards/docker/)
- [Saved objects API](https://docs.opensearch.org/latest/dashboards/management/saved-objects-api/)
- [Discover and DQL](https://docs.opensearch.org/latest/dashboards/dql/)
