---
title: "Упражнения: Приём данных"
lang: ru
track: opensearch
kind: module
doc: exercises
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Упражнения: Приём данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Удалить секрет

**Задача:** через simulate удалите поле `password`.

**Ожидаемый результат:** только `user`.

<details><summary>Подсказка</summary>

процессор `remove`.

</details>

<details><summary>Решение</summary>

```python
r = client.ingest.simulate(body={"pipeline": {"processors": [{"remove": {"field": "password"}}]},
                                 "docs": [{"_source": {"user": "ann", "password": "x"}}]})
print(r["docs"][0]["doc"]["_source"])
```

```text
{'user': 'ann'}
```

</details>

## 2. Маскирование

**Задача:** замените цифры карты, кроме последних четырёх, через `gsub`.

**Ожидаемый результат:** `************1111`.

<details><summary>Подсказка</summary>

просмотр вперёд.

</details>

<details><summary>Решение</summary>

```python
r = client.ingest.simulate(body={"pipeline": {"processors": [
    {"gsub": {"field": "card", "pattern": "\\d(?=\\d{4})", "replacement": "*"}}]},
    "docs": [{"_source": {"card": "4111111111111111"}}]})
print(r["docs"][0]["doc"]["_source"]["card"])
```

```text
************1111
```

</details>

## 3. Пересчёт старых

**Задача:** добавьте поле существующим документам через `_update_by_query` с конвейером.

**Ожидаемый результат:** `1 True`.

<details><summary>Подсказка</summary>

параметр `pipeline`.

</details>

<details><summary>Решение</summary>

```python
client.index(index="old", body={"n": 1}, refresh=True)
client.ingest.put_pipeline(id="mark", body={"processors": [{"set": {"field": "migrated", "value": True}}]})
r = client.update_by_query(index="old", params={"pipeline": "mark", "refresh": "true"})
print(r["updated"], client.search(index="old")["hits"]["hits"][0]["_source"]["migrated"])
```

```text
1 True
```

</details>
