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
updated: 2026-12-24
---

# MongoDB in applications: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Transactions and consistency](../08-transactions-and-consistency/overview.en.md) · **Time:** ~3 h

## What this module is about

Modules [02](../02-crud/basics.en.md) and [08](../08-transactions-and-consistency/basics.en.md) worked in `mongosh`. Now the same operations are called from a program in Python and C#. By the end of the module the reader can:

- connect with a driver and run CRUD;
- write idempotent and concurrency-safe operations;
- use transactions with a session and know when a connection error appears.

## The model: client, connection pool, server

A **driver** is a library through which a program talks to MongoDB. The client object (`MongoClient`) holds a **connection pool**: a set of open connections that are reused because opening a connection per query is expensive. So the client is created once per process. The analogy is a taxi rank at a station: cars are already waiting and nobody buys a new one for every ride. Reliability stands on three techniques: a repeated request must be harmless (idempotency), concurrent changes must not get lost (atomic operators, versions) and a group of changes must be done as a whole or not at all (a transaction, [module 08](../08-transactions-and-consistency/basics.en.md)).

```mermaid
flowchart LR
  A["application code"] --> C["MongoClient (one per process)"]
  C --> P["connection pool"]
  P --> S["MongoDB server (replica set)"]
```

## Preparation

The programs run against MongoDB 8.3 with a replica set (transactions need one, see [module 08](../08-transactions-and-consistency/basics.en.md)); the address in the examples is `localhost:27017`. For Python the driver is installed with `pip install pymongo`. For C# the file `app.cs` includes the package with a `#:package` directive and needs the .NET 10 SDK.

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

## A scenario: reliable writes from an application

A Python program (PyMongo 4.20) checks five techniques: an idempotent payment through a unique index, an atomic operator instead of read and write, optimistic locking by version, a transaction with a session and the moment a connection error appears.

`app.py`:

```python
from pymongo import MongoClient, ReturnDocument
from pymongo.errors import DuplicateKeyError

client = MongoClient("mongodb://localhost:27017/?directConnection=true")
db = client["learnmongo16"]
client.drop_database("learnmongo16")

# 1. Idempotent payment: a unique key makes a retry harmless
db.payments.create_index("request_id", unique=True)

def pay(request_id, order_id, amount):
    try:
        db.payments.insert_one({"request_id": request_id, "order": order_id, "amount": amount})
        return "created"
    except DuplicateKeyError:
        return "duplicate"

print(pay("r-1", 1, 40), pay("r-1", 1, 40), db.payments.count_documents({}))

# 2. Two requests sell one item each: read-then-write loses an update, $inc does not
db.stock.insert_one({"_id": "sku1", "qty": 10, "version": 1})
first = db.stock.find_one({"_id": "sku1"})            # request A reads 10
second = db.stock.find_one({"_id": "sku1"})           # request B reads 10
db.stock.update_one({"_id": "sku1"}, {"$set": {"qty": first["qty"] - 1}})
db.stock.update_one({"_id": "sku1"}, {"$set": {"qty": second["qty"] - 1}})
print("read-then-write:", db.stock.find_one({"_id": "sku1"})["qty"])

db.stock.update_one({"_id": "sku1"}, {"$set": {"qty": 10}})
db.stock.update_one({"_id": "sku1"}, {"$inc": {"qty": -1}})
db.stock.update_one({"_id": "sku1"}, {"$inc": {"qty": -1}})
print("$inc:", db.stock.find_one({"_id": "sku1"})["qty"])

# 3. Optimistic concurrency: the version in the filter detects a concurrent change
seen = db.stock.find_one({"_id": "sku1"})
db.stock.update_one({"_id": "sku1"}, {"$inc": {"version": 1}})   # another writer
r = db.stock.update_one({"_id": "sku1", "version": seen["version"]},
                        {"$set": {"qty": 0}, "$inc": {"version": 1}})
print("matched:", r.matched_count)

# 4. A transaction: the session goes into every operation
db.acc.insert_many([{"_id": "a", "bal": 100}, {"_id": "b", "bal": 0}])
def transfer(s):
    db.acc.update_one({"_id": "a"}, {"$inc": {"bal": -30}}, session=s)
    db.acc.update_one({"_id": "b"}, {"$inc": {"bal": 30}}, session=s)
with client.start_session() as s:
    s.with_transaction(transfer)
print([(d["_id"], d["bal"]) for d in db.acc.find().sort("_id")])

def failing(s):
    db.acc.update_one({"_id": "a"}, {"$inc": {"bal": -50}}, session=s)
    raise RuntimeError("boom")
try:
    with client.start_session() as s:
        s.with_transaction(failing)
except RuntimeError as e:
    print("error:", e)
print([(d["_id"], d["bal"]) for d in db.acc.find().sort("_id")])

# 5. Connection errors appear on the first operation, not on MongoClient()
from pymongo.errors import ServerSelectionTimeoutError
bad = MongoClient("mongodb://localhost:1/", serverSelectionTimeoutMS=500)
print("client created")
try:
    bad.db.c.find_one()
except ServerSelectionTimeoutError as e:
    print(type(e).__name__)
client.drop_database("learnmongo16")
```

```text
created duplicate 1
read-then-write: 9
$inc: 8
matched: 0
[('a', 70), ('b', 30)]
error: boom
[('a', 70), ('b', 30)]
client created
ServerSelectionTimeoutError
```

### Walkthrough

- `pay` is called twice with the same `request_id`: the first call returned `created`, the second `duplicate` and there is one payment in the collection. The unique index turns a retried request (for example after a network timeout) into a harmless operation.
- Two requests read the stock 10 before either wrote, and after “read, change, write” the stock is 9 though two items were sold. Two `$inc` gave 8: the operator is applied atomically on the server.
- The version in the filter: while the reader was thinking another writer increased `version` so the condition did not match (`matched: 0`) and nothing was written. The application re-reads the document and repeats.
- `with_transaction` ran the transfer as a whole (`a` 70, `b` 30). When the function raised an exception the transaction rolled back: the balance did not change. The session `s` is passed into every operation of the transaction, otherwise the operation runs outside of it.
- `MongoClient(...)` with a wrong address was created without an error (`client created`): the connection is lazy and `ServerSelectionTimeoutError` appeared on the first query. So the connection state is checked, for example, with the `ping` command and not by creating the client.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a service with a document data model | the MongoDB driver directly | an ORM with a rigid relational schema |
| a .NET application with a class model | `MongoDB.Driver` or [EF Core](../../../entity-framework-core/overview.en.md) with the MongoDB provider | manual `BsonDocument` parsing everywhere |
| a client repeats a request | a unique request key | hoping there will be no repeat |
| counters and stock | `$inc` and conditional updates | read, change, write |
| several documents must change together | a transaction | separate writes without compensation |
| many interactive queries | one client and a pool | a client per request |

Comparison with analogues: The driver gives full access to MongoDB features; object-document layers (ODM, for example Beanie or MongoEngine for [Python](../../../python/overview.en.md)) add models and validation at the cost of flexibility. In [C#](../../../csharp/overview.en.md) the driver maps classes to documents and supports LINQ; the MongoDB provider for EF Core gives the familiar `DbContext`. For reliability the same question in a relational database is solved by transactions by default; in MongoDB a write of one document is already atomic and transactions are needed for several.

> ⚠️ Verify: the C# example runs with `dotnet run app.cs` and was not executed in the verification environment (no .NET SDK); its output is taken from the original text of the module.

## Try it yourself

1. What happens if a `MongoClient` is created for every request?
2. Why does the second `pay` call with the same `request_id` not create a payment?
3. How can one find out that the server is unavailable without running a real query?

<details>
<summary>Answers</summary>

1. Every client creates its own pool and connections so the number of connections and the response time grow; there must be one client per process (model).
2. The unique index on `request_id` rejects the repeat, the driver raises `DuplicateKeyError` and the function returns `duplicate` (scenario).
3. The `ping` command (`client.admin.command("ping")`): creating the client shows no error because the connection is lazy (scenario).

</details>

## Summary

- One client per process: it holds the connection pool.
- A repeated request is made harmless with a unique request key.
- An atomic operator (`$inc`) is more reliable than read and write; a version in the filter detects a concurrent change.
- A transaction requires passing the session into every operation.
- A connection error appears on the first operation.

**Next:** next are the [advanced level](advanced.en.md) of this module and the overview of the [whole track](../../overview.en.md): retryable writes, pools and typical application errors.

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PyMongo documentation](https://www.mongodb.com/docs/languages/python/pymongo-driver/current/)
- [MongoDB .NET/C# Driver](https://www.mongodb.com/docs/drivers/csharp/current/)
- [MongoDB Manual: Connection pool overview](https://www.mongodb.com/docs/manual/administration/connection-pool-overview/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
- [MongoDB EF Core Provider](https://www.mongodb.com/docs/entity-framework/current/)
