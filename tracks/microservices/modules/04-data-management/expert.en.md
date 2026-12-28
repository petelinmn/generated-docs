---
title: "Data in microservices: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 04-data-management
part: 1
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Data in microservices: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: why there are no distributed joins

A table join is efficient when both sides are close: the planner knows statistics, indexes and order. Between services each has its own indexes and response time, and the network adds delay; there is no single optimization. Work has to be moved into the application (composition) or copies prepared in advance (replicas and views). This is a conscious price of independence.

## Reference

| Pattern | Reads | Freshness | Link with the owner |
|---|---|---|---|
| direct database access | the owner's tables | current | through the schema (an anti-pattern) |
| API composition | the owner's API | current | at request time |
| replica on events | a local copy | lags | through events |
| CQRS view | its own view | lags | through events of several services |
| analytical store | a reporting copy | lags more | through exports and events |

## Gotchas

### A replica diverges silently

A lost event or a handler bug leaves the replica wrong, and there is no error. Lag metrics, periodic reconciliation with the source and the ability to rebuild the copy are needed.

### An event arrives before the copy is ready

An order event may arrive before the customer replica receives the event about the customer's creation: a lookup by customer returns "not found". Acceptable options: a delayed retry, storing "a reference without data", or asking the owner on a miss.

### A transaction across services is impossible

An attempt to update the data of two services "atomically" without a saga leads to partial changes (see [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)). Use a saga, or keep the data in one service if the operation is truly atomic.

### Secrets in copies

When replicating data it is easy to copy too much (personal data). Copy only the needed fields, and let the retention and deletion policy cover all copies.

## Trade-offs and alternatives

| Alternative | When it fits |
|---|---|
| a shared database between a small number of tightly coupled services | a temporary migration step or one owner for both services |
| a modular monolith with one database | boundaries are unclear, transactions are needed |
| databases of different kinds for tasks (polyglot persistence) | a service has special data requirements |
| a cache | speed is needed, not a copy with a right to read |

The trade-off: **service independence versus the simplicity of consistent data**.

## Data review checklist

1. Every fact has one owner; others keep copies or references.
2. Nobody except the owner has direct access to its database.
3. Assembling answers from several services uses batch requests, not N+1.
4. Replicas are updated by events; handlers are idempotent.
5. The allowed lag of replicas is known and accepted by the product.
6. Operations that change data in several services are described as a saga.
7. Schema migrations are done by the owner without coordinating with consumers (the contract is an API or events).

## Interview questions

<details><summary>1. Why must services not share a database?</summary>

The schema becomes a public contract without versions: the owner renaming a column breaks others' queries. Independent releases disappear, giving a distributed monolith.

</details>

<details><summary>2. How to get another service's data without a table join?</summary>

Two main ways: request composition (call the owner's API, preferably in batches) and a replica updated by events. Composition gives fresh data, a replica gives fast reads with lag.

</details>

<details><summary>3. What is the N+1 problem in request composition?</summary>

For N records N calls are made to another service. The fix: a batch operation that takes a set of identifiers in one call.

</details>

<details><summary>4. What is eventual consistency?</summary>

Copies of data may temporarily diverge but converge when no new changes arrive. This is the price of service independence and asynchronous updates.

</details>

<details><summary>5. Why are idempotent handlers needed for replica events?</summary>

Events may arrive twice. An update of the "write the value" kind is harmless on repeat, "increase by 1" is not.

</details>

<details><summary>6. How to rebuild a replica?</summary>

Clear it and replay the event log, or apply a snapshot of the owner's state and then the events after it. A way to rebuild is needed in advance.

</details>

<details><summary>7. What is a golden source of data?</summary>

The service whose value is considered true for a fact. Other copies are secondary and can be recomputed. It excludes a conflict between two owners.

</details>

<details><summary>8. How to build reports over several services?</summary>

Not with joins over working databases. Data goes by events or exports into a separate analytical store.

</details>

<details><summary>9. Trick: an order event arrived before the customer event. What to do?</summary>

Options: delay and retry, store the order with "a reference without data", ask the owner on a miss. One must not assume order between different sources.

</details>

<details><summary>10. Trick: "each service has its own schema in one DBMS, so it is database per service". True?</summary>

Only if other services' direct access to the schema is closed by permissions and nobody joins across schemas. Otherwise the schema remains a shared contract.

</details>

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
