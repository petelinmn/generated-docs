---
title: "Основы OpenSearch: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 01-opensearch-basics
part: 1
tags: [opensearch, index, document, shard, replica, refresh, bulk, optimistic-concurrency]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Основы OpenSearch: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Нужно хранить каталог товаров и искать в нём по тексту: быстро, с учётом релевантности, с опечатками. Реляционная база для этого неудобна, а отдельный поисковый движок решает задачу прямо. Модуль знакомит с OpenSearch: как устроены кластер, индекс и документ, как записывать и читать данные через REST и почему только что записанный документ не сразу находится поиском. К концу модуля читатель умеет:

- запустить узел и создать индекс;
- выполнять создание, замену, частичное изменение и удаление документа;
- объяснять, чем `index` отличается от `update` и `create`;
- понимать, когда документ становится виден поиску (`refresh`);
- писать пакетом (`_bulk`) и проверять ошибки каждой операции;
- читать статусы `green`, `yellow` и `red`.

Сквозной пример трека — каталог товаров интернет-магазина.

## Модель: картотека с оглавлением

**OpenSearch** — распределённый поисковый движок: он хранит JSON-документы и умеет быстро искать по их содержимому. **Документ** — один JSON-объект, например товар. **Индекс (index)** — набор документов с общими настройками, как картотечный ящик. **Узел (node)** — один запущенный процесс OpenSearch, **кластер (cluster)** — один или несколько узлов с общим состоянием. Индекс делится на **шарды (shard)** — части, каждая из которых самостоятельный индекс библиотеки Lucene; **реплика (replica)** — копия шарда на другом узле. Аналогия: библиотека с несколькими залами (шарды), в каждом свои карточки; новые карточки попадают в общий каталог не мгновенно, а раз в секунду (`refresh`).

```mermaid
flowchart LR
  APP[Application] -->|"REST: PUT /products/_doc/1"| N[node]
  N --> P0[primary shard 0]
  P0 -.->|copy| R0[replica of shard 0]
  P0 -->|refresh, 1 s| S["searchable segment"]
  APP -->|"GET /_search"| S
  APP -->|"GET /_doc/1 (immediately)"| P0
```

## Зачем это нужно

Реляционная база плохо отвечает на вопрос «найди товары, похожие на "беспроводная мышь", и покажи самые подходящие первыми». OpenSearch строит [обратный индекс](../02-mappings-and-analysis/basics.ru.md) и вычисляет релевантность.

## Основные понятия

| Понятие | Что это |
|---|---|
| Кластер | один или несколько узлов с общим состоянием |
| Узел | один процесс OpenSearch |
| Индекс | набор документов с общими настройками и отображением |
| Документ | JSON-объект с уникальным в индексе `_id` |
| Основной шард (primary) | часть индекса; каждый шард — это индекс Lucene |
| Реплика (replica) | копия основного шарда на другом узле |

## Подключение

Узел запускается командой из [обзора трека](../../overview.ru.md#окружение).

```python
from opensearchpy import OpenSearch

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])
print(client.info()["version"]["number"])   # 3.10.1
client.indices.create(index="products",
    body={"settings": {"number_of_shards": 1, "number_of_replicas": 0}})
```

Те же действия через `curl`:

```bash
curl -X PUT "localhost:9200/products/_doc/1?refresh=true" \
  -H "Content-Type: application/json" -d '{"name":"Blue mug","price":12.5}'
curl "localhost:9200/products/_search?q=name:mug&pretty"
curl "localhost:9200/_cat/indices?v"
```

## CRUD

```python
r = client.index(index="products", id="1", body={"name": "Blue mug", "price": 12.5})
# result: created, _version: 1
r = client.index(index="products", id="1", body={"name": "Blue mug", "price": 13.0})
# result: updated, _version: 2
r = client.update(index="products", id="1", body={"doc": {"price": 14.0}})
# result: updated, _version: 3
r = client.update(index="products", id="1", body={"doc": {"price": 14.0}})
# result: noop, _version: 3
print(client.get(index="products", id="1")["_source"])
# {'name': 'Blue mug', 'price': 14.0}
client.delete(index="products", id="1")          # result: deleted
```

- `index` с занятым `_id` **заменяет** документ целиком.
- `update` с `doc` объединяет поля; если ничего не изменилось, результат `noop` и версия не растёт.
- Без `id` OpenSearch генерирует идентификатор сам (в эксперименте — 20 символов).
- `create` с занятым `_id` отвечает `409 version_conflict_engine_exception`.

## Когда документ виден поиску

Поиск видит документ после **refresh**. Чтение по `_id` (`get`) видит его сразу.

```python
client.indices.put_settings(index="products", body={"index": {"refresh_interval": "-1"}})
client.index(index="products", id="9", body={"name": "Hidden"})
print(client.get(index="products", id="9")["found"])   # True
print(client.count(index="products")["count"])         # does not include document 9
client.indices.refresh(index="products")
print(client.count(index="products")["count"])         # includes it
client.indices.put_settings(index="products", body={"index": {"refresh_interval": "1s"}})
```

По умолчанию `index.refresh_interval` равен `1s`. Параметр запроса `refresh=wait_for` заставляет запись дождаться ближайшего обновления; `refresh=true` обновляет немедленно и для массовой записи слишком дорог.

## Массовая запись

```python
from opensearchpy import helpers

actions = [{"_op_type": "index", "_index": "products", "_id": str(i), "name": f"Item {i}"} for i in range(10, 15)]
actions.append({"_op_type": "create", "_index": "products", "_id": "10", "name": "dup"})
ok, errors = helpers.bulk(client, actions, raise_on_error=False, refresh=True)
print(ok)                                               # 5
print([(e["create"]["_id"], e["create"]["status"]) for e in errors])   # [('10', 409)]
```

`_bulk` не атомарен: одни операции могут пройти, другие — нет. Проверяйте ошибки каждой.

## Здоровье кластера

| Статус | Значение |
|---|---|
| `green` | все основные шарды и реплики назначены |
| `yellow` | основные назначены, часть реплик — нет |
| `red` | часть основных шардов не назначена |

Индекс, созданный автоматически первой записью, получил 1 основной шард и 1 реплику. На одном узле реплику разместить негде, поэтому статус `yellow`.

## Сценарий: каталог товаров через REST

Скрипт обращается к узлу из [обзора трека](../../overview.ru.md#окружение) (в примере порт 19200; задайте свой адрес переменной `OSURL`). Функция `call` отправляет JSON-запрос методом и путём; `filter_path` оставляет в ответе только нужные поля. Скрипт создаёт индекс, меняет документ тремя способами, пробует повторное создание, показывает невидимость документа до `refresh`, пишет пакетом с одной ошибкой и сравнивает статус индексов. Результаты получены на OpenSearch 3.10.1:

`crud.sh`:

```bash
#!/usr/bin/env bash
# CRUD, refresh, bulk and cluster health on a single OpenSearch node.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }   # method path [body]

call DELETE /products >/dev/null; call DELETE /auto >/dev/null

echo "--- create an index"
call PUT /products '{"settings":{"number_of_shards":1,"number_of_replicas":0}}'

echo "--- index, replace, partial update, repeat the update"
call PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":12.5}'
call PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":13.0}'
call POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14.0}}'
call POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14.0}}'
call GET '/products/_doc/1?filter_path=found,_source'

echo "--- create on an existing id"
curl -s -o /dev/null -w 'HTTP %{http_code}\n' -X PUT "$OSURL/products/_create/1" -H "$J" -d '{"name":"dup"}'

echo "--- search does not see a document before refresh"
call PUT /products/_settings '{"index":{"refresh_interval":"-1"}}' >/dev/null
call PUT '/products/_doc/9' '{"name":"Hidden"}' >/dev/null
call GET '/products/_doc/9?filter_path=found'
call GET '/products/_count?filter_path=count'
call POST '/products/_refresh?filter_path=_shards.failed' >/dev/null
call GET '/products/_count?filter_path=count'
call PUT /products/_settings '{"index":{"refresh_interval":"1s"}}' >/dev/null

echo "--- bulk: one operation fails, the others pass"
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors,items.*.status" -H 'Content-Type: application/x-ndjson' --data-binary $'{"index":{"_index":"products","_id":"10"}}\n{"name":"Item 10"}\n{"index":{"_index":"products","_id":"11"}}\n{"name":"Item 11"}\n{"create":{"_index":"products","_id":"10"}}\n{"name":"dup"}\n'; echo
call GET '/products/_count?filter_path=count'

echo "--- cluster health: explicit index and an auto-created one"
call PUT '/auto/_doc/1' '{"x":1}' >/dev/null
sleep 2
curl -s "$OSURL/_cat/indices/products,auto?h=index,health,pri,rep&s=index"
call DELETE /products >/dev/null; call DELETE /auto >/dev/null
```

```text
--- create an index
{"acknowledged":true,"shards_acknowledged":true,"index":"products"}
--- index, replace, partial update, repeat the update
{"_version":1,"result":"created"}
{"_version":2,"result":"updated"}
{"_version":3,"result":"updated"}
{"_version":3,"result":"noop"}
{"found":true,"_source":{"name":"Blue mug","price":14.0}}
--- create on an existing id
HTTP 409
--- search does not see a document before refresh
{"found":true}
{"count":1}
{"count":2}
--- bulk: one operation fails, the others pass
{"errors":true,"items":[{"index":{"status":201}},{"index":{"status":201}},{"create":{"status":409}}]}
{"count":4}
--- cluster health: explicit index and an auto-created one
auto     yellow 1 1
products green  1 0
```

### Разбор

- `PUT /products/_doc/1` создал документ (`created`, версия 1); повтор с тем же `_id` **заменил** его целиком (`updated`, версия 2). `_update` с `doc` слил поля (`updated`, версия 3), а повторное одинаковое изменение вернуло `noop`: версия осталась 3.
- `_create` для занятого `_id` ответил `HTTP 409` (`version_conflict_engine_exception`): так защищаются от случайной перезаписи.
- При `refresh_interval = -1` документ `9` читается по `_id` (`found: true`) сразу, но `_count` остался 1 и вырос до 2 только после `_refresh`: поиск видит данные после обновления, а чтение по идентификатору — сразу.
- В `_bulk` три операции: две записи прошли (`201`), `create` для занятого `_id` вернул `409`, при этом `"errors": true` на уровне ответа. Остальные операции не откатились: `_count` равен 4. Каждую позицию в `items` нужно проверять отдельно.
- Индекс `products` с `number_of_replicas: 0` — `green`; индекс `auto`, созданный первой записью, получил 1 реплику по умолчанию. На одном узле реплику разместить негде, поэтому статус `yellow`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| полнотекстовый поиск по каталогу с ранжированием | OpenSearch | `LIKE '%…%'` в [PostgreSQL](../../../postgresql/overview.ru.md) |
| заменить документ целиком | `index` с `_id` | `update`, если меняется одно поле |
| изменить одно поле | `update` с `doc` | `index`: перезапишет остальные поля |
| защита от перезаписи | `create` | `index` |
| много документов | `_bulk` | цикл одиночных `index` |
| транзакции между документами, основной источник истины | реляционная база | OpenSearch |

Сравнение с аналогами: в PostgreSQL полнотекстовый поиск встроен в базу (`tsvector`) и подходит для небольших объёмов без отдельного сервиса, а OpenSearch выигрывает на больших объёмах, ранжировании и агрегациях. [Elasticsearch](../15-elasticsearch/basics.ru.md) — родственный продукт, от которого OpenSearch отделился, а [Redis](../../../redis/overview.ru.md) с поиском годится, когда данные уже в памяти.

## Попробуйте сами

1. Выполните `_update` для несуществующего `_id`. Что ответит сервер, и как создать документ, если его нет?
2. Выполните `_bulk` из трёх `create` для одного `_id`. Сколько операций пройдёт?
3. Как проверить, виден ли документ поиску сразу после записи, не меняя настроек?

<details>
<summary>Ответы</summary>

1. Ошибка `404 document_missing_exception`; с `"doc_as_upsert": true` документ создаётся (`result: created`, проверено запуском).
2. Одна: первая создаёт документ, две следующие получают `409`: `create` не заменяет существующий документ.
3. Сравнить результат `GET /<index>/_doc/<id>` (находит сразу) с `_search` или `_count` до и после `POST /<index>/_refresh`, как в сценарии.

</details>

## Частые ошибки новичков

- Ожидать, что поиск увидит документ сразу после записи.
- Использовать `index` там, где нужно изменить одно поле.
- Не проверять ошибки `_bulk`.
- Полагаться на автоматически созданный индекс в рабочей системе.
- Открывать в сеть узел с отключённой безопасностью.

## Шпаргалка

| Действие | REST |
|---|---|
| создать индекс | `PUT /<index>` |
| записать | `PUT /<index>/_doc/<id>` или `POST /<index>/_doc` |
| только создать | `PUT /<index>/_create/<id>` |
| прочитать | `GET /<index>/_doc/<id>` |
| изменить | `POST /<index>/_update/<id>` |
| удалить | `DELETE /<index>/_doc/<id>` |
| пакет | `POST /_bulk` |
| состояние | `GET /_cluster/health`, `GET /_cat/indices?v` |

## Итоги

- OpenSearch хранит JSON-документы в индексах; индекс делится на шарды, шарды копируются репликами.
- `index` заменяет документ, `update` меняет поля, `create` отказывает на занятый `_id` (`409`).
- Поиск видит документ после `refresh` (по умолчанию раз в секунду); чтение по `_id` видит его сразу.
- `_bulk` не атомарен: статус каждой операции проверяют отдельно.
- `yellow` — основные шарды назначены, реплики нет; на одном узле это нормально, `red` — потеряны основные шарды.

**Дальше:** чтобы поиск находил «кружки» по запросу «кружка», текст нужно разобрать на термы. Как это настраивается, — в [модуле 02](../02-mappings-and-analysis/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Отображения и анализ текста](../02-mappings-and-analysis/basics.ru.md)
- [Python](../../../python/overview.ru.md)

## Источники

- [Index document API](https://opensearch.org/docs/latest/api-reference/document-apis/index-document/)
- [Bulk API](https://opensearch.org/docs/latest/api-reference/document-apis/bulk/)
- [Cluster health](https://opensearch.org/docs/latest/api-reference/cluster-api/cluster-health/)
