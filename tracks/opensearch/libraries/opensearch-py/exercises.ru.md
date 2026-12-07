---
title: "Упражнения: opensearch-py"
lang: ru
track: opensearch
kind: library
doc: exercises
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# Упражнения: opensearch-py

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Загрузка с идентификаторами

**Задача:** загрузите 3 документа дважды и убедитесь, что их 3.

**Ожидаемый результат:** `3`.

<details><summary>Подсказка</summary>

`_id` в действии.

</details>

<details><summary>Решение</summary>

```python
docs = [{"_index": "ex1", "_id": i, "n": i} for i in range(3)]
for _ in range(2):
    helpers.bulk(client, docs, refresh=True)
print(client.count(index="ex1")["count"])
```

```text
3
```

</details>

## 2. Только создать

**Задача:** напишите функцию, возвращающую `False`, если документ уже есть.

**Ожидаемый результат:** `True False`.

<details><summary>Подсказка</summary>

`ConflictError`.

</details>

<details><summary>Решение</summary>

```python
from opensearchpy.exceptions import ConflictError


def create_once(doc_id):
    try:
        client.create(index="ex2", id=doc_id, body={"x": 1})
        return True
    except ConflictError:
        return False


print(create_once("a"), create_once("a"))
```

```text
True False
```

</details>

## 3. Выгрузка

**Задача:** загрузите 25 документов и посчитайте их сумму через `helpers.scan` страницами по 10.

**Ожидаемый результат:** `300`.

<details><summary>Подсказка</summary>

параметр `size`.

</details>

<details><summary>Решение</summary>

```python
helpers.bulk(client, ({"_index": "ex3", "n": i} for i in range(25)), refresh=True)
print(sum(h["_source"]["n"] for h in helpers.scan(client, index="ex3", size=10)))
```

```text
300
```

</details>

## 4. Сборка запроса

**Задача:** с DSL найдите книги после 1900 года.

**Ожидаемый результат:** `['Solaris']`.

<details><summary>Подсказка</summary>

`filter("range", ...)`.

</details>

<details><summary>Решение</summary>

```python
from opensearchpy import Search

for i, (title, year) in enumerate((("Emma", 1815), ("Solaris", 1961))):
    client.index(index="ex4", id=i, body={"title": title, "year": year}, refresh=True)
s = Search(using=client, index="ex4").filter("range", year={"gt": 1900})
print([h.title for h in s.execute()])
```

```text
['Solaris']
```

</details>
