---
title: "MongoDB in applications: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3, PyMongo 4.20, MongoDB.Driver 3"
status: draft
updated: 2026-12-16
---

# MongoDB in applications: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Transactions and consistency](../08-transactions-and-consistency/overview.en.md) · **Time:** ~3 h

The module is about the Python and C# drivers, reliable writes and typical mistakes in application code. All programs were run against MongoDB 8.3 (a single-node replica set): Python 3 with PyMongo and a single-file .NET application with `MongoDB.Driver` 3 (`dotnet run app.cs`).

## Connecting and CRUD from Python

`basic.py`:

```python
from datetime import datetime, timezone
from pymongo import MongoClient

client = MongoClient("mongodb://localhost:27017/?directConnection=true", tz_aware=True)  # one per process
db = client["learnmongo16"]
client.drop_database("learnmongo16")

db.orders.insert_one({"_id": 1, "customer": "Ann", "total": 40, "created": datetime(2026, 1, 5, tzinfo=timezone.utc)})
db.orders.insert_many([{"_id": 2, "customer": "Bob", "total": 15}, {"_id": 3, "customer": "Ann", "total": 70}])

for doc in db.orders.find({"customer": "Ann"}, {"_id": 0, "total": 1}).sort("total", -1):
    print(doc)
print(db.orders.find_one({"_id": 1})["created"])
client.close()
```

```text
{'total': 70}
{'total': 40}
2026-01-05 00:00:00+00:00
```

`MongoClient` is created once and reused: it holds a connection pool. `tz_aware=True` returns dates with a time zone.

## The same from C#

`app.cs`:

```csharp
#:package MongoDB.Driver@3.*
#:property PublishAot=false
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

var client = new MongoClient("mongodb://localhost:27017/?directConnection=true"); // singleton in an application
var db = client.GetDatabase("learnmongo16cs");
await client.DropDatabaseAsync("learnmongo16cs");
var orders = db.GetCollection<Order>("orders");

await orders.InsertManyAsync([
    new Order(1, "Ann", 40m), new Order(2, "Bob", 15m), new Order(3, "Ann", 70m)]);

var filter = Builders<Order>.Filter.Eq(o => o.Customer, "Ann");
var update = Builders<Order>.Update.Inc(o => o.Total, 5m);
var result = await orders.UpdateManyAsync(filter, update);
Console.WriteLine($"modified: {result.ModifiedCount}");

var totals = await orders.AsQueryable()
    .GroupBy(o => o.Customer)
    .Select(g => new { Customer = g.Key, Total = g.Sum(o => o.Total) })
    .OrderBy(x => x.Customer)
    .ToListAsync();
foreach (var t in totals) Console.WriteLine($"{t.Customer} {t.Total}");

var raw = await db.GetCollection<BsonDocument>("orders").Find(new BsonDocument("_id", 1)).FirstAsync();
Console.WriteLine(raw);

public record Order(
    int Id,
    [property: BsonElement("customer")] string Customer,
    [property: BsonElement("total"), BsonRepresentation(BsonType.Decimal128)] decimal Total);
```

```text
modified: 2
Ann 120
Bob 15
{ "_id" : 1, "customer" : "Ann", "total" : { "$numberDecimal" : "45" } }
```

The `BsonElement` and `BsonRepresentation` attributes set the field name and the type in the database: money is stored as `Decimal128`.

## What to remember

- One client per process
- Idempotency through a unique index
- An atomic operator beats read-then-write
- The session goes into every operation of a transaction
- Connection errors show on the first operation

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PyMongo documentation](https://www.mongodb.com/docs/languages/python/pymongo-driver/current/)
- [MongoDB .NET/C# Driver](https://www.mongodb.com/docs/drivers/csharp/current/)
- [MongoDB Manual: Connection pool overview](https://www.mongodb.com/docs/manual/administration/connection-pool-overview/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
- [MongoDB EF Core Provider](https://www.mongodb.com/docs/entity-framework/current/)
