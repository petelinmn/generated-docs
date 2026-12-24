---
title: "Релевантность: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 06-relevance-tuning
part: 2
tags: [relevance, bm25, boosting, function-score, synonyms]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Релевантность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 03](../03-search-queries/basics.ru.md) запросы возвращали документы с оценкой `_score`, но почему первым идёт именно этот документ? Покупатель ожидает, что свежая и точная статья окажется выше длинной случайной. Модуль объясняет, как считается оценка и чем её можно управлять. К концу модуля читатель умеет:

- объяснять, от чего зависит оценка BM25: редкость слова, частота в поле и длина поля;
- искать сразу по нескольким полям и выбирать между `best_fields`, `most_fields` и `tie_breaker`;
- усиливать поле (`title^5`) и поднимать или понижать документы (`should` с `boost`, `boosting`);
- подключать синонимы при поиске;
- не сравнивать оценки разных запросов между собой.

## Модель: судейская оценка с весами

**Релевантность (relevance)** — насколько документ соответствует запросу. OpenSearch считает её по формуле **BM25**: слово ценнее, если оно **редкое** в индексе (idf), встречается в поле **чаще**, но с насыщением (повтор десятый раз почти не добавляет), и если поле **короче** среднего. Аналогия: жюри ставит баллы, и совпадение в заголовке весит больше, чем в тексте. Настройка релевантности — это изменение весов так, чтобы порядок совпал с ожиданиями пользователей.

```mermaid
flowchart LR
  T["term frequency in field (saturates)"] --> S[BM25 score]
  I["rarity of the term (idf)"] --> S
  L["field length vs average"] --> S
  S --> B["boost: title^5, should, boosting"]
  B --> R[final _score → order]
```

## Данные для примеров

```python
from opensearchpy import helpers

client.indices.create(index="art", body={
    "settings": {"number_of_shards": 1, "number_of_replicas": 0, "analysis": {
        "filter": {"syn": {"type": "synonym_graph", "synonyms": ["laptop, notebook computer", "mice => mouse"]}},
        "analyzer": {"search_syn": {"type": "custom", "tokenizer": "standard", "filter": ["lowercase", "syn"]}}}},
    "mappings": {"properties": {"title": {"type": "text", "search_analyzer": "search_syn"},
        "body": {"type": "text"}, "views": {"type": "integer"}, "published": {"type": "date"}}}})
rows = [
    ("1", "Search engines", "search search search", 10, "2026-11-01"),
    ("2", "Search", "a very long article about many things where search appears just once among lots of other words here", 1000, "2026-06-01"),
    ("3", "Cooking", "search for the best recipe", 5000, "2025-01-01"),
    ("4", "Laptop review", "the laptop is fine", 50, "2026-11-20"),
    ("5", "Notebook computer deals", "cheap notebook computer", 70, "2026-10-01"),
    ("6", "Paper notebook", "a notebook for writing", 20, "2026-10-01"),
    ("7", "Mouse guide", "choose a mouse", 30, "2026-09-01"),
]
fields = ("title", "body", "views", "published")
helpers.bulk(client, [{"_index": "art", "_id": i, **dict(zip(fields, rest))} for i, *rest in rows], refresh=True)

def search(query, **extra):
    r = client.search(index="art", body={"query": query, **extra})
    return [(h["_id"], round(h["_score"], 3)) for h in r["hits"]["hits"]]

body_q = {"match": {"body": "search"}}
```

## BM25

```python
search(body_q)      # [('1', 0.657), ('3', 0.396), ('2', 0.2)]
```

Документ 1 первый: слово встречается трижды в коротком поле. Документ 2 последний: одно вхождение в длинном поле. Три фактора: редкость терма (idf), частота с насыщением и длина поля относительно средней.

## Несколько полей

```python
base = {"query": "search", "fields": ["title", "body"]}
search({"multi_match": base})                              # [('1', 0.657), ('2', 0.652), ('3', 0.396)]  best_fields
search({"multi_match": {**base, "type": "most_fields"}})   # [('1', 1.17), ('2', 0.852), ('3', 0.396)]
search({"multi_match": {**base, "tie_breaker": 0.3}})      # [('1', 0.811), ('2', 0.712), ('3', 0.396)]
search({"multi_match": {**base, "fields": ["title^5", "body"]}})  # [('2', 3.259), ('1', 2.563), ('3', 0.396)]
```

| `type` | Как складывает оценки |
|---|---|
| `best_fields` (по умолчанию) | берёт лучшее поле; `tie_breaker` добавляет долю остальных |
| `most_fields` | суммирует поля |
| `cross_fields` | рассматривает поля как одно |

`title^5` умножает вклад заголовка на 5 — и порядок первых двух документов меняется.

## Повысить или понизить

```python
search({"bool": {"must": body_q, "should": {"range": {"published": {"gte": "2026-10-01", "boost": 2}}}}})
# [('1', 2.657), ('3', 0.396), ('2', 0.2)]     fresh documents get a bonus
search({"boosting": {"positive": body_q, "negative": {"match": {"body": "recipe"}}, "negative_boost": 0.1}})
# [('1', 0.657), ('2', 0.2), ('3', 0.04)]      pushed down, not removed
```

## Сценарий: семь статей и несколько способов ранжирования

Скрипт создаёт индекс `art` с анализатором синонимов для поиска по заголовку (`laptop` ↔ `notebook computer`, `mice` → `mouse`), загружает семь статей и выполняет запросы с разными настройками. Функция `search` печатает пары `идентификатор=оценка`. В конце показано, из чего состоит оценка документа 1. Результаты получены на OpenSearch 3.10.1:

`rel.sh`:

```bash
#!/usr/bin/env bash
# Relevance: BM25, multi_match, boosts and synonyms. Prints "id=score" for each hit.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
curl -s -X DELETE "$OSURL/art" >/dev/null
curl -s -X PUT "$OSURL/art" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0,"analysis":{
  "filter":{"syn":{"type":"synonym_graph","synonyms":["laptop, notebook computer","mice => mouse"]}},
  "analyzer":{"search_syn":{"type":"custom","tokenizer":"standard","filter":["lowercase","syn"]}}}},
 "mappings":{"properties":{"title":{"type":"text","search_analyzer":"search_syn"},"body":{"type":"text"},
  "views":{"type":"integer"},"published":{"type":"date"}}}}'
curl -s -X POST "$OSURL/_bulk?refresh=true" -H 'Content-Type: application/x-ndjson' -o /dev/null --data-binary '{"index":{"_index":"art","_id":"1"}}
{"title":"Search engines","body":"search search search","views":10,"published":"2026-11-01"}
{"index":{"_index":"art","_id":"2"}}
{"title":"Search","body":"a very long article about many things where search appears just once among lots of other words here","views":1000,"published":"2026-06-01"}
{"index":{"_index":"art","_id":"3"}}
{"title":"Cooking","body":"search for the best recipe","views":5000,"published":"2025-01-01"}
{"index":{"_index":"art","_id":"4"}}
{"title":"Laptop review","body":"the laptop is fine","views":50,"published":"2026-11-20"}
{"index":{"_index":"art","_id":"5"}}
{"title":"Notebook computer deals","body":"cheap notebook computer","views":70,"published":"2026-10-01"}
{"index":{"_index":"art","_id":"6"}}
{"title":"Paper notebook","body":"a notebook for writing","views":20,"published":"2026-10-01"}
{"index":{"_index":"art","_id":"7"}}
{"title":"Mouse guide","body":"choose a mouse","views":30,"published":"2026-09-01"}
'
search() {
  printf '%-30s' "$1"
  curl -s "$OSURL/art/_search?filter_path=hits.hits._id,hits.hits._score" -H "$J" -d "$2" |
    grep -oE '"_(id|score)":("[0-9]+"|[0-9.]+)' | tr -d '"' | sed -E 's/_id:/ /; s/_score:/=/' | tr -d '\n'
  echo
}
echo "--- BM25 on one field"
search "match body: search"        '{"query":{"match":{"body":"search"}}}'
echo "--- several fields"
search "best_fields"               '{"query":{"multi_match":{"query":"search","fields":["title","body"]}}}'
search "most_fields"               '{"query":{"multi_match":{"query":"search","fields":["title","body"],"type":"most_fields"}}}'
search "best_fields, tie_breaker"  '{"query":{"multi_match":{"query":"search","fields":["title","body"],"tie_breaker":0.3}}}'
search "title^5"                   '{"query":{"multi_match":{"query":"search","fields":["title^5","body"]}}}'
echo "--- raise and lower"
search "should + boost (fresh)"    '{"query":{"bool":{"must":{"match":{"body":"search"}},"should":{"range":{"published":{"gte":"2026-10-01","boost":2}}}}}}'
search "boosting (demote recipe)"  '{"query":{"boosting":{"positive":{"match":{"body":"search"}},"negative":{"match":{"body":"recipe"}},"negative_boost":0.1}}}'
echo "--- synonyms applied at search time"
search "title: laptop"             '{"query":{"match":{"title":"laptop"}}}'
search "title: mice"               '{"query":{"match":{"title":"mice"}}}'
echo "--- why a document scored: explain for id 1"
curl -s "$OSURL/art/_explain/1" -H "$J" -d '{"query":{"match":{"body":"search"}}}' | grep -oE '"description":"(weight\([^"]*\)|idf[^"]*|tf[^"]*)"' | head -4
curl -s -X DELETE "$OSURL/art" >/dev/null
```

```text
--- BM25 on one field
match body: search             1=0.65739846 3=0.39601368 2=0.19992226
--- several fields
best_fields                    1=0.65739846 2=0.6517655 3=0.39601368
most_fields                    1=1.1699734 2=0.8516878 3=0.39601368
best_fields, tie_breaker       1=0.81117094 2=0.7117422 3=0.39601368
title^5                        2=3.2588277 1=2.5628746 3=0.39601368
--- raise and lower
should + boost (fresh)         1=2.6573985 3=0.39601368 2=0.19992226
boosting (demote recipe)       1=0.65739846 2=0.19992226 3=0.039601367
--- synonyms applied at search time
title: laptop                  5=1.0302417 4=0.7376845
title: mice                    7=0.7376845
--- why a document scored: explain for id 1
"description":"idf, computed as log(1 + (N - n + 0.5) / (n + 0.5)) from:"
"description":"tf, computed as freq / (freq + k1 * (1 - b + b * dl / avgdl)) from:"
```

### Разбор

- В `match` по полю `body` первым идёт документ 1 (0.657): слово встречается трижды в коротком поле. Документ 2 с одним вхождением в длинном поле — последний (0.200). Объяснение (`_explain`) показывает компоненты `idf` и `tf`; в `tf` входит длина поля `dl` относительно средней `avgdl`.
- `multi_match` по `title` и `body`: `best_fields` берёт лучшее поле (документ 2 близко к документу 1: 0.652 против 0.657), `most_fields` суммирует поля (1.170 у документа 1), `tie_breaker: 0.3` добавляет долю худшего поля.
- `title^5` умножает вклад заголовка на 5: документ 2, у которого слово `Search` — весь заголовок, обогнал документ 1 (3.259 против 2.563).
- `should` с `boost` добавил документу 1 бонус за свежесть (0.657 → 2.657), остальные остались на местах. `boosting` понизил документ 3 из-за слова `recipe` (0.396 → 0.040), но не убрал его из выдачи, в отличие от `must_not`.
- Синонимы при поиске: запрос `laptop` по заголовку нашёл документ 5 «Notebook computer deals» (многословный синоним) и документ 4; `mice` превратилось в `mouse` и нашло документ 7. Документ 6 «Paper notebook» не найден: слово `notebook` само по себе не синоним `laptop`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| заголовок важнее текста | `multi_match` с `title^N` | одно поле с конкатенацией |
| поля — разные формулировки одного смысла | `most_fields` | `best_fields` |
| свежие материалы выше | `should` с `range` и `boost` | сортировка по дате (отключает оценку) |
| нежелательное опустить, не убирая | `boosting` | `must_not` |
| разные слова с одним смыслом | синонимы в `search_analyzer` | перечислять слова в запросе вручную |
| учесть поведение пользователей | `function_score` (см. [продвинутую теорию](advanced.ru.md)) | подбор весов по одному запросу |

Сравнение с аналогами: в полнотекстовом поиске [PostgreSQL](../../../postgresql/overview.ru.md) ранжирование (`ts_rank`) проще и без настройки полей по весам в одном запросе, а [Elasticsearch](../15-elasticsearch/basics.ru.md) использует ту же формулу BM25 с теми же `boost` и `function_score`. Векторный поиск ([модуль 09](../09-vector-search/basics.ru.md)) ранжирует по смыслу, а не по словам.

## Попробуйте сами

1. Измените `title^5` на `title^1`: как изменится порядок документов 1 и 2?
2. Что произойдёт с документом 3, если вместо `boosting` взять `must_not` по слову `recipe`?
3. Почему нельзя сравнивать `_score` одного запроса с `_score` другого?

<details>
<summary>Ответы</summary>

1. Порядок станет как у обычного `best_fields` (1 выше 2: 0.657 против 0.652), потому что вес заголовка перестаёт превалировать.
2. Он исчезнет из выдачи: `must_not` исключает документ, а `boosting` лишь снижает оценку (с 0.396 до 0.040).
3. Оценка зависит от статистики индекса и от формы запроса и не нормирована, поэтому имеет смысл только внутри одной выдачи.

</details>

## Частые ошибки новичков

- Сравнивать `_score` разных запросов: оценка не нормирована.
- Исключать нежелательное через `must_not`, когда нужно лишь понизить.
- Подбирать веса по одному запросу.

## Итоги

- Оценка BM25 зависит от редкости слова, частоты в поле с насыщением и длины поля.
- `multi_match`: `best_fields` берёт лучшее поле, `most_fields` суммирует, `tie_breaker` добавляет долю остальных; `^N` усиливает поле.
- `should` с `boost` поднимает, `boosting` понижает без исключения, `must_not` исключает.
- Синонимы задают в анализаторе поиска (`search_analyzer`), не меняя индекс.
- Оценки разных запросов не сопоставимы; подбирать веса нужно по набору запросов, а не по одному.

**Дальше:** запросы и ранжирование работают на одном узле. Как индекс распределяется по узлам и что происходит при отказе, — в [модуле 07](../07-cluster-and-shards/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Поисковые запросы](../03-search-queries/expert.ru.md)

## Источники

- [Multi-match query](https://docs.opensearch.org/latest/query-dsl/full-text/multi-match/)
- [Boosting query](https://docs.opensearch.org/latest/query-dsl/compound/boosting/)
