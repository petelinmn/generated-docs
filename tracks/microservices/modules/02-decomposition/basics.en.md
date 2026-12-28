---
title: "Decomposition: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 02-decomposition
part: 1
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Decomposition: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

After the decision "we build services" ([01 · What microservices are](../01-what-are-microservices/overview.en.md)) the main question is where the boundaries run. A bad cut stays with the system for long: moving boundaries between services is expensive because contracts must change and data must move. The module teaches choosing boundaries by business meaning and checking the choice with numbers.

From the previous module the three ways to organize an application and the price of the network are needed: every operation that crosses a boundary becomes a network chain. By the end of the module the reader can:

- explain why a cut by business capability beats a cut by entities and by technical layers;
- describe a bounded context and show why a shared "product model" for everyone does not work;
- assess a boundary by operations and by the history of joint changes.

The running example is the online shop. Here its system of eight operations is cut in different ways.

## Three ways to cut

An analogy: a company. It can be divided by **professions** (a department of programmers, of lawyers, of accountants), by **documents** (a contracts department, an invoices department, an acts department) or by **lines of work** (sales, purchasing, delivery). To launch a product by the first or second way every department is needed, and coordination is constant. A cut by lines of work lets one department close most tasks.

In architecture these ways look like this:

| Way | Example services | What comes out |
|---|---|---|
| by technical layers | an interface service, a logic service, a data service | any change passes through all layers: a distributed monolith |
| by entities (by nouns) | a products service, an orders service, an addresses service | operations are smeared across services, many network chains |
| by business capabilities | catalog, sales, warehouse, billing, delivery | most operations are inside one service |

A **business capability** is what the business does to bring value: "accept an order", "issue an invoice", "deliver a parcel". Capabilities are stable: the way orders are accepted changes, while the capability stays, so boundaries along them live long.

```mermaid
flowchart LR
    subgraph Catalog
        P[product] --- C[category] --- PR[price]
    end
    subgraph Sales
        CART[cart] --- O[order] --- OL[order line]
    end
    subgraph Warehouse
        S[stock item] --- SUP[supplier]
    end
    subgraph Billing
        PAY[payment]
    end
    subgraph Delivery
        SH[shipment] --- A[address]
    end
    Sales -- product id --> Catalog
    Sales -- reservation --> Warehouse
    Sales -- payment --> Billing
    Sales -- shipping --> Delivery
```

## Experiment: by entities or by capabilities

Check the difference by counting. Eight shop operations, the entities of each, and the number of services involved under two cuts:

| Operation | Entities | By entity | By capability |
|---|---|---|---|
| `place_order` | order, line, stock item, payment | 4 | 3 (sales, warehouse, billing) |
| `cancel_order` | order, line, stock item, payment | 4 | 3 (sales, warehouse, billing) |
| `add_to_cart` | cart, cart item, product | 3 | 2 (sales, catalog) |
| `search_products` | product, category, price | 3 | 1 |
| `update_price` | price, product | 2 | 1 |
| `ship_order` | order, shipment, address | 3 | 2 (sales, delivery) |
| `track_shipment` | shipment, address | 2 | 1 |
| `restock` | stock item, supplier | 2 | 1 |

| Cut | Services | Average per operation | Single-service operations |
|---|---|---|---|
| by entity | 12 | 2.88 | 0 of 8 |
| by capability | 5 | 1.75 | 4 of 8 |


### Walk-through

- The cut **by entity** gives a service per table, and none of the eight operations fits into one service: almost three services on average. This is the very network chain that lowers availability and raises latency.
- The cut **by capability** gives 5 services, and half of the operations are entirely inside one.
- The remaining crossings cannot be removed: they are what [03 · Communication](../03-communication/overview.en.md) and [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md) are for.
- The goal of a cut is not to remove all crossings (impossible) but to make them **rare and explicit**.

The count is simplified: real operations read and write differently, but the method carries over directly — list the operations and entities and count.


## Bounded context

The second tool is an idea from domain-driven design (DDD). A **bounded context** is an area within which words and the model have one meaning. The word "product" means different things in different parts of the shop. Trying to make one "product model" for everyone turns it into a bloated structure that changes for everyone's reasons at once.

```mermaid
flowchart TB
    subgraph Catalog
        A["product: sku, title, description"]
    end
    subgraph Warehouse
        B["product: sku, weight, shelf"]
    end
    subgraph Billing
        C["product: sku, tax class"]
    end
    A -. "only sku is shared" .- B
    B -. "only sku is shared" .- C
```


### Walk-through

- Three models describe the same product, but each has its own fields: the catalog needs no weight, the warehouse needs no description.
- Only `sku`, the identifier, is shared. It is the link between contexts: the sales service stores `sku` and goes to the catalog for details or receives a copy of the needed fields.
- A context boundary is a natural candidate for a service boundary: inside it the model is consistent, outside there is a contract. If a team argues about "what an order is", two contexts are probably mixed in one service.

Strategic design (subdomains, the context map, kinds of relationships between contexts) is covered in the [advanced level](advanced.en.md).


## How to check a boundary

The diagram and the operations show a boundary "on paper". The change history confirms it: if two services almost always change together, the boundary is wrong (or the services should be merged). This measure is called **change coupling**. The data comes from the pull request history: for each one, record which services it touched.

Twelve changes in a quarter:

| What changed together | Changes |
|---|---|
| orders + payment | 4 |
| orders + payment + stock | 1 |
| catalog + search | 1 |
| catalog only | 3 |
| shipping only | 2 |
| stock only | 1 |

| Pair | Together | Share of the changes of the smaller one |
|---|---|---|
| orders + payment | 5 | 100% |
| orders + stock | 1 | 50% |
| payment + stock | 1 | 50% |
| catalog + search | 1 | 100% |


### Walk-through

- `orders+payment`: five joint changes, which is 100 % of the changes of the smaller of the two services. Every time one changed, the other changed too. Either the boundary is wrong (this is one capability, "checkout") or the contract between them is too detailed. A candidate for merging or for revisiting the interface.
- `orders+stock` and `payment+stock`: one joint change out of two possible (50 %), a single case, a one-off task rather than a regularity.
- `catalog+search`: also 100 %, but the cause is a single change. With such a sample no conclusion can be drawn: a threshold on the number of changes (for example at least five) and on time (a quarter or more) is needed.
- The services `shipping` and `catalog` change mostly alone: a sign of healthy boundaries.

## Service size

The question "how small should a service be" sets the wrong frame. Size is defined not by lines of code but by three properties: the team remembers the service entirely, a typical change stays inside it, and it can be rewritten in reasonable time (weeks, not years). A guide: a service is small enough for one team to own it, and large enough that its changes need coordination less often than the service itself does.

## When to use

| Situation | What to do |
|---|---|
| choosing boundaries for a new project | start with capabilities and bounded contexts, a modular monolith, then extract |
| the system is already cut and releases are coordinated | compute change coupling, merge or revisit boundaries |
| many entities, few operations | a cut by capabilities, not "table = service" |
| a team cannot agree on the meaning of a word | check whether two contexts are mixed |
| not suitable: a purely technical system without business logic | boundaries are defined by load and duties (for example a gateway, a store) |

Comparison of cutting approaches:

| Criterion | By layers | By entities | By capabilities | By teams |
|---|---|---|---|---|
| operations inside one service | almost none | rarely | most often | depends on teams |
| stability of the boundary over time | low | medium | high | changes with the org structure |
| matches Conway's law | no | no | yes, if teams follow capabilities | yes |
| risk | distributed monolith | nano-services | misunderstood capabilities | boundaries follow the org chart, not the business |

Styles and boundaries in general are in [architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md); separation principles in code are in [software design](../../../software-design/overview.en.md).

## Try it yourself

1. Under the capability cut, price is moved from the catalog to sales. What happens to the average number of services per operation?
2. An "apply discount" operation is added that touches the cart, the price and the payment. How many services does it involve under the capability cut?
3. Three more changes touching both catalog and search appear in the quarter. What does the measure say about the pair now?

<details><summary>Answers</summary>

1. The average grows from 1.75 to 2.00, and only 2 of 8 operations stay inside one service: search and price update now cross the boundary between catalog and sales. Price is tightly bound to the product, so separating them is wrong. Moving one entity changes many operations, so boundaries are checked on the whole set at once.
2. Three services: sales (cart), catalog (price) and billing (payment); the average over nine operations is 1.89. A reason to ask whether such a chain is needed or the discounted price can be stored in sales.
3. Four joint changes out of four for `search`: 100%, but the sample (4) is still small (a reasonable threshold is at least five), so a conclusion is premature. If the picture repeats, search and catalog should be treated as one capability or the contract simplified.

</details>


## Common beginner mistakes

- ❌ "A service per table": nano-services without operations inside.
- ❌ A cut by layers: a "database" service or a "business logic" service.
- ❌ One shared "product" model for everyone: each context waits for changes tailored to itself.
- ❌ Cutting before understanding the domain: boundaries will have to be redone.
- ❌ Judging by a single change: change coupling is computed on a sample over a quarter.

## Summary

- Boundaries are chosen by business capabilities and bounded contexts.
- A good cut leaves most operations inside one service.
- Between contexts identifiers and events stay shared, not tables.
- A boundary is checked by operations and by joint changes.
- Service size is defined by the team and the speed of change, not by lines of code.

**Next:** how services communicate across the boundaries that could not be removed — in module 03 · Service communication; deeper boundary design — at the [advanced level](advanced.en.md).

## Related materials

- [Previous module: what microservices are](../01-what-are-microservices/overview.en.md)
- Next module: 03 · Service communication
- [Architecture styles: DDD and the context map](../../../system-design/modules/11-architecture-styles/expert.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Evans. Domain-Driven Design Reference](https://www.domainlanguage.com/ddd/reference/)
- [Microservices.io. Decompose by business capability](https://microservices.io/patterns/decomposition/decompose-by-business-capability.html)
- [Microservices.io. Decompose by subdomain](https://microservices.io/patterns/decomposition/decompose-by-subdomain.html)
- [Microsoft. Identify microservice boundaries](https://learn.microsoft.com/azure/architecture/microservices/model/microservice-boundaries)
