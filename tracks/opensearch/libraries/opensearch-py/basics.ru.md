---
title: "opensearch-py: базовая теория"
lang: ru
track: opensearch
kind: library
doc: basics
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# opensearch-py: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Подключение, документы, поиск и ошибки. Установка: `pip install opensearch-py`.

## Подключение

```python
client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}], use_ssl=False)
```

```python
info = client.info()
print(info["version"]["distribution"], info["version"]["number"])
print(client.ping())
```

```text
opensearch 3.10.1
True
```

Это учебный узел с отключённой защитой. Для защищённого кластера:

```python
import os
from opensearchpy import OpenSearch

client = OpenSearch(
    hosts=[{"host": "search.example.internal", "port": 9200}],
    http_auth=(os.environ["OPENSEARCH_USER"], os.environ["OPENSEARCH_PASSWORD"]),
    use_ssl=True,
    verify_certs=True,
    ca_certs="ca.pem",
)
```

## Документы

```python
client.indices.create(index="books", body={"mappings": {"properties": {
    "title": {"type": "text"}, "year": {"type": "integer"}}}})
r = client.index(index="books", id="1", body={"title": "Dune", "year": 1965})
print(r["result"])
print(client.get(index="books", id="1")["_source"])
print(client.update(index="books", id="1", body={"doc": {"year": 1966}})["result"])
print(client.exists(index="books", id="1"), client.exists(index="books", id="2"))
```

```text
created
{'title': 'Dune', 'year': 1965}
updated
True False
```

## Поиск

```python
client.index(index="books", id="2", body={"title": "Dune Messiah", "year": 1969}, refresh=True)
r = client.search(index="books", body={"query": {"match": {"title": "dune"}}, "sort": [{"year": "asc"}]})
print(r["hits"]["total"]["value"], [h["_source"]["title"] for h in r["hits"]["hits"]])
```

```text
2 ['Dune', 'Dune Messiah']
```

`refresh=True` делает запись сразу видимой поиску. В рабочем коде не ставьте его на каждую запись: это дорого.

## Ошибки

```python
from opensearchpy import exceptions

for call in (lambda: client.get(index="books", id="404"),
             lambda: client.search(index="books", body={"query": {"nope": {}}}),
             lambda: client.create(index="books", id="1", body={"title": "x"})):
    try:
        call()
    except exceptions.TransportError as e:
        print(type(e).__name__, e.status_code)

print(client.get(index="books", id="404", params={"ignore": 404})["found"])
```

```text
NotFoundError 404
RequestError 400
ConflictError 409
False
```

Все они наследуют `TransportError`. Параметр `ignore` превращает ожидаемый статус в обычный ответ.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [OpenSearch.Client для .NET](../opensearch-net/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [opensearch-py user guide](https://github.com/opensearch-project/opensearch-py/blob/main/USER_GUIDE.md)
- [Python client](https://docs.opensearch.org/latest/clients/python-low-level/)
- [Point in Time](https://docs.opensearch.org/latest/search-plugins/searching-data/point-in-time/)
