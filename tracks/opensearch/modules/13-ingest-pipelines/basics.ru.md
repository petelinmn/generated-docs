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
updated: 2026-12-07
---

# Приём данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Конвейер для строк вида «IP метод путь статус миллисекунды».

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
