---
title: "Поисковые запросы: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 03-search-queries
part: 1
tags: [query-dsl, full-text-search, bool-query, relevance, bm25, pagination]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Поисковые запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Покупатель вводит «wireless mouse» и ждёт сначала самые подходящие товары, потом остальные; другой хочет только электронику дешевле 60 с остатком на складе. В [модуле 02](../02-mappings-and-analysis/basics.ru.md) текст разбирался на термы, теперь из этих термов строятся запросы. К концу модуля читатель умеет:

- искать по тексту запросами `match`, `match_phrase` и допускать опечатки (`fuzziness`);
- фильтровать точно запросами `term`, `terms`, `range`;
- объединять условия через `bool` и отличать `must` от `filter`;
- сортировать, разбивать на страницы и подсвечивать найденное;
- читать оценку релевантности `_score`.

## Модель: «найти» и «отсеять»

Запрос OpenSearch — JSON на языке **Query DSL**. Условия бывают двух видов: **полнотекстовые** отвечают на вопрос «насколько документ подходит» и дают число `_score` (оценку релевантности), **точные** (`term`, `range`) отвечают «подходит или нет» и оценку не меняют, если стоят в `filter`. Аналогия: в магазине продавец сначала откладывает всё, что не подходит по цене и категории (фильтр), а потом выбирает из оставшегося самое похожее на описание (оценка).

```mermaid
flowchart LR
  Q[bool query] --> M["must: match → affects _score"]
  Q --> F["filter: term, range → yes/no, no score"]
  Q --> N["must_not: excluded"]
  Q --> S["should: bonus to _score"]
  M & F & N & S --> H[hits sorted by _score]
```

## Данные для примеров

```python
from opensearchpy import helpers

client.indices.create(index="shop", body={"settings": {"number_of_shards": 1, "number_of_replicas": 0},
    "mappings": {"properties": {
        "name": {"type": "text", "analyzer": "english", "fields": {"raw": {"type": "keyword"}}},
        "description": {"type": "text", "analyzer": "english"},
        "category": {"type": "keyword"}, "price": {"type": "double"},
        "stock": {"type": "integer"}, "created": {"type": "date"}}}})

rows = [
    ("1", "Wireless Mouse", "Ergonomic wireless mouse with silent buttons", "electronics", 25.0, 10, "2026-01-10"),
    ("2", "Wired Keyboard", "Mechanical keyboard with a wired connection", "electronics", 70.0, 0, "2026-02-05"),
    ("3", "Wireless Keyboard", "Compact keyboard, wireless and quiet", "electronics", 55.0, 3, "2026-03-20"),
    ("4", "Coffee Mug", "Ceramic mug for coffee and tea", "kitchen", 9.5, 100, "2025-12-01"),
    ("5", "Mouse Pad", "Soft pad for your mouse", "accessories", 7.0, 50, "2026-03-01"),
]
fields = ("name", "description", "category", "price", "stock", "created")
helpers.bulk(client, [{"_index": "shop", "_id": i, **dict(zip(fields, rest))} for i, *rest in rows], refresh=True)

def search(**body):
    r = client.search(index="shop", body=body)
    return [(h["_id"], h["_score"] and round(h["_score"], 3)) for h in r["hits"]["hits"]]
```

## Полнотекстовые запросы

```python
search(query={"match": {"name": "wireless mouse"}})
# [('1', 0.796), ('3', 0.398), ('5', 0.398)]            any of the words
search(query={"match": {"name": {"query": "wireless mouse", "operator": "and"}}})
# [('1', 0.796)]                                        all words
search(query={"match": {"name": "keyboards"}})
# [('2', 0.398), ('3', 0.398)]                          stemmed
search(query={"match_phrase": {"description": "wireless mouse"}})
# [('1', 0.738)]                                        words in order
search(query={"match_phrase": {"description": {"query": "mouse silent", "slop": 1}}})
# [('1', 0.604)]                                        one gap allowed; with slop 0: []
search(query={"multi_match": {"query": "mouse", "fields": ["name^3", "description"]}})
# [('1', 1.194), ('5', 1.194)]                          name weighs three times more
search(query={"match": {"name": {"query": "keybord", "fuzziness": "AUTO"}}})
# [('2', 0.341), ('3', 0.341)]                          typo tolerated
```

## Запросы уровня термов

```python
search(query={"term": {"category": "kitchen"}})                      # [('4', 1.0)]
search(query={"term": {"name": "Wireless"}})                         # []  text is lowercased in the index
search(query={"terms": {"category": ["kitchen", "accessories"]}})    # ids 4, 5
search(query={"range": {"price": {"gte": 25, "lt": 70}}})            # ids 1, 3
search(query={"range": {"created": {"gte": "2026-03-01||-1M", "lt": "2026-03-01"}}})  # id 2
search(query={"prefix": {"name.raw": "Wire"}})                       # ids 1, 2, 3
search(query={"wildcard": {"name.raw": "*Key*"}})                    # ids 2, 3
search(query={"ids": {"values": ["2", "4"]}})                        # ids 2, 4
```

## Объединение: `bool`

| Раздел | Должно совпасть | Влияет на `_score` |
|---|---|---|
| `must` | да | да |
| `filter` | да | нет |
| `should` | зависит от `minimum_should_match` | да |
| `must_not` | не должно | нет |

```python
search(query={"bool": {"must": [{"match": {"description": "keyboard"}}],
    "filter": [{"term": {"category": "electronics"}}, {"range": {"stock": {"gt": 0}}}]}})
# [('3', 0.406)]
search(query={"bool": {"filter": [{"term": {"category": "electronics"}}]}})     # ids 1, 2, 3 with score 0.0
search(query={"bool": {"must_not": [{"term": {"category": "electronics"}}]}})   # ids 4, 5 with score 0.0
```

## Сортировка, поля и страницы

```python
search(sort=[{"price": "asc"}])                  # ids 5, 4, 1, 3, 2; _score is None
search(sort=[{"name.raw": "desc"}], size=3)      # ids 1, 3, 2
search(**{"from": 2, "size": 2, "sort": [{"price": "asc"}]})   # ids 1, 3
```

По умолчанию результаты упорядочены по `_score`, возвращается 10 документов. При сортировке по полю оценка не вычисляется.

## Подсветка и выбор полей

```python
r = client.search(index="shop", body={"query": {"match": {"description": "mouse"}},
    "_source": ["name", "price"], "highlight": {"fields": {"description": {}}}})
# highlights: 'Soft pad for your <em>mouse</em>',
#             'Ergonomic wireless <em>mouse</em> with silent buttons'
```

## Сценарий: поиск по каталогу из пяти товаров

Скрипт создаёт индекс `shop` с отображением из модуля 02, загружает пять товаров пакетом и выполняет серию запросов. Функция `search` печатает пары `идентификатор=оценка` в порядке выдачи. Результаты получены на OpenSearch 3.10.1:

`q.sh`:

```bash
#!/usr/bin/env bash
# Search queries over a small product index. Prints "id=score" for every hit.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
curl -s -X DELETE "$OSURL/shop" >/dev/null
curl -s -X PUT "$OSURL/shop" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},
 "description":{"type":"text","analyzer":"english"},"category":{"type":"keyword"},
 "price":{"type":"double"},"stock":{"type":"integer"}}}}'
curl -s -X POST "$OSURL/_bulk?refresh=true" -H 'Content-Type: application/x-ndjson' -o /dev/null --data-binary '{"index":{"_index":"shop","_id":"1"}}
{"name":"Wireless Mouse","description":"Ergonomic wireless mouse with silent buttons","category":"electronics","price":25.0,"stock":10}
{"index":{"_index":"shop","_id":"2"}}
{"name":"Wired Keyboard","description":"Mechanical keyboard with a wired connection","category":"electronics","price":70.0,"stock":0}
{"index":{"_index":"shop","_id":"3"}}
{"name":"Wireless Keyboard","description":"Compact keyboard, wireless and quiet","category":"electronics","price":55.0,"stock":3}
{"index":{"_index":"shop","_id":"4"}}
{"name":"Coffee Mug","description":"Ceramic mug for coffee and tea","category":"kitchen","price":9.5,"stock":100}
{"index":{"_index":"shop","_id":"5"}}
{"name":"Mouse Pad","description":"Soft pad for your mouse","category":"accessories","price":7.0,"stock":50}
'
# search <title> <json body>: id=score pairs in result order
search() {
  printf '%-34s' "$1"
  curl -s "$OSURL/shop/_search?filter_path=hits.hits._id,hits.hits._score" -H "$J" -d "$2" |
    grep -oE '"_(id|score)":("[0-9]+"|[0-9.]+|null)' | tr -d '"' | sed -E 's/_id:/ /; s/_score:/=/' | tr -d '\n'
  echo
}
search "match: any word"          '{"query":{"match":{"name":"wireless mouse"}}}'
search "match: all words"         '{"query":{"match":{"name":{"query":"wireless mouse","operator":"and"}}}}'
search "match: plural (stemming)" '{"query":{"match":{"name":"keyboards"}}}'
search "match_phrase"             '{"query":{"match_phrase":{"description":"wireless mouse"}}}'
search "match: typo, fuzziness"   '{"query":{"match":{"name":{"query":"keybord","fuzziness":"AUTO"}}}}'
search "term on keyword"          '{"query":{"term":{"category":"kitchen"}}}'
search "term on text, wrong case" '{"query":{"term":{"name":"Wireless"}}}'
search "range on price"           '{"query":{"range":{"price":{"gte":25,"lt":70}}}}'
search "must + filter"            '{"query":{"bool":{"must":[{"match":{"description":"keyboard"}}],"filter":[{"term":{"category":"electronics"}},{"range":{"stock":{"gt":0}}}]}}}'
search "filter only"              '{"query":{"bool":{"filter":[{"term":{"category":"electronics"}}]}}}'
search "sort by price"            '{"sort":[{"price":"asc"}]}'
search "page 2 (from 2, size 2)"  '{"from":2,"size":2,"sort":[{"price":"asc"}]}'
echo "--- highlight"
curl -s "$OSURL/shop/_search?filter_path=hits.hits.highlight" -H "$J" -d '{"query":{"match":{"description":"mouse"}},"highlight":{"fields":{"description":{}}}}'; echo
curl -s -X DELETE "$OSURL/shop" >/dev/null
```

```text
match: any word                    1=0.7958806 3=0.3979403 5=0.3979403
match: all words                   1=0.7958806
match: plural (stemming)           2=0.3979403 3=0.3979403
match_phrase                       1=0.73834705
match: typo, fuzziness             2=0.3410917 3=0.3410917
term on keyword                    4=1.0
term on text, wrong case          
range on price                     1=1.0 3=1.0
must + filter                      3=0.40584642
filter only                        1=0.0 2=0.0 3=0.0
sort by price                      5=null 4=null 1=null 3=null 2=null
page 2 (from 2, size 2)            1=null 3=null
--- highlight
{"hits":{"hits":[{"highlight":{"description":["Soft pad for your <em>mouse</em>"]}},{"highlight":{"description":["Ergonomic wireless <em>mouse</em> with silent buttons"]}}]}}
```

### Разбор

- `match` по `wireless mouse` ищет **любое** из слов: документ 1 содержит оба слова и получил максимальную оценку 0.796, документы 3 и 5 — по одному слову (0.398). С `operator: and` остался только документ 1.
- `keyboards` нашёл документы 2 и 3: английский анализатор привёл слово к основе (`keyboard`).
- `match_phrase` требует слова подряд и в порядке: найден только документ 1. С `slop: 1` допускается одно слово между «mouse» и «silent» (при `slop: 0` результат пуст).
- `fuzziness: AUTO` допускает опечатку: `keybord` нашёл документы 2 и 3 с более низкой оценкой (0.341).
- `term` по `keyword` нашёл `kitchen`, а `term` по `text`-полю со словом `Wireless` не нашёл ничего: в индексе термы в нижнем регистре.
- `range` по цене — 25 включительно, 70 исключительно: документы 1 и 3, оценка `1.0` одинакова, так как это точное условие.
- В `bool` `must` с `match` даёт оценку (0.406), а `filter` по категории и остатку только отбирает: документ 2 с `stock = 0` отброшен. Запрос из одних `filter` возвращает оценку `0.0`, а при сортировке по полю оценка отсутствует (`null`).
- `from: 2, size: 2` пропустил два первых по цене документа и вернул следующие два (1 и 3). Подсветка обернула найденное слово в `<em>`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| поиск по словам с ранжированием | `match`, `multi_match` | `term`: не анализирует запрос |
| точная фраза | `match_phrase` | `match` с `operator: and` (порядок не важен) |
| опечатки | `fuzziness: AUTO` | точные запросы |
| категория, статус, диапазон цен | `filter` с `term` и `range` | `must`: считает ненужную оценку |
| исключить товары | `must_not` | фильтрация на стороне приложения |
| глубокие страницы | `search_after` (см. [продвинутую теорию](advanced.ru.md)) | большой `from` |

Сравнение с аналогами: SQL-запрос `WHERE name LIKE '%mouse%' AND price < 60` возвращает совпадения без порядка по близости, а `bool` с `must` и `filter` ранжирует найденное. Ту же задачу с готовой подсказкой «возможно, вы имели в виду» решают [Elasticsearch](../15-elasticsearch/basics.ru.md) и полнотекстовый поиск [PostgreSQL](../../../postgresql/overview.ru.md), но с меньшим набором возможностей ранжирования.

## Попробуйте сами

1. Выполните `match` по `name` для `wireless keyboard` с `operator: and`. Какие документы вернутся?
2. Что вернёт `bool` с одним `must_not` по категории `electronics`, и какая у результатов оценка?
3. Как изменится результат `match_phrase` по `description` для `mouse silent` при `slop: 0` и `slop: 1`?

<details>
<summary>Ответы</summary>

1. Только документ 3 (оценка 0.796): «Wireless Keyboard» содержит оба слова.
2. Документы 4 и 5 с оценкой `0.0`: `must_not` только исключает.
3. При `slop: 0` — пусто (слова не стоят рядом), при `slop: 1` — документ 1 (оценка 0.604). Все ответы проверены запуском.

</details>

## Частые ошибки новичков

- `term` по `text`-полю.
- Все условия в `must`, включая точные фильтры.
- Путать порядок слов: `match` не учитывает его, `match_phrase` учитывает.
- Листать далеко через `from`.

## Итоги

- `match` разбирает запрос анализатором и ранжирует по `_score`; `match_phrase` требует порядок слов, `fuzziness` терпит опечатки.
- `term`, `terms`, `range` — точные условия для `keyword`, чисел и дат; по `text`-полю `term` не найдёт слово с заглавной буквы.
- `bool`: `must` и `should` влияют на оценку, `filter` и `must_not` только отбирают; точные условия кладут в `filter`.
- Сортировка по полю отключает оценку (`_score = null`); страницы — `from` и `size`.
- Подсветка `highlight` возвращает фрагменты с найденными словами в `<em>`.

**Дальше:** запросы находят документы, а как посчитать, сколько товаров в каждой категории и какая средняя цена? Для этого служат агрегации — [модуль 04](../04-aggregations/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Отображения и анализ](../02-mappings-and-analysis/basics.ru.md)

## Источники

- [Query DSL](https://opensearch.org/docs/latest/query-dsl/)
- [Boolean query](https://opensearch.org/docs/latest/query-dsl/compound/bool/)
- [Match query](https://opensearch.org/docs/latest/query-dsl/full-text/match/)
