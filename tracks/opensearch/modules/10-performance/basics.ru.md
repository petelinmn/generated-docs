---
title: "Производительность: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-24
---

# Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Поиск работает, но на миллионах документов запросы замедляются, ответы становятся тяжёлыми, а глубокие страницы вовсе не открываются. В [модуле 03](../03-search-queries/basics.ru.md) условия делились на `must` и `filter`, а в [модуле 07](../07-cluster-and-shards/basics.ru.md) данные раскладывались по шардам. Теперь речь о том, как не делать лишней работы в каждом запросе. К концу модуля читатель умеет:

- переносить точные условия в `filter` и понимать, что при этом не считается;
- уменьшать ответ (`_source`, `docvalue_fields`);
- управлять подсчётом общего числа совпадений (`track_total_hits`);
- понимать предел `from + size` и листать глубоко через `search_after`.

## Модель: не делать лишнего

Время запроса складывается из поиска совпадений, подсчёта оценок, сортировки, сбора полей и передачи ответа по сети. Каждая из этих частей поддаётся настройке. **Контекст фильтра (filter context)** отвечает только «подходит или нет»: оценка не считается, а результат можно кэшировать. **Постраничная выдача** требует от каждого шарда собрать `from + size` лучших документов, поэтому глубокие страницы дороги, и OpenSearch ограничивает `from + size` значением `10000`. Аналогия: библиотекарь, которого просят «страницу 5000 из каталога»: проще продолжить с последней карточки, чем отсчитывать пять тысяч заново.

```mermaid
flowchart LR
  Q[query] --> F["filter: match yes/no, cacheable"]
  Q --> S["must: score every match"]
  F --> C[collect top from+size per shard]
  S --> C
  C --> R["response: _source or only needed fields"]
```

## Фильтры вместо оценки

```console
GET /events/_search
{
  "size": 1,
  "query": {
    "bool": {
      "filter": [
        {
          "term": {
            "status": "error"
          }
        }
      ]
    }
  },
  "_source": [
    "user",
    "ms"
  ]
}
```

```json
{
  "hits": {
    "total": {
      "value": 2000,
      "relation": "eq"
    },
    "max_score": 0.0,
    "hits": [
      {
        "_index": "events",
        "_id": "0",
        "_score": 0.0,
        "_source": {
          "ms": 0,
          "user": "u0"
        }
      }
    ]
  }
}
```

В контексте `filter` оценка не считается (`0.0`), а результат фильтра может кэшироваться.

## Объём ответа

```python
full = client.search(index="events", body={"size": 100})
slim = client.search(index="events", body={"size": 100, "_source": False, "docvalue_fields": ["user"]})
print(len(json.dumps(full["hits"])), len(json.dumps(slim["hits"])))
print(slim["hits"]["hits"][0]["fields"])
```

```text
16474 7954
{'user': ['u0']}
```

`_source: false` с `docvalue_fields` возвращает только нужное: здесь ответ примерно вдвое меньше, а на больших документах разница больше.

## Сколько всего найдено

```python
for track in (None, True, False):
    body = {"size": 0} if track is None else {"size": 0, "track_total_hits": track}
    print(track, client.search(index="events", body=body)["hits"].get("total"))
```

```text
None {'value': 10000, 'relation': 'gte'}
True {'value': 20000, 'relation': 'eq'}
False None
```

По умолчанию точный счёт останавливается на 10 000 (`relation: gte`). Точное число и полный отказ от счёта задаёт `track_total_hits`.

## Постраничность

```python
from opensearchpy.exceptions import RequestError

try:
    client.search(index="events", body={"from": 10000, "size": 10})
except RequestError as e:
    print(e.status_code, e.info["error"]["root_cause"][0]["reason"][:96])
```

```text
400 Result window is too large, from + size must be less than or equal to: [10000] but was [10010]. 
```

```python
body = {"size": 3, "sort": [{"ts": "asc"}, {"user": "asc"}, {"ms": "asc"}], "_source": False}
first = client.search(index="events", body=body)["hits"]["hits"]
second = client.search(index="events", body={**body, "search_after": first[-1]["sort"]})["hits"]["hits"]
print([h["_id"] for h in first])
print([h["_id"] for h in second])
```

```text
['0', '17500', '14000']
['10500', '7000', '3500']
```

`search_after` продолжает с последнего значения сортировки и не копит пропущенные документы. Порядок должен быть однозначным; для неизменной картины во время листания используют point in time.

## Сценарий: 20 000 событий и четыре приёма

Скрипт загружает 20 000 событий (каждое десятое — `error`), затем сравнивает `must` и `filter`, размер ответа с полным `_source` и с одним полем из doc values, способы подсчёта числа совпадений, глубокую страницу через `from` и листание через `search_after`. Размер ответа измерен в байтах и зависит от данных. Результаты получены на OpenSearch 3.10.1:

`perf.sh`:

```bash
#!/usr/bin/env bash
# Cheap queries: filters, response size, total hits and deep pagination on 20000 events.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'; N='Content-Type: application/x-ndjson'
curl -s -X DELETE "$OSURL/events" >/dev/null
curl -s -X PUT "$OSURL/events" -H "$J" -o /dev/null -d '{"settings":{"number_of_shards":1,"number_of_replicas":0},
 "mappings":{"properties":{"ts":{"type":"long"},"user":{"type":"keyword"},"status":{"type":"keyword"},"ms":{"type":"integer"}}}}'
awk 'BEGIN{for(i=0;i<20000;i++) printf "{\"index\":{\"_index\":\"events\",\"_id\":\"%d\"}}\n{\"ts\":%d,\"user\":\"u%d\",\"status\":\"%s\",\"ms\":%d}\n", i, i, i%50, (i%10==0?"error":"ok"), i%900}' > /tmp/events10.ndjson
curl -s -X POST "$OSURL/_bulk?refresh=true&filter_path=errors" -H "$N" --data-binary @/tmp/events10.ndjson; echo
rm -f /tmp/events10.ndjson
s() { curl -s "$OSURL/events/_search$1" -H "$J" -d "$2"; }

echo "--- must scores, filter does not"
s '?filter_path=hits.total.value,hits.hits._score' '{"size":1,"query":{"bool":{"must":[{"term":{"status":"error"}}]}}}'; echo
s '?filter_path=hits.total.value,hits.hits._score' '{"size":1,"query":{"bool":{"filter":[{"term":{"status":"error"}}]}}}'; echo

echo "--- size of a response in bytes: full _source vs one doc value"
echo -n "full:  "; s '' '{"size":100}' | wc -c
echo -n "slim:  "; s '' '{"size":100,"_source":false,"docvalue_fields":["user"]}' | wc -c

echo "--- how many matched"
echo -n "default:              "; s '?filter_path=hits.total' '{"size":0}'; echo
echo -n "track_total_hits true:  "; s '?filter_path=hits.total' '{"size":0,"track_total_hits":true}'; echo
echo -n "track_total_hits false: "; s '?filter_path=hits.total' '{"size":0,"track_total_hits":false}'; echo

echo "--- deep pagination with from"
s '' '{"from":10000,"size":10}' | grep -o 'Result window is too large[^"]*' | head -1

echo "--- search_after"
body='"size":3,"sort":[{"ts":"asc"}],"_source":false'
echo -n "page 1: "; s '?filter_path=hits.hits._id,hits.hits.sort' "{$body}"; echo
echo -n "page 2: "; s '?filter_path=hits.hits._id,hits.hits.sort' "{$body,\"search_after\":[2]}"; echo
curl -s -X DELETE "$OSURL/events" >/dev/null
```

```text
{"errors":false}
--- must scores, filter does not
{"hits":{"total":{"value":2000},"hits":[{"_score":1.0}]}}
{"hits":{"total":{"value":2000},"hits":[{"_score":0.0}]}}
--- size of a response in bytes: full _source vs one doc value
full:  10043
slim:  7133
--- how many matched
default:              {"hits":{"total":{"value":10000,"relation":"gte"}}}
track_total_hits true:  {"hits":{"total":{"value":20000,"relation":"eq"}}}
track_total_hits false: {}
--- deep pagination with from
Result window is too large, from + size must be less than or equal to: [10000] but was [10010]. See the scroll api for a more efficient way to request large data sets. This limit can be set by changing the [index.max_result_window] index level setting.
--- search_after
page 1: {"hits":{"hits":[{"_id":"0","sort":[0]},{"_id":"1","sort":[1]},{"_id":"2","sort":[2]}]}}
page 2: {"hits":{"hits":[{"_id":"3","sort":[3]},{"_id":"4","sort":[4]},{"_id":"5","sort":[5]}]}}
```

### Разбор

- Один и тот же отбор (`status = error`, 2000 документов) в `must` даёт `_score: 1.0`, а в `filter` — `0.0`: оценка не считалась. Когда ранжирование не нужно, условие кладут в `filter`.
- Ответ на 100 документов с полным `_source` — 10 044 байта, с `_source: false` и одним полем из `docvalue_fields` — 7 134: поля нужно запрашивать по необходимости, а на больших документах разница заметнее.
- По умолчанию точный счёт останавливается на 10 000 (`"relation": "gte"`: «не менее»). `track_total_hits: true` даёт точные 20 000 за дополнительную работу, `false` вовсе отказывается от счёта (в ответе нет `total`).
- `from: 10000, size: 10` отклонён: `from + size` не больше `index.max_result_window` (10 000 по умолчанию).
- `search_after` продолжает с последнего значения сортировки: вторая страница начинается с документа 3 после значения `2`. Порядок сортировки должен быть однозначным (для неповторяющихся значений — как здесь по `ts`; иначе добавляют второе поле).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| точные условия: статус, категория, диапазон | `filter` | `must`: считает ненужную оценку |
| лёгкий ответ | `_source` с перечнем полей, `docvalue_fields` | полный `_source` по умолчанию |
| нужна только сумма или список | `size: 0` с агрегациями | выгрузка документов |
| бесконечная лента, выгрузка по порядку | `search_after` (с point in time) | `from` с большим значением |
| точное число найденных нужно пользователю | `track_total_hits: true` | значение по умолчанию |
| число не нужно | `track_total_hits: false` | подсчёт на каждый запрос |

Сравнение с аналогами: в реляционной базе глубокие страницы через `OFFSET` тоже дорожают (см. [PostgreSQL: производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/basics.ru.md)), а постраничная навигация по ключу (`WHERE id > last`) аналогична `search_after`. Стоимость хранения и метрики кластера — в [модуле 12](../12-monitoring-and-snapshots/basics.ru.md).

## Попробуйте сами

1. Выполните `_search` с `size: 0` и `track_total_hits: 100`. Что вернётся?
2. Почему `search_after` второй страницы использует значение `sort` последнего документа, а не номер страницы?
3. Почему в сценарии все документы `must`-запроса получили одинаковую оценку `1.0`?

<details>
<summary>Ответы</summary>

1. Счёт останавливается на 100: `total` будет `{"value": 100, "relation": "gte"}` (проверено запуском).
2. Сервер не хранит позицию курсора: каждая страница — новый запрос, которому нужно знать, откуда продолжать, и значение сортировки однозначно задаёт это место без пропуска `from` документов.
3. Условие `term` по полю `keyword` — точное совпадение: все найденные документы одинаково подходят. Разные оценки дали бы `match` по `text`-полю и BM25 ([модуль 06](../06-relevance-tuning/basics.ru.md)).

</details>

## Итоги

- Точные условия кладут в `filter`: оценка не считается, результат кэшируется.
- Ответ уменьшают перечнем полей и `docvalue_fields`; агрегациям достаточно `size: 0`.
- Точный подсчёт совпадений по умолчанию ограничен 10 000; `track_total_hits` настраивает порог или отключает подсчёт.
- `from + size` не больше `index.max_result_window`; глубокие страницы листают через `search_after` с однозначной сортировкой.
- Скорость сначала измеряют, а потом оптимизируют.

**Дальше:** запросы оптимизированы. Теперь нужно защитить доступ к данным: аутентификация, роли и шифрование — в [модуле 11](../11-security/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- модуль 12 дорожной карты (Мониторинг и резервные копии)
- [PostgreSQL: производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)

## Источники

- [Query and filter context](https://docs.opensearch.org/latest/query-dsl/query-filter-context/)
- [Paginate results](https://docs.opensearch.org/latest/search-plugins/searching-data/paginate/)
- [Profile API](https://docs.opensearch.org/latest/api-reference/search-apis/profile/)
- [Index request cache](https://docs.opensearch.org/latest/search-plugins/caching/request-cache/)
- [Search shard slow logs](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/logs/)
- [Tuning for indexing speed](https://docs.opensearch.org/latest/tuning-your-cluster/performance/)
