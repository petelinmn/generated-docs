---
title: "Log analytics: basics"
lang: en
track: opensearch
kind: recipe
doc: basics
slug: log-analytics
part: 2
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Log analytics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimum: a stream, loading, and three questions to the data.

## The template and data stream

```python
client.indices.put_index_template(name="app-logs", body={
    "index_patterns": ["logs-app*"], "data_stream": {}, "priority": 200,
    "template": {
        "settings": {"number_of_shards": 1, "number_of_replicas": 0},
        "mappings": {"dynamic": False, "properties": {
            "@timestamp": {"type": "date"},
            "service": {"type": "keyword"},
            "level": {"type": "keyword"},
            "status": {"type": "short"},
            "ms": {"type": "integer"},
            "path": {"type": "keyword"},
            "message": {"type": "text"},
            "context": {"type": "flat_object"}}}}})
print(client.indices.create_data_stream(name="logs-app")["acknowledged"])
```

```text
True
```

`dynamic: false` keeps unknown fields in `_source` without indexing them. `flat_object` takes an arbitrary nested object as a single field.

## Writing

```python
from datetime import datetime, timedelta, timezone

start = datetime(2026, 12, 7, 10, 0, tzinfo=timezone.utc)
actions = []
for i in range(360):                                  # one event every 10 seconds for an hour
    failing = 180 <= i < 240 and i % 3 == 0           # an incident between 10:30 and 10:40
    actions.append({"_op_type": "create", "_index": "logs-app",
                    "@timestamp": (start + timedelta(seconds=10 * i)).isoformat(),
                    "service": "orders" if i % 2 == 0 else "catalog",
                    "status": 500 if failing else 200,
                    "level": "error" if failing else "info",
                    "ms": 900 + i % 50 if failing else 20 + i % 30,
                    "path": "/api/orders" if i % 2 == 0 else "/api/items",
                    "message": "database timeout" if failing else "request completed"})
print(helpers.bulk(client, actions, refresh=True)[0])
```

```text
360
```

Documents in a data stream are only created: the `create` operation, and `@timestamp` is mandatory.

## Errors over time

```python
r = client.search(index="logs-app", body={"size": 0, "aggs": {"per_10m": {
    "date_histogram": {"field": "@timestamp", "fixed_interval": "10m"},
    "aggs": {"errors": {"filter": {"term": {"level": "error"}}}}}}})
for b in r["aggregations"]["per_10m"]["buckets"]:
    print(b["key_as_string"][11:16], b["doc_count"], "errors:", b["errors"]["doc_count"])
```

```text
10:00 60 errors: 0
10:10 60 errors: 0
10:20 60 errors: 0
10:30 60 errors: 20
10:40 60 errors: 0
10:50 60 errors: 0
```

The incident is obvious: all errors fall into the 10:30 bucket.

## Searching messages

```python
r = client.search(index="logs-app", body={"size": 2, "sort": [{"@timestamp": "desc"}], "query": {"bool": {
    "must": {"match": {"message": "timeout"}},
    "filter": [{"range": {"@timestamp": {"gte": "2026-12-07T10:30:00Z", "lt": "2026-12-07T10:40:00Z"}}}]}}})
print(r["hits"]["total"]["value"])
for h in r["hits"]["hits"]:
    print(h["_source"]["@timestamp"][11:19], h["_source"]["service"], h["_source"]["ms"])
```

```text
20
10:39:30 catalog 937
10:39:00 orders 934
```

Always bound the time in `filter`: the cluster can skip shards outside the range.

## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Index lifecycle](../../modules/08-index-lifecycle/overview.en.md)
- [13 · Ingest pipelines](../../modules/13-ingest-pipelines/overview.en.md)
- [04 · Aggregations](../../modules/04-aggregations/overview.en.md)
- [OpenSearch Dashboards](../../tools/opensearch-dashboards/overview.en.md)
- [Kubernetes: observability](../../../kubernetes/modules/16-observability/overview.en.md)

## Sources

- [Data streams](https://docs.opensearch.org/latest/im-plugin/data-streams/)
- [ISM policies](https://docs.opensearch.org/latest/im-plugin/ism/policies/)
- [Date histogram aggregation](https://docs.opensearch.org/latest/aggregations/bucket/date-histogram/)
- [Flat object field type](https://docs.opensearch.org/latest/mappings/supported-field-types/flat-object/)
