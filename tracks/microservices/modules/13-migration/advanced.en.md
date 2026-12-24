---
title: "Migrating from a monolith: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Migrating from a monolith: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): strangler fig, anti-corruption layer, branch by abstraction, shadow mode.

## The extraction order

Criteria for choosing the first part:

| Criterion | Why |
|---|---|
| frequent changes | independent release pays off faster |
| different scaling requirements | separate scaling |
| clear boundaries | fewer links to cut |
| low risk | first experience on a safe part |

Do not start with the core of the business or the most tangled part: first experience and infrastructure (gateway, observability, deployment) are needed.

## Extracting data step by step

1. The service reads the monolith's data through a translation layer.
2. Set up its own storage and copy the data (initial load and continuous synchronisation, for example by events).
3. Reconcile: both copies give the same answers.
4. Switch writes to the service; the monolith reads through the service API.
5. Remove the data from the monolith.

On steps 2–4 a dual write is possible; it is better built through an outbox and events ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)) than as two independent writes.

## Shadow mode and comparison

Real requests are duplicated to the new implementation, the results are compared, differences are logged and analysed. Side effects of the new code in shadow mode are switched off (do not send emails, do not charge money).

## The "interception" pattern

For complicated places an interceptor is sometimes placed inside the monolith instead of a facade in front of it: via events or the monolith's database. It is a temporary measure; it grows into debt if not removed.

## When to use

| Situation | Approach |
|---|---|
| a new service must know the monolith's data | read through a translation layer, then its own storage |
| releasing the new service is risky | shadow mode without side effects |
| a dual write is needed | through an outbox and events |
| a part of the monolith hardly changes | leave it, do not extract |
| not suitable: two systems write the same data without rules | divergence and conflicts |

## Try it yourself

1. Why disable side effects in shadow mode?
2. What is reconciled before switching writes?
3. Why not start with the core of the business?

<details><summary>Answers</summary>

1. So that the trial run does not send emails or charge money twice.
2. That both copies of data give the same answers to the same queries.
3. The risk is maximal, while the infrastructure and the team's experience are not ready yet.

</details>

## Common mistakes

- ❌ A dual write without coordination.
- ❌ Shadow mode with real side effects.
- ❌ A temporary interceptor becomes permanent.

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
