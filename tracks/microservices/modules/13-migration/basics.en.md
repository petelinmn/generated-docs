---
title: "Migrating from a monolith: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Migrating from a monolith: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Most systems start as a monolith ([01 · What microservices are](../01-what-are-microservices/overview.en.md)), and the move to microservices must happen without stopping the business. The module shows techniques for a gradual transition. By the end the reader can:

- explain why "rewrite from scratch" is dangerous;
- apply strangler fig: a facade with switchable routes;
- protect the new model with a translating layer (anti-corruption layer);
- replace an implementation behind an interface with shadow comparison.

The module relies on service boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), the gateway ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)), data ([04 · Data in microservices](../04-data-management/overview.en.md)) and safe releases ([12 · Deployment and releases](../12-deployment/overview.en.md)).

## Why not "rewrite from scratch"

An analogy: renovating a flat in which people live. You could move out for a year and build a new one, but over the year requirements change, the old one gets no development and the new one turns out incomplete. It is more practical to renovate room by room.

The big rewrite suffers because: value appears only at the end, two years of deferred changes pile up, and the hidden rules of the old system are forgotten. So migration is done **gradually**: each step is small, released and rolled back separately.

## Strangler fig

The name comes from the strangler fig tree, which wraps a tree and gradually replaces it. **Strangler fig**: a **facade** (a gateway, [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)) is placed in front of the monolith. It routes requests either to the monolith or to a new service. A capability is moved along a route and the route is switched.

```mermaid
flowchart LR
    U[Clients] --> F{Facade}
    F -->|/orders| M[Monolith]
    F -->|/reviews| N[New reviews service]
```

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

### Walkthrough

- While `MIGRATED` is empty, the monolith serves both routes.
- `/reviews` was added to the set: this route went to the new service, while `/orders` stayed in the monolith. The rest of the code did not change.
- Rollback is removing the route from the set: `/reviews` is served by the monolith again. Switching and rollback are instant.
- Order of choice: first a part with clear boundaries that changes often or needs scaling ([02 · Decomposition](../02-decomposition/overview.en.md)); not the most tangled one.

## Anti-corruption layer

The old system uses its own model: strange field names, status codes. If a new service uses them directly, the old concepts "leak" and spoil the new model. An **anti-corruption layer** is a translator at the boundary: the only place that knows the old format.

```python
# Anti-corruption layer: translate the legacy model into the new bounded context's own model.
legacy_row = {"CUST_NM": "LOVELACE, ADA", "CUST_STAT": "A", "CR_LMT_X100": 150000}

class Customer:                           # the new service's clean model
    def __init__(self, name, active, credit_limit):
        self.name, self.active, self.credit_limit = name, active, credit_limit

def from_legacy(row):                     # the only place that knows the legacy format
    last, first = [p.strip().title() for p in row["CUST_NM"].split(",")]
    return Customer(f"{first} {last}", row["CUST_STAT"] == "A", row["CR_LMT_X100"] / 100)

c = from_legacy(legacy_row)
print(c.name, c.active, c.credit_limit)
```

Output:

```text
Ada Lovelace True 1500.0
```

### Walkthrough

- From a monolith row (`CUST_NM: "LOVELACE, ADA"`, `CUST_STAT: "A"`, `CR_LMT_X100: 150000`) the layer built a clean model: `Ada Lovelace`, active, limit `1500.0`.
- All knowledge of the old format (name order, status code, ×100 scale) is concentrated in `from_legacy`. The new service works only with `Customer`.
- When the monolith disappears, only the layer is rewritten, not the whole service. This is the protection of a bounded context boundary ([02 · Decomposition](../02-decomposition/overview.en.md)).

## Branch by abstraction

A module inside the monolith must be replaced without creating a long-lived branch. **Branch by abstraction**: 1) extract an interface; 2) hide the old implementation behind it; 3) add a new one (for example a call to the new service); 4) switch; 5) delete the old one.

```python
# Branch by abstraction: hide the old implementation behind an interface, then swap it.
class OldTax:
    def tax(self, amount): return round(amount * 0.20, 2)

class NewTaxService:                      # stands for a call to the extracted service
    def tax(self, amount): return round(amount * 0.20, 2)

class Compare:                            # shadow mode: both run, differences are logged, the old result is returned
    def __init__(self, old, new): self.old, self.new, self.diffs = old, new, 0
    def tax(self, amount):
        a, b = self.old.tax(amount), self.new.tax(amount)
        if a != b: self.diffs += 1
        return a

def invoice(tax_calc, amount):
    return amount + tax_calc.tax(amount)

shadow = Compare(OldTax(), NewTaxService())
print([invoice(shadow, x) for x in (100, 250.5)], "diffs:", shadow.diffs)
print("switched:", invoice(NewTaxService(), 100))
```

Output:

```text
[120.0, 300.6] diffs: 0
switched: 120.0
```

### Walkthrough

- `invoice` depends only on the `tax` interface, so the implementation can change.
- In **shadow mode** (`Compare`) both implementations run, the old result is returned to the user, and differences are counted. Here `diffs: 0`: the new one computes the same, so switching is safe.
- After switching (`switched: 120.0`) the new implementation runs. Shadow mode gives confidence before the switch and uncovers hidden rules of the old system.

## Data

Data is the hardest part. A typical order: first move the **behaviour** (the service reads the monolith's data through a translation layer), then set up its own storage and synchronise, reconcile the results, switch writes and only then remove the data from the monolith ([04 · Data in microservices](../04-data-management/overview.en.md)). A shared database is not left for long: it is a distributed monolith ([01 · What microservices are](../01-what-are-microservices/overview.en.md)).

## A scenario: extracting reviews from the monolith

A shop runs on a monolith. The team is tired of the fact that any change to the reviews block requires releasing the whole application. It was decided to extract reviews into a separate service. Let us go through the stages.

### Stage 0. Preparation

Before the first service a facade (gateway) in front of the monolith, automated release, logs and metrics are needed ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md), [09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)). Without them the extracted service becomes the first problem rather than a solution. The team also clarifies the boundaries: what belongs to "reviews" — text, rating, moderation, a product's average rating — and which data belongs to reviews alone ([02 · Decomposition](../02-decomposition/overview.en.md)).

### Stage 1. The new service reads the monolith's data

At first the reviews service can only read the monolith's review tables through a translation layer (an anti-corruption layer). The route `GET /reviews` is switched to the new service. Shadow mode compares the answers of the monolith and the service: differences are fixed before the switch. Once the route is switched, rollback is removing the route from the set.

### Stage 2. Writing

Then creating reviews moves to the new service. A data question appears: who holds the source of truth? It is decided that the new service becomes it, and the monolith receives data through events or an API ([04 · Data in microservices](../04-data-management/overview.en.md), [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)). The old tables stay for reading until it is confirmed that everything works.

### Stage 3. Its own storage

The service gets its own database. Old data is copied, new data is written into it. Reconciliation compares counts and content. After a confident reconciliation the writes are switched finally.

### Stage 4. Cleanup

The reviews code is removed from the monolith, the old tables are archived and dropped. Without this cleanup the monolith keeps carrying the costs and the system has to support two paths: this stage is often forgotten.

### What determines success

| Factor | Why it matters |
|---|---|
| small steps | each step is released and rolled back separately |
| shadow mode | differences are found before users |
| a translation layer | the old model does not leak into the new one |
| a clear completion date | otherwise the "temporary" monolith stays forever |
| metrics | it is visible whether things got better (release frequency, change time) |

### Typical traps

- Extracting "by tables": a reference-data service and distributed joins appear.
- A shared database "for now": coupling remains, independence does not appear ([17 · Anti-patterns](../17-antipatterns/overview.en.md)).
- Extracting the most tangled part first: the team has no experience yet and the risk is maximal.
- Not measuring the result: it is unclear whether the migration paid off.

### How to tell the migration should stop

If after extracting a few parts the monolith has stopped hindering (releases are fast, teams are independent), the rest need not be extracted. The aim of the migration is to remove a specific problem, not to turn everything into services. A remaining monolith with clear modules is a normal result.

## When to use

| Situation | Approach |
|---|---|
| functionality must be extracted gradually | strangler fig with a facade |
| the new model must not borrow foreign concepts | anti-corruption layer |
| an implementation inside code must be replaced | branch by abstraction |
| unclear whether the new version computes the same | shadow mode |
| not suitable: a big rewrite with one switchover | high risk and late value |

Comparison of approaches:

| Criterion | Big rewrite | Strangler fig | Modular monolith |
|---|---|---|---|
| value | at the end | with every step | at once |
| risk | high | low | low |
| rollback | almost none | per route | per module |
| result | microservices | microservices | one application with boundaries |

The theory of styles is in [system design](../../../system-design/modules/11-architecture-styles/overview.en.md).

## Try it yourself

1. In the shadow-mode model change the new tax rate to 0.21. What will the differences show and what does the user get?
2. What happens on rolling back a route in strangler fig?
3. Where in an anti-corruption layer must the old-format parsing logic live?

<details><summary>Answers</summary>

1. `diffs: 2`: both calls diverged. The user still gets the old implementation's result (`[120.0, 300.6]`), and after switching would have received `121.0`: the error is found before release.
2. The route is removed from the set and the facade sends it to the monolith again: rollback is instant.
3. Only in the translating layer (`from_legacy`): the rest of the code does not know the old format.

</details>

## Common beginner mistakes

- ❌ A big rewrite with one switchover.
- ❌ Extracting the most tangled part first.
- ❌ Leaving a shared database between the monolith and the new service.
- ❌ Not comparing the new implementation with the old one.
- ❌ Not deleting the old code after the switch.

## Summary

- Migration must be gradual: small steps, each rollbackable.
- Strangler fig: a facade switches routes between the monolith and new services.
- An anti-corruption layer keeps the old model out of the new one.
- Branch by abstraction with shadow mode replaces an implementation safely.
- Data moves last, with synchronisation and reconciliation.

**Next:** how to move cross-cutting concerns (encryption, retries, telemetry) out of service code is in module [14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md).

## Related materials

- [Previous module: deployment](../12-deployment/overview.en.md)
- Next module: [14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)
- [Decomposition](../02-decomposition/overview.en.md)
- [Data](../04-data-management/overview.en.md)
- [Architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources

- [Martin Fowler. StranglerFigApplication](https://martinfowler.com/bliki/StranglerFigApplication.html)
- [Microsoft. Strangler Fig pattern](https://learn.microsoft.com/azure/architecture/patterns/strangler-fig)
- [Microsoft. Anti-corruption Layer pattern](https://learn.microsoft.com/azure/architecture/patterns/anti-corruption-layer)
- [Martin Fowler. BranchByAbstraction](https://martinfowler.com/bliki/BranchByAbstraction.html)
