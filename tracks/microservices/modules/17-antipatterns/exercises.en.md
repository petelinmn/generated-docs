---
title: "Exercises: Microservices anti-patterns"
lang: en
track: microservices
kind: module
doc: exercises
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Microservices anti-patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Chain availability

**Task:** Compute the availability of a chain of 8 sequential calls, each 99.9 % available, and of 2 calls.

**Expected result:**

8 calls: 99.20%, 2 calls: 99.80%

<details><summary>Hint</summary>

Multiply the availabilities.

</details>

<details><summary>Solution</summary>

```python
a = 0.999
print(f"8 calls: {a ** 8:.2%}, 2 calls: {a ** 2:.2%}")
```

```text
8 calls: 99.20%, 2 calls: 99.80%
```

Every added dependency multiplies availability: merging services reduces the number of links in the chain.

</details>

## 2. 🟡 Finding a shared database

**Task:** Given a dict "service → database", print the databases used by more than one service.

**Expected result:**

{'db1': ['orders', 'payment']}

<details><summary>Hint</summary>

Group services by database.

</details>

<details><summary>Solution</summary>

```python
dbs = {"orders": "db1", "payment": "db1", "stock": "db2"}
by_db = {}
for svc, db in dbs.items():
    by_db.setdefault(db, []).append(svc)
print({db: svcs for db, svcs in by_db.items() if len(svcs) > 1})
```

```text
{'db1': ['orders', 'payment']}
```

Such databases are candidates for separation: a database per service ([04 · Data in microservices](../04-data-management/overview.en.md)).

</details>

## 3. 🔴 Diagnosis

**Task:** A team complains: every price change needs edits in five services and a coordinated release; the order scenario makes 14 calls. Name the likely anti-patterns and a treatment plan.

<details><summary>Hint</summary>

Coupling, chattiness, boundaries.

</details>

<details><summary>Solution</summary>

Likely a **distributed monolith** with wrong boundaries (one business change touches five services, change coupling is high) and **chattiness** (14 calls per scenario). Plan: measure joint changes ([02 · Decomposition](../02-decomposition/overview.en.md)), find shared databases and cycles; merge services that change together around the "pricing" business capability; reduce the number of calls by aggregation or a data replica ([04 · Data in microservices](../04-data-management/overview.en.md)); check that boundaries match teams ([16 · Organization and ownership](../16-organization/overview.en.md)). Do not add infrastructure (caches, retries, a mesh) before revising the boundaries.

</details>
