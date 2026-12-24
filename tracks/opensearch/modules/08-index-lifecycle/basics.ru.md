---
title: "Жизненный цикл индексов: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 08-index-lifecycle
part: 2
tags: [index-lifecycle, data-stream, ism, retention, rollover]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Жизненный цикл индексов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Логи и метрики только прибывают: через год их миллиарды, а нужны последние недели. В [модуле 05](../05-indexing-at-scale/basics.ru.md) индексы заменялись псевдонимом вручную; для потока событий это нужно делать автоматически и без потерь. К концу модуля читатель умеет:

- объяснять, зачем данные хранят в череде индексов, а не в одном;
- создать поток данных (data stream) через шаблон индекса;
- выполнить rollover и понять, в какой индекс попадает новая запись;
- назвать операции, запрещённые для потока, и причины;
- удалять старые данные целыми индексами.

## Модель: журнал с сменными тетрадями

**Поток данных (data stream)** — одно имя для записи и поиска, за которым скрыта череда **backing-индексов**. Аналогия: бухгалтерский журнал, в который записывают в текущую тетрадь, а старые тетради убирают в архив и со временем выбрасывают целиком, не вырывая листы. **Rollover** — создание новой текущей тетради; после него запись идёт в новый индекс, а чтение — по всем. Удаление индекса почти мгновенно, а удаление миллионов документов `_delete_by_query` создаёт нагрузку на диск и сегменты.

```mermaid
flowchart LR
  APP[Logger] -->|"POST logs-app/_doc"| DS{{data stream logs-app}}
  DS -->|write| W[".ds-logs-app-000002 (write index)"]
  DS -.->|read| O[".ds-logs-app-000001 (old)"]
  DS -.->|read| W
  O -->|delete when old| X[removed]
```

## Зачем это

Логи и метрики только прибывают, а нужны недавние. Удалять документы по одному дорого, удалить целый индекс — дёшево. Поэтому данные пишут в череду индексов: новый создаётся по расписанию или размеру, старые переводятся в более дешёвое состояние и удаляются.

## Data stream

Поток данных (data stream) — одно имя над скрытыми backing-индексами. Запись идёт в последний, поиск — по всем. Ему нужен шаблон с `data_stream`, а каждому документу — поле `@timestamp`.

```python
from opensearchpy import OpenSearch
from opensearchpy.exceptions import RequestError

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])

def api(method, path, body=None, **params):
    return client.transport.perform_request(method, path, body=body, params=params)

api("PUT", "/_index_template/logs", {"index_patterns": ["logs-app*"], "data_stream": {}, "priority": 100,
    "template": {"settings": {"number_of_shards": 1, "number_of_replicas": 0}}})

client.index(index="logs-app", body={"@timestamp": "2026-11-25T10:00:00Z", "msg": "start"},
             params={"refresh": "true"})["_index"]        # '.ds-logs-app-000001'
```

```python
ds = api("GET", "/_data_stream/logs-app")["data_streams"][0]
ds["generation"], [i["index_name"] for i in ds["indices"]]    # (1, ['.ds-logs-app-000001'])

api("POST", "/logs-app/_rollover")["new_index"]               # '.ds-logs-app-000002'
client.index(index="logs-app", body={"@timestamp": "2020-01-01T00:00:00Z", "msg": "late"},
             params={"refresh": "true"})["_index"]            # '.ds-logs-app-000002'
client.count(index="logs-app")["count"]                       # 2
```

Документ с датой 2020 года попал в новый индекс: выбирается всегда текущий индекс записи, а не «подходящий по дате».

## Что запрещено

```python
def refused(call):
    try:
        call()
    except RequestError as e:
        return e.error

refused(lambda: client.index(index="logs-app", body={"msg": "no time"}))
# 'mapper_parsing_exception'
refused(lambda: client.index(index="logs-app", id="1", body={"@timestamp": "2026-11-25T10:00:00Z"}))
# 'illegal_argument_exception'    only op_type=create is allowed
client.create(index="logs-app", id="1", body={"@timestamp": "2026-11-25T10:00:00Z"}, params={"refresh": "true"})["result"]
# 'created'
refused(lambda: client.delete(index="logs-app", id="1"))
# 'illegal_argument_exception'
refused(lambda: client.indices.delete(index=".ds-logs-app-000002"))
# 'illegal_argument_exception'    the write index cannot be deleted
```

Поток рассчитан на добавление. Если данные часто меняются по `_id`, берите обычный индекс.

## Удаление старого

```python
api("DELETE", "/_data_stream/logs-app")       # the stream and all its backing indices
```

Вручную удаляют и отдельные старые backing-индексы. Автоматически это делает ISM — [следующий уровень](advanced.ru.md).

## Сценарий: поток логов, rollover и запреты

Скрипт создаёт шаблон индекса с `data_stream`, первой записью порождает поток `logs-app`, делает rollover, пишет документ со старой датой, проверяет запрещённые операции и удаляет backing-индекс и поток. Функция `errtype` показывает тип ошибки ответа. Результаты получены на OpenSearch 3.10.1:

`ds.sh`:

```bash
#!/usr/bin/env bash
# A data stream: backing indexes, rollover and what is not allowed.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
errtype() { grep -o '"type":"[a-z_]*"' | head -1; }   # first error type of a reply
curl -s -X DELETE "$OSURL/_data_stream/logs-app" >/dev/null
curl -s -X DELETE "$OSURL/_index_template/logs" >/dev/null

echo "--- a template with data_stream turns the first write into a stream"
call PUT /_index_template/logs '{"index_patterns":["logs-app*"],"data_stream":{},"priority":100,"template":{"settings":{"number_of_shards":1,"number_of_replicas":0}}}'
call POST '/logs-app/_doc?refresh=true&filter_path=_index,result' '{"@timestamp":"2026-11-25T10:00:00Z","msg":"start"}'
call GET '/_data_stream/logs-app?filter_path=data_streams.generation,data_streams.indices.index_name'

echo "--- rollover starts a new backing index; a late document goes to the newest one"
call POST '/logs-app/_rollover?filter_path=old_index,new_index'
call POST '/logs-app/_doc?refresh=true&filter_path=_index' '{"@timestamp":"2020-01-01T00:00:00Z","msg":"late"}'
call GET '/logs-app/_count?filter_path=count'

echo "--- what is refused"
echo -n "no @timestamp:        "; curl -s -X POST "$OSURL/logs-app/_doc" -H "$J" -d '{"msg":"no time"}' | errtype
echo -n "index with an id:     "; curl -s -X PUT "$OSURL/logs-app/_doc/1" -H "$J" -d '{"@timestamp":"2026-11-25T10:00:00Z"}' | errtype
echo -n "create with an id:    "; curl -s -X PUT "$OSURL/logs-app/_create/1?refresh=true&filter_path=result" -H "$J" -d '{"@timestamp":"2026-11-25T10:00:00Z"}'; echo
echo -n "delete by id:         "; curl -s -X DELETE "$OSURL/logs-app/_doc/1" | errtype
echo -n "delete the write index: "; curl -s -X DELETE "$OSURL/.ds-logs-app-000002" | errtype

echo "--- deleting an old backing index is allowed"
call DELETE /.ds-logs-app-000001
call GET '/logs-app/_count?filter_path=count'
echo "--- deleting the stream removes all its indexes"
call DELETE /_data_stream/logs-app
curl -s -o /dev/null -w 'HTTP %{http_code}\n' "$OSURL/.ds-logs-app-000002"
curl -s -X DELETE "$OSURL/_index_template/logs" >/dev/null
```

```text
--- a template with data_stream turns the first write into a stream
{"acknowledged":true}
{"_index":".ds-logs-app-000001","result":"created"}
{"data_streams":[{"indices":[{"index_name":".ds-logs-app-000001"}],"generation":1}]}
--- rollover starts a new backing index; a late document goes to the newest one
{"old_index":".ds-logs-app-000001","new_index":".ds-logs-app-000002"}
{"_index":".ds-logs-app-000002"}
{"count":2}
--- what is refused
no @timestamp:        "type":"mapper_parsing_exception"
index with an id:     "type":"illegal_argument_exception"
create with an id:    {"result":"created"}
delete by id:         "type":"illegal_argument_exception"
delete the write index: "type":"illegal_argument_exception"
--- deleting an old backing index is allowed
{"acknowledged":true}
{"count":2}
--- deleting the stream removes all its indexes
{"acknowledged":true}
HTTP 404
```

### Разбор

- Шаблон с `"data_stream": {}` для имён `logs-app*` превращает первую запись в создание потока: документ попал в скрытый индекс `.ds-logs-app-000001`, поколение (`generation`) равно 1.
- `_rollover` создал `.ds-logs-app-000002`. Документ с датой 2020 года ушёл в **новый** индекс: пишут всегда в текущий индекс записи, а не в «подходящий по времени». `_count` по потоку — 2: поиск идёт по всем backing-индексам.
- Запрещено: запись без `@timestamp` (`mapper_parsing_exception`), `index` с `_id` (разрешён только `create`), удаление документа по `_id` и удаление текущего индекса записи. Поток рассчитан на добавление, а не на изменение.
- Старый backing-индекс удалить можно: `_count` стал 2, потому что исчез документ `start`, а остались `late` и документ `1`.
- `DELETE /_data_stream/logs-app` удаляет поток со всеми индексами (`.ds-logs-app-000002` — `HTTP 404`).

## Когда что использовать

| Данные | Подходит | Не подходит, лучше |
|---|---|---|
| логи, метрики, события — только добавление | data stream | один растущий индекс |
| документы часто меняются по `_id` | обычный индекс с псевдонимом | data stream: запрещены `index` и `delete` по `_id` |
| очистка по возрасту | удаление backing-индексов (вручную или ISM) | `_delete_by_query` |
| небольшой объём логов | один индекс на месяц | индекс на каждый день: сотни крошечных шардов |
| автоматический rollover и удаление | политика ISM ([продвинутая теория](advanced.ru.md)) | ручные команды по расписанию |

Сравнение с аналогами: [Elasticsearch](../15-elasticsearch/basics.ru.md) имеет похожий механизм с ILM вместо ISM; в [ClickHouse](../../../clickhouse/overview.ru.md) за хранение по срокам отвечают TTL и секции; в [PostgreSQL](../../../postgresql/modules/10-partitioning/basics.ru.md) для той же цели служит секционирование с удалением секций.

## Попробуйте сами

1. Запишите в поток документ с `_create` и `_id`, затем повторите тот же `_create`. Что ответит сервер?
2. Почему документ с датой 2020 года не попал в старый индекс?
3. Какой командой удалить весь поток?

<details>
<summary>Ответы</summary>

1. Первый запрос — `created`, повторный вернёт конфликт версий `409` (`_create` не заменяет существующий документ, как в [модуле 01](../01-opensearch-basics/basics.ru.md)). Для потока допустим только `create`.
2. Запись всегда идёт в текущий индекс записи (последний backing-индекс); дата документа на выбор индекса не влияет.
3. `DELETE /_data_stream/logs-app`; шаблон удаляется отдельно (`DELETE /_index_template/logs`).

</details>

## Частые ошибки новичков

- Чистить логи через `_delete_by_query` вместо удаления индексов.
- Забыть `@timestamp` в отправителе логов.
- Заводить индекс на каждый день при малом объёме: получаются сотни крошечных шардов.

## Итоги

- Данные логов хранят в череде индексов: старые удаляют целиком, а не документами.
- Поток данных — одно имя над backing-индексами; запись идёт в последний, поиск — по всем; нужен шаблон с `data_stream` и поле `@timestamp`.
- Rollover создаёт новый индекс записи; дата документа не влияет на выбор индекса.
- В потоке запрещены `index` с `_id`, `delete` по `_id` и удаление текущего индекса записи; допустим `create`.
- Автоматизируют rollover и удаление политиками ISM.

**Дальше:** индексы с текстом ищут по словам. Поиск по смыслу, когда запрос и документ не обязаны содержать одинаковые слова, — в [модуле 09](../09-vector-search/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Индексация: шаблоны, псевдонимы, rollover](../05-indexing-at-scale/basics.ru.md)

## Источники

- [Data streams](https://docs.opensearch.org/latest/im-plugin/data-streams/)
