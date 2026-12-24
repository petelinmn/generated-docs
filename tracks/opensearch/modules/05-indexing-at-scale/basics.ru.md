---
title: "Индексация в большом объёме: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 05-indexing-at-scale
part: 2
tags: [bulk, index-template, alias, reindex, rollover]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Индексация в большом объёме: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 01](../01-opensearch-basics/basics.ru.md) документы записывались по одному, а в [модуле 02](../02-mappings-and-analysis/basics.ru.md) выяснилось, что тип поля нельзя изменить. В работе данных миллионы, а структура со временем меняется. Модуль о том, как загружать данные быстро и менять структуру без остановки сервиса. К концу модуля читатель умеет:

- загружать документы пакетами через `_bulk` и проверять результат каждой операции;
- понимать, почему пакеты быстрее одиночных запросов;
- пользоваться псевдонимами (aliases), чтобы приложение не зависело от имени индекса;
- менять отображение через новый индекс, `_reindex` и атомарную смену псевдонима;
- задавать индекс для записи, если псевдоним указывает на несколько индексов.

## Модель: вывеска на двери

**Пакетная запись (bulk)** — один HTTP-запрос с множеством операций: как отправить посылку с сотней товаров, а не сто посылок с одним. **Псевдоним (alias)** — второе имя индекса: вывеска на двери, которую можно перевесить на другую дверь, не меняя адрес для посетителей. **Reindex** — копирование документов из одного индекса в другой, обычно с новым отображением. Схема смены структуры: создать новый индекс, перелить данные, перевесить вывеску.

```mermaid
flowchart LR
  APP[Application] -->|"read/write: items"| AL{{alias items}}
  AL -.->|before| V1[(items-v1: price text)]
  V1 -->|_reindex| V2[(items-v2: price integer)]
  AL ==>|after atomic swap| V2
```

## Пакетная запись

```python
from opensearchpy import helpers

def docs(index, n):
    return ({"_index": index, "_id": str(i), "n": i, "msg": f"event {i}"} for i in range(n))

client.indices.create(index="events", body={"settings": {"number_of_replicas": 0}})
print(helpers.bulk(client, docs("events", 1000), chunk_size=500, refresh=True))   # (1000, [])
```

Тело `_bulk` — строки JSON (NDJSON): строка действия, затем строка документа. Помощник `helpers.bulk` формирует их сам.

## Сколько это даёт

Замер на одном узле в Docker (один шард, без реплик, короткие документы, один поток, подключение по `127.0.0.1`). Это порядок величин, а не ориентир для вашей системы:

| Способ | Документов | Скорость или время |
|---|---|---|
| по одному запросу | 1000 | 5.0 с |
| по одному с `refresh=true` | 1000 | 12.7 с |
| `_bulk` по 1 | 1000 | ≈ 200 док/с |
| `_bulk` по 100 | 20000 | ≈ 15 000 док/с |
| `_bulk` по 1000 | 20000 | ≈ 44 000 док/с |
| `_bulk` по 5000 | 20000 | ≈ 45 000 док/с |

Начиная с некоторого размера пакета рост прекращается. Размер подбирают измерением; предел тела HTTP-запроса `http.max_content_length` — `100mb`.

## Ошибки в пакете

```python
client.indices.create(index="app-v", body={"mappings": {"properties": {"n": {"type": "long"}}}})
bad = [{"_index": "app-v", "n": 1}, {"_index": "app-v", "n": "x"}]
[(ok, item["index"]["status"]) for ok, item in helpers.streaming_bulk(client, bad, raise_on_error=False)]
# [(True, 201), (False, 400)]
try:
    helpers.bulk(client, [{"_index": "app-v", "n": "x"}])
except helpers.BulkIndexError as e:
    print(len(e.errors))     # 1
```

`helpers.bulk` по умолчанию бросает `BulkIndexError`; успешные операции пакета при этом уже выполнены.

## Псевдонимы

```python
client.indices.create(index="items-v1", body={"settings": {"number_of_replicas": 0}})
client.index(index="items-v1", id="1", body={"price": "10"}, params={"refresh": "true"})
client.indices.put_alias(index="items-v1", name="items")
client.index(index="items", id="2", body={"price": "20"}, params={"refresh": "true"})
print(client.count(index="items-v1")["count"])   # 2: written through the alias
```

Псевдоним — второе имя одного или нескольких индексов.

## Смена структуры без простоя

```python
client.indices.create(index="items-v2", body={"settings": {"number_of_replicas": 0},
    "mappings": {"properties": {"price": {"type": "integer"}}}})
r = client.reindex(body={"source": {"index": "items-v1"}, "dest": {"index": "items-v2"}},
                   params={"refresh": "true"})
print(r["total"], r["created"])                  # 2 2
client.indices.update_aliases(body={"actions": [
    {"remove": {"index": "items-v1", "alias": "items"}},
    {"add": {"index": "items-v2", "alias": "items"}}]})
print(list(client.indices.get_alias(name="items")))   # ['items-v2']
```

Действия одного вызова `_aliases` применяются атомарно: читатели не увидят момента без индекса.

## Сценарий: загрузка тысячи документов и смена отображения

Скрипт строит файл NDJSON из 1000 событий и отправляет его одним запросом `_bulk`, затем отправляет пакет с одним некорректным документом, создаёт псевдоним, переливает данные в индекс с типом `integer` и переключает псевдоним. Время загрузки не измерялось: на узле в Docker оно зависит от оборудования. Результаты получены на OpenSearch 3.10.1:

`scale.sh`:

```bash
#!/usr/bin/env bash
# Bulk loading, aliases and a zero-downtime reindex.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'; N='Content-Type: application/x-ndjson'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
for i in events app-v items-v1 items-v2; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done

echo "--- 1000 documents in one _bulk request (NDJSON built with awk)"
call PUT /events '{"settings":{"number_of_shards":1,"number_of_replicas":0}}' >/dev/null
awk 'BEGIN{for(i=0;i<1000;i++) printf "{\"index\":{\"_index\":\"events\",\"_id\":\"%d\"}}\n{\"n\":%d,\"msg\":\"event %d\"}\n", i, i, i}' > /tmp/events.ndjson
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors,took" -H "$N" --data-binary @/tmp/events.ndjson | sed 's/"took":[0-9]*,//'; echo
call GET '/events/_count?filter_path=count'

echo "--- errors are reported per operation"
call PUT /app-v '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"n":{"type":"long"}}}}' >/dev/null
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors,items.*.status,items.*.error.type" -H "$N" --data-binary $'{"index":{"_index":"app-v"}}\n{"n":1}\n{"index":{"_index":"app-v"}}\n{"n":"x"}\n'; echo
call GET '/app-v/_count?filter_path=count'

echo "--- an alias is a second name for an index"
call PUT /items-v1 '{"settings":{"number_of_shards":1,"number_of_replicas":0}}' >/dev/null
call PUT '/items-v1/_doc/1?refresh=true' '{"price":"10"}' >/dev/null
call PUT /items-v1/_alias/items >/dev/null
call PUT '/items/_doc/2?refresh=true&filter_path=_index,result' '{"price":"20"}'
call GET '/items-v1/_count?filter_path=count'

echo "--- reindex into an index with a better mapping, then swap the alias"
call PUT /items-v2 '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"price":{"type":"integer"}}}}' >/dev/null
call POST '/_reindex?refresh=true&filter_path=total,created,failures' '{"source":{"index":"items-v1"},"dest":{"index":"items-v2"}}'
call POST /_aliases '{"actions":[{"remove":{"index":"items-v1","alias":"items"}},{"add":{"index":"items-v2","alias":"items"}}]}'
curl -s "$OSURL/_alias/items?filter_path=*.aliases"; echo
call POST '/items/_search?filter_path=hits.hits._source' '{"query":{"range":{"price":{"gte":15}}}}'
for i in events app-v items-v1 items-v2; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done
rm -f /tmp/events.ndjson
```

```text
--- 1000 documents in one _bulk request (NDJSON built with awk)
{"errors":false}
{"count":1000}
--- errors are reported per operation
{"errors":true,"items":[{"index":{"status":201}},{"index":{"status":400,"error":{"type":"mapper_parsing_exception"}}}]}
{"count":1}
--- an alias is a second name for an index
{"_index":"items-v1","result":"created"}
{"count":2}
--- reindex into an index with a better mapping, then swap the alias
{"total":2,"created":2,"failures":[]}
{"acknowledged":true}
{"items-v2":{"aliases":{"items":{}}}}
{"hits":{"hits":[{"_source":{"price":"20"}}]}}
```

### Разбор

- Тело `_bulk` — NDJSON: строка действия, затем строка документа; каждая строка заканчивается переводом строки. Один запрос записал 1000 документов (`errors: false`, `count: 1000`).
- Во втором пакете некорректный документ (`"n": "x"` при типе `long`) получил `400 mapper_parsing_exception`, а корректный — `201`. HTTP-ответ на весь пакет успешен, поэтому признак `errors: true` и статус каждой позиции нужно проверять: в индексе остался 1 документ.
- Запись через псевдоним `items` попала в `items-v1` (`_index: items-v1`), и `count` индекса `items-v1` равен 2.
- `_reindex` перенёс оба документа в `items-v2` (`total: 2, created: 2, failures: []`); строка `"10"` преобразована к числу при записи в поле `integer`.
- Одно действие `_aliases` с `remove` и `add` выполняется атомарно: теперь `items` указывает на `items-v2`, а запрос по диапазону `price >= 15` вернул документ с ценой `20` (источник хранит исходную строку `"20"`).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| загрузка тысяч документов | `_bulk` пакетами (сотни и тысячи документов, подбирается измерением) | одиночные `index` |
| приложение не должно знать версию индекса | псевдоним | обращение к `items-v1` напрямую |
| изменить тип поля | новый индекс + `_reindex` + смена псевдонима | правка отображения на месте (невозможна) |
| видеть новые данные сразу после каждой записи | `refresh=wait_for` для одной записи | `refresh=true` на каждый документ пакета |
| псевдоним на несколько индексов и запись | `is_write_index` на одном индексе | запись без указания |

Сравнение с аналогами: в реляционной базе столбец меняют через `ALTER TABLE` (иногда с блокировкой таблицы), а в OpenSearch тот же результат даёт новый индекс и псевдоним, который заменяет миграцию; для потоковой доставки событий в индекс часто ставят очередь, например [Kafka](../../../kafka/overview.ru.md), с пакетной записью на стороне потребителя.

## Попробуйте сами

1. Выполните `_reindex` из индекса, где `price` равно `"abc"`, в индекс с типом `integer`. Что вернётся?
2. Добавьте один псевдоним к двум индексам и запишите документ через него. Что ответит сервер?
3. Как сделать, чтобы запись через такой псевдоним проходила?

<details>
<summary>Ответы</summary>

1. `total: 1`, `created: 0` и список `failures` с `mapper_parsing_exception` (`number_format_exception` как причина): документы с неподходящим значением не переносятся, поэтому перед переключением псевдонима сверяют `created` и `failures`.
2. Ошибку `no write index is defined for alias [both]…`: при двух индексах записывать неоднозначно.
3. Пометить один индекс записи: в действии `add` указать `"is_write_index": true`; запись пройдёт в этот индекс (проверено запуском).

</details>

## Частые ошибки новичков

- Писать по одному документу.
- Обращаться из приложения напрямую к `items-v1`.
- Ожидать, что `reindex` перенесёт отображение: целевой индекс создают заранее.
- Забыть, что записи, пришедшие во время `reindex`, нужно догнать.

## Итоги

- `_bulk` принимает NDJSON и записывает множество документов одним запросом; успех HTTP не означает успеха каждой операции.
- Пакеты быстрее одиночных запросов; размер подбирают измерением.
- Псевдоним — второе имя индекса, приложение работает с ним, а не с `items-v1`.
- Тип поля меняют новым индексом: `_reindex`, затем атомарная смена псевдонима одним вызовом `_aliases`.
- Перед переключением проверяют `failures` в ответе `_reindex`.

**Дальше:** данные загружены, но порядок в выдаче определяет оценка релевантности. Как её настраивать, — в [модуле 06](../06-relevance-tuning/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы](../01-opensearch-basics/basics.ru.md)

## Источники

- [Bulk API](https://docs.opensearch.org/latest/api-reference/document-apis/bulk/)
- [Index aliases](https://docs.opensearch.org/latest/im-plugin/index-alias/)
- [Reindex data](https://docs.opensearch.org/latest/im-plugin/reindex-data/)
