---
title: "Exercises: Data in microservices"
lang: en
track: microservices
kind: module
doc: exercises
slug: 04-data-management
part: 1
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Data in microservices

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Batch composition

**Task:** Implement a function that gets customer names for a list of orders with one `get_many` call and returns pairs (order, name).

**Expected result:**

[(1, 'Ada'), (2, 'Linus'), (3, 'Ada')] calls = 1

<details><summary>Hint</summary>

Collect the set of unique `customer_id`, call `get_many` once and map.

</details>

<details><summary>Solution</summary>

```python
CUSTOMERS = {1: "Ada", 2: "Linus"}
calls = 0

def get_many(ids):
    global calls
    calls += 1
    return {i: CUSTOMERS[i] for i in ids}

def compose(orders):
    names = get_many({o["customer_id"] for o in orders})
    return [(o["id"], names[o["customer_id"]]) for o in orders]

orders = [{"id": 1, "customer_id": 1}, {"id": 2, "customer_id": 2}, {"id": 3, "customer_id": 1}]
print(compose(orders), "calls =", calls)
```

```text
[(1, 'Ada'), (2, 'Linus'), (3, 'Ada')] calls = 1
```

The size of the set depends on the number of unique customers, but not on the number of orders.

</details>

## 2. 🟡 Replica version

**Task:** Protect the replica from stale events: an event is applied only if its version is higher than the current one.

**Expected result:**

after old event: Ada Lovelace (v2)

<details><summary>Hint</summary>

Store a version number with the name and compare.

</details>

<details><summary>Solution</summary>

```python
replica = {"id": 1, "name": "Ada", "version": 1}

def apply(event):
    if event["version"] <= replica["version"]:
        return
    replica["name"], replica["version"] = event["name"], event["version"]

apply({"name": "Ada Lovelace", "version": 2})
apply({"name": "Ada", "version": 1})          # a late, stale event
print("after old event:", replica["name"], f"(v{replica['version']})")
```

```text
after old event: Ada Lovelace (v2)
```

A version makes the update safe against both repeats and reordering.

</details>

## 3. 🔴 Choose how to get data

**Task:** For each case choose composition or a replica and explain: an order page shows the customer name; the shipping service checks the address at dispatch; search for orders by customer name.

<details><summary>Hint</summary>

Think of read frequency, acceptable lag and the need to filter by a foreign field.

</details>

<details><summary>Solution</summary>

- An order page with the customer name: a **replica** (read often, the name changes rarely, lag is acceptable), or composition at the gateway if the name is needed on one screen only.
- Address check at dispatch: **a request to the owner** (a rare operation, freshness is needed).
- Search of orders by customer name: a **replica or an index** filled by events: composition cannot filter by a foreign field without loading all records.

</details>
