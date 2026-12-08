---
title: "opensearch-py: продвинутая теория"
lang: ru
track: opensearch
kind: library
doc: advanced
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# opensearch-py: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## helpers.bulk

```python
actions = ({"_index": "numbers", "_id": i, "n": i} for i in range(1200))
ok, errors = helpers.bulk(client, actions, chunk_size=500, refresh=True)
print(ok, errors)
print(client.count(index="numbers")["count"])
```

```text
1200 []
1200
```

Генератор не требует держать все документы в памяти: helper режет поток на пачки по `chunk_size` (по умолчанию 500) и `max_chunk_bytes` (100 МиБ).

## Ошибки bulk

```python
client.indices.create(index="typed", body={"mappings": {"properties": {"n": {"type": "integer"}}}})
docs = [{"_index": "typed", "n": 1}, {"_index": "typed", "n": "abc"}]
try:
    helpers.bulk(client, docs)
except helpers.BulkIndexError as e:
    print("raised:", len(e.errors), e.errors[0]["index"]["error"]["type"])

for ok, item in helpers.streaming_bulk(client, docs, raise_on_error=False):
    print(ok, item["index"]["status"])
```

```text
raised: 1 mapper_parsing_exception
True 201
False 400
```

`bulk` по умолчанию бросает `BulkIndexError`, но успешные документы к этому моменту уже записаны. Повторная загрузка без явных `_id` создаст дубли — задавайте идентификаторы. Параметр `max_retries` у `streaming_bulk` (по умолчанию 0) повторяет документы, отклонённые со статусом 429.

## parallel_bulk

```python
actions = ({"_index": "par", "n": i} for i in range(3000))
results = helpers.parallel_bulk(client, actions, thread_count=4, chunk_size=500)
print(sum(ok for ok, _ in results))

lazy = helpers.parallel_bulk(client, [{"_index": "never", "n": 1}])
print(client.indices.exists(index="never"))
```

```text
3000
False
```

`parallel_bulk` ленив: пока результат не прочитан, ничего не отправляется (индекс `never` так и не появился). Это частая причина «пропавших» данных.

## Обход всех документов

```python
found = helpers.scan(client, index="numbers", query={"query": {"range": {"n": {"lt": 2500}}}}, size=500)
print(sum(1 for _ in found))
```

```text
1200
```

`helpers.scan` использует scroll. Для постраничного чтения с сортировкой предпочтителен PIT:

```python
pit = client.create_pit(index="numbers", params={"keep_alive": "1m"})["pit_id"]
after, seen = None, 0
while True:
    body = {"size": 500, "pit": {"id": pit, "keep_alive": "1m"}, "sort": [{"n": "asc"}]}
    if after:
        body["search_after"] = after
    hits = client.search(body=body)["hits"]["hits"]
    if not hits:
        break
    seen += len(hits)
    after = hits[-1]["sort"]
    print(len(hits), "up to", after[0])
print(seen)
client.delete_pit(body={"pit_id": [pit]})
```

```text
500 up to 499
500 up to 999
200 up to 1199
1200
```

Сортировка должна однозначно упорядочивать документы; если значения повторяются, добавьте второе поле. PIT нужно закрывать.

## Пул, таймауты и повторы

```python
def maxsize(**kwargs):
    c = OpenSearch(hosts=[{"host": "localhost", "port": 9200}], **kwargs)
    conn = c.transport.get_connection()
    return conn.pool.pool.maxsize, conn.timeout, c.transport.max_retries, c.transport.retry_on_timeout


print(maxsize())
print(maxsize(pool_maxsize=20, timeout=30, max_retries=5, retry_on_timeout=True))
```

```text
(1, 10, 3, False)
(20, 30, 5, True)
```

По умолчанию: одно сохраняемое соединение на узел, таймаут 10 секунд, 3 повтора на статусы 502, 503, 504 и ошибки соединения, но не на таймаут. В многопоточном приложении увеличьте `pool_maxsize`. Повтор по таймауту может выполнить неидемпотентную запись дважды.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [OpenSearch.Client для .NET](../opensearch-net/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [opensearch-py user guide](https://github.com/opensearch-project/opensearch-py/blob/main/USER_GUIDE.md)
- [Python client](https://docs.opensearch.org/latest/clients/python-low-level/)
- [Point in Time](https://docs.opensearch.org/latest/search-plugins/searching-data/point-in-time/)
