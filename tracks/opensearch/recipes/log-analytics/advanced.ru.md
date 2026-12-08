---
title: "Аналитика логов: продвинутая теория"
lang: ru
track: opensearch
kind: recipe
doc: advanced
slug: log-analytics
part: 2
tags: [opensearch, log-analytics, data-stream, index-state-management, observability]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Аналитика логов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Перцентили

```python
r = client.search(index="logs-app", body={"size": 0, "aggs": {"services": {
    "terms": {"field": "service"},
    "aggs": {"latency": {"percentiles": {"field": "ms", "percents": [50, 99]}},
             "avg": {"avg": {"field": "ms"}}}}}})
for b in r["aggregations"]["services"]["buckets"]:
    p = b["latency"]["values"]
    print(f"{b['key']:8} avg={b['avg']['value']:.0f} p50={p['50.0']:.0f} p99={p['99.0']:.0f}")
```

```text
catalog  avg=84 p50=36 p99=939
orders   avg=84 p50=35 p99=942
```

Среднее смешивает быстрые и зависшие запросы в число, которого не наблюдал никто. p50 показывает типичный запрос, p99 — хвост. Перцентили вычисляются приближённо.

## Разбор на входе

```python
client.ingest.put_pipeline(id="app-logs", body={"processors": [
    {"dissect": {"field": "line", "pattern": "%{@timestamp} %{service} %{status} %{ms} %{path}"}},
    {"convert": {"field": "status", "type": "integer"}},
    {"convert": {"field": "ms", "type": "integer"}},
    {"set": {"field": "level", "value": "error", "if": "ctx.status >= 500"}},
    {"set": {"field": "level", "value": "info", "override": False}},
    {"remove": {"field": "line"}}],
    "on_failure": [{"set": {"field": "level", "value": "unparsed"}},
                   {"set": {"field": "message", "value": "{{ _ingest.on_failure_message }}"}},
                   {"set": {"field": "@timestamp", "value": "{{ _ingest.timestamp }}"}}]})
client.indices.put_settings(index="logs-app", body={"index.default_pipeline": "app-logs"})
for line in ("2026-12-07T11:00:00Z billing 503 40 /api/pay", "broken"):
    r = client.index(index="logs-app", body={"line": line}, params={"refresh": "true"})
    doc = client.search(index="logs-app", body={"query": {"ids": {"values": [r["_id"]]}}})["hits"]["hits"][0]["_source"]
    print(doc["level"], doc.get("service"), doc.get("status"))
```

```text
error billing 503
unparsed None None
```

Нераспознанная строка не теряется, а получает `level: unparsed` и причину — по этому значению стоит настроить алерт.

## Rollover

```python
r = client.indices.rollover(alias="logs-app")
print(r["rolled_over"], r["old_index"], "->", r["new_index"])
r = client.indices.rollover(alias="logs-app", body={"conditions": {"max_docs": 1000}})
print(r["rolled_over"])
print([i["index_name"] for i in client.indices.get_data_stream(name="logs-app")["data_streams"][0]["indices"]])
```

```text
True .ds-logs-app-000001 -> .ds-logs-app-000002
False
['.ds-logs-app-000001', '.ds-logs-app-000002']
```

Запись идёт в последний backing index, поиск — по всем. Второй вызов не сменил индекс: условие не выполнено.

## Настройки после rollover

```python
from opensearchpy.exceptions import RequestError

line = {"line": "2026-12-07T11:05:00Z billing 200 8 /api/pay"}
try:
    client.index(index="logs-app", body=line)
except RequestError as e:
    print(e.info["error"]["caused_by"]["reason"])

template = client.indices.get_index_template(name="app-logs")["index_templates"][0]["index_template"]
template["template"]["settings"]["index"]["default_pipeline"] = "app-logs"
client.indices.put_index_template(name="app-logs", body=template)           # for future backing indices
client.indices.put_settings(index="logs-app", body={"index.default_pipeline": "app-logs"})  # for existing ones
client.indices.rollover(alias="logs-app")
print(client.index(index="logs-app", body=line, params={"refresh": "true"})["result"])
```

```text
documents must contain a single-valued timestamp field '@timestamp' of date type
created
```

Конвейер был задан настройкой существующих индексов, а новый backing index создаётся из шаблона — и разбор молча исчез. Всё постоянное (конвейер по умолчанию, `refresh_interval`, отображение) задавайте в шаблоне индекса.

## Политика хранения

```python
client.transport.perform_request("PUT", "/_plugins/_ism/policies/app-logs", body={"policy": {
    "description": "rollover daily, delete after 14 days",
    "default_state": "hot",
    "states": [
        {"name": "hot", "actions": [{"rollover": {"min_index_age": "1d", "min_primary_shard_size": "30gb"}}],
         "transitions": [{"state_name": "warm", "conditions": {"min_index_age": "2d"}}]},
        {"name": "warm", "actions": [{"read_only": {}}, {"force_merge": {"max_num_segments": 1}}],
         "transitions": [{"state_name": "delete", "conditions": {"min_index_age": "14d"}}]},
        {"name": "delete", "actions": [{"delete": {}}], "transitions": []}],
    "ism_template": [{"index_patterns": ["logs-app*"], "priority": 100}]}})
r = client.transport.perform_request("GET", "/_plugins/_ism/policies/app-logs")
print([s["name"] for s in r["policy"]["states"]])
```

```text
['hot', 'warm', 'delete']
```

Для rollover возраст считается от создания индекса, а переходы в `warm` и `delete` — тоже по возрасту индекса; точный отсчёт после rollover задаёт `min_rollover_age`. ISM проверяет условия периодически, а не мгновенно.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
