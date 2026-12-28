---
title: "Data in microservices: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 04-data-management
part: 1
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Data in microservices: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics level](basics.en.md): database per service, composition, a replica.

## CQRS views

Often it is convenient to separate reading from writing: writes go to the owning service, while for reading a separate **view** (read model) is built, optimized for queries (for example a list of orders with customer names, payment and delivery status). The view is filled by events of many services. It is the same replica pattern, but assembled from several sources for a specific screen or report. More in event-driven architecture ([08 · Event-driven architecture](../08-event-driven/overview.en.md)) and in [CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md).

## Initial load and reloading a replica

A replica is updated by events, but where does it start? Options:

- **snapshot and events**: load a snapshot of the owner's state, then apply events after the moment of the snapshot;
- **log replay**: if the event log keeps the whole history (Kafka with long retention), the replica is built from scratch;
- **ask the owner**: fetch what is missing as needed.

A way to **rebuild** the replica is mandatory: a handler bug or lost events would otherwise leave a permanent divergence.

## Ownership and the "golden source"

For every fact a **golden source** (system of record) is named: the service whose value is considered true. Other copies are secondary and can be recomputed. If two services consider themselves owners of one field, conflicts arise: either make one the owner or introduce a resolution rule (last write wins, versions, [CRDT](../../../distributed-systems/modules/11-crdt/overview.en.md)).

## What to do with reports

Reports over data of several services are built not with live joins but in a separate analytical store that receives data by events or exports. Then report load does not disturb working services, and service schemas stay closed.

## Search and denormalization

Search across several entities is also implemented as a separate index (for example [OpenSearch](../../../opensearch/overview.en.md)) filled by events. Data in the index is denormalized for queries; that is acceptable because the index is a derived copy, not a source of truth.

## Reconciling a copy with the source

Events get lost and are processed with errors, so a copy of another service's data drifts sooner or later. Reconciliation compares keys and versions and repairs only the differences.

| Key | Source (version, price) | Copy (version, price) | Diagnosis | Action |
|---|---|---|---|---|
| p1 | 3, 100 | 3, 100 | matches | nothing |
| p2 | 5, 250 | 4, 200 | stale | overwrite |
| p3 | 1, 70 | none | missing | add |
| p4 | none | 2, 10 | extra (deleted at the source) | delete |

```mermaid
flowchart LR
    A[get source keys and versions] --> B[compare with the copy]
    B --> C[repair only the differences]
    C --> D[reconcile again: 0 differences]
```

Comparing versions is cheap: a key and a number are sent instead of the whole record. For large tables, checksums over key ranges are compared and only the differing ones are descended into.

Data changes during reconciliation too, so a repair follows the same rule as events: never replace a version with an older one. The number of differences found is a metric: if it does not drop to zero, delivery has a permanent error and reconciliation only hides it.


## When to use

| Situation | Approach |
|---|---|
| a screen collects data of many services | a view (read model) |
| a replica lags or events are lost | rebuild from the log or a snapshot |
| two services change one fact | name a golden source |
| reports over the whole system | a separate analytical store |
| not suitable: a complex view for rare queries | plain composition |

## Try it yourself

1. How to build the view "orders with customer name and payment status" from the events of three services?
2. How to rebuild a replica if a bug is found in the handler?
3. Who is the golden source of the delivery address that the customer enters when ordering?

<details><summary>Answers</summary>

1. Subscribe to the events of orders, customers and payments and update one record by the order identifier; each event changes its own part of the fields.
2. Fix the handler, clear the replica and replay the event log (or a snapshot plus events) again.
3. The order keeps the address at the moment of checkout as its own fact (a snapshot); the customer profile stays the source of the current address. These are two different facts.

</details>

## Common mistakes

- ❌ A replica without a way to rebuild it.
- ❌ Reports as direct queries to services' working databases.
- ❌ No golden source: divergences cannot be resolved.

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
