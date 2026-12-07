---
title: "Упражнения: OpenSearch Dashboards"
lang: ru
track: opensearch
kind: library
doc: exercises
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Упражнения: OpenSearch Dashboards

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Список объектов

**Задача:** выведите заголовки всех index pattern.

**Ожидаемый результат:** `['web-*']`.

<details><summary>Подсказка</summary>

`_find?type=index-pattern`.

</details>

<details><summary>Решение</summary>

```python
found = json.loads(call("GET", "/api/saved_objects/_find?type=index-pattern"))
print([item["attributes"]["title"] for item in found["saved_objects"]])
```

```text
['web-*']
```

</details>

## 2. Прокси консоли

**Задача:** через прокси получите здоровье кластера, только поле `status`.

**Ожидаемый результат:** `green` или `yellow`.

<details><summary>Подсказка</summary>

`filter_path`, закодированный в path.

</details>

<details><summary>Решение</summary>

```python
raw = call("POST", "/api/console/proxy?path=_cluster%2Fhealth%3Ffilter_path%3Dstatus&method=GET")
print(raw)
```

```text
{"status":"yellow"}
```

</details>

## 3. Удаление

**Задача:** удалите сохранённый поиск `errors` и покажите, что поисков не осталось.

**Ожидаемый результат:** `0`.

<details><summary>Подсказка</summary>

`DELETE /api/saved_objects/search/errors`.

</details>

<details><summary>Решение</summary>

```python
call("DELETE", "/api/saved_objects/search/errors")
print(json.loads(call("GET", "/api/saved_objects/_find?type=search"))["total"])
```

```text
0
```

</details>
