---
title: "What microservices are: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 01-what-are-microservices
part: 1
tags: [microservices, monolith, modular-monolith, independent-deployment, distribution-cost]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# What microservices are: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md), [distributed systems fundamentals](../../../distributed-systems/modules/01-fundamentals/overview.en.md) · **Time:** ~1.5 h

## What this module is about

The first question of any project: build one application or many small ones? The answer "microservices, because big companies do it" is the most common and most expensive mistake. This module explains what exactly changes when moving from one application to a set of services, what is gained and what it costs, and how to choose the right option for a specific system.

Two earlier materials are needed: [architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md) (a monolith and services as ways of cutting) and [distributed systems fundamentals](../../../distributed-systems/modules/01-fundamentals/overview.en.md) (the network is unreliable, partial failure is the norm). Here they are brought into one picture.

By the end of the module the reader can:

- tell a monolith, a modular monolith and microservices apart by three signs: the unit of deployment, data ownership and the way parts communicate;
- show on step-by-step traces what exactly is lost when leaving the process boundary: the transaction, availability and speed;
- name the conditions under which microservices pay off and the conditions under which a modular monolith is better.

**The running example of the track** is an online shop: orders, stock, payment, shipping. In this module it lives as a monolith and is then cut into three services.

## Three ways to organize an application

An analogy: a restaurant. A **monolith** is one kitchen, one cook-generalist or one brigade, one storeroom: everything is close, agreeing is easy, but during a repair the whole kitchen is closed, and only the whole kitchen can be enlarged. A **modular monolith** is the same kitchen divided into stations (cold, hot, pastry) with hatches for passing orders: the boundaries are clear, and the building is one. **Microservices** are a chain of separate outlets: each has its own kitchen, storeroom and team, and orders between outlets are carried by couriers. Outlets can be opened and closed one at a time, but a courier can be late, get lost or deliver an order twice.

```mermaid
flowchart TB
    subgraph M["Monolith"]
        direction LR
        A1[orders] --- B1[stock] --- C1[payment]
        DB1[(one database)]
        A1 & B1 & C1 --> DB1
    end
    subgraph MM["Modular monolith"]
        direction LR
        A2[orders] -- interface --> B2[stock]
        B2 -- interface --> C2[payment]
        DB2[(one database,<br/>tables per module)]
        A2 & B2 & C2 --> DB2
    end
    subgraph MS["Microservices"]
        direction LR
        A3[orders] -- network --> B3[stock]
        A3 -- network --> C3[payment]
        A3 --> D3[(database)]
        B3 --> E3[(database)]
        C3 --> F3[(database)]
    end
```

| Sign | Monolith | Modular monolith | Microservices |
|---|---|---|---|
| unit of deployment | one | one | one per service |
| data | shared tables | tables belong to modules | each service has its own database |
| how parts communicate | function call | call through a module interface | network call or message |
| transaction across parts | one transaction | one transaction (not recommended) | none, sagas are needed |
| failure of one part | everything fails | everything fails | can be isolated |

A **microservice** is a small service built around one business capability that owns its data, is **deployed independently** (a new version of one service is released without the others) and talks to other services over the network. Size in lines of code does not define it: the boundaries of responsibility and independence do. How to draw those boundaries is covered in the next module.

## What the monolith gives: one transaction

Start with the shop as a monolith. An order is three actions: take the item from stock, create the order record, charge the payment. In one program with one database all three run in a **transaction**: either all or none. Three orders with 5 books in stock:

```text
order 1: 2 books, card accepted
  BEGIN -> stock 5 -> 3, order row added, payment row added -> COMMIT
order 2: 1 book, card declined
  BEGIN -> stock 3 -> 2, order row added, payment fails     -> ROLLBACK
  state after: stock 3, orders 1, payments 1
order 3: 9 books
  BEGIN -> stock would become -6, the database rejects it   -> ROLLBACK
  state after: stock 3
```


### Walk-through

- In the second order the stock was already reduced and the order recorded, but the payment error rolls back the whole transaction: no trace of the failed order remains.
- The third order breaks the rule "stock is not below zero": the database itself rejects the operation.
- No "undo" code had to be written: the database provided atomicity. This is the hidden convenience of a monolith and the first thing lost when it is cut apart.


## What the network takes away: transaction, availability, speed

Now the same shop where stock, orders and payment are separate services with separate data. Calls between them go over the network and there is no shared transaction. An order for one book, the card is declined:

```mermaid
sequenceDiagram
    participant O as Orders
    participant S as Stock
    participant P as Payment
    O->>S: reserve 1 book
    S-->>O: ok (committed: stock 5 → 4)
    O->>O: create order (committed)
    O->>P: charge
    P-->>O: card declined
    Note over O,S: no shared rollback: reservation and order remain
    O->>S: compensation: release reservation
    O->>O: compensation: cancel order
```

| Variant | Stock | Orders | Payments |
|---|---|---|---|
| without compensations | 4 | 1 | 0 |
| with compensations | 5 | 0 | 0 |


### Walk-through

- Without compensations an "order without payment" and a reserved book remain: each service committed its own part, and no single call rolls it back.
- Explicit undo actions are called **compensations**, and a chain of steps with them is a saga ([module 07](../07-sagas-and-consistency/overview.en.md)). A compensation can fail too: the stock service may be down at the moment of rollback, so it is retried until it succeeds.

The second loss is availability. If a request has to call several services in sequence and each is available 99.9%, the request succeeds only when all of them are.

```mermaid
flowchart LR
    R[request] --> A["service 1<br/>99.9%"] --> B["service 2<br/>99.9%"] --> C["service 3<br/>99.9%"] --> OK["success<br/>≈ 99.7%"]
```

| Services in the chain | Availability | Downtime per year, about | Call latency in process / over network |
|---|---|---|---|
| 1 | 99.90% | 526 min | 0.001 / 2 ms |
| 5 | 99.50% | 2,600 min | 0.005 / 10 ms |
| 10 | 99.00% | 5,200 min | 0.01 / 20 ms |
| 20 | 98.02% | 10,400 min | 0.02 / 40 ms |


### Walk-through

- The availability of a chain is the product of availabilities: `0.999^5 ≈ 99.50%`. Twenty services push the system below 99% and close to 98%: each service is "reliable", the system as a whole is not.
- A function call costs microseconds, a network call milliseconds (2 ms is assumed in the table), and in a sequential chain the delays add up. Real values depend on the network and serialisation; what matters is the orders-of-magnitude gap and that it accumulates.

The conclusion from both examples: microservices **add** complexity rather than remove it. They move it from the code into the network and the organisation.


## What microservices give

If the price is that high, why bother? The gain is real, but it is organizational and about scale, not "technological":

- **Independent releases.** The stock team ships a new version without coordinating with the payment team. In a monolith all changes go through a shared release cycle.
- **Independent scaling.** The catalog is read a hundred times more often than orders are placed: one can run 20 copies of the catalog and 2 of payment. A monolith scales as a whole.
- **Fault isolation.** A failing recommendation service must not bring down checkout, provided services are designed to be resilient ([module 06](../06-resilience/overview.en.md)).
- **Freedom of technology.** The search service may use another language and another database. This is an extra possibility rather than a goal: very different technologies are expensive to maintain.
- **A bounded codebase.** A new developer understands one service, not a million lines.

All these gains show up when there are several teams, stable boundaries between parts and mature deployment and monitoring infrastructure.

## When to use

| Situation | What to choose |
|---|---|
| one person or a team up to ~10, the product is looking for a market | a monolith; boundaries can be drawn later |
| one team, but the system grows and parts differ noticeably | a modular monolith |
| several teams get in each other's way in one release cycle | microservices along team boundaries |
| parts of the system are loaded by orders of magnitude differently | extract those parts as services, keep the rest |
| a part needs independent availability (for example, accepting payments) | extract that part |
| no automated deployment, monitoring or on-call culture | not suitable: infrastructure first, [Kubernetes](../../../kubernetes/overview.en.md), [observability](../../../observability/overview.en.md) |
| the domain boundaries are not clear yet | not suitable: a wrong cut costs more than no cut |

Comparison with alternatives:

| Criterion | Monolith | Modular monolith | Microservices | Serverless functions |
|---|---|---|---|---|
| speed of starting development | maximal | high | low (a platform is needed) | medium |
| transactions | its own | its own | none, only sagas | none |
| independent releases | no | no | yes | yes |
| operational complexity | low | low | high | medium, depends on the platform |
| fits several teams | poorly | moderately | well | well |

Styles, their boundaries and transitions are covered in more detail in the [system design](../../../system-design/modules/11-architecture-styles/overview.en.md) track; the theoretical basis of failures is in [distributed systems](../../../distributed-systems/overview.en.md).

## A modular monolith as an honest alternative

Often the best move is not to choose between the extremes but to build a monolith with microservice boundaries: modules own their tables and talk through interfaces. Then, when one module is "ripe" for extraction, the boundary is already there.

```mermaid
flowchart LR
    subgraph P["one process"]
        O["Orders module<br/>table orders_lines"] -->|"price(sku)"| C["Catalog module<br/>table catalog_items"]
    end
    O -. "forbidden: reading catalog_items directly" .-> C
```

The orders module does not read the catalog table: it gets the price through the `price(sku)` operation of the public interface. If the catalog becomes a service, only the implementation of this operation changes (it becomes a network call, with all the consequences from the previous section), and the orders module stays as it was. Cutting in advance is cheap in a monolith and very expensive afterwards.


## Try it yourself

1. Each of five services in a chain is 99% available. What does the chain give?
2. A fourth step is added to the order scenario after payment — arranging delivery, which can fail too. What has to be undone now?
3. The orders module starts reading the `catalog_items` table directly. What breaks when the catalog is extracted into a service?

<details><summary>Answers</summary>

1. `0.99 ^ 5 ≈ 95.1%`: almost 18 days of downtime a year. Every "nine" per service matters a lot.
2. A delivery failure requires undoing the payment (a refund), the order and the stock reservation: there are now three compensations, and their order matters. The longer the chain, the harder it gets; that is one reason to keep an operation inside one service where possible.
3. Reading another module's table creates a hidden coupling through data: once the catalog is extracted such a query cannot run, because the table is no longer in this database. The orders module has to be rewritten. That is why modules talk only through interfaces.

</details>


## Common beginner mistakes

- ❌ Choosing microservices "because big companies do": they have hundreds of teams, you have one.
- ❌ Starting with dozens of services in an empty project: boundaries are guessed wrong, and each mistake is expensive.
- ❌ Splitting by technical layers ("database service", "logic service") instead of business boundaries.
- ❌ Leaving a shared database "for now": services are coupled through tables, and there are no independent releases.
- ❌ Treating a service call as a function call: it has a different speed, failures and error semantics.

## Summary

- Three ways to organize: monolith, modular monolith, microservices; they differ in the unit of deployment, data ownership and the way parts communicate.
- A monolith gives one transaction; when cutting, sagas and compensations replace it.
- Chain availability is the product of availabilities, and delays add up.
- The gain of microservices is organizational: independent releases, scaling and fault isolation with several teams.
- A modular monolith is a safe step: boundaries are ready, the price of the network is not yet paid.

**Next:** how to choose boundaries so the cut does not have to be redone — in module [02 "Decomposition"](../02-decomposition/overview.en.md); traps, Conway's law and ways to decide — at the [advanced level](advanced.en.md).

## Related materials

- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Distributed systems fundamentals](../../../distributed-systems/modules/01-fundamentals/overview.en.md)
- [Reliability](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- Next module: decomposition

## Sources

- [Fowler, Lewis. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microservices.io. Monolithic architecture pattern](https://microservices.io/patterns/monolithic.html)
- [Microsoft. Microservices architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/microservices)
