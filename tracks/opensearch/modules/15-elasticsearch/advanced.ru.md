---
title: "Elasticsearch и отличия от OpenSearch: продвинутая теория"
lang: ru
track: opensearch
kind: module
doc: advanced
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Elasticsearch и отличия от OpenSearch: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## ES|QL

ES|QL — язык, в котором запрос — это конвейер: `FROM` берёт данные, каждая следующая команда после `|` преобразует таблицу. Он выполняется отдельным движком по колонкам и дополняет Query DSL.

| Команда | Что делает |
|---|---|
| `WHERE` | фильтрует строки |
| `EVAL` | добавляет вычисляемые колонки |
| `STATS … BY` | агрегирует |
| `SORT`, `LIMIT` | сортирует и обрезает |
| `KEEP`, `DROP`, `RENAME` | выбирает и переименовывает колонки |
| `LOOKUP JOIN` | присоединяет справочник из индекса с `index.mode: lookup` |

```python
from elasticsearch import Elasticsearch, helpers

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-requests,demo-hosts")
es.indices.create(index="demo-hosts", settings={"index.mode": "lookup"}, mappings={
    "properties": {"host": {"type": "keyword"}, "team": {"type": "keyword"}}})
es.indices.create(index="demo-requests", mappings={
    "properties": {"host": {"type": "keyword"}, "ms": {"type": "integer"}}})
helpers.bulk(es, [{"_index": "demo-hosts", "host": "a", "team": "search"}] +
             [{"_index": "demo-requests", "host": h, "ms": ms}
              for h, ms in [("a", 5), ("a", 15), ("b", 70), ("b", 90)]], refresh=True)

result = es.esql.query(query="""
    FROM demo-requests
    | WHERE ms >= ?min_ms
    | STATS requests = COUNT(*), slowest = MAX(ms) BY host
    | LOOKUP JOIN demo-hosts ON host
    | SORT host
    | LIMIT 10
""", params=[{"min_ms": 10}])
for row in result["values"]:
    print(row)
```

```text
[1, 15, 'a', 'search']
[2, 90, 'b', None]
```

Значения передаются параметрами (`?min_ms`), а не склейкой строк. У хоста `b` нет записи в справочнике, поэтому команда `LOOKUP JOIN` оставила его с `null` — это левое соединение.

Без `LIMIT` сервер сам добавляет ограничение в 1000 строк и присылает предупреждение.

## Data streams и жизненный цикл

[Data stream](../08-index-lifecycle/basics.ru.md) устроен так же: поток из скрытых индексов, запись только с `op_type=create`, поле `@timestamp`. Управлять сроком жизни можно двумя способами:

| Механизм | Что умеет | Когда |
|---|---|---|
| Data stream lifecycle (DSL) | rollover и срок хранения задаются одним параметром `data_retention` | нужен только срок хранения |
| ILM | фазы hot, warm, cold, frozen, delete и действия в каждой | нужны уровни хранения и тонкая настройка |

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete_data_stream(name="demo-events")
es.indices.put_index_template(name="demo-events", index_patterns=["demo-events*"],
    data_stream={}, priority=200, template={"lifecycle": {"data_retention": "7d"}})
es.index(index="demo-events", document={"@timestamp": "2026-12-08T10:00:00Z"})

stream = es.indices.get_data_stream(name="demo-events")["data_streams"][0]
print(stream["next_generation_managed_by"])
print(stream["lifecycle"]["data_retention"])
```

```text
Data stream lifecycle
7d
```

Имена вида `logs-*-*` особые: встроенный шаблон сам создаёт для них data stream в режиме `logsdb` (компактное хранение логов), назначает ILM-политику `logs` и включает failure store — отдельные индексы для документов, которые не удалось принять.

## Векторный поиск

Поле — `dense_vector`, поиск — параметр `knn` рядом с `query`. `k` — сколько ближайших вернуть, `num_candidates` — сколько кандидатов рассмотреть на каждом шарде: больше — точнее и медленнее.

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-vectors")
es.indices.create(index="demo-vectors", mappings={"properties": {
    "v": {"type": "dense_vector", "dims": 3}}})
es.index(index="demo-vectors", id="1", document={"v": [1, 0, 0]}, refresh=True)
es.index(index="demo-vectors", id="2", document={"v": [0, 1, 0]}, refresh=True)

hits = es.search(index="demo-vectors", knn={"field": "v", "query_vector": [1, 0.1, 0],
                                            "k": 2, "num_candidates": 10})["hits"]["hits"]
for hit in hits:
    print(hit["_id"], round(hit["_score"], 4), hit["_source"])
field = es.indices.get_field_mapping(index="demo-vectors", fields="v", include_defaults=True)
mapping = field["demo-vectors"]["mappings"]["v"]["mapping"]["v"]
print(mapping["similarity"], mapping["index_options"]["type"])
```

```text
1 0.9975 {}
2 0.5498 {}
cosine int8_hnsw
```

Обрати внимание на два умолчания: мера близости — косинусная, а сам вектор не возвращается в `_source` (его можно запросить через `source={"exclude_vectors": False}`). Тип индекса зависит от размерности: для 3 измерений — `int8_hnsw`, для 384 на этом же узле — `bbq_hnsw` (двоичное квантование).

## Гибридный поиск и лицензия

Указать `query` и `knn` вместе можно и бесплатно: оценки складываются. Объединение по рангам (RRF) и взвешенный `linear` retriever, а также поле `semantic_text` с встроенными моделями на лицензии `basic` отвечают ошибкой 403.

```python
from elasticsearch import AuthorizationException, Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-docs")
es.index(index="demo-docs", id="1", document={"text": "wireless mouse"}, refresh=True)
try:
    es.search(index="demo-docs", retriever={"rrf": {"retrievers": [
        {"standard": {"query": {"match": {"text": "mouse"}}}},
        {"standard": {"query": {"match": {"text": "wireless"}}}},
    ]}})
except AuthorizationException as error:
    print(error.status_code, error.body["error"]["reason"])
```

```text
403 current license is non-compliant for [Reciprocal Rank Fusion (RRF)]
```

## Безопасность

В обычной установке (без `xpack.security.enabled=false`) узел 9.x включает аутентификацию и TLS: HTTP без шифрования не принимается, в `config/certs` появляются `http_ca.crt` и ключи. Клиенту передают CA и ключ API:

```py
import os

from elasticsearch import Elasticsearch

es = Elasticsearch("https://localhost:9200",
                   ca_certs="http_ca.crt",
                   api_key=os.environ["ELASTIC_API_KEY"])
```

Роли и ключи API с правами на индексы доступны на `basic`. Права на уровне документов и полей — нет: попытка создать такую роль отвечает 403. В [OpenSearch](../11-security/overview.ru.md) они входят в бесплатный плагин безопасности.

## Лучшие практики

- Держать клиент той же основной версии, что и сервер.
- Перед проектированием проверить по странице подписок, какие функции платные.
- Для логов использовать data streams и явно задавать срок хранения.
- Всегда писать `LIMIT` в ES|QL и передавать значения параметрами.
- Приложению выдавать ключ API с минимальными правами, а не пароль `elastic`.

## Частые ошибки

- Построить гибридный поиск на RRF и обнаружить 403 в production.
- Считать, что логи в `logs-*-*` удаляются сами.
- Складывать BM25 и косинусную близость без нормализации и ждать равного вклада.
- Переносить ISM-политики в Elasticsearch как есть.

## Сравнение с другими треками

| Задача | Elasticsearch | OpenSearch |
|---|---|---|
| Конвейерный язык | ES\|QL (`/_query`) | PPL (`/_plugins/_ppl`), SQL |
| Жизненный цикл | ILM, data stream lifecycle | ISM |
| Векторное поле | `dense_vector` | `knn_vector` + `index.knn: true` |
| Объект как набор строк | `flattened` | `flat_object` |
| Point in time | `POST /index/_pit` | `POST /index/_search/point_in_time` |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Жизненный цикл индексов](../08-index-lifecycle/advanced.ru.md), [векторный поиск](../09-vector-search/advanced.ru.md)

## Источники

- [Elastic: ES\|QL](https://www.elastic.co/docs/reference/query-languages/esql)
- [Elastic: data streams](https://www.elastic.co/docs/manage-data/data-store/data-streams)
- [Elastic: data stream lifecycle](https://www.elastic.co/docs/manage-data/lifecycle/data-stream)
- [Elastic: index lifecycle management](https://www.elastic.co/docs/manage-data/lifecycle/index-lifecycle-management)
- [Elastic: kNN search](https://www.elastic.co/docs/solutions/search/vector/knn)
- [Elastic: dense_vector](https://www.elastic.co/docs/reference/elasticsearch/mapping-reference/dense-vector)
- [Elastic: hybrid search](https://www.elastic.co/docs/solutions/search/hybrid-search)
- [Elastic: semantic_text](https://www.elastic.co/docs/reference/elasticsearch/mapping-reference/semantic-text)
