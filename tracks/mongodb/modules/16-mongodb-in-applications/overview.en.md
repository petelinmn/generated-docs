---
title: "MongoDB in applications"
lang: en
track: mongodb
kind: module
doc: overview
slug: 16-mongodb-in-applications
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3, PyMongo 4.20, MongoDB.Driver 3"
status: draft
updated: 2027-01-02
---

# MongoDB in applications

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An application works with MongoDB through a **driver**: one client per process with a connection pool, unique indexes for idempotency, document versions against lost updates and transactions where one document is not enough.

## Key ideas

- One client per process
- Idempotency through a unique index
- An atomic operator beats read-then-write
- The session goes into every operation of a transaction
- Connection errors show on the first operation

## Minimal example

```python
from pymongo import MongoClient, ReturnDocument
from pymongo.errors import DuplicateKeyError

client = MongoClient("mongodb://localhost:27017/?directConnection=true")
db = client["learnmongo16"]

# a repeated request must not create a second payment
db.payments.create_index("requestId", unique=True)
for attempt in (1, 2):
    try:
        db.payments.insert_one({"requestId": "r-1", "amount": 10})
        print(attempt, "inserted")
    except DuplicateKeyError:
        print(attempt, "already processed")

# optimistic concurrency: update only the version that was read
db.stock.insert_one({"_id": "tea", "count": 5, "version": 1})
read = db.stock.find_one({"_id": "tea"})
for writer in ("first", "second"):
    result = db.stock.update_one(
        {"_id": "tea", "version": read["version"]},
        {"$set": {"count": read["count"] - 1}, "$inc": {"version": 1}})
    print(writer, result.modified_count)

# atomic "take one if there is any"
print(db.stock.find_one_and_update({"_id": "tea", "count": {"$gt": 0}}, {"$inc": {"count": -1}},
                                   return_document=ReturnDocument.AFTER)["count"])
client.close()
```

```text
1 inserted
2 already processed
first 1
second 0
3
```

## When you need this

- **The driver directly:** full control over queries and updates.
- **ODM/EF Core:** typical CRUD and models; check which queries come out.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the client and CRUD in Python and C# |
| [2. Advanced](advanced.en.md) | idempotency, versions, transactions, errors |
| [3. Expert](expert.en.md) | pool, retries, layers over the driver |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Indexes](../05-indexes/overview.en.md)
- [Schema validation](../10-schema-validation/overview.en.md)
- [Testing: integration tests and Testcontainers](../../../testing/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
- [Python](../../../python/overview.en.md)
- [Track glossary](../../glossary.en.md)
