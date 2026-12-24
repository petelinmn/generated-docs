---
title: "Elasticsearch и отличия от OpenSearch: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-24
---

# Elasticsearch и отличия от OpenSearch: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы OpenSearch](../01-opensearch-basics/basics.ru.md), Python, Docker · **Время:** ~1 ч

## О чём этот модуль

Большая часть руководств, ответов и статей в интернете написана про Elasticsearch, и читатель OpenSearch постоянно на них натыкается. Часть из них подходит без изменений, часть — нет. Модуль объясняет, почему появилось два проекта, что у них общего и где различается клиент и запуск, и показывает те же операции из [модулей 01–04](../01-opensearch-basics/basics.ru.md) на Elasticsearch 9.6. К концу модуля читатель умеет:

- объяснить происхождение и различия лицензий двух проектов;
- запустить Elasticsearch и подключиться клиентом `elasticsearch`;
- переносить запросы и агрегации между продуктами и замечать, что отличается (параметры клиента, `body=`);
- проверять ошибки внутри ответа `_bulk`;
- выбирать продукт под задачу.

## Модель: два ответвления одной дороги

До версии 7.10.2 Elasticsearch и Kibana были одним проектом под лицензией Apache 2.0. После смены лицензии AWS продолжила ветку 7.10.2 как OpenSearch, а Elastic развивает Elasticsearch сам. Аналогия: две книги, выросшие из одного учебника; основные главы совпадают (индекс, документ, `match`, `bool`, агрегации), но каждое издание добавляло своё. Поэтому REST-интерфейс и язык запросов в основном совпадают, а клиентские библиотеки, функции подписки и части плагинов различаются.

```mermaid
flowchart TB
  ES710["Elasticsearch 7.10.2 (Apache 2.0)"] --> ES["Elasticsearch 7.11 and later: SSPL / Elastic License / AGPLv3"]
  ES710 --> OS["OpenSearch (Apache 2.0, fork by AWS)"]
  ES --> ES9["Elasticsearch 9.x"]
  OS --> OS3["OpenSearch 3.x"]
```

## Откуда два проекта

В 2021 году, начиная с версии 7.11, Elastic перевела Elasticsearch и Kibana с Apache 2.0 на двойную лицензию SSPL / Elastic License. В ответ AWS создала ответвление от 7.10.2 — OpenSearch под Apache 2.0. В 2024 году Elastic добавила для исходного кода третий вариант — AGPLv3; готовая сборка по-прежнему распространяется под Elastic License 2.0.

| | Elasticsearch | OpenSearch |
|---|---|---|
| Визуализация | Kibana | OpenSearch Dashboards |
| Лицензия кода | AGPLv3, SSPL или ELv2 на выбор | Apache 2.0 |
| Платные функции | есть (уровни подписки) | нет |
| Клиент Python | `elasticsearch` | `opensearch-py` |

## Запуск и клиент

Узел для опытов — отдельный контейнер. Аутентификация отключена, поэтому порт открыт только на `127.0.0.1`.

```bash
docker run -d --name elasticsearch -p 127.0.0.1:9200:9200 \
  -e discovery.type=single-node -e xpack.security.enabled=false \
  -e "ES_JAVA_OPTS=-Xms512m -Xmx512m" \
  docker.elastic.co/elasticsearch/elasticsearch:9.6.0
pip install "elasticsearch>=9.6,<10"
```

Клиент 9.x передаёт параметры запроса именованными аргументами, а не одним словарём `body`.

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")

info = es.info()
print(info["version"]["number"], "Lucene", info["version"]["lucene_version"])
print(es.license.get()["license"]["type"])
```

```text
9.6.0 Lucene 10.5.2
basic
```

Лицензия `basic` — бесплатная, она действует по умолчанию.

## Документы и поиск

Всё знакомо по [основам](../01-opensearch-basics/basics.ru.md): отображение с `text` и `keyword`, `match`, фильтры в `bool`, `refresh`.

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-products")
es.indices.create(index="demo-products", mappings={"properties": {
    "name": {"type": "text"}, "brand": {"type": "keyword"}, "price": {"type": "integer"}}})
for i, (name, brand, price) in enumerate([("wireless mouse", "acme", 20),
                                          ("wired mouse", "acme", 10),
                                          ("wireless keyboard", "globex", 45)], 1):
    es.index(index="demo-products", id=str(i), refresh=True,
             document={"name": name, "brand": brand, "price": price})

hits = es.search(index="demo-products", query={"bool": {
    "must": {"match": {"name": "wireless mouse"}},
    "filter": {"range": {"price": {"lte": 30}}},
}})["hits"]["hits"]
for hit in hits:
    print(hit["_source"]["name"], round(hit["_score"], 3))
```

```text
wireless mouse 0.94
wired mouse 0.47
```

Агрегации записываются так же, как в [модуле об агрегациях](../04-aggregations/basics.ru.md):

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-products")
es.indices.create(index="demo-products", mappings={"properties": {
    "name": {"type": "text"}, "brand": {"type": "keyword"}, "price": {"type": "integer"}}})
for i, (name, brand, price) in enumerate([("wireless mouse", "acme", 20),
                                          ("wired mouse", "acme", 10),
                                          ("wireless keyboard", "globex", 45)], 1):
    es.index(index="demo-products", id=str(i), refresh=True,
             document={"name": name, "brand": brand, "price": price})

response = es.search(index="demo-products", size=0, aggs={
    "brands": {"terms": {"field": "brand"},
               "aggs": {"avg_price": {"avg": {"field": "price"}}}}})
for bucket in response["aggregations"]["brands"]["buckets"]:
    print(bucket["key"], bucket["doc_count"], bucket["avg_price"]["value"])
```

```text
acme 2 15.0
globex 1 45.0
```

## Массовая загрузка

Вспомогательная функция `helpers.bulk` разбивает поток действий на запросы `_bulk`. Ошибки отдельных документов нужно проверять: при `raise_on_error=False` они возвращаются списком.

```python
from elasticsearch import Elasticsearch, helpers

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-bulk")
es.indices.create(index="demo-bulk", mappings={"properties": {"n": {"type": "integer"}}})
actions = [{"_index": "demo-bulk", "_id": "1", "n": 1},
           {"_index": "demo-bulk", "_id": "2", "n": "not a number"},
           {"_op_type": "create", "_index": "demo-bulk", "_id": "1", "n": 3}]
ok, errors = helpers.bulk(es, actions, raise_on_error=False, refresh=True)
print("ok:", ok)
for item in errors:
    (operation, result), = item.items()
    print(operation, result["status"], result["error"]["type"])
```

```text
ok: 1
index 400 document_parsing_exception
create 409 version_conflict_engine_exception
```

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| нужна полностью свободная лицензия Apache 2.0 | OpenSearch | Elasticsearch: код под AGPLv3, SSPL или ELv2 |
| облачный сервис AWS | Amazon OpenSearch Service | самостоятельный Elasticsearch |
| функции подписки Elastic (расширенная безопасность, ML) | Elasticsearch с платным уровнем | OpenSearch: эквиваленты устроены иначе |
| есть готовое приложение на клиенте `elasticsearch` | совместимая версия Elasticsearch | `opensearch-py` без проверки совместимости |
| учебный пример из интернета | сверить версию и клиент, запустить на нужном продукте | копировать без проверки |

Сравнение с аналогами: для поиска по большому тексту и логам оба продукта дают близкие возможности; для аналитики на миллиардах строк больше подходит [ClickHouse](../../../clickhouse/overview.ru.md), для небольших объёмов хватает полнотекстового поиска в [PostgreSQL](../../../postgresql/overview.ru.md).

## Попробуйте сами

1. В примере с `bool` замените `lte: 30` на `lte: 15`. Какие документы вернутся?
2. Что изменится в коде клиента, если перенести пример с Elasticsearch на `opensearch-py`?
3. Почему при `helpers.bulk(..., raise_on_error=False)` ответ показывает 1 успешную операцию из 3?

<details>
<summary>Ответы</summary>

1. Только `wired mouse` (цена 10): `wireless mouse` стоит 20 и отсечён фильтром. Фильтр оценку не меняет, поэтому слова запроса считаются по-прежнему.
2. Меняется пакет и класс (`opensearchpy.OpenSearch`), а запросы передаются словарём `body=...` вместо именованных аргументов; REST-запросы и язык запросов те же.
3. Вторая операция не прошла разбор (`"not a number"` в поле `integer`, `400`), третья — `create` для существующего `_id` (`409`); первая выполнена. Ответ нужно разбирать по каждой позиции.

</details>

## Ошибки новичка

- Брать пример для OpenSearch (или старый для Elasticsearch с `body=` и типами документов) и ждать, что он сработает.
- Оставить `xpack.security.enabled=false` на узле, доступном по сети.
- Ставить клиент новее сервера на основную версию.
- Не смотреть на ошибки внутри ответа `_bulk`.

## Итоги

- Elasticsearch и OpenSearch выросли из одного кода 7.10.2: REST-интерфейс, `match`, `bool` и агрегации в основном совпадают.
- Различаются лицензия (AGPLv3, SSPL, ELv2 против Apache 2.0), клиентские библиотеки и платные функции.
- Клиент `elasticsearch` 9.x принимает параметры именованными аргументами; клиент должен соответствовать основной версии сервера.
- Примеры из интернета нужно сверять по версии и клиенту; ошибки внутри `_bulk` проверяют по каждой операции.
- Выбор продукта определяют лицензия, облако и нужные функции.

**Дальше:** базовая часть трека закончена. Для практики — [рецепты](../../overview.ru.md) и продвинутые файлы модулей; для закрепления — квиз и упражнения.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Поисковые запросы OpenSearch](../03-search-queries/basics.ru.md)

## Источники

- [Elastic: Install Elasticsearch with Docker](https://www.elastic.co/docs/deploy-manage/deploy/self-managed/install-elasticsearch-docker-basic)
- [Elastic: Python client](https://www.elastic.co/docs/reference/elasticsearch/clients/python)
- [Elastic: licensing FAQ](https://www.elastic.co/pricing/faq/licensing)
