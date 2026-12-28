---
title: "Migrating from a monolith: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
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

The name comes from the strangler fig, which wraps a tree and gradually replaces it. **Strangler fig**: a **facade** (gateway, [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)) is put in front of the monolith. It sends requests either to the monolith or to a new service. A capability is moved route by route and the route is switched.

```mermaid
flowchart LR
    U[Clients] --> F{Facade}
    F -->|/orders| M[Monolith]
    F -->|/reviews| N[New reviews service]
```

| Step | Migrated | `/reviews` served by | `/orders` served by |
|---|---|---|---|
| before the migration | nothing | monolith | monolith |
| route switched | `/reviews` | new service | monolith |
| rollback | nothing | monolith | monolith |


### Walkthrough

- While nothing is migrated the monolith serves both routes.
- Switching `/reviews` sends that route to the new service while `/orders` stays in the monolith. Nothing else changes.
- Rollback is switching the route back: the monolith serves `/reviews` again. Switching and rolling back are instant.
- The order of choice: first a part with clear boundaries that changes often or needs scaling ([02 · Decomposition](../02-decomposition/overview.en.md)), not the most tangled one.


## Anti-corruption layer

The old system uses its own model: odd field names, status codes. If the new service uses them directly, the old concepts leak in and spoil the new model. The **anti-corruption layer** is a translator at the boundary: the only place that knows the old format.

```mermaid
flowchart LR
    M[(Monolith)] -->|row in the old format| T[Translation layer]
    T -->|Customer model| S[New service]
```

| Monolith field | Value | New model field | Value |
|---|---|---|---|
| `CUST_NM` | `"LOVELACE, ADA"` | `name` | `Ada Lovelace` |
| `CUST_STAT` | `"A"` | `active` | yes |
| `CR_LMT_X100` | `150000` | `credit_limit` | `1500.00` |


### Walkthrough

- From the monolith's row the layer builds a clean model: name `Ada Lovelace`, active, limit 1500.
- All knowledge of the old format (name order, status code, ×100 scale) lives in the layer. The new service works only with its own model.
- When the monolith is gone only the layer is rewritten, not the whole service. That is how the bounded context's boundary is protected ([02 · Decomposition](../02-decomposition/overview.en.md)).


## Branch by abstraction

A module inside the monolith has to be replaced without a long-lived branch. **Branch by abstraction**: 1) extract an interface; 2) hide the old implementation behind it; 3) add a new one (say, a call to a new service); 4) switch; 5) delete the old one.

```mermaid
flowchart LR
    I[Invoicing] --> A{{tax calculation interface}}
    A --> C[Comparison: shadow mode]
    C -->|answer to the user| O[Old calculation]
    C -.->|compare only| N[New tax service]
```

| Invoice | Old calculation, total | New calculation, total | Difference | Answer to the user |
|---|---|---|---|---|
| 100 | 120.00 | 120.00 | none | 120.00 |
| 250.50 | 300.60 | 300.60 | none | 300.60 |


### Walkthrough

- Invoicing depends only on the tax calculation interface, so the implementation can be changed.
- In **shadow mode** both implementations run, the user gets the old one's result, and differences are counted. There are none: the new one computes the same, so it is safe to switch.
- After the switch the new implementation works. Shadow mode gives confidence before the switch and uncovers the old system's hidden rules.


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

1. In shadow mode the new calculation uses a 21% tax rate instead of 20%. What does the comparison show and what does the user get?
2. What happens when a route is rolled back in the strangler fig?
3. Where in the anti-corruption layer should the parsing of the old format live?

<details><summary>Answers</summary>

1. A difference on both invoices (121.00 against 120.00 and 303.11 against 300.60). The user gets the old implementation's result, so the error is found before anyone sees it.
2. The facade sends the route to the monolith again: rollback is instant.
3. Only in the translation layer: the rest of the code does not know the old format.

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
