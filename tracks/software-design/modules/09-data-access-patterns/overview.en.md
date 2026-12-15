---
title: "Data access and enterprise patterns"
lang: en
track: software-design
kind: module
doc: overview
slug: 09-data-access-patterns
part: 2
levels: [1, 2, 3, 4]
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-07
---

# Data access and enterprise patterns

🌐 [Русский](overview.ru.md) · **English**

> How to separate business logic from storage: Repository, Unit of Work, Data Mapper, Service Layer, DTO and Specification — and which traps (N+1, lazy queries) wait when working with data.

## In short

These patterns from Martin Fowler's catalogue ("Patterns of Enterprise Application Architecture") solve one task: **so that domain logic does not know how storage is arranged**. A **Repository** looks like a collection of objects, a **Unit of Work** collects changes and applies them atomically, a **Data Mapper** translates between objects and rows, a **Service Layer** defines the boundary of application scenarios, a **DTO** carries data across a boundary without extra fields, a **Specification** turns selection conditions into objects. Modern ORMs already implement some of them (in EF Core `DbContext` combines Unit of Work and Repository), so it is important to understand what exactly you add on top.

## Key ideas

- **A Repository is a collection in domain terms**, not a wrapper over SQL.
- **A Unit of Work guarantees "all or nothing"** for a group of changes.
- **A Data Mapper keeps the domain clean**, Active Record is simpler but mixes logic and storage.
- **A Service Layer is one transaction per scenario**: controllers stay thin, the domain does not know about transactions.
- **A DTO protects boundaries**: only what was promised goes out (an entity's password does not leak into the API).
- **A Specification makes conditions named and combinable.**
- **Data traps**: N+1 queries and lazy queries executed after the connection is closed.

## Minimal example

Business code depends on the storage interface, not on a database: in a test an in-memory implementation replaces it:

```python
from dataclasses import dataclass
from typing import Protocol


@dataclass(frozen=True)
class Product:
    id: int
    name: str
    price: float


class ProductRepository(Protocol):               # the domain sees a collection, not a database
    def get(self, id: int) -> Product | None: ...
    def all(self) -> list[Product]: ...
    def add(self, product: Product) -> None: ...


class InMemoryProductRepository:                 # a real one would talk to SQL; a test uses this one
    def __init__(self) -> None:
        self._items: dict[int, Product] = {}

    def get(self, id: int) -> Product | None:
        return self._items.get(id)

    def all(self) -> list[Product]:
        return sorted(self._items.values(), key=lambda p: p.id)

    def add(self, product: Product) -> None:
        self._items[product.id] = product


class Catalog:
    def __init__(self, products: ProductRepository) -> None:   # business code depends on the protocol only
        self._products = products

    def price_of(self, id: int) -> float:
        product = self._products.get(id)
        if product is None:
            raise KeyError(f"no product {id}")
        return product.price


repo = InMemoryProductRepository()
repo.add(Product(1, "pen", 1.5))
repo.add(Product(2, "book", 12))
catalog = Catalog(repo)
print(f"price of 2: {catalog.price_of(2)}")
try:
    catalog.price_of(9)
except KeyError as e:
    print(e.args[0])
```

```text
price of 2: 12
no product 9
```

All examples were run on C# (.NET 11) and Python 3.15; the storage everywhere is in memory, with no database. Details are in the [basic theory](basics.en.md).

## When to use and when not

| Need | Pattern |
|---|---|
| Hide the storage method behind a collection interface | Repository |
| Save a group of changes atomically | Unit of Work |
| Keep the domain independent of the table schema | Data Mapper |
| Organize application scenarios and transactions | Service Layer |
| Pass data across a boundary without exposing an entity | DTO |
| Reuse and combine selection conditions | Specification |

- ❌ Do not wrap an ORM in a "repository" for a single call: it already is a repository.
- ❌ Do not return entities outside the API: use DTOs.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | six patterns with code in C# and Python |
| [2. Advanced theory](advanced.en.md) | Repository and ORM, Data Mapper against Active Record, N+1, lazy queries, how to choose |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design 09-data-access-patterns level 5` |
| 6. Tests | not created yet — `/learn software-design 09-data-access-patterns level 6` |

## Related materials

- Prerequisites: [01 · SOLID](../01-solid/overview.en.md), [07 · Dependency injection](../07-dependency-injection/overview.en.md)
- Before: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/overview.en.md)
- Next: [the track roadmap](../../overview.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/overview.en.md), [Dependency injection](../../../csharp/modules/13-di-config-logging/overview.en.md)
- In databases: [PostgreSQL](../../../postgresql/overview.en.md)
- [Go databases](../../../golang/modules/13-databases/overview.en.md)
- In EF Core: [Patterns and architecture](../../../entity-framework-core/modules/17-patterns-and-architecture/overview.en.md) — repository, aggregates and CQRS on top of EF Core
