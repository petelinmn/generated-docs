---
title: "Domain-driven design: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 11-domain-driven-design
part: 3
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Domain-driven design: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## How to draw aggregate boundaries

An aggregate is a boundary of **transactional consistency**: everything inside is consistent at once, between aggregates — eventually. Practical rules:

- **Keep aggregates small.** A large aggregate (a customer with all orders) locks a lot of data and creates conflicts of concurrent changes.
- **Reference other aggregates by identifier**, not by object: `Order` keeps a `CustomerId`, not a `Customer`.
- **One transaction — one aggregate.** If a rule spans two aggregates, reconcile them with an event.
- **The root is the single entry point**; the other objects are not modified from outside.
- **The invariant defines the boundary:** an aggregate contains what must be consistent immediately.

## Consistency: immediate and eventual

| | Inside an aggregate | Between aggregates and contexts |
|---|---|---|
| Consistency | immediate, in one transaction | eventual, through events |
| Mechanism | an invariant in the root | domain events, queues |
| Cost | locks, aggregate size | latency, handling failures and duplicates |

Events between contexts must be handled **idempotently**: delivery may repeat. More about queues and events is in [system design](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md).

## Domain services and repositories

- **A domain service** is a domain operation that belongs to no entity or value object (for example a money transfer between two accounts). It is stateless and operates on domain objects.
- **A repository** — one per aggregate: it loads and saves an aggregate as a whole ([09](../09-data-access-patterns/basics.en.md)).
- **A factory** creates a complex aggregate with correct initial invariants.

An application service (the application layer) differs from a domain one: it coordinates a scenario and a transaction but contains no domain rules.

## The context map

Contexts are connected, and the type of connection is a decision, not an accident:

| Relationship | Essence |
|---|---|
| Shared kernel | two contexts share a small common model and own it jointly |
| Customer–supplier | the supplier takes the needs of the downstream context into account |
| Conformist | the downstream context submits to the upstream model with no influence |
| Anti-corruption layer | a layer of your own protects the model from a foreign one |
| Open host service and published language | a common exchange format (events, an API) |

## Subdomains

| Type | What it is | How to treat it |
|---|---|---|
| Core | what distinguishes the business from competitors | the best people, the full DDD model |
| Supporting | needed but does not distinguish | simpler, CRUD is fine |
| Generic | solved problems (payments, mail) | buy or take a ready solution |

DDD is invested in the core subdomain. The others should not be complicated with a model.

## Equality and hashing

The rules of equality are a frequent trap. A value object must be compared by values and be immutable; an entity — by identity:
```csharp
public class Money(decimal amount) { public decimal Amount { get; set; } = amount; }   // a value object made mutable by mistake
public record SafeMoney(decimal Amount);

public static class Demo
{
    public static void Run()
    {
        // 1) a class does not compare by value unless you write Equals yourself
        Console.WriteLine($"class:  {new Money(5).Equals(new Money(5))}");
        Console.WriteLine($"record: {new SafeMoney(5).Equals(new SafeMoney(5))}");

        // 2) mutating a key inside a hash-based collection "loses" it
        var key = new List<int> { 1, 2 };
        var dict = new Dictionary<List<int>, string>(new ListComparer()) { [key] = "found" };
        key.Add(3);                                                                    // the key changed after insertion
        Console.WriteLine($"after mutating the key: {dict.ContainsKey(key)}");
    }
}

public class ListComparer : IEqualityComparer<List<int>>
{
    public bool Equals(List<int>? a, List<int>? b) => a!.SequenceEqual(b!);
    public int GetHashCode(List<int> l) => l.Aggregate(17, (h, x) => h * 31 + x);
}
```

```python
from dataclasses import dataclass


@dataclass                                       # eq=True (the default), but not frozen
class Money:
    amount: float
    currency: str


@dataclass(frozen=True)
class SafeMoney:
    amount: float
    currency: str


print(Money(5, "EUR") == Money(5, "EUR"))        # equality by value works...
try:
    {Money(5, "EUR")}                            # ...but a mutable dataclass with eq is unhashable
except TypeError as e:
    print(f"set of Money: {e}")
print(f"set of SafeMoney: {len({SafeMoney(5, 'EUR'), SafeMoney(5, 'EUR')})} element")
```

```text
class:  False
record: True
after mutating the key: False
```

Python output:

```text
True
set of Money: cannot use 'Money' as a set element (unhashable type: 'Money')
set of SafeMoney: 1 element
```

An ordinary class in C# is compared by reference (`False`), a `record` by value (`True`). If you change a key **after** it was added to a hash collection its hash changes and the key is "lost" (`False`). In Python a `dataclass` with `eq=True` but without `frozen=True` becomes unhashable: it cannot be put in a `set` or used as a key. A value object must be immutable — this removes both problems.

## How to choose

| Situation | What to take |
|---|---|
| Complex rules and many terms | full DDD in the core subdomain |
| Simple CRUD | no DDD |
| A notion means different things in parts of the system | bounded contexts |
| A rule spans two aggregates | an event and eventual consistency |
| You need to protect the model from a foreign one | an anti-corruption layer |

## Best practices

- Start with the language: a glossary of terms matters more than diagrams.
- Keep aggregates small, reference by identifier.
- Value objects are immutable.
- Name events in the past tense and handle them idempotently.
- Apply DDD only in the core subdomain.

## Common mistakes

- ❌ A "customer with everything" aggregate → ✅ small aggregates.
- ❌ References to objects of other aggregates → ✅ identifiers.
- ❌ An anemic model: data in entities, logic in services → ✅ rules in aggregates ([12](../12-anti-patterns/overview.en.md)).
- ❌ An event as a command ("send an email") → ✅ an event is a fact ("order placed").

## Related materials

- Before: [basic theory](basics.en.md), [09 · Data access patterns](../09-data-access-patterns/advanced.en.md), [10 · Architectural patterns](../10-architectural-patterns/advanced.en.md)
- Next: [expert theory](expert.en.md)
- In system design: [Event sourcing and CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md)

## Sources

- [Bounded Context (Fowler)](https://martinfowler.com/bliki/BoundedContext.html)
- [DDD Aggregate (Fowler)](https://martinfowler.com/bliki/DDD_Aggregate.html)
- [Records — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
