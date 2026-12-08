---
title: "Elasticsearch и отличия от OpenSearch: экспертная теория"
lang: ru
track: opensearch
kind: module
doc: expert
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Elasticsearch и отличия от OpenSearch: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Оба движка — это распределённый слой над Lucene: [шарды](../07-cluster-and-shards/expert.ru.md), реплики, транзакционный журнал (translog), refresh и слияние сегментов унаследованы от общего кода. Расхождения копятся в слоях выше и в том, какие версии Lucene и настройки по умолчанию используются.

ES|QL не переписывается в Query DSL: у него свой планировщик и вычислительный движок, который обрабатывает данные блоками по колонкам, по возможности перенося фильтры и сортировку в Lucene. Поэтому в ответе есть `columns` и `values`, а не `hits`.

Клиент Elasticsearch 9 отправляет заголовок совместимости `application/vnd.elasticsearch+json; compatible-with=9` и проверяет, что отвечает настоящий Elasticsearch. OpenSearch отклоняет такой `Content-Type` с кодом 406.

Режим `logsdb` сортирует индекс по хосту и времени и применяет специальные кодеки. На лицензии `basic` в проверке `_source` у такого индекса оставался в режиме `STORED`, а не синтетическим.

## Справочник

### Что совпадает

Документы и CRUD, `_bulk`, `_seq_no` и `_primary_term`, типы `text`, `keyword`, числовые, `date`, `nested`, `match_only_text`, анализаторы, Query DSL, агрегации, псевдонимы, компонуемые шаблоны индексов, `_reindex`, ingest-конвейеры, снимки в репозитории, ограничение `from + size` в 10 000.

### Что отличается

| Область | Elasticsearch 9.6 | OpenSearch 3.10 |
|---|---|---|
| Клиент | `elasticsearch`, параметры аргументами | `opensearch-py`, параметры в `body` |
| Язык запросов | Query DSL, ES\|QL, SQL | Query DSL, PPL, SQL |
| Объединение результатов | `retriever` (`rrf`, `linear`) | search pipelines |
| kNN | параметр `knn` | запрос `{"query": {"knn": …}}` |
| Мера близости по умолчанию | косинусная | L2 |
| Вектор в `_source` | исключён | возвращается |
| Жизненный цикл | ILM, DSL (`/_ilm`, `/_lifecycle`) | ISM (`/_plugins/_ism`) |
| Семантическое поле | `semantic_text` | `semantic` и нейронный поиск |
| `logs-*-*` | встроенный data stream | обычный индекс |
| Безопасность | часть бесплатно, часть по подписке | плагин Apache 2.0 |
| Лицензии | `GET /_license` | понятия нет |

### Проверено на лицензии basic

| Возможность | Результат |
|---|---|
| Полнотекстовый поиск, агрегации, ES\|QL, `LOOKUP JOIN` | работает |
| `knn`, `knn` вместе с `query` | работает |
| ILM, data stream lifecycle, failure store | работает |
| TLS, роли, ключи API | работает |
| `retriever` с `rrf` или `linear` | 403 |
| Индексация в `semantic_text` | 403 (inference) |
| Роль с правами на документы или поля | 403 |

### Переход между движками

| Способ | Когда |
|---|---|
| Переиндексация из источника данных | всегда предпочтительна |
| Чтение из старого кластера и `_bulk` в новый | источника нет; нужно остановить запись или догнать изменения |
| `_reindex` из удалённого кластера | прямое подключение разрешено настройкой |
| Восстановление снимка | только в рамках официально поддерживаемых пар версий |

Отображения, шаблоны, политики и клиентский код переносятся отдельно. Обновление внутри Elasticsearch до 9.x идёт через 8.19; минимальная совместимая версия индексов, которую сообщает узел 9.6, — 8.0.0.

## Подвохи

### Оценки BM25 отличаются в 2,2 раза

Тот же документ и тот же запрос: порядок совпадает, числа — нет.

```python
import json
import urllib.error
import urllib.request


def top_score(url):
    def call(method, path, body=None):
        request = urllib.request.Request(url + path, method=method,
            data=json.dumps(body).encode() if body else None,
            headers={"Content-Type": "application/json"})
        return json.load(urllib.request.urlopen(request))

    try:
        call("DELETE", "/demo-score")
    except urllib.error.HTTPError:
        pass
    call("PUT", "/demo-score", {"mappings": {"properties": {"name": {"type": "text"}}}})
    for i, name in enumerate(["wireless mouse", "wired mouse", "wireless keyboard"]):
        call("PUT", f"/demo-score/_doc/{i}?refresh=true", {"name": name})
    return call("POST", "/demo-score/_search",
                {"query": {"match": {"name": "wireless mouse"}}})["hits"]["max_score"]


es_score = top_score("http://localhost:9200")
os_score = top_score("http://localhost:9202")
print(round(es_score, 4), round(os_score, 4), round(es_score / os_score, 2))
```

```text
0.94 0.4273 2.2
```

Для этого примера OpenSearch запущен на порту 9202. Elasticsearch по-прежнему включает в числитель BM25 множитель `k1 + 1` (при `k1 = 1.2` это 2,2), а в OpenSearch 3 он убран. Ранжирование не меняется, но пороги вроде `min_score` и веса при складывании с другими оценками переносить нельзя.

### Клиент Elasticsearch не работает с OpenSearch

```python
from elasticsearch import Elasticsearch, UnsupportedProductError

wrong = Elasticsearch("http://localhost:9202")  # an OpenSearch node
try:
    wrong.info()
except UnsupportedProductError:
    print("UnsupportedProductError")
```

```text
UnsupportedProductError
```

Обратное направление в наших проверках (`info` и простой `search` через `opensearch-py` к Elasticsearch 9.6) проходило, но поддерживаемым не является.

### Документ с ошибкой «успешно» записан

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete_data_stream(name="logs-demo-default")
es.index(index="logs-demo-default", document={"@timestamp": "2026-12-08T10:00:00Z"})
response = es.index(index="logs-demo-default", document={"@timestamp": "yesterday"})
print(response["result"], response.get("failure_store"))
print(response["_index"].startswith(".fs-"))
```

```text
created used
True
```

У потоков `logs-*-*` включён failure store: непринятый документ уходит в него, и клиент получает `created`. Проверяй поле `failure_store` в ответе и следи за этими индексами.

### Срок хранения задан, но не действует

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete_data_stream(name="logs-demo-default")
es.index(index="logs-demo-default", document={"@timestamp": "2026-12-08T10:00:00Z"})
es.indices.put_data_lifecycle(name="logs-demo-default", data_retention="7d")
stream = es.indices.get_data_stream(name="logs-demo-default")["data_streams"][0]
print(stream["lifecycle"]["effective_retention"])
print(stream["next_generation_managed_by"], stream["prefer_ilm"])
```

```text
7d
Index Lifecycle Management True
```

Пока у потока есть ILM-политика и `prefer_ilm: true`, управляет им ILM, а политика `logs` делает только rollover (30 дней или 50 ГБ) и ничего не удаляет. Меняй политику ILM либо отключи `prefer_ilm` и отвяжи политику.

### Многозначное поле в ES|QL даёт null

```python
from elasticsearch import Elasticsearch

es = Elasticsearch("http://localhost:9200")
es.options(ignore_status=404).indices.delete(index="demo-tags")
es.index(index="demo-tags", id="1", document={"sizes": [3, 1, 2]}, refresh=True)
result = es.esql.query(query="""
    FROM demo-tags | EVAL plus_one = sizes + 1, total = MV_SUM(sizes)
    | KEEP sizes, plus_one, total | LIMIT 1""")
print(result["values"][0])
```

```text
[[1, 2, 3], None, 6]
```

Скалярная операция над несколькими значениями возвращает `null` с предупреждением, а не ошибку. Используй функции `MV_*` или `MV_EXPAND`. Порядок значений тоже изменился: они читаются из doc values отсортированными.

### Одни и те же векторы, разные оценки

Для векторов `[1, 0, 0]` и запроса `[1, 0.1, 0]` Elasticsearch вернул оценку `0.9975` (косинусная мера: `(1 + cos) / 2`), а OpenSearch с настройками по умолчанию — `0.9901` (L2: `1 / (1 + d²)`). Меру близости всегда задавай явно.

## Компромиссы и альтернативы

- Elasticsearch против OpenSearch: решают лицензия, нужные платные функции, экосистема (Kibana и решения Elastic) и то, какой управляемый сервис доступен.
- ES|QL удобен для анализа и преобразований, Query DSL — для поиска с тонкой релевантностью и всех возможностей запросов.
- ILM даёт уровни хранения, data stream lifecycle — меньше настроек.
- Для аналитики по большим объёмам событий без полнотекстового поиска часто выгоднее колоночная база вроде [ClickHouse](../../../clickhouse/overview.ru.md).

## Вопросы с собеседований

**1. Как связаны Elasticsearch и OpenSearch?**

<details><summary>Ответ</summary>

OpenSearch — ответвление от Elasticsearch и Kibana 7.10.2, сделанное после смены лицензии в 2021 году. С тех пор это независимые проекты.

</details>

**2. Под какими лицензиями сейчас Elasticsearch?**

<details><summary>Ответ</summary>

Исходный код — на выбор AGPLv3, SSPL или Elastic License 2.0; готовая сборка — под ELv2, часть функций открывается подпиской.

</details>

**3. Можно ли переключить приложение с одного на другой, сменив адрес?**

<details><summary>Ответ</summary>

Нет. Официальные клиенты разные, отличаются API жизненного цикла, векторного поиска, point in time и безопасности, а оценки BM25 различаются в абсолютных значениях.

</details>

**4. Что такое ES|QL и чем отличается от Query DSL?**

<details><summary>Ответ</summary>

Конвейерный язык с отдельным колоночным движком: возвращает таблицу, умеет вычисляемые колонки и соединения со справочниками. Query DSL — JSON-запросы, возвращающие документы с оценками и агрегации.

</details>

**5. Что означают `k` и `num_candidates`?**

<details><summary>Ответ</summary>

`k` — сколько ближайших соседей вернуть; `num_candidates` — сколько кандидатов собрать на каждом шарде при обходе графа. Увеличение второго повышает полноту ценой времени.

</details>

**6. ILM или data stream lifecycle?**

<details><summary>Ответ</summary>

DSL — если нужны только rollover и срок хранения. ILM — если нужны фазы и перемещение по уровням. Если заданы оба и `prefer_ilm: true`, работает ILM.

</details>

**7. Как сделать гибридный поиск без платной подписки?**

<details><summary>Ответ</summary>

Передать `query` и `knn` в одном запросе и подобрать `boost`, или выполнить два запроса и объединить ранги алгоритмом RRF в приложении.

</details>

**8. Что такое failure store?**

<details><summary>Ответ</summary>

Отдельные индексы data stream для документов, которые не удалось принять: например, из-за ошибки отображения. Запись при этом считается успешной, о перенаправлении сообщает поле ответа `failure_store`.

</details>

**9. Как перенести данные из OpenSearch в Elasticsearch?**

<details><summary>Ответ</summary>

Лучше переиндексировать из источника. Иначе — прочитать документы (point in time с `search_after`) и записать `_bulk`, предварительно создав отображения и шаблоны; изменения во время переноса нужно догонять или останавливать запись.

</details>

**10. Какие настройки безопасности действуют по умолчанию в 9.x?**

<details><summary>Ответ</summary>

Аутентификация и TLS включены: нужен HTTPS, доверие к сгенерированному CA и учётные данные или ключ API.

</details>

## Шпаргалка

| Хочу | Elasticsearch |
|---|---|
| Конвейерный запрос | `es.esql.query(query="FROM i \| LIMIT 10")` |
| kNN | `es.search(knn={"field": …, "query_vector": …, "k": 5, "num_candidates": 50})` |
| Вернуть векторы | `source={"exclude_vectors": False}` |
| Срок хранения потока | `es.indices.put_data_lifecycle(name=…, data_retention="7d")` |
| Кто управляет потоком | `next_generation_managed_by` в `get_data_stream` |
| Тип лицензии | `es.license.get()` |
| Point in time | `es.open_point_in_time(index=…, keep_alive="1m")` |

## Связанные материалы

- [Кластер и шарды](../07-cluster-and-shards/expert.ru.md), [производительность](../10-performance/expert.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Elastic: licensing FAQ](https://www.elastic.co/pricing/faq/licensing)
- [Elastic: subscriptions](https://www.elastic.co/subscriptions)
- [Elastic: ES\|QL](https://www.elastic.co/docs/reference/query-languages/esql)
- [Elastic: dense_vector](https://www.elastic.co/docs/reference/elasticsearch/mapping-reference/dense-vector)
- [Elastic: data stream lifecycle](https://www.elastic.co/docs/manage-data/lifecycle/data-stream)
- [Elastic: failure store](https://www.elastic.co/docs/manage-data/data-store/data-streams/failure-store)
- [OpenSearch: documentation](https://docs.opensearch.org/latest/about/)
