---
title: "Производительность: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Три привычки, которые дают основной выигрыш.

## Фильтры вместо оценки

```console
GET /events/_search
{
  "size": 1,
  "query": {
    "bool": {
      "filter": [
        {
          "term": {
            "status": "error"
          }
        }
      ]
    }
  },
  "_source": [
    "user",
    "ms"
  ]
}
```

```json
{
  "hits": {
    "total": {
      "value": 2000,
      "relation": "eq"
    },
    "max_score": 0.0,
    "hits": [
      {
        "_index": "events",
        "_id": "0",
        "_score": 0.0,
        "_source": {
          "ms": 0,
          "user": "u0"
        }
      }
    ]
  }
}
```

В контексте `filter` оценка не считается (`0.0`), а результат фильтра может кэшироваться.

## Объём ответа

```python
full = client.search(index="events", body={"size": 100})
slim = client.search(index="events", body={"size": 100, "_source": False, "docvalue_fields": ["user"]})
print(len(json.dumps(full["hits"])), len(json.dumps(slim["hits"])))
print(slim["hits"]["hits"][0]["fields"])
```

```text
16474 7954
{'user': ['u0']}
```

`_source: false` с `docvalue_fields` возвращает только нужное: здесь ответ примерно вдвое меньше, а на больших документах разница больше.

## Сколько всего найдено

```python
for track in (None, True, False):
    body = {"size": 0} if track is None else {"size": 0, "track_total_hits": track}
    print(track, client.search(index="events", body=body)["hits"].get("total"))
```

```text
None {'value': 10000, 'relation': 'gte'}
True {'value': 20000, 'relation': 'eq'}
False None
```

По умолчанию точный счёт останавливается на 10 000 (`relation: gte`). Точное число и полный отказ от счёта задаёт `track_total_hits`.

## Постраничность

```python
from opensearchpy.exceptions import RequestError

try:
    client.search(index="events", body={"from": 10000, "size": 10})
except RequestError as e:
    print(e.status_code, e.info["error"]["root_cause"][0]["reason"][:96])
```

```text
400 Result window is too large, from + size must be less than or equal to: [10000] but was [10010]. 
```

```python
body = {"size": 3, "sort": [{"ts": "asc"}, {"user": "asc"}, {"ms": "asc"}], "_source": False}
first = client.search(index="events", body=body)["hits"]["hits"]
second = client.search(index="events", body={**body, "search_after": first[-1]["sort"]})["hits"]["hits"]
print([h["_id"] for h in first])
print([h["_id"] for h in second])
```

```text
['0', '17500', '14000']
['10500', '7000', '3500']
```

`search_after` продолжает с последнего значения сортировки и не копит пропущенные документы. Порядок должен быть однозначным; для неизменной картины во время листания используют point in time.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- модуль 12 дорожной карты (Мониторинг и резервные копии)
- [PostgreSQL: производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)

## Источники

- [Query and filter context](https://docs.opensearch.org/latest/query-dsl/query-filter-context/)
- [Paginate results](https://docs.opensearch.org/latest/search-plugins/searching-data/paginate/)
- [Profile API](https://docs.opensearch.org/latest/api-reference/search-apis/profile/)
- [Index request cache](https://docs.opensearch.org/latest/search-plugins/caching/request-cache/)
- [Search shard slow logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Tuning for indexing speed](https://docs.opensearch.org/latest/tuning-your-cluster/performance/)
