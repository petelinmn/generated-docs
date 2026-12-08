---
title: "OpenSearch Dashboards: продвинутая теория"
lang: ru
track: opensearch
kind: library
doc: advanced
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# OpenSearch Dashboards: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Защита от CSRF

```python
import urllib.error

try:
    urllib.request.urlopen(urllib.request.Request(BASE + "/api/saved_objects/index-pattern/x", method="POST",
        data=b'{"attributes": {"title": "x"}}', headers={"Content-Type": "application/json"}))
except urllib.error.HTTPError as e:
    print(e.code, json.loads(e.read())["message"])
```

```text
400 Request must contain the osd-xsrf header.
```

Без заголовка `osd-xsrf` изменяющий запрос отклоняется. Значение может быть любым.

## Сохранённые объекты

```python
source = {"query": {"query": "status >= 500", "language": "kuery"}, "filter": [],
          "indexRefName": "kibanaSavedObjectMeta.searchSourceJSON.index"}
call("POST", "/api/saved_objects/search/errors?overwrite=true", {
    "attributes": {"title": "Server errors", "columns": ["status", "path"], "sort": [["@timestamp", "desc"]],
                   "kibanaSavedObjectMeta": {"searchSourceJSON": json.dumps(source)}},
    "references": [{"name": "kibanaSavedObjectMeta.searchSourceJSON.index", "type": "index-pattern", "id": "web"}]})
found = json.loads(call("GET", "/api/saved_objects/_find?type=search&type=index-pattern"))
for item in sorted(found["saved_objects"], key=lambda o: o["type"]):
    print(item["type"], item["id"], item["attributes"]["title"])
```

```text
index-pattern web web-*
search errors Server errors
```

Поиск ссылается на index pattern через `references`. Всё это хранится в обычном системном индексе:

```python
rows = client.cat.indices(index=".kibana*", params={"format": "json", "h": "index,health", "expand_wildcards": "all"})
for row in rows:
    print(row["index"])
```

```text
.kibana_1
```

## Экспорт

```python
ndjson = call("POST", "/api/saved_objects/_export",
              {"objects": [{"type": "search", "id": "errors"}], "includeReferencesDeep": True})
for line in ndjson.splitlines():
    item = json.loads(line)
    print(item.get("type", "summary"), item.get("id", item.get("exportedCount")))
```

```text
index-pattern web
search errors
summary 2
```

`includeReferencesDeep` тянет всё, от чего зависит объект. Последняя строка NDJSON — сводка.

## Импорт

```python
ndjson = call("POST", "/api/saved_objects/_export", {"type": ["search"], "includeReferencesDeep": True})
call("DELETE", "/api/saved_objects/search/errors")

boundary = "learnboundary"
body = (f"--{boundary}\r\nContent-Disposition: form-data; name=\"file\"; filename=\"objects.ndjson\"\r\n"
        f"Content-Type: application/ndjson\r\n\r\n{ndjson}\r\n--{boundary}--\r\n")
request = urllib.request.Request(BASE + "/api/saved_objects/_import?overwrite=true", data=body.encode(),
                                 headers={"osd-xsrf": "true", "Content-Type": f"multipart/form-data; boundary={boundary}"})
result = json.loads(urllib.request.urlopen(request).read())
print(result["success"], result["successCount"])
```

```text
True 2
```

Так дашборды переносят из тестовой среды в рабочую и хранят в git. `overwrite=true` заменяет объекты с теми же идентификаторами без вопросов.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [04 · Агрегации](../../modules/04-aggregations/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Аналитика логов](../../recipes/log-analytics/overview.ru.md)

## Источники

- [OpenSearch Dashboards quickstart](https://docs.opensearch.org/latest/dashboards/quickstart/)
- [Docker installation of Dashboards](https://docs.opensearch.org/latest/install-and-configure/install-dashboards/docker/)
- [Saved objects API](https://docs.opensearch.org/latest/dashboards/management/saved-objects-api/)
- [Discover and DQL](https://docs.opensearch.org/latest/dashboards/dql/)
