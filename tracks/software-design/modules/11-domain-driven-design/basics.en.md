---
title: "Domain-driven design: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 11-domain-driven-design
part: 3
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Domain-driven design: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In a complex subject area code drifts from the business language: an "order" in sales and in shipping are different things, rules like "an order cannot be changed after placing" are scattered across controllers and tables dictate classes. Domain-driven design (DDD) builds code around the model of the subject area. The module analyzes the entity and the value object, the aggregate and invariants, the domain event and the bounded context; the through scenario shows an order as an aggregate root, the event "order placed" and translation of a customer between the sales and shipping contexts. It builds on encapsulation and "Tell, Don't Ask" from [module 02](../02-core-principles/basics.en.md), the repository from [module 09](../09-data-access-patterns/basics.en.md) and the domain boundary from [module 10](../10-architectural-patterns/basics.en.md).

By the end of the module the reader can:

- tell an entity from a value object;
- protect invariants inside an aggregate;
- publish a domain event as a fact in the past tense;
- draw a context boundary and translate data across it.

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs. The wording of the Python `unhashable` error belongs to version 3.15 and differs slightly in other versions.

## Why DDD

When the logic is complex, the most expensive mistake is a wrong understanding of the subject area. DDD lowers the risk: developers and experts build a shared model and language, and the code mirrors them literally. Then a new requirement is read from the model rather than from a scatter of conditions.

| Concept | What it is |
|---|---|
| Ubiquitous language | a shared vocabulary of experts and developers, the same in code |
| Bounded context | a boundary inside which the model and terms are unambiguous |
| Entity | an object with identity living through time |
| Value object | an object without identity, defined by its values |
| Aggregate | a group of objects with a root and shared invariants |
| Domain event | a fact that happened in the domain |

## Entity and value object

A **value object** (money, an address, a date range) is immutable, compared by values and interchangeable: five euros equal five euros. An **entity** (a customer, an order) is defined by identity: the customer stays the same even after a rename:
```csharp
// Value object: no identity, equality by value, immutable
public record Money(decimal Amount, string Currency)
{
    public Money Add(Money other) =>
        other.Currency == Currency ? this with { Amount = Amount + other.Amount }
                                   : throw new InvalidOperationException("different currencies");
}

// Entity: identity matters, state may change over time
public class Customer(Guid id, string name)
{
    public Guid Id { get; } = id;
    public string Name { get; set; } = name;

    public override bool Equals(object? obj) => obj is Customer c && c.Id == Id;     // equality by identity
    public override int GetHashCode() => Id.GetHashCode();
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new Money(5, "EUR") == new Money(5, "EUR"));                 // two different objects, equal values

        var id = Guid.NewGuid();
        var before = new Customer(id, "Ann");
        var after = new Customer(id, "Ann Smith");                                     // the same customer, renamed
        Console.WriteLine($"same customer: {before.Equals(after)}");
        Console.WriteLine($"different customers: {!new Customer(Guid.NewGuid(), "Ann").Equals(before)}");
    }
}
```

```python
from dataclasses import dataclass
from uuid import UUID, uuid4


@dataclass(frozen=True)                          # value object: no identity, equality by value, immutable
class Money:
    amount: float
    currency: str

    def add(self, other: "Money") -> "Money":
        if other.currency != self.currency:
            raise ValueError("different currencies")
        return Money(self.amount + other.amount, self.currency)


class Customer:                                  # entity: identity matters, state may change over time
    def __init__(self, id: UUID, name: str) -> None:
        self.id, self.name = id, name

    def __eq__(self, other) -> bool:             # equality by identity
        return isinstance(other, Customer) and other.id == self.id

    def __hash__(self) -> int:
        return hash(self.id)


print(Money(5, "EUR") == Money(5, "EUR"))        # two different objects, equal values

id = uuid4()
before = Customer(id, "Ann")
after = Customer(id, "Ann Smith")                # the same customer, renamed
print(f"same customer: {before == after}")
print(f"different customers: {Customer(uuid4(), 'Ann') != before}")
```

```text
True
same customer: True
different customers: True
```

`record` in C# and a `frozen` `dataclass` in Python give equality by value out of the box. For an entity equality by identifier is written explicitly (`Equals`/`GetHashCode`, `__eq__`/`__hash__`). Value objects replace [primitives](../08-code-smells-and-refactoring/basics.en.md).

## An aggregate — a consistency boundary

An **aggregate** is a group of objects that change together. One of them is the **root**: changes are made only through it, and it guarantees an **invariant** (a rule that is always true). Here an order does not let the total exceed the limit:
```csharp
public record OrderLine(string Sku, int Quantity, decimal Price);

// Aggregate root: the only way in; it protects the invariant "an order total never exceeds the limit"
public class Order
{
    private readonly List<OrderLine> _lines = new();
    public IReadOnlyList<OrderLine> Lines => _lines;            // read-only view: outsiders cannot add lines directly
    public decimal Limit { get; }
    public Order(decimal limit) => Limit = limit;

    public decimal Total => _lines.Sum(l => l.Quantity * l.Price);

    public void AddLine(string sku, int quantity, decimal price)
    {
        if (quantity <= 0) throw new ArgumentException("quantity must be positive");
        if (Total + quantity * price > Limit) throw new InvalidOperationException($"limit {Limit} exceeded");
        _lines.Add(new OrderLine(sku, quantity, price));
    }
}

public static class Demo
{
    public static void Run()
    {
        var order = new Order(100m);
        order.AddLine("pen", 10, 2m);
        try { order.AddLine("book", 10, 10m); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
        Console.WriteLine($"lines: {order.Lines.Count}, total: {order.Total}");
        // order.Lines.Add(...) does not compile: IReadOnlyList has no Add
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class OrderLine:
    sku: str
    quantity: int
    price: float


class Order:                                     # aggregate root: the only way in; it protects the invariant
    def __init__(self, limit: float) -> None:
        self.limit = limit
        self._lines: list[OrderLine] = []

    @property
    def lines(self) -> tuple[OrderLine, ...]:    # a read-only view: outsiders cannot append directly
        return tuple(self._lines)

    @property
    def total(self) -> float:
        return sum(l.quantity * l.price for l in self._lines)

    def add_line(self, sku: str, quantity: int, price: float) -> None:
        if quantity <= 0:
            raise ValueError("quantity must be positive")
        if self.total + quantity * price > self.limit:
            raise ValueError(f"limit {self.limit} exceeded")
        self._lines.append(OrderLine(sku, quantity, price))


order = Order(100)
order.add_line("pen", 10, 2)
try:
    order.add_line("book", 10, 10)
except ValueError as e:
    print(e)
print(f"lines: {len(order.lines)}, total: {order.total}")
```

```text
limit 100 exceeded
lines: 1, total: 20
```

An attempt to add a line over the limit is rejected, and the list of lines is exposed read-only: the root cannot be bypassed to break the invariant. This is [Tell, Don't Ask](../02-core-principles/basics.en.md) at the scale of a model.

## A domain event

An event is a fact that has already happened in the domain (`OrderPlaced`, a name in the past tense). An aggregate only **records** the event, and it is published after a successful save; subscribers react each in its own way:
```csharp
public record OrderPlaced(int OrderId, decimal Total);        // a fact that happened, named in the past tense

public class Order(int id, decimal total)
{
    private readonly List<object> _events = new();
    public IReadOnlyList<object> Events => _events;

    public void Place() => _events.Add(new OrderPlaced(id, total));   // the aggregate records, it does not send
    public void ClearEvents() => _events.Clear();
}

public class EventDispatcher
{
    private readonly List<Action<object>> _handlers = new();
    public void Subscribe(Action<object> handler) => _handlers.Add(handler);
    public void Dispatch(IEnumerable<object> events)
    {
        foreach (var e in events) foreach (var h in _handlers) h(e);
    }
}

public static class Demo
{
    public static void Run()
    {
        var dispatcher = new EventDispatcher();
        dispatcher.Subscribe(e => { if (e is OrderPlaced p) Console.WriteLine($"email: order {p.OrderId} placed, total {p.Total}"); });
        dispatcher.Subscribe(e => { if (e is OrderPlaced p) Console.WriteLine($"stock: reserve items for order {p.OrderId}"); });

        var order = new Order(7, 59.9m);
        order.Place();
        // ... the order is saved here; only after a successful save are the events published
        dispatcher.Dispatch(order.Events);
        order.ClearEvents();
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class OrderPlaced:                               # a fact that happened, named in the past tense
    order_id: int
    total: float


class Order:
    def __init__(self, id: int, total: float) -> None:
        self.id, self.total, self.events = id, total, []

    def place(self) -> None:
        self.events.append(OrderPlaced(self.id, self.total))   # the aggregate records, it does not send


class EventDispatcher:
    def __init__(self) -> None:
        self._handlers = []

    def subscribe(self, handler) -> None:
        self._handlers.append(handler)

    def dispatch(self, events) -> None:
        for event in events:
            for handler in self._handlers:
                handler(event)


dispatcher = EventDispatcher()
dispatcher.subscribe(lambda e: print(f"email: order {e.order_id} placed, total {e.total}"))
dispatcher.subscribe(lambda e: print(f"stock: reserve items for order {e.order_id}"))

order = Order(7, 59.9)
order.place()
# ... the order is saved here; only after a successful save are the events published
dispatcher.dispatch(order.events)
order.events.clear()
```

```text
email: order 7 placed, total 59.9
stock: reserve items for order 7
```

The order does not know that an email and a stock reservation will be sent: these reactions are added by subscribers, and the aggregate does not change ([Observer](../05-behavioral-patterns-1/overview.en.md)).

## A bounded context

The word "product" in sales is a price, in shipping it is weight and dimensions. A single "product for everything" model turns into a bloated class with contradictions. Better two contexts with their own models and a **translation layer** (an anti-corruption layer) at the boundary:
```csharp
// Context "Sales": a product is something with a price
public class SalesProduct { public string Sku = ""; public decimal Price; }

// Context "Shipping": a product is something with weight and size; it has no price at all
public class ShippingItem { public string Sku = ""; public double WeightKg; }

// Anti-corruption layer: translates the other context's model; the contexts never share classes
public class ShippingCatalog
{
    private readonly Dictionary<string, double> _weights = new() { ["pen"] = 0.02, ["book"] = 0.5 };

    public ShippingItem ToShippingItem(SalesProduct product) =>
        new() { Sku = product.Sku, WeightKg = _weights.GetValueOrDefault(product.Sku, 1.0) };
}

public static class Demo
{
    public static void Run()
    {
        var sold = new SalesProduct { Sku = "book", Price = 12m };
        var item = new ShippingCatalog().ToShippingItem(sold);
        Console.WriteLine($"sales sees {sold.Sku} for {sold.Price}; shipping sees {item.Sku} weighing {item.WeightKg} kg");
    }
}
```

```python
from dataclasses import dataclass


@dataclass
class SalesProduct:                              # context "Sales": a product is something with a price
    sku: str
    price: float


@dataclass
class ShippingItem:                              # context "Shipping": weight and size; no price at all
    sku: str
    weight_kg: float


class ShippingCatalog:                           # anti-corruption layer: translates the other context's model
    _weights = {"pen": 0.02, "book": 0.5}

    def to_shipping_item(self, product: SalesProduct) -> ShippingItem:
        return ShippingItem(product.sku, self._weights.get(product.sku, 1.0))


sold = SalesProduct("book", 12)
item = ShippingCatalog().to_shipping_item(sold)
print(f"sales sees {sold.sku} for {sold.price}; shipping sees {item.sku} weighing {item.weight_kg} kg")
```

```text
sales sees book for 12; shipping sees book weighing 0.5 kg
```

The contexts do not share classes: `ShippingCatalog` translates `SalesProduct` into `ShippingItem`. A change to the sales model does not break shipping as long as the translation did not change.

## Common beginner mistakes

- ❌ One class for all meanings of a word → ✅ separate models in different contexts.
- ❌ Changing parts of an aggregate bypassing the root → ✅ only through the root.
- ❌ An entity without an identifier or with equality on all fields → ✅ explicit identity.
- ❌ A mutable value object → ✅ an immutable one.
- ❌ DDD "just in case" for CRUD → ✅ only for complex logic.

## An analogy: a warehouse and accounting

The word "goods" in a warehouse means boxes on a shelf and in accounting a line with a price and VAT. These are two contexts; a common dictionary is not needed, a translator at the border is. The order itself is like a folder of documents: its content can be changed only through a clerk (the aggregate root) who watches that it does not contain an empty order or a foreign currency. A 5-euro bill equals any other such bill — it is a value; customer number 7 remains themself even after changing the address — it is an entity.

```mermaid
flowchart LR
    subgraph Sales
      O[Order aggregate] --> E[OrderPlaced event]
    end
    E --> T[translation at the border]
    subgraph Shipping
      S[ShippingCustomer]
    end
    T --> S
```

## A scenario: placing an order

`Money` is a value object: immutable and compared by value. `Order` is an entity and an aggregate root: it has an identifier, its lines are available only through methods and invariants (a placed order cannot be changed, an empty one cannot be placed, currencies cannot be mixed) are checked inside. `OrderPlaced` is an event. `SalesCustomer` and `ShippingCustomer` show two contexts and `to_shipping` the translation at the border. The script `ddd.py` uses only the standard library (Python 3.13):

```python
from dataclasses import dataclass, field

@dataclass(frozen=True)
class Money:                                   # value object: equal by value
    amount: int; currency: str
    def __add__(self, o):
        if o.currency != self.currency:
            raise ValueError("currency mismatch")
        return Money(self.amount + o.amount, self.currency)

@dataclass(frozen=True)
class OrderPlaced:                             # domain event: a fact in the past
    order_id: int; total: Money

class Order:                                   # aggregate root + entity (identity = id)
    def __init__(self, id):
        self.id, self._lines, self.status, self.events = id, [], "draft", []
    def add_line(self, name, price: Money):
        if self.status != "draft":
            raise ValueError("order is not editable")
        self._lines.append((name, price))      # invariants live inside the aggregate
    def total(self):
        t = self._lines[0][1]
        for _, p in self._lines[1:]:
            t = t + p
        return t
    def place(self):
        if not self._lines:
            raise ValueError("empty order")
        self.status = "placed"
        self.events.append(OrderPlaced(self.id, self.total()))

print("value equality:", Money(5, "EUR") == Money(5, "EUR"), "| entity identity:", Order(1) is Order(1))
o = Order(1); o.add_line("pen", Money(250, "EUR")); o.add_line("ink", Money(1000, "EUR"))
o.place()
print("events:", o.events)
for bad in (lambda: o.add_line("late", Money(1, "EUR")), lambda: Order(2).place(), lambda: Money(1, "EUR") + Money(1, "USD")):
    try: bad()
    except ValueError as e: print("invariant:", e)

# Bounded contexts: the same word means different things, translated at the border.
@dataclass
class SalesCustomer:            # sales cares about discounts
    id: int; discount: float
@dataclass
class ShippingCustomer:         # shipping cares about the address
    id: int; address: str
def to_shipping(c: SalesCustomer, addresses: dict) -> ShippingCustomer:
    return ShippingCustomer(c.id, addresses[c.id])
print("translated:", to_shipping(SalesCustomer(7, 0.1), {7: "Main St 1"}))

# Handling an event in another context, after the transaction.
shipments = []
for e in o.events:
    shipments.append(f"ship order {e.order_id}")
print("reaction:", shipments)
```

```text
value equality: True | entity identity: False
events: [OrderPlaced(order_id=1, total=Money(amount=1250, currency='EUR'))]
invariant: order is not editable
invariant: empty order
invariant: currency mismatch
translated: ShippingCustomer(id=7, address='Main St 1')
reaction: ['ship order 1']
```

### Walkthrough

- Value and entity: two `Money(5, "EUR")` are equal (`True`) while two `Order(1)` are different objects (`False`); an entity is distinguished by identifier and not by content. Adding money of different currencies is rejected inside `Money`.
- The aggregate: after `place()` editing the order is rejected (`order is not editable`), an empty order is not placed (`empty order`). All changes go through the root so invariants cannot be bypassed. In the event `OrderPlaced` the total `1250 EUR` is a fact recorded at the moment of placing.
- The contexts: `SalesCustomer` with a discount field and `ShippingCustomer` with an address are different models of the same person and `to_shipping` is the translator at the border. The reaction to the event (`reaction: ['ship order 1']`) is executed in another context without tying it to the insides of the order.

## When to use what

| Concept | Suits | Does not suit, better |
|---|---|---|
| an entity | has identity and a life cycle | a value suffices: a value object |
| an aggregate | a group of objects with a common invariant | independent data: separate entities |
| a domain event | other parts need to know about a fact | a single consumer: a direct call |
| a bounded context | one term means different things | a small application with one dictionary |
| full DDD | a complex subject area and a domain expert | CRUD without rules |

Comparison: an anemic model (data in classes, logic in services) is simpler but rules scatter across services; DDD moves them into aggregates. Context boundaries often become service boundaries — see [decomposition in microservices](../../../microservices/overview.en.md); delivery of events between contexts with guarantees is in [distributed transactions](../../../system-design/modules/10-distributed-transactions/basics.en.md).

## Try it yourself

1. Call `place()` twice on a correct order. How many events accumulate?
2. Assign `Money(1, "EUR").amount = 3`. What happens?
3. Append a line in another currency to `o._lines` directly. Does the aggregate protect?

<details>
<summary>Answers</summary>

1. Two: repeated placing is not forbidden and the event is duplicated. The invariant "can be placed once" must be added: `if self.status != "draft": raise ...`.
2. `FrozenInstanceError`: a value object is immutable; a new value is created as a new object.
3. It does not: an underscore in Python is a convention and direct access bypasses the check; the error appears later in `total()` (`currency mismatch`). Invariants work only if access goes through the root methods.

</details>

## Summary

- A value object is compared by value and immutable, an entity by identifier.
- An aggregate is a consistency boundary: changes go through the root and invariants are inside.
- A domain event is a fact in the past tense for other parts of the system.
- A bounded context separates meanings of terms and requires translation at the border.

**Next:** modeling techniques are described; what to avoid — typical bad decisions that look reasonable — is in the module [Anti-patterns](../12-anti-patterns/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — aggregate boundaries, consistency, the context map
- Before: [10 · Architectural patterns](../10-architectural-patterns/basics.en.md), [09 · Data access patterns](../09-data-access-patterns/basics.en.md), [08 · Code smells and refactoring](../08-code-smells-and-refactoring/basics.en.md)
- Next module: [12 · Anti-patterns](../12-anti-patterns/overview.en.md)

## Sources

- [Domain-Driven Design (Wikipedia)](https://en.wikipedia.org/wiki/Domain-driven_design)
- [Bounded Context (Fowler)](https://martinfowler.com/bliki/BoundedContext.html)
- [DDD Aggregate (Fowler)](https://martinfowler.com/bliki/DDD_Aggregate.html)
- [Tackle business complexity in a microservice with DDD and CQRS patterns — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/)
