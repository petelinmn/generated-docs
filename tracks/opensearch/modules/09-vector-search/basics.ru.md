---
title: "Векторный поиск: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 09-vector-search
part: 2
tags: [vector-search, knn, embeddings, hybrid-search, hnsw]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Векторный поиск: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 06](../06-relevance-tuning/basics.ru.md) пришлось подключать синонимы, чтобы запрос `laptop` нашёл «notebook computer»: поиск по словам не знает смысла. Векторный поиск решает это иначе: модель превращает текст в набор чисел так, что близкие по смыслу тексты оказываются рядом. К концу модуля читатель умеет:

- объяснять, что такое эмбеддинг, вектор и ближайшие соседи (k-NN);
- создать индекс с полем `knn_vector` и найти ближайшие документы;
- различать `k` и `size`, читать оценку близости;
- ограничивать поиск фильтром;
- назвать причины типичных ошибок: размерность, `index.knn`, смена модели.

## Модель: карта смыслов

**Эмбеддинг (embedding)** — массив чисел, который модель строит по тексту или картинке. **Вектор** в этом массиве — точка в многомерном пространстве; **близкие смыслом объекты лежат рядом**, расстояние между точками показывает непохожесть. Аналогия: карта города, на которой кафе стоят рядом с кафе, а склады — рядом со складами; по точке «что-то перекусить» находят ближайшие заведения, даже если слова в их названии другие. **k-NN (k nearest neighbours)** — поиск `k` ближайших точек. Чтобы не сравнивать запрос со всеми векторами, строится граф **HNSW**: поиск быстрый, но приближённый.

```mermaid
flowchart LR
  TXT["text: wireless mouse"] -->|embedding model| V["[0.9, 0.1, 0.0]"]
  Q["query vector [0.85, 0.15, 0.0]"] --> KNN[k-NN over HNSW graph]
  V --> IDX[(knn_vector field)]
  IDX --> KNN
  KNN --> R["nearest documents, score = 1 / (1 + distance²)"]
```

## Идея

Полнотекстовый поиск ищет совпадающие слова. Векторный — близкий смысл: модель превращает текст или картинку в массив чисел (эмбеддинг, embedding), и похожие объекты оказываются рядом. OpenSearch хранит такие векторы и находит ближайшие (k-NN, k nearest neighbours).

Здесь векторы из трёх чисел придуманы руками, чтобы результат был предсказуем и не требовал модели. Настоящие эмбеддинги — сотни и тысячи измерений от обученной модели.

## Индекс

Нужны настройка `index.knn` и поле `knn_vector` с точной размерностью.

```python
from opensearchpy import OpenSearch
from opensearchpy.exceptions import RequestError

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])

docs = [  # id, title, category, price, toy vector: [peripherals-ness, furniture-ness, food-ness]
    ("1", "wireless mouse", "peripherals", 20, [0.9, 0.1, 0.0]),
    ("2", "wired keyboard", "peripherals", 35, [0.7, 0.3, 0.0]),
    ("3", "office chair", "furniture", 120, [0.0, 0.9, 0.1]),
    ("4", "standing desk", "furniture", 300, [0.1, 0.8, 0.2]),
    ("5", "coffee beans", "food", 15, [0.0, 0.1, 0.9]),
    ("6", "mouse pad", "peripherals", 8, [0.8, 0.2, 0.1]),
]

def make(name, method=None):
    field = {"type": "knn_vector", "dimension": 3}
    if method:
        field["method"] = method
    client.indices.create(index=name, body={
        "settings": {"index.knn": True, "number_of_shards": 1, "number_of_replicas": 0},
        "mappings": {"properties": {"title": {"type": "text"}, "category": {"type": "keyword"},
                                    "price": {"type": "integer"}, "v": field}}})
    for i, title, category, price, v in docs:
        client.index(index=name, id=i, body={"title": title, "category": category, "price": price, "v": v})
    client.indices.refresh(index=name)

make("items")

def search(body, index="items", **params):
    r = client.search(index=index, body=body, params=params)
    return [(h["_id"], round(h["_score"], 4)) for h in r["hits"]["hits"]]

Q = [0.85, 0.15, 0.0]          # "something for the computer"

def knn(vector=Q, **kw):
    return {"query": {"knn": {"v": {"vector": vector, **kw}}}}
```

## Поиск ближайших

```python
search(knn(k=3))                     # [('1', 0.995), ('6', 0.9852), ('2', 0.9569)]
search({"size": 2, **knn(k=5)})      # [('1', 0.995), ('6', 0.9852)]
```

`k` — сколько соседей искать, `size` — сколько вернуть. Оценка для метрики по умолчанию (`l2`) равна `1 / (1 + расстояние²)`: чем ближе, тем выше, максимум 1.

## Размерность строгая

```python
try:
    search(knn([1, 0], k=2))
except RequestError as e:
    print(e.error)                   # search_phase_execution_exception: Dimension should be: 3
```

И документ, и запрос должны содержать ровно столько чисел, сколько в mapping. Векторы запроса и документов должны быть от **одной и той же модели**.

## Приближённый поиск

Сравнивать запрос со всеми векторами дорого, поэтому по умолчанию строится граф HNSW: поиск быстрый, но приближённый — изредка пропускает настоящего соседа.

## Сценарий: шесть товаров с векторами из трёх чисел

Векторы придуманы вручную: три числа показывают «похожесть на периферию, мебель, еду». Так результат предсказуем и не нужна модель; реальные эмбеддинги имеют сотни и тысячи измерений. Скрипт создаёт индекс с `index.knn: true` и полем `knn_vector` размерности 3, находит ближайшие к запросу `[0.85, 0.15, 0.0]` («что-то для компьютера»), ограничивает поиск фильтром и показывает две типичные ошибки. Результаты получены на OpenSearch 3.10.1:

`knn.sh`:

```bash
#!/usr/bin/env bash
# k-NN search with hand-made three-dimensional vectors.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'; N='Content-Type: application/x-ndjson'
for i in items plain; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done
curl -s -X PUT "$OSURL/items" -H "$J" -o /dev/null -d '{"settings":{"index.knn":true,"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"title":{"type":"text"},"category":{"type":"keyword"},"price":{"type":"integer"},
 "v":{"type":"knn_vector","dimension":3}}}}'
# toy vector = [peripherals-ness, furniture-ness, food-ness]
curl -s -X POST "$OSURL/_bulk?refresh=true" -H "$N" -o /dev/null --data-binary '{"index":{"_index":"items","_id":"1"}}
{"title":"wireless mouse","category":"peripherals","price":20,"v":[0.9,0.1,0.0]}
{"index":{"_index":"items","_id":"2"}}
{"title":"wired keyboard","category":"peripherals","price":35,"v":[0.7,0.3,0.0]}
{"index":{"_index":"items","_id":"3"}}
{"title":"office chair","category":"furniture","price":120,"v":[0.0,0.9,0.1]}
{"index":{"_index":"items","_id":"4"}}
{"title":"standing desk","category":"furniture","price":300,"v":[0.1,0.8,0.2]}
{"index":{"_index":"items","_id":"5"}}
{"title":"coffee beans","category":"food","price":15,"v":[0.0,0.1,0.9]}
{"index":{"_index":"items","_id":"6"}}
{"title":"mouse pad","category":"peripherals","price":8,"v":[0.8,0.2,0.1]}
'
search() {   # title, body: id=score pairs
  printf '%-28s' "$1"
  curl -s "$OSURL/items/_search?filter_path=hits.hits._id,hits.hits._score,error.reason" -H "$J" -d "$2" |
    grep -oE '"(_id|_score|reason)":("[^"]*"|[0-9.]+)' | tr -d '"' | sed -E 's/_id:/ /; s/_score:/=/' | tr -d '\n' | head -c 150
  echo
}
echo '--- query vector [0.85, 0.15, 0.0]: "something for the computer"'
search "k=3"                    '{"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3}}}}'
search "k=5, size=2"            '{"size":2,"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":5}}}}'
search "k=3 + filter price<=20" '{"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":3,"filter":{"range":{"price":{"lte":20}}}}}}}'
search "furniture only"         '{"query":{"knn":{"v":{"vector":[0.85,0.15,0.0],"k":2,"filter":{"term":{"category":"furniture"}}}}}}'
echo "--- the dimension is strict"
curl -s "$OSURL/items/_search" -H "$J" -d '{"query":{"knn":{"v":{"vector":[1,0],"k":2}}}}' | grep -o 'Query vector has invalid dimension[^"]*' | head -1
echo "--- an index without index.knn"
curl -s -X PUT "$OSURL/plain" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"v":{"type":"knn_vector","dimension":3}}}}'
curl -s -X PUT "$OSURL/plain/_doc/1?refresh=true" -H "$J" -o /dev/null -d '{"v":[1,0,0]}'
curl -s "$OSURL/plain/_search" -H "$J" -d '{"query":{"knn":{"v":{"vector":[1,0,0],"k":1}}}}' | grep -o "Field 'v' is not built for ANN search" | head -1
for i in items plain; do curl -s -X DELETE "$OSURL/$i" >/dev/null; done
```

```text
--- query vector [0.85, 0.15, 0.0]: "something for the computer"
k=3                          1=0.99502486 6=0.9852217 2=0.95693785
k=5, size=2                  1=0.99502486 6=0.9852217
k=3 + filter price<=20       1=0.99502486 6=0.9852217 5=0.39447734
furniture only               4=0.49382713 3=0.43572983
--- the dimension is strict
Query vector has invalid dimension: 2. Dimension should be: 3
--- an index without index.knn
Field 'v' is not built for ANN search
```

### Разбор

- При `k = 3` ближайшие к запросу — «wireless mouse» (1, оценка 0.995), «mouse pad» (6) и «wired keyboard» (2): все из категории `peripherals`, хотя слово «компьютер» в них не встречается. Оценка для метрики по умолчанию — `1 / (1 + расстояние²)`: чем ближе, тем она выше, максимум 1.
- `k` — сколько соседей искать, `size` — сколько вернуть: при `k = 5` и `size = 2` остались два лучших.
- Фильтр `price <= 20` внутри `knn` ограничивает кандидатов до поиска: вместо «wired keyboard» (35) в выдачу попал «coffee beans» (15) с низкой оценкой 0.394. Фильтр не гарантирует осмысленность: если подходящих мало, придут далёкие соседи.
- Фильтр `furniture` вернул документы 4 и 3 с оценками 0.49 и 0.44: они далеки от запроса, но ближе всего среди мебели.
- Ошибки: вектор запроса из 2 чисел отклонён (`Dimension should be: 3`), а индекс без `index.knn` не принимает запрос (`not built for ANN search`).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| поиск по смыслу, перефразированные запросы | k-NN по эмбеддингам | только `match`: не знает синонимов без списка |
| точные термины, артикулы, коды | `match` / `term` | k-NN: может промахнуться на коде |
| лучшее из двух миров | гибридный поиск (текст + векторы, см. [продвинутую теорию](advanced.ru.md)) | один способ |
| рекомендации «похожие товары» | k-NN по векторам товаров | правила по категориям вручную |
| небольшая коллекция, точность важнее скорости | точный перебор (script score) | приближённый граф |

Сравнение с аналогами: векторы умеют хранить и [PostgreSQL](../../../postgresql/overview.ru.md) (расширение pgvector), и специализированные векторные базы; OpenSearch выигрывает, когда нужны вместе полнотекстовый поиск, фильтры и агрегации. Получение эмбеддингов и построение поиска по документам (RAG) описано в [треке LLM](../../../llm/modules/07-rag/overview.ru.md).

## Попробуйте сами

1. Ищите по вектору `[0.0, 0.1, 0.9]` с `k = 1`. Что вернётся и какая оценка?
2. Замените размерность в запросе на 4. Какая ошибка?
3. Почему при смене модели эмбеддингов нужно переиндексировать все документы?

<details>
<summary>Ответы</summary>

1. Документ 5 «coffee beans»: его вектор совпадает с запросом, расстояние 0, оценка `1 / (1 + 0) = 1.0`.
2. `Query vector has invalid dimension: 4. Dimension should be: 3`: размерность в запросе должна совпадать с отображением (как в разборе для 2 чисел).
3. Каждая модель строит собственное пространство: векторы разных моделей несравнимы, поэтому и документы, и запросы должны быть от одной модели.

</details>

## Частые ошибки новичков

- Забыть `index.knn: true`: запрос `knn` отклоняется (`not built for ANN search`).
- Сменить модель, не переиндексировав документы.
- Читать оценку как вероятность или сравнивать её между метриками.

## Итоги

- Эмбеддинг — вектор чисел, близкий по смыслу текст имеет близкий вектор; k-NN находит `k` ближайших.
- Нужны `index.knn: true` и поле `knn_vector` с точной размерностью; запрос должен иметь ту же размерность.
- `k` — число искомых соседей, `size` — число возвращаемых документов; оценка для `l2` — `1 / (1 + расстояние²)`.
- Фильтр внутри `knn` сужает кандидатов, но далёкие соседи всё равно возвращаются, если ближних нет.
- Документы и запросы должны быть от одной модели эмбеддингов; поиск по HNSW приближённый.

**Дальше:** индексы и запросы работают, но медленные запросы и перегруженный кластер нужно уметь диагностировать. Как — в [модуле 10](../10-performance/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Релевантность](../06-relevance-tuning/basics.ru.md)

## Источники

- [Vector search](https://docs.opensearch.org/latest/vector-search/)
- [k-NN vector field type](https://docs.opensearch.org/latest/mappings/supported-field-types/knn-vector/)
