---
title: "OpenSearch Dashboards: базовая теория"
lang: ru
track: opensearch
kind: library
doc: basics
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# OpenSearch Dashboards: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Запуск и основные разделы.

## Запуск и проверка

Команды запуска — в [обзоре](overview.ru.md). Только для локального обучения: защита отключена.

```python
import json
import urllib.request

BASE = "http://localhost:5601"


def call(method, path, body=None):
    request = urllib.request.Request(BASE + path, method=method,
                                     data=None if body is None else json.dumps(body).encode(),
                                     headers={"osd-xsrf": "true", "Content-Type": "application/json"})
    with urllib.request.urlopen(request) as response:
        return response.read().decode()


status = json.loads(call("GET", "/api/status"))
print(status["version"]["number"], status["status"]["overall"]["state"])
```

```text
3.10.0 green
```

Состояние доступно по `/api/status`; интерфейс — по `http://localhost:5601`.

## Dev Tools

Консоль принимает те же запросы, что показаны во всём треке:

```console
GET web-logs/_search
{"query": {"range": {"status": {"gte": 500}}}}
```

Ctrl+Enter (на macOS Cmd+Enter) выполняет запрос под курсором, есть автодополнение и форматирование. Под капотом консоль пересылает запрос через сервер Dashboards:

```python
print(call("POST", "/api/console/proxy?path=web-logs/_count&method=GET"))
```

```text
{"count":4,"_shards":{"total":1,"successful":1,"skipped":0,"failed":0}}
```

Поэтому права в консоли — это права вошедшего пользователя.

> ⚠️ Проверить: 

## Index pattern и Discover

Index pattern (в интерфейсе — Dashboards Management) задаёт, какие индексы читать и какое поле считать временем. Его можно создать и через API:

```python
created = json.loads(call("POST", "/api/saved_objects/index-pattern/web?overwrite=true",
                          {"attributes": {"title": "web-*", "timeFieldName": "@timestamp"}}))
print(created["type"], created["id"], created["attributes"]["title"])
```

```text
index-pattern web web-*
```

В Discover выбирают pattern и интервал времени, фильтруют строкой DQL (`status >= 500 and path: "/api/orders"`) и выбирают колонки. Пустой Discover чаще всего означает слишком узкий интервал времени.

> ⚠️ Проверить: 

## Визуализации и дашборды

| Что нужно увидеть | Визуализация | Агрегация под ней |
|---|---|---|
| Ошибки во времени | линия или столбцы | `date_histogram` |
| Самые частые пути | таблица или горизонтальные столбцы | `terms` |
| Одно число | Metric | `count`, `avg`, `cardinality` |
| Доли статусов | круговая | `terms` |

Дашборд собирает визуализации и сохранённые поиски и применяет к ним общий фильтр и интервал.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [04 · Агрегации](../../modules/04-aggregations/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Аналитика логов](../../recipes/log-analytics/overview.ru.md)

## Источники

- [OpenSearch Dashboards quickstart](https://docs.opensearch.org/latest/dashboards/quickstart/)
- [Docker installation of Dashboards](https://docs.opensearch.org/latest/install-and-configure/install-dashboards/docker/)
- [Saved objects API](https://docs.opensearch.org/latest/dashboards/management/saved-objects-api/)
- [Discover and DQL](https://docs.opensearch.org/latest/dashboards/dql/)
