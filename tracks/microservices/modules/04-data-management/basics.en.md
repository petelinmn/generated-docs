---
title: "Data in microservices: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 04-data-management
part: 1
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Data in microservices: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Having cut the system into services ([02 · Decomposition](../02-decomposition/overview.en.md)) and chosen how they talk ([03 · Service communication](../03-communication/overview.en.md)), one must decide where the data lives. In a monolith one database gives everything at once: table joins, a transaction, a single source of truth. Between services none of this exists, and each of the three gains is replaced by a separate pattern.

From earlier modules service boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)) and the difference between synchronous and asynchronous exchange ([03 · Service communication](../03-communication/overview.en.md)) are needed. By the end of the module the reader can:

- explain why services must not share a database;
- obtain another service's data in two ways: a request through an API and a replica on events;
- name the price of each way and choose the suitable one.

## The rule: database per service

An analogy: cells of a shared warehouse. If all employees take goods straight from the shelves, any rearrangement of shelves breaks everyone's work. If each department has its own storeroom and exchange goes through a service hatch, a department can rearrange its shelves freely: the hatch stays the same.

**Database per service**: a service owns its data, and **only it** reads and writes it directly. Others go through an API or events. "Its own database" is not necessarily a separate server: a separate schema with closed permissions is enough; the point is the ban on direct access.

```mermaid
flowchart LR
    O[orders] --> ODB[(orders database)]
    C[customers] --> CDB[(customers database)]
    S[stock] --> SDB[(stock database)]
    O -- API / events --> C
    O -- API / events --> S
```

## Experiment: what a shared database breaks

Suppose the orders service builds a report by joining its own `orders` table with the `customers` table owned by the customer service.

```mermaid
sequenceDiagram
    participant C as Customers team
    participant DB as Shared database
    participant O as Orders report
    O->>DB: SELECT ... JOIN customers (column name)
    DB-->>O: rows with names
    C->>DB: rename name to full_name (customers release)
    O->>DB: the same query
    DB-->>O: error: no such column
```


### Walk-through

- While the schema does not change, the report works: a join is convenient and fast.
- The customers team renamed a column in its own release, knowing nothing about the report. The orders report broke without a single change in its code.
- The error showed up in production, not at build time: a coupling through the schema is invisible to tests until they are made to use the other database.
- Conclusion: a shared database turns the schema into a **public contract** with no versions and no owner. The services stop being independent, which is a distributed monolith ([01 · What are microservices](../01-what-are-microservices/overview.en.md)). The right contract is an API or an event that the owner versions deliberately ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).


## Other services' data, way one: request composition

If orders need customer names and the tables are in different databases, a join is impossible. **API composition** means a component (a gateway or the service itself) queries the owners and combines the results in memory. A list of ten orders from three customers can be assembled in two ways:

```mermaid
sequenceDiagram
    participant O as Orders
    participant C as Customers
    Note over O,C: naive
    loop for each of 10 orders
        O->>C: name of customer N
        C-->>O: name
    end
    Note over O,C: batched
    O->>C: names of customers 0, 1, 2
    C-->>O: three names
```

| Way | Calls per 10 orders |
|---|---|
| one per order | 10 |
| one batch request | 1 |


### Walk-through

- Naive composition is the "N+1" problem known from databases, but every call now goes over the network: latency and failure risk multiply ([01 · What are microservices](../01-what-are-microservices/overview.en.md)).
- A batch request passes the set of unique ids in one call. The owning service has to offer such an operation.
- Limits of composition: the answer depends on all services being available, filtering and sorting by another service's fields is awkward (you cannot "sort orders by customer name" without loading everything), and the result is rebuilt for every request.


## Other services' data, way two: a replica on events

If the data is needed often, a service keeps a **replica** of the needed fields and updates it from the owner's events. Reads become local: fast and independent of the owner's availability.

```mermaid
sequenceDiagram
    participant C as Customers
    participant B as Event bus
    participant O as Orders (replica)
    C->>C: rename: Ada → Ada Lovelace
    C->>B: CustomerRenamed
    Note over O: reads the replica and sees "Ada"
    B->>O: CustomerRenamed
    O->>O: name = Ada Lovelace
    B->>O: CustomerRenamed (duplicate)
    O->>O: name = Ada Lovelace (no change)
```


### Walk-through

- Right after the rename, orders see the old name: the event is still in the bus. This is **eventual consistency**: the replica lags and then catches up.
- After the event is processed the replica is updated.
- A repeated delivery of the same event is harmless: a "write the value" update is idempotent ([03 · Communication](../03-communication/overview.en.md)).
- The price of a replica: data is stored twice, it can lag, and you have to decide what to do if an event is lost or the replica is built from scratch (initial load). The gain: reads without a network call and independence from the customer service's availability.


## What exactly to copy into a replica

A replica is not a full copy of another's database but the minimum set of fields the consumer needs. For orders from the customers service an identifier and a name are usually enough; addresses, phones and purchase history stay with the owner. The rule: copy what is needed for **reading without a call** (showing a name in a list), and do not copy what only the owner's decisions need. Extra fields turn the replica into a second customer database: it needs the same protection of personal data, the same deletions and retention, and the owner's changes start breaking consumers.

The second question is what to do when the owner has changed a value and the event has not arrived yet. For a name in an order list a lag of seconds is harmless. For the stock level at checkout it is dangerous: two buyers may both see "one left" and both press "buy". So critical checks (stock, balance, limit) are made by the owner itself at the moment of the operation, and replicas are used for display and search, not for decisions.

## Choosing between composition and a replica

| Criterion | Request composition | Replica on events |
|---|---|---|
| data freshness | always current | lags by the delivery time |
| read latency | network on every request | local read |
| dependence on the owner | must be available always | not needed for reads |
| complexity | simpler | events, initial load, idempotency |
| filtering by foreign fields | awkward | free |
| fits | rare requests, freshness is critical | frequent reads, lag is acceptable |

## A scenario: a report over data of several services

When every service has its own database, the familiar query with a table join is no longer possible. Consider a task: on a buyer's profile page show their recent orders with product names and payment status. Orders live in the orders service, names in the catalogue, payment in the payments service.

### Option 1. Composition through an API

A separate component (a gateway or an aggregator service) makes three requests and assembles the response. It is simple and always gives fresh data. Drawbacks: latency equals the slowest call, and if one service is unavailable it must be decided whether to show the page without part of the data. It fits small volumes and screens with little data.

### Option 2. A copy of the needed fields

The orders service stores the product name at the moment of purchase next to the order. This is not a violation of boundaries but a deliberate decision: in an order the name and price must be exactly what the buyer saw, even if the catalogue later changed. The copy is updated by events, or not updated at all if a historical snapshot is needed.

### Option 3. A read model

A separate service subscribes to events of orders, the catalogue and payments and maintains a ready denormalised table for this screen. A query turns into a read of one table. The price: data lags by the event processing time, and one more store must be maintained and be rebuildable.

### How to choose

| Criterion | Composition | Copy of fields | Read model |
|---|---|---|---|
| freshness | maximal | depends on events | with a small lag |
| latency | sum of calls | like one service | like one table |
| resilience to failures | low | high | high |
| complexity | low | medium | high |

One usually starts with composition. If the screen is slow or fails together with a dependency, a copy of fields is added. A read model is introduced where queries are complex, frequent and touch many sources.

### Questions to ask before choosing

1. Who owns the truth of each field: who changes it and who has the right to change it?
2. How acceptable is stale data: seconds, minutes, hours?
3. What does the user see if part of the data is unavailable?
4. Can the copy be restored if it is corrupted or lost?

If the answer to the third question is "an error for the whole page", the decision should be revisited: it is usually better to show the page with a "data temporarily unavailable" mark for some blocks than to refuse entirely.

## When to use

| Situation | Approach |
|---|---|
| a service needs rare, always fresh data of another | a request through the API (with a batch operation) |
| data is read often, lag is acceptable | a replica on events |
| a page is assembled from many services | composition at a gateway or BFF ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)) |
| reports over data of many services are needed | a separate store filled by events |
| not suitable: reading another's database directly | always replace with an API or an event |

Analogues: a monolith with one database (joins and transactions "for free", but coupling through the schema), a shared database between services (an anti-pattern), an external cache such as [Redis](../../../redis/overview.en.md) (keeps a copy but does not own the data).

## Try it yourself

1. In the composition scenario there are now 30 orders and still three customers. How many calls do the batched and naive versions make?
2. The rename event is never processed. What do orders see and for how long?
3. Why is a replica update "increase the counter by 1" more dangerous than "write the value"?

<details><summary>Answers</summary>

1. Batched: one call, since it takes the set of unique customers (three) and the number of orders does not matter. Naive: 30 calls.
2. The old name `Ada`, indefinitely: until the event is processed the replica does not change. So lag has to be watched and there must be a way to reload the replica.
3. "Increase by 1" is not idempotent: a repeated delivery changes the result. "Write the value" gives the same state on repeat.

</details>


## Common beginner mistakes

- ❌ "Temporarily" reading another's database: the coupling stays for years.
- ❌ Composition with N+1 calls instead of batch requests.
- ❌ Two systems write the same field: the fact has no single owner.
- ❌ A replica without a plan for initial load and resynchronization.
- ❌ Assuming consistency between services is instant.

## Summary

- Each service has its own data, and only the owner has direct access.
- A shared database turns the schema into a public contract without versions.
- Other services' data is obtained by request composition (fresh but expensive) or a replica on events (fast but lagging).
- Eventual consistency is the normal price of independence.
- Replicas are updated by idempotent events.

**Next:** how to hide many services from a client and find their addresses — in module [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md); how to change data in several services at once — in module [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md).

## Related materials

- [Previous module: service communication](../03-communication/overview.en.md)
- Next module: [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)
- Sagas for changes across several services: [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- [Replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)

## Sources

- [Microservices.io. Database per service](https://microservices.io/patterns/data/database-per-service.html)
- [Microservices.io. API composition](https://microservices.io/patterns/data/api-composition.html)
- [Microsoft. Data considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/data-considerations)
