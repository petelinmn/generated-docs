---
title: "Exercises: mongoDB in applications"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
status: draft
updated: 2026-12-16
---

# Exercises: mongoDB in applications

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Upsert instead of insert

Make device registration idempotent without exceptions.

<details><summary>Hint</summary>

`upsert=True` and `$setOnInsert`.

</details>

<details><summary>Solution</summary>

```python
db.devices.update_one({"_id": device_id}, {"$setOnInsert": {"created": now}}, upsert=True)
```

</details>

## 2. Retry on conflict

Write an update loop with a version and three attempts.

<details><summary>Hint</summary>

Read again inside the loop.

</details>

<details><summary>Solution</summary>

```python
for _ in range(3):
    doc = db.stock.find_one({"_id": "tea"})
    result = db.stock.update_one({"_id": "tea", "version": doc["version"]},
                                 {"$set": {"count": doc["count"] - 1}, "$inc": {"version": 1}})
    if result.modified_count == 1:
        break
else:
    raise RuntimeError("conflict")
```

</details>

## 3. A filter in C#

Select Ann's orders above 50.

<details><summary>Hint</summary>

`&` of filters.

</details>

<details><summary>Solution</summary>

```csharp
var f = Builders<Order>.Filter;
var found = await orders.Find(f.Eq(o => o.Customer, "Ann") & f.Gt(o => o.Total, 50m)).ToListAsync();
```

</details>
