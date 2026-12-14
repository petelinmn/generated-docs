---
title: "Аналитика логов: базовая теория"
lang: ru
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

# Аналитика логов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимум: поток данных, загрузка и три вопроса к данным.

## Шаблон и data stream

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

`dynamic: false` сохраняет неизвестные поля в `_source`, но не индексирует их. `flat_object` принимает произвольный вложенный объект одним полем.

## Запись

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

В data stream документы только создаются: операция `create`, поле `@timestamp` обязательно.

## Ошибки во времени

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

Инцидент виден сразу: все ошибки лежат в интервале 10:30.

## Поиск по сообщению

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

Всегда ограничивайте время в `filter`: кластер может пропустить шарды вне диапазона.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [13 · Приём данных](../../modules/13-ingest-pipelines/overview.ru.md)
- [04 · Агрегации](../../modules/04-aggregations/overview.ru.md)
- [OpenSearch Dashboards](../../tools/opensearch-dashboards/overview.ru.md)
- [Kubernetes: наблюдаемость](../../../kubernetes/modules/16-observability/overview.ru.md)

## Источники

- [Data streams](https://docs.opensearch.org/latest/im-plugin/data-streams/)
- [ISM policies](https://docs.opensearch.org/latest/im-plugin/ism/policies/)
- [Date histogram aggregation](https://docs.opensearch.org/latest/aggregations/bucket/date-histogram/)
- [Flat object field type](https://docs.opensearch.org/latest/mappings/supported-field-types/flat-object/)
