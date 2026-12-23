---
title: "Decomposition: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 02-decomposition
part: 1
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

Check the difference with numbers. The model lists eight shop operations and the entities each one touches, and two variants of the cut. The metric: how many services an operation has to involve.

```python
OPS = {
    "place_order":     {"order", "order_line", "stock_item", "payment"},
    "cancel_order":    {"order", "order_line", "stock_item", "payment"},
    "add_to_cart":     {"cart", "cart_item", "product"},
    "search_products": {"product", "category", "price"},
    "update_price":    {"price", "product"},
    "ship_order":      {"order", "shipment", "address"},
    "track_shipment":  {"shipment", "address"},
    "restock":         {"stock_item", "supplier"},
}

BY_CAPABILITY = {
    "product": "catalog", "category": "catalog", "price": "catalog",
    "cart": "sales", "cart_item": "sales", "order": "sales", "order_line": "sales",
    "stock_item": "warehouse", "supplier": "warehouse",
    "payment": "billing",
    "shipment": "delivery", "address": "delivery",
}
BY_ENTITY = {e: e for e in set().union(*OPS.values())}   # one service per noun

def report(name, cut):
    spans = {op: len({cut[e] for e in ents}) for op, ents in OPS.items()}
    single = sum(1 for s in spans.values() if s == 1)
    print(f"{name}: services={len(set(cut.values()))}, "
          f"avg per operation={sum(spans.values()) / len(spans):.2f}, "
          f"single-service operations={single}/{len(OPS)}")
    return spans

report("by entity    ", BY_ENTITY)
spans = report("by capability", BY_CAPABILITY)
print({op: s for op, s in spans.items() if s > 1})
```

Output:

```text
by entity    : services=12, avg per operation=2.88, single-service operations=0/8
by capability: services=5, avg per operation=1.75, single-service operations=4/8
{'place_order': 3, 'cancel_order': 3, 'add_to_cart': 2, 'ship_order': 2}
```

### Walk-through

- The cut **by entities** gives 12 services (one per table), and none of the eight operations fits in one service: on average an operation touches nearly three services (2.88). This is the network chain that lowers availability and raises latency.
- The cut **by capabilities** gives 5 services, and half of the operations (4 of 8) are entirely inside one. On average 1.75 services per operation.
- The remaining operations cross boundaries: placing and cancelling an order touch three services (sales, warehouse, billing), adding to the cart touches two (sales and the catalog for the price), shipping touches two (sales and delivery). These links are unavoidable: that is what 03 · Service communication and 07 · Sagas and consistency are for.
- The goal of a cut is not to remove all crossings (impossible) but to make them **rare and explicit**.

The model is simplified: real operations often read and write differently, but the method carries over directly: list operations and entities and count.

## Bounded context

The second tool is an idea from domain-driven design (DDD). A **bounded context** is an area inside which words and the model have one meaning. The word "product" means a title, description and photos for the catalog; weight, dimensions and a shelf for the warehouse; a tax class for billing. An attempt to make one "product model" for everyone turns it into a bloated class that changes for everyone's reasons at once.

```python
from dataclasses import dataclass

# One word, three meanings: each bounded context has its own model of "product".
@dataclass
class CatalogProduct:          # context: catalog
    sku: str
    title: str
    description: str

@dataclass
class WarehouseProduct:        # context: warehouse
    sku: str
    weight_kg: float
    shelf: str

@dataclass
class BillingProduct:          # context: billing
    sku: str
    tax_class: str

sku = "book-42"               # the only thing the contexts share
catalog = CatalogProduct(sku, "Distributed Systems", "A textbook")
warehouse = WarehouseProduct(sku, 0.8, "A-12")
billing = BillingProduct(sku, "reduced")

for model in (catalog, warehouse, billing):
    print(type(model).__name__, sorted(vars(model)))
print("shared fields:", sorted(set(vars(catalog)) & set(vars(warehouse)) & set(vars(billing))))
```

Output:

```text
CatalogProduct ['description', 'sku', 'title']
WarehouseProduct ['shelf', 'sku', 'weight_kg']
BillingProduct ['sku', 'tax_class']
shared fields: ['sku']
```

### Walk-through

- Three classes describe the same product, but each has its own fields: the catalog does not need weight, the warehouse does not need the description.
- Only `sku`, the identifier, is shared. It is the link between contexts: the sales service stores `sku` and goes to the catalog for details or receives a copy of the needed fields.
- A context boundary is a natural candidate for a service boundary: inside it the model is consistent, outside it is a contract. If a team argues about "what an order is", probably two contexts are mixed in one service.

Strategic design (subdomains, the context map, kinds of relationships between contexts) is covered by the [advanced level](advanced.en.md).

## How to check a boundary

A schema and operations show a boundary "on paper". The change history confirms it: if two services almost always change together, the boundary is wrong (or the services should be merged). This indicator is called **change coupling**. The data comes from the pull request history: for each change, record which services it touched.

```python
from itertools import combinations
from collections import Counter

# Which services were changed by each pull request in the last quarter?
CHANGES = [
    {"orders", "payment"}, {"orders", "payment"}, {"orders", "payment", "stock"},
    {"catalog"}, {"catalog"}, {"catalog", "search"}, {"orders", "payment"},
    {"shipping"}, {"shipping"}, {"stock"}, {"orders", "payment"}, {"catalog"},
]

together = Counter()
alone = Counter()
for change in CHANGES:
    for s in change:
        alone[s] += 1
    for pair in combinations(sorted(change), 2):
        together[pair] += 1

for (a, b), n in together.most_common():
    share = n / min(alone[a], alone[b])
    print(f"{a}+{b}: changed together {n} times, {share:.0%} of the changes of the smaller one")
```

Output:

```text
orders+payment: changed together 5 times, 100% of the changes of the smaller one
orders+stock: changed together 1 times, 50% of the changes of the smaller one
payment+stock: changed together 1 times, 50% of the changes of the smaller one
catalog+search: changed together 1 times, 100% of the changes of the smaller one
```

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

1. In the cut model move `price` from the catalog to sales. How does the average number of services per operation change?
2. Add an operation `apply_discount` with the entities `{"cart", "price", "payment"}`. How many services does it touch under the capability cut?
3. Add three more changes `{"catalog", "search"}` to `CHANGES`. What does the indicator for `catalog+search` say now and how should it be interpreted?

<details><summary>Answers</summary>

1. The average grows from 1.75 to 2.00, and only 2 of 8 operations stay inside one service: `search_products` and `update_price` now cross the boundary between the catalog and sales. A price is tightly tied to a product, so separating them is wrong. Moving one entity changes many operations, so boundaries are checked on the whole set at once.
2. Three services: sales (`cart`), the catalog (`price`) and billing (`payment`); the average over nine operations is 1.89. An operation that goes to three places every time is a reason to ask whether such a chain is needed or whether the discount price can be kept in sales.
3. Four joint changes out of four for `search`: 100 %, but the sample (4) is still below the threshold of five, so the conclusion is premature. If the picture repeats during the quarter, search and the catalog should be treated as one capability or the contract simplified.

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
