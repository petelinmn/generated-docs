---
title: "Производительность: продвинутая теория"
lang: ru
track: opensearch
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Профилировщик

```python
r = client.search(index="events", body={"profile": True, "size": 0, "query": {"bool": {
    "must": [{"match": {"message": "timeout"}}], "filter": [{"range": {"ms": {"gte": 500}}}]}}})


def walk(node, depth=0):
    print("  " * depth + node["type"], "-", node["description"][:50])
    for child in node.get("children", []):
        walk(child, depth + 1)


walk(r["profile"]["shards"][0]["searches"][0]["query"][0])
```

```text
ConstantScoreQuery - ConstantScore(#message:timeout #IndexOrDocValuesQu
  BooleanQuery - #message:timeout #IndexOrDocValuesQuery(indexQuery
    TermQuery - message:timeout
    IndexOrDocValuesQuery - IndexOrDocValuesQuery(indexQuery=ms:[500 TO 214748
```

`profile: true` показывает, во что превратился запрос и сколько времени занял каждый узел дерева. Профилирование само замедляет запрос.

## Дорогие запросы

| Приём | Почему дорого | Замена |
|---|---|---|
| `wildcard` с `*` в начале | перебор термов | тип `wildcard`, n-граммы, обратное поле |
| `script` в запросе или сортировке | выполняется для каждого документа | вычислить при индексации |
| `terms` с тысячами значений | большой запрос | terms lookup, переразметка |
| агрегация с огромным `size` | память | composite с постраничностью |
| `join`, `nested` | дополнительные соединения | денормализация |

## Кэши

```python
def stats():
    s = client.indices.stats(index="events", metric="request_cache")["_all"]["total"]["request_cache"]
    return s["hit_count"], s["miss_count"]


client.indices.clear_cache(index="events")
before = stats()
body = {"size": 0, "aggs": {"by_status": {"terms": {"field": "status"}}}}
for _ in range(3):
    client.search(index="events", body=body)
after = stats()
print("hits:", after[0] - before[0], "misses:", after[1] - before[1])
```

```text
hits: 2 misses: 1
```

Request cache хранит результаты на шарде для запросов с `size: 0` и сбрасывается при refresh с изменениями. Первый запрос — промах, следующие — попадания.

| Кэш | Что хранит |
|---|---|
| request cache | ответы шардов (агрегации, счётчики) |
| query cache | результаты фильтров |
| field data | колонки `text`-полей в heap |
| page cache ОС | файлы сегментов |

## Агрегации по text

```python
from opensearchpy.exceptions import RequestError

try:
    client.search(index="events", body={"size": 0, "aggs": {"m": {"terms": {"field": "message"}}}})
except RequestError as e:
    print(e.info["error"]["root_cause"][0]["reason"][:75])
```

```text
Text fields are not optimised for operations that require per-document fiel
```

Агрегируйте по `keyword`; включение `fielddata` на `text` дорого по памяти.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
