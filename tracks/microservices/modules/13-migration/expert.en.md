---
title: "Migrating from a monolith: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Migrating from a monolith: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

Strangler fig relies on **routing at the facade level**: by path, header, user or traffic percentage a request is directed to the old or the new handler. The same technique can serve as a canary ([12 · Deployment and releases](../12-deployment/overview.en.md)). The anti-corruption layer implements model conversion: mapping of fields, values and invariants; the more the models differ, the thicker the layer.

**Branch by abstraction** requires the old and new implementations to live in one codebase at the same time (a short integration branch without long divergence), and the switch to go through a flag ([12 · Deployment and releases](../12-deployment/overview.en.md)).

## Reference

| Concept | Meaning |
|---|---|
| strangler fig | gradual replacement through a facade |
| anti-corruption layer | a translation layer between models |
| branch by abstraction | replacing an implementation behind an interface |
| shadow mode | duplicating traffic without affecting the user |
| parallel run | running both implementations with comparison |
| change data capture | reading changes from the database log for synchronisation |
| dark launch | launching a feature without showing it to users |

## Gotchas

### Hidden rules

A monolith contains implicit rules (roundings, processing order) that are not in the documentation. Shadow mode finds them through differences.

### A dual write

A write to two systems without a transaction sooner or later diverges. There is one source of truth, and the second system receives data by events.

### Endless migration

If the monolith "temporarily" stays forever, the system pays the costs of both architectures. Completion criteria and a decommission date are needed.

### Tables are extracted instead of capabilities

Extracting "by tables" leads to reference-data services and distributed joins ([02 · Decomposition](../02-decomposition/overview.en.md)). Business capabilities are extracted along with their data.

### Organisation

If teams are not restructured around services, the new architecture inherits the links of the old one (Conway's law, [16 · Organization and ownership](../16-organization/overview.en.md)).

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| big rewrite | a clean start | risk, late value |
| strangler fig | gradual, rollbackable | long, temporary complexity of two systems |
| modular monolith | simpler operation | single deployment |
| keep the monolith | no migration cost | scaling and team limits remain |

The trade-off: **migration speed versus risk and continuity**. The choice begins with the question whether microservices are needed at all.

## Interview questions

## Migration checklist

1. Migration goes in small steps, each released and rolled back separately.
2. There is a facade (gateway) that can switch routes.
3. The old model does not leak into new services (anti-corruption layer).
4. The new implementation is compared with the old one in shadow mode.
5. Data is moved after behaviour, with a plan for synchronisation and reconciliation.
6. It is defined what is removed from the monolith and when.
7. The team and the metrics are ready to operate a distributed system.

## Interview questions

<details><summary>1. Why is a big rewrite from scratch dangerous?</summary>

Value appears only at the end, changes to the old system pile up meanwhile, hidden rules are lost, and rollback is almost impossible.

</details>

<details><summary>2. What is strangler fig?</summary>

A facade in front of the monolith routes routes to new services in parts; the old system is gradually "strangled" until it is empty.

</details>

<details><summary>3. What is an anti-corruption layer and why is it needed?</summary>

A translating layer between the old and new models; it keeps old concepts from leaking into the new context and localises knowledge of the old format.

</details>

<details><summary>4. What is branch by abstraction?</summary>

The implementation is hidden behind an interface, a new one is added alongside, switched by a flag and the old one deleted; without long-lived branches.

</details>

<details><summary>5. What is shadow mode?</summary>

The new implementation receives the same requests but its result is only compared with the old one; errors are found before the switch.

</details>

<details><summary>6. Where to start the extraction?</summary>

With a part with clear boundaries, frequent changes or special scaling needs, not with the core and not with the most tangled one.

</details>

<details><summary>7. In what order is data extracted?</summary>

First behaviour (reading through a translation layer), then its own storage with synchronisation, reconciliation, switching writes, removal from the monolith.

</details>

<details><summary>8. Why not leave a shared database for long?</summary>

It is a distributed monolith: coupling through the schema hinders independent changes and releases.

</details>

<details><summary>9. Gotcha: is a dual write to two systems safe?</summary>

No: without a shared transaction the systems diverge. There is one source of truth, and the others get data by events (outbox).

</details>

<details><summary>10. Gotcha: is the migration done when the new service is running?</summary>

No: while the old code and data remain and are maintained, the costs of two systems persist; the old one must be decommissioned.

</details>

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
