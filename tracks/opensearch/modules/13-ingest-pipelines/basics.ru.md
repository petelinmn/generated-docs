---
title: "Приём данных: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-24
---

# Приём данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 05](../05-indexing-at-scale/basics.ru.md) данные загружались пакетами уже в нужном виде. Реальные логи приходят строками вида `10.0.0.7 POST /api/orders 500 840`, и перед записью из них надо вытащить поля, привести типы и добавить служебные значения. Для этого служит конвейер приёма. К концу модуля читатель умеет:

- создавать конвейер из процессоров `grok`, `lowercase`, `set`, `remove`;
- проверять конвейер на примерах без записи (`_simulate`);
- записывать документы через конвейер параметром `pipeline`;
- обрабатывать ошибки разбора через `on_failure`;
- понимать, чем конвейер приёма отличается от сбора данных внешним агентом.

## Модель: сборочная линия

**Конвейер приёма (ingest pipeline)** — последовательность **процессоров**, которые преобразуют документ на узле до его записи в индекс. Аналогия: сборочная линия на складе: посылка проходит станции — распаковка, маркировка, взвешивание — и только потом попадает на полку. **Grok** — процессор, который по шаблону вырезает из строки именованные поля (`%{IP:client}`). Если станция не справилась (строка не подошла), документ по умолчанию отклоняется целиком, а `on_failure` позволяет отметить ошибку и оставить документ.

```mermaid
flowchart LR
  L["10.0.0.7 POST /api/orders 500 840"] --> G[grok: client, method, path, status, ms]
  G --> LC[lowercase: method]
  LC --> S["set: env = dev"]
  S --> R[remove: message]
  R --> IDX[(index logs)]
  G -.->|no match| F["error 400 or on_failure"]
```

## Создание конвейера

```console
PUT /_ingest/pipeline/access
{
  "description": "parse access lines",
  "processors": [
    {
      "grok": {
        "field": "message",
        "patterns": [
          "%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"
        ]
      }
    },
    {
      "lowercase": {
        "field": "method"
      }
    },
    {
      "set": {
        "field": "env",
        "value": "dev"
      }
    },
    {
      "remove": {
        "field": "message"
      }
    }
  ]
}
```

```json
{
  "acknowledged": true
}
```

## Проверка через simulate

```console
POST /_ingest/pipeline/access/_simulate
{
  "docs": [
    {
      "_source": {
        "message": "10.0.0.5 GET /api/items 200 12"
      }
    },
    {
      "_source": {
        "message": "garbage"
      }
    }
  ]
}
```

```json
{
  "docs": [
    {
      "_source": {
        "path": "/api/items",
        "method": "get",
        "ms": 12,
        "client": "10.0.0.5",
        "env": "dev",
        "status": 200
      }
    },
    {
      "error": "illegal_argument_exception",
      "reason": "Provided Grok expressions do not match field value: [garbage]"
    }
  ]
}
```

Второй документ не подошёл под шаблон grok — ошибка видна до записи данных.

## Использование

```python
client.index(index="logs", body={"message": "10.0.0.7 POST /api/orders 500 840"}, params={"pipeline": "access"}, refresh=True)
doc = client.search(index="logs")["hits"]["hits"][0]["_source"]
print(sorted(doc.items()))
```

```text
[('client', '10.0.0.7'), ('env', 'dev'), ('method', 'post'), ('ms', 840), ('path', '/api/orders'), ('status', 500)]
```

Поля `status` и `ms` стали числами благодаря `:int` в шаблоне, а исходная строка удалена.

## Сценарий: разбор строк журнала доступа

Скрипт создаёт конвейер `access`, проверяет его через `_simulate` на корректной и испорченной строках, записывает документ через параметр `pipeline`, показывает отказ при нераспознанной строке и конвейер `access-safe` с `on_failure`. В ответе `_simulate` оставлены только нужные поля. Результаты получены на OpenSearch 3.10.1:

`ing.sh`:

```bash
#!/usr/bin/env bash
# An ingest pipeline: grok, lowercase, set, remove; simulate first, then use it.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
call DELETE /logs >/dev/null; call DELETE /_ingest/pipeline/access >/dev/null

echo "--- create the pipeline"
call PUT /_ingest/pipeline/access '{"description":"parse access lines","processors":[
  {"grok":{"field":"message","patterns":["%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"]}},
  {"lowercase":{"field":"method"}},
  {"set":{"field":"env","value":"dev"}},
  {"remove":{"field":"message"}}]}'

echo "--- simulate: a good line and a broken one"
call POST '/_ingest/pipeline/access/_simulate?filter_path=docs.doc._source,docs.error.reason' '{"docs":[{"_source":{"message":"10.0.0.5 GET /api/items 200 12"}},{"_source":{"message":"garbage"}}]}'

echo "--- index through the pipeline"
call PUT '/logs/_doc/1?pipeline=access&refresh=true&filter_path=result' '{"message":"10.0.0.7 POST /api/orders 500 840"}'
call GET '/logs/_doc/1?filter_path=_source'
echo "--- a broken line is rejected, nothing is written"
curl -s -o /dev/null -w 'HTTP %{http_code}\n' -X PUT "$OSURL/logs/_doc/2?pipeline=access" -H "$J" -d '{"message":"garbage"}'
call GET '/logs/_count?filter_path=count'

echo "--- on_failure: keep the document and mark the error"
call PUT /_ingest/pipeline/access-safe '{"processors":[
  {"grok":{"field":"message","patterns":["%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"],
           "on_failure":[{"set":{"field":"parse_error","value":"{{_ingest.on_failure_message}}"}}]}}]}'
call PUT '/logs/_doc/3?pipeline=access-safe&refresh=true&filter_path=result' '{"message":"garbage"}'
call GET '/logs/_doc/3?filter_path=_source'
call DELETE /logs >/dev/null; call DELETE /_ingest/pipeline/access >/dev/null; call DELETE /_ingest/pipeline/access-safe >/dev/null
```

```text
--- create the pipeline
{"acknowledged":true}
--- simulate: a good line and a broken one
{"docs":[{"doc":{"_source":{"path":"/api/items","method":"get","ms":12,"client":"10.0.0.5","env":"dev","status":200}}},{"error":{"reason":"Provided Grok expressions do not match field value: [garbage]"}}]}
--- index through the pipeline
{"result":"created"}
{"_source":{"path":"/api/orders","method":"post","ms":840,"client":"10.0.0.7","env":"dev","status":500}}
--- a broken line is rejected, nothing is written
HTTP 400
{"count":1}
--- on_failure: keep the document and mark the error
{"acknowledged":true}
{"result":"created"}
{"_source":{"message":"garbage","parse_error":"Provided Grok expressions do not match field value: [garbage]"}}
```

### Разбор

- Конвейер из четырёх процессоров: `grok` вырезал `client`, `method`, `path`, `status`, `ms`; `lowercase` привёл метод к нижнему регистру; `set` добавил `env: dev`; `remove` убрал исходную строку `message`.
- `_simulate` проверил конвейер без записи: первая строка разобрана (`status` и `ms` стали числами благодаря `:int`), на второй — ошибка «Provided Grok expressions do not match field value: [garbage]». Ошибка видна до записи данных.
- Через параметр `pipeline` документ записан уже обработанным: в индексе нет `message`, а `method` равен `post`.
- Испорченная строка с `pipeline=access` отклонена целиком (`HTTP 400`), поэтому `_count` остался 1.
- В конвейере `access-safe` ошибка перехвачена блоком `on_failure`: документ сохранён с исходным `message` и полем `parse_error` с текстом ошибки (`{{_ingest.on_failure_message}}`). Такие документы позже находят поиском по `parse_error` и разбирают.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| простая обработка при записи: разбор строки, переименование, тип | ingest-конвейер | обработка в каждом приложении по-своему |
| нужно проверить обработку заранее | `_simulate` | запись пробных документов в рабочий индекс |
| нельзя терять документы из-за ошибки разбора | `on_failure` с полем ошибки | конвейер без обработки ошибок |
| тяжёлое преобразование, буферизация, несколько источников | внешний сборщик (Data Prepper, Logstash; см. [продвинутую теорию](advanced.ru.md)) | тяжёлая нагрузка на узлы данных |
| доставка событий с гарантиями | очередь ([Kafka](../../../kafka/overview.ru.md)) перед индексом | прямая запись из приложения |

Сравнение с аналогами: в [Elasticsearch](../15-elasticsearch/basics.ru.md) есть такие же ingest-конвейеры и grok; в [ClickHouse](../../../clickhouse/overview.ru.md) преобразование делают в материализованных представлениях, а в [PostgreSQL](../../../postgresql/overview.ru.md) — в триггерах или при загрузке (`COPY` + SQL). Готовая цепочка сбора логов описана в рецепте [Аналитика логов](../../recipes/log-analytics/overview.ru.md).

## Попробуйте сами

1. Уберите из конвейера `remove` и запишите документ. Что изменится в `_source`?
2. Запишите строку `10.0.0.7 POST /api/orders 500` (без времени) через `access`. Что произойдёт?
3. Чем `_simulate` полезнее пробной записи?

<details>
<summary>Ответы</summary>

1. В документе останется исходная строка `message` рядом с разобранными полями.
2. Шаблон не совпадает, документ отклоняется с `HTTP 400` и текстом `Provided Grok expressions do not match field value`, как для строки `garbage`.
3. `_simulate` не записывает данные и показывает результат каждого документа, включая ошибки, поэтому конвейер отлаживают без мусора в индексе.

</details>

## Итоги

- Конвейер приёма — последовательность процессоров, выполняемая на узле до записи документа.
- `grok` вырезает поля по шаблону, `:int` приводит тип; `lowercase`, `set`, `remove` дополняют.
- `_simulate` проверяет конвейер на примерах без записи, `?pipeline=` подключает его при записи.
- Нераспознанная строка по умолчанию отклоняется целиком; `on_failure` сохраняет документ с описанием ошибки.
- Тяжёлую обработку и несколько источников выносят во внешний сборщик.

**Дальше:** OpenSearch редко живёт один: чаще его запускают в Kubernetes. Как это делается и что важно учесть, — в [модуле 14](../14-kubernetes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [08 · Жизненный цикл индексов](../../modules/08-index-lifecycle/overview.ru.md)
- [02 · Отображения и анализ](../../modules/02-mappings-and-analysis/overview.ru.md)
- [Аналитика логов](../../recipes/log-analytics/overview.ru.md)

## Источники

- [Ingest pipelines](https://docs.opensearch.org/latest/ingest-pipelines/)
- [Ingest processors](https://docs.opensearch.org/latest/ingest-pipelines/processors/index-processors/)
- [Handling pipeline failures](https://docs.opensearch.org/latest/ingest-pipelines/pipeline-failures/)
- [Search pipelines](https://docs.opensearch.org/latest/search-plugins/search-pipelines/index/)
- [Data Prepper](https://docs.opensearch.org/latest/data-prepper/)
