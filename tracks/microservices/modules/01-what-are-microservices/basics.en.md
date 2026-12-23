---
title: "What microservices are: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 01-what-are-microservices
part: 1
tags: [microservices, monolith, modular-monolith, independent-deployment, distribution-cost]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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
- show on runnable models what exactly is lost when leaving the process boundary: the transaction, availability and speed;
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

Start with the monolith shop. An order is three actions: take the goods from stock, create the order record, process the payment. In one program with one database all three run in a **transaction**: all or none. The example uses `sqlite3` from the standard library.

```python
"""Monolith: one transaction covers stock, payment and order."""
import sqlite3

def setup() -> sqlite3.Connection:
    db = sqlite3.connect(":memory:")
    db.executescript("""
        CREATE TABLE stock (sku TEXT PRIMARY KEY, qty INTEGER CHECK (qty >= 0));
        CREATE TABLE payments (order_id INTEGER, amount REAL);
        CREATE TABLE orders (id INTEGER PRIMARY KEY, sku TEXT, qty INTEGER);
        INSERT INTO stock VALUES ('book', 5);
    """)
    return db

def place_order(db, sku, qty, amount, card_ok):
    with db:  # one transaction: commit on success, rollback on any exception
        db.execute("UPDATE stock SET qty = qty - ? WHERE sku = ?", (qty, sku))
        cur = db.execute("INSERT INTO orders (sku, qty) VALUES (?, ?)", (sku, qty))
        if not card_ok:
            raise RuntimeError("card declined")
        db.execute("INSERT INTO payments VALUES (?, ?)", (cur.lastrowid, amount))

db = setup()
place_order(db, "book", 2, 40.0, card_ok=True)
try:
    place_order(db, "book", 1, 20.0, card_ok=False)
except RuntimeError as e:
    print("error:", e)
print("stock:", db.execute("SELECT qty FROM stock").fetchone()[0])
print("orders:", db.execute("SELECT COUNT(*) FROM orders").fetchone()[0])
print("payments:", db.execute("SELECT COUNT(*) FROM payments").fetchone()[0])
try:
    place_order(db, "book", 9, 1.0, card_ok=True)
except sqlite3.IntegrityError as e:
    print("error:", e)
print("stock:", db.execute("SELECT qty FROM stock").fetchone()[0])
```

Output:

```text
error: card declined
stock: 3
orders: 1
payments: 1
error: CHECK constraint failed: qty >= 0
stock: 3
```

### Walk-through

- The order with a declined card (`card declined`): inside `with db:` the stock has already decreased and the order is written, but the exception rolls the whole transaction back. Hence `stock: 3` (it was 5, one successful order of 2 items was sold), `orders: 1`, `payments: 1`: the failed order left no traces.
- An attempt to order 9 items violates the `qty >= 0` constraint: the database itself rejects the operation, and the stock is again `3`.
- The programmer did not have to write "undo" code: the database provided atomicity. This is the hidden convenience of a monolith and the first thing that disappears when cutting.

## What the network takes away: transaction, availability, speed

Now the same shop where stock, orders and payment are separate services with separate data. Calls between them go over the network, and there is no shared transaction.

```python
"""Microservices: each service owns its data; no shared transaction."""
class StockService:
    def __init__(self): self.qty = {"book": 5}
    def reserve(self, sku, n): self.qty[sku] -= n
    def release(self, sku, n): self.qty[sku] += n

class OrderService:
    def __init__(self): self.orders = []
    def create(self, sku, n): self.orders.append((sku, n)); return len(self.orders)

class PaymentService:
    def __init__(self): self.payments = []
    def charge(self, order_id, amount, card_ok):
        if not card_ok:
            raise RuntimeError("card declined")
        self.payments.append((order_id, amount))

stock, orders, payments = StockService(), OrderService(), PaymentService()

def place_order(sku, n, amount, card_ok, compensate=False):
    stock.reserve(sku, n)                      # call 1: committed in the stock service
    order_id = orders.create(sku, n)           # call 2: committed in the order service
    try:
        payments.charge(order_id, amount, card_ok)   # call 3: fails
    except RuntimeError:
        if compensate:                         # undo is now our job
            orders.orders.pop()
            stock.release(sku, n)
        raise

try:
    place_order("book", 1, 20.0, card_ok=False)
except RuntimeError as e:
    print("error:", e)
print("without compensation: stock", stock.qty["book"], "orders", len(orders.orders), "payments", len(payments.payments))
try:
    place_order("book", 1, 20.0, card_ok=False, compensate=True)
except RuntimeError:
    pass
print("with compensation:    stock", stock.qty["book"], "orders", len(orders.orders), "payments", len(payments.payments))
```

Output:

```text
error: card declined
without compensation: stock 4 orders 1 payments 0
with compensation:    stock 4 orders 1 payments 0
```

### Walk-through

- After the first order with a payment failure: `stock 4`, `orders 1`, `payments 0`. The stock service decreased the quantity, the order service recorded the order, the payment failed, and this cannot be rolled back with one call: each service committed its own part. An "order without payment" and goods held in reserve are left.
- The second order with `compensate=True` returns the quantity and removes the order by hand, so the numbers did not change compared with the first run (`4`, `1`, `0`): the leak from the first order remains, and the second added no damage. Such explicit "undo" steps are called **compensations**, and their orchestration is a saga. A compensation can also fail: the stock service may be unavailable at the moment of the rollback.

The second loss is availability. If handling a request requires calling N services in sequence and each is 99.9 % available, the request succeeds only when all of them are available.

```python
"""The price of a network call: availability and latency add up along a chain."""
import random

def chain_availability(per_service: float, length: int) -> float:
    return per_service ** length

for n in (1, 3, 5, 10, 20):
    a = chain_availability(0.999, n)
    print(f"{n:>2} services in a chain: {a:.4%} available, ~{(1 - a) * 365 * 24 * 60:.0f} min/year down")

random.seed(7)
def simulate(length, p_ok, requests=100_000):
    ok = sum(all(random.random() < p_ok for _ in range(length)) for _ in range(requests))
    return ok / requests
print("simulated, 5 services:", f"{simulate(5, 0.999):.3%}")

IN_PROCESS_MS, NETWORK_MS = 0.001, 2.0
for calls in (1, 5, 10):
    print(f"{calls:>2} sequential calls: in-process {calls * IN_PROCESS_MS:.3f} ms, over network {calls * NETWORK_MS:.1f} ms")
```

Output:

```text
 1 services in a chain: 99.9000% available, ~526 min/year down
 3 services in a chain: 99.7003% available, ~1575 min/year down
 5 services in a chain: 99.5010% available, ~2623 min/year down
10 services in a chain: 99.0045% available, ~5232 min/year down
20 services in a chain: 98.0189% available, ~10413 min/year down
simulated, 5 services: 99.502%
 1 sequential calls: in-process 0.001 ms, over network 2.0 ms
 5 sequential calls: in-process 0.005 ms, over network 10.0 ms
10 sequential calls: in-process 0.010 ms, over network 20.0 ms
```

### Walk-through

- The availability of a chain is the product of availabilities: `0.999^5 ≈ 99.50 %`, about 2600 minutes of downtime a year instead of 526 for one service. A simulation of 100,000 requests gave `99.502 %`, confirming the calculation.
- Twenty services in a chain push the system below 98 %. Each service is "reliable" on its own, but the system as a whole is not.
- Speed: a function call costs microseconds, a network call milliseconds (2 ms in the model), and in a sequential chain the delays add up: ten calls give 20 ms against 0.01 ms. Real delays depend on the network and serialization; what matters is the difference of orders of magnitude and that it accumulates.

The conclusion from the three experiments: microservices **add** complexity, they do not remove it. They move complexity from the code into the network and the organization.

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

Often the best move is not to choose between extremes but to build a monolith with microservice boundaries: modules own their tables and communicate through interfaces. Then, when one module "matures" for extraction, the boundary is already there.

```python
"""A modular monolith: modules talk through public interfaces and own their tables."""
import sqlite3

class Catalog:
    """Module 'catalog': owns table catalog_items, exposes price()."""
    def __init__(self, db):
        self._db = db
        db.execute("CREATE TABLE catalog_items (sku TEXT PRIMARY KEY, price REAL)")
        db.execute("INSERT INTO catalog_items VALUES ('book', 20.0)")
    def price(self, sku: str) -> float:
        return self._db.execute("SELECT price FROM catalog_items WHERE sku=?", (sku,)).fetchone()[0]

class Orders:
    """Module 'orders': owns table orders_lines, calls Catalog only through its interface."""
    def __init__(self, db, catalog: Catalog):
        self._db, self._catalog = db, catalog
        db.execute("CREATE TABLE orders_lines (sku TEXT, qty INTEGER, unit_price REAL)")
    def add_line(self, sku, qty):
        self._db.execute("INSERT INTO orders_lines VALUES (?,?,?)", (sku, qty, self._catalog.price(sku)))
    def total(self) -> float:
        return self._db.execute("SELECT SUM(qty*unit_price) FROM orders_lines").fetchone()[0]

db = sqlite3.connect(":memory:")
orders = Orders(db, Catalog(db))
orders.add_line("book", 3)
print("total:", orders.total())
# Later, 'catalog' can move to its own process: only Catalog.price() has to become a network call.
```

Output:

```text
total: 60.0
```

The `Orders` module does not read the `catalog_items` table: it gets the price by calling `Catalog.price()`. If the catalog becomes a service, only the implementation of this method changes (it becomes a network call, with all the consequences from the previous section), while `Orders` stays the same. Such a "cut in advance" is cheap in a monolith and very expensive afterwards.

## Try it yourself

1. In `ex3.py` change the service availability to `0.99`. What percentage does a chain of five services give?
2. In `ex2.py` add a fourth step (a shipping service) after payment that can also fail. What must be rolled back now?
3. In `ex5.py` try reading `catalog_items` directly in `Orders.total`. What breaks when the catalog is extracted into a service?

<details><summary>Answers</summary>

1. `0.99 ** 5 ≈ 95.1 %`: almost 18 days of downtime a year. Every "nine" per service matters a lot.
2. A shipping failure requires cancelling the payment (a refund), the order and the stock reservation: there are now three compensations, and their order matters. The longer the chain, the harder it is; this is one reason to keep an operation inside one service where possible.
3. Reading another module's table directly creates a hidden coupling through data: after the catalog is extracted such a query cannot run, because the table is no longer in this database. `Orders` would have to be rewritten. That is why modules communicate only through interfaces.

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
