---
title: "MongoDB in applications: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3, PyMongo 4.20, MongoDB.Driver 3"
status: draft
updated: 2026-12-16
---

# MongoDB in applications: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The connection pool

The driver keeps a pool for each server of the cluster (`maxPoolSize` is 100 by default). A client per request sets up TCP and TLS and authenticates again and soon exhausts the server's connections.

## Retries

Retryable writes and retryable reads are on by default in current drivers: one more attempt after a primary change or a broken network. This does not replace idempotency in the application: a repeated user request is a new operation for the driver.

## Layers over the driver

| Language | What there is |
|---|---|
| Python | `AsyncMongoClient` in PyMongo (the replacement of Motor), the Beanie and MongoEngine ODMs |
| C# | LINQ in the driver, the `MongoDB.EntityFrameworkCore` provider |
| JavaScript | Mongoose |

These libraries were not run here.

## Reference

| Task | PyMongo | C# |
|---|---|---|
| Client | `MongoClient(uri)` | `new MongoClient(uri)` (singleton) |
| Filter | a dictionary | `Builders<T>.Filter` or LINQ |
| Update | `{"$set": ...}` | `Builders<T>.Update` |
| Transaction | `session.with_transaction` | `session.WithTransactionAsync` |
| Duplicate key | `DuplicateKeyError` | `MongoWriteException` with the `DuplicateKey` category |

| Connection string option | Meaning |
|---|---|
| `maxPoolSize` | pool size |
| `serverSelectionTimeoutMS` | waiting for a suitable server (30 s) |
| `w`, `readPreference` | write guarantees and node choice |
| `appName` | the application name in server logs |

## Gotchas

### Gotcha 1. A client per request

The pool is not reused, the server gets a flood of connections.

### Gotcha 2. Read, change in memory, save the whole

Without a version or an atomic operator parallel changes are lost.

### Gotcha 3. A forgotten `session=`

The operation runs outside the transaction and is not rolled back with it.

### Gotcha 4. A user dictionary straight into a filter

The value `{"$ne": None}` changes the meaning of the query; check types.

## Code review checklist

- [ ] One client per process
- [ ] The password of the connection string comes from a secret
- [ ] Unique indexes protect from repeats
- [ ] Concurrent changes are atomic or versioned
- [ ] All operations of a transaction get the session
- [ ] Selections are limited and projected
- [ ] Timeouts are set deliberately

## Code review example 1: Withdrawing from an account

Bad:

```python
client = MongoClient(uri)                       # inside the request handler
account = client.bank.accounts.find_one({"_id": user_input})
if account["balance"] >= amount:
    account["balance"] -= amount
    client.bank.accounts.replace_one({"_id": account["_id"]}, account)
```

Reviewer's notes: a client is created for each request; `user_input` may turn out to be a dictionary with operators; two parallel requests both pass the check and one withdrawal is lost; `replace_one` overwrites other people's changes of other fields.

Fixed (the same technique as in `tx.py`):

```python
result = db.accounts.update_one(
    {"_id": str(user_input), "balance": {"$gte": amount}},
    {"$inc": {"balance": -amount}})
if result.modified_count != 1:
    raise ValueError("not enough money")
```

## Interview questions

**1. How many `MongoClient` instances are needed?**

<details><summary>Answer</summary>

One per process (per cluster and set of settings).

</details>

**2. What is a connection pool?**

<details><summary>Answer</summary>

A set of reused connections.

</details>

**3. How to protect from processing a request twice?**

<details><summary>Answer</summary>

A unique index on the request id or an upsert by it.

</details>

**4. What is optimistic locking?**

<details><summary>Answer</summary>

An update conditional on the version that was read.

</details>

**5. Trick: does creating a client with a wrong address fail?**

<details><summary>Answer</summary>

No, the error comes on the first operation.

</details>

**6. What does `with_transaction` do?**

<details><summary>Answer</summary>

Starts, commits and retries a transaction on transient errors.

</details>

**7. Trick: do retryable writes replace idempotency?**

<details><summary>Answer</summary>

No: a repeat by the user is a new operation.

</details>

**8. How to store money?**

<details><summary>Answer</summary>

As `Decimal128`.

</details>

**9. Why a projection?**

<details><summary>Answer</summary>

Less data over the network and in memory.

</details>

**10. What does `appName` give?**

<details><summary>Answer</summary>

It shows which application sends queries.

</details>

## Cheat sheet

```text
one MongoClient per process (pool inside)
unique index = idempotency; version filter = no lost updates
transaction: pass the session to every operation
connection is lazy: errors appear on the first operation
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PyMongo documentation](https://www.mongodb.com/docs/languages/python/pymongo-driver/current/)
- [MongoDB .NET/C# Driver](https://www.mongodb.com/docs/drivers/csharp/current/)
- [MongoDB Manual: Connection pool overview](https://www.mongodb.com/docs/manual/administration/connection-pool-overview/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
- [MongoDB EF Core Provider](https://www.mongodb.com/docs/entity-framework/current/)
