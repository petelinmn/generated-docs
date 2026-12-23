---
title: "Exercises: Versioning and contract evolution"
lang: en
track: microservices
kind: module
doc: exercises
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Versioning and contract evolution

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Tolerant reading

**Task:** Write a function that returns `name` from JSON and ignores other fields; for a missing field return `None`.

**Expected result:**

Ada None

<details><summary>Hint</summary>

Use `dict.get`.

</details>

<details><summary>Solution</summary>

```python
import json

def read_name(payload):
    return json.loads(payload).get("name")

print(read_name('{"id": 1, "name": "Ada", "vip": true}'), read_name('{"id": 1, "full_name": "Ada"}'))
```

```text
Ada None
```

The extra field `vip` is ignored. A missing field gives `None`: the consumer decides how to proceed.

</details>

## 2. 🟡 The removal decision

**Task:** Given a dict of field usage by client `{"web": 0, "mobile": 4, "partner": 0}`, write a function returning the list of clients to warn before removal.

**Expected result:**

['mobile']

<details><summary>Hint</summary>

Select clients with non-zero usage.

</details>

<details><summary>Solution</summary>

```python
def to_notify(usage):
    return [client for client, calls in usage.items() if calls > 0]

print(to_notify({"web": 0, "mobile": 4, "partner": 0}))
```

```text
['mobile']
```

Removal is possible when the list is empty.

</details>

## 3. 🔴 A change of units

**Task:** The `amount` field in an event stores roubles and must move to kopecks. How to carry out the change safely?

<details><summary>Hint</summary>

The schema does not know meaning: a new field is needed.

</details>

<details><summary>Solution</summary>

The type stays integer, so the schema registry will let the change pass and consumers will start computing wrongly. The safe way: add a new field `amount_minor` (kopecks) and publish both values; document `amount` as deprecated; move consumers to `amount_minor`, measuring usage; remove `amount` at zero usage. An alternative is a new event `OrderPaidV2`.

</details>
