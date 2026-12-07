---
title: "Exercises: opensearch-py"
lang: en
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

# Exercises: opensearch-py

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Loading with ids

**Task:** load 3 documents twice and check there are 3.

**Expected result:** `3`.

<details><summary>Hint</summary>

an `_id` in the action.

</details>

<details><summary>Solution</summary>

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

## 2. Create only

**Task:** write a function returning `False` when the document exists.

**Expected result:** `True False`.

<details><summary>Hint</summary>

`ConflictError`.

</details>

<details><summary>Solution</summary>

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

## 3. Export

**Task:** load 25 documents and sum them with `helpers.scan` in pages of 10.

**Expected result:** `300`.

<details><summary>Hint</summary>

the `size` parameter.

</details>

<details><summary>Solution</summary>

```python
helpers.bulk(client, ({"_index": "ex3", "n": i} for i in range(25)), refresh=True)
print(sum(h["_source"]["n"] for h in helpers.scan(client, index="ex3", size=10)))
```

```text
300
```

</details>

## 4. Building a query

**Task:** use the DSL to find books after 1900.

**Expected result:** `['Solaris']`.

<details><summary>Hint</summary>

`filter("range", ...)`.

</details>

<details><summary>Solution</summary>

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
