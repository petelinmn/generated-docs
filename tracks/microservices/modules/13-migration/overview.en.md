---
title: "Migrating from a monolith"
lang: en
track: microservices
kind: module
doc: overview
slug: 13-migration
part: 3
levels: [1, 2, 3, 4]
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Migrating from a monolith

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Rewriting a monolith from scratch and switching over in a single day almost always ends in failure. The reliable path is gradual: a facade routes part of the routes to new services (strangler fig), an anti-corruption layer translates the old model into the new one, branch by abstraction swaps an implementation behind an interface. Data is moved separately and carefully, comparing the results of old and new code in shadow mode.

## Key ideas

- Gradual migration: every step is released and rolled back separately.
- Strangler fig: a facade routes in parts, the old is "strangled" by the new.
- Anti-corruption layer: a translator between the old model and the new service's clean model.
- Branch by abstraction: hide the implementation behind an interface and replace it without stopping.
- Shadow mode compares the results of old and new code before switching.
- Data moves last: behaviour first, then storage.
- Start with a part that changes often or needs scale, not with the most tangled one.

## Minimal example

```python
# Strangler fig: a facade routes each route to the monolith or to a new service; migration is incremental.
def monolith(path):
    return f"monolith handled {path}"

def new_reviews(path):
    return f"reviews-service handled {path}"

MIGRATED = set()

def facade(path):
    handler = new_reviews if path in MIGRATED else monolith
    return handler(path)

print(facade("/reviews"))
print(facade("/orders"))
MIGRATED.add("/reviews")                 # switch one route, the rest stays untouched
print(facade("/reviews"))
print(facade("/orders"))
MIGRATED.discard("/reviews")             # rollback is removing the route from the set
print(facade("/reviews"))
```

Output:

```text
monolith handled /reviews
monolith handled /orders
reviews-service handled /reviews
monolith handled /orders
monolith handled /reviews
```

## When to use and when not

- ✅ The monolith slows teams down: gradually extract parts with clear boundaries.
- ✅ A module must be replaced safely: branch by abstraction and shadow mode.
- ❌ "The big rewrite": years without releases and without value.
- ❌ Do not extract a part if the benefit is unclear: a modular monolith may be enough.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | strangler fig, anti-corruption layer, branch by abstraction on models |
| [2. Advanced](advanced.en.md) | extracting data, shadow mode, choosing the order, dual writes |
| [3. Expert](expert.en.md) | migration gotchas, the organisational side, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: deployment](../12-deployment/overview.en.md)
- Next module: [14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)
- [Decomposition](../02-decomposition/overview.en.md)
- [Data](../04-data-management/overview.en.md)
- [Architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Track glossary](../../glossary.en.md)
