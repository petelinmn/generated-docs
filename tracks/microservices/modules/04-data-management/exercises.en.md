---
title: "Exercises: Data in microservices"
lang: en
track: microservices
kind: module
doc: exercises
slug: 04-data-management
part: 1
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Data in microservices

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Batch composition

**Task:** there are three orders: No. 1 and No. 3 belong to customer 1, No. 2 to customer 2. Draw the exchange between the orders and customers services that gets the names in one call, and the composition result.

<details><summary>Hint</summary>

First collect the set of unique customer ids.

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant O as Orders
    participant C as Customers
    O->>C: names for 1 and 2
    C-->>O: 1 = Ada, 2 = Linus
    Note over O: match with the orders
```

| Order | Customer |
|---|---|
| 1 | Ada |
| 2 | Linus |
| 3 | Ada |

One call. The number of unique customers affects only the size of the set; the number of calls does not depend on the number of orders.

</details>


## 2. 🟡 Replica version

**Task:** the replica holds the name `Ada` at version 1. Events arrive: "Ada Lovelace, version 2", then a late "Ada, version 1". Which rule protects the replica and what ends up in it?

<details><summary>Hint</summary>

Keep the version number with the name and compare.

</details>

<details><summary>Solution</summary>

The rule: an event is applied only if its version is higher than the current one.

| Event | Current version | Apply? | Replica after |
|---|---|---|---|
| Ada Lovelace, v2 | 1 | yes | Ada Lovelace, v2 |
| Ada, v1 | 2 | no | Ada Lovelace, v2 |

The version makes the update resistant both to repeats and to reordering.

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
