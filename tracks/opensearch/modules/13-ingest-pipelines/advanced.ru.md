---
title: "Приём данных: продвинутая теория"
lang: ru
track: opensearch
kind: module
doc: advanced
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Приём данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Что происходит при ошибке

```python
from opensearchpy.exceptions import RequestError

try:
    client.index(index="logs", body={"message": "garbage"}, params={"pipeline": "access"})
except RequestError as e:
    print(e.status_code, e.info["error"]["type"])
```

```text
400 illegal_argument_exception
```

```python
body = [{"index": {}}, {"message": "10.0.0.1 GET /a 200 1"}, {"index": {}}, {"message": "garbage"}]
r = client.bulk(body=body, index="logs", params={"pipeline": "access"})
print("errors:", r["errors"], [i["index"]["status"] for i in r["items"]])
```

```text
errors: True [201, 400]
```

В bulk ошибка одного документа не отменяет остальные: проверяйте `errors` и статусы элементов.

## on_failure

```python
client.ingest.put_pipeline(id="safe", body={"processors": [
    {"grok": {"field": "message", "patterns": ["%{IP:client}"]}}],
    "on_failure": [{"set": {"field": "_index", "value": "logs-failed"}},
                   {"set": {"field": "error", "value": "{{ _ingest.on_failure_message }}"}}]})
r = client.index(index="logs", body={"message": "garbage"}, params={"pipeline": "safe"}, refresh=True)
print(r["_index"])
print(client.search(index="logs-failed")["hits"]["hits"][0]["_source"]["error"][:60])
```

```text
logs-failed
Provided Grok expressions do not match field value: [garbage
```

Документ не потерян: он записан в отдельный индекс с причиной. `on_failure` можно задать и у отдельного процессора, а `ignore_failure: true` просто пропускает его.

## Условия и скрипты

```console
POST /_ingest/pipeline/_simulate
{
  "pipeline": {
    "processors": [
      {
        "set": {
          "field": "level",
          "value": "error",
          "if": "ctx.status != null && ctx.status >= 500"
        }
      },
      {
        "drop": {
          "if": "ctx.path == '/health'"
        }
      },
      {
        "script": {
          "source": "ctx.slow = ctx.ms > params.limit",
          "params": {
            "limit": 500
          }
        }
      }
    ]
  },
  "docs": [
    {
      "_source": {
        "status": 503,
        "path": "/a",
        "ms": 900
      }
    },
    {
      "_source": {
        "status": 200,
        "path": "/health",
        "ms": 1
      }
    }
  ]
}
```

```json
{
  "docs": [
    {
      "path": "/a",
      "slow": true,
      "level": "error",
      "ms": 900,
      "status": 503
    },
    null
  ]
}
```

`drop` отбрасывает документ целиком (в ответе `null`). Скрипты на Painless мощны, но дороже готовых процессоров.

## Конвейер по умолчанию

```python
client.indices.create(index="app", body={"settings": {"index.default_pipeline": "access", "number_of_replicas": 0}})
client.index(index="app", body={"message": "10.0.0.9 GET /x 404 3"}, refresh=True)
print(client.search(index="app")["hits"]["hits"][0]["_source"]["status"])
client.index(index="app", body={"message": "raw"}, params={"pipeline": "_none"}, refresh=True)
print(client.count(index="app")["count"])
```

```text
404
2
```

`index.default_pipeline` применяется, если запрос не указал свой; `_none` отключает его. `index.final_pipeline` выполняется всегда последним и не отключается запросом.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
