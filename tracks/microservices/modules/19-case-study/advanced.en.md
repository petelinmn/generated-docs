---
title: "A whole-system walkthrough: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# A whole-system walkthrough: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): the end-to-end model, the "risk → pattern" map, the order of introduction, the selection heuristic.

## The maturity map

| Stage | What exists | What is introduced |
|---|---|---|
| 1. Modular monolith | one deployment, modules by capability | boundaries, tests, module dependencies |
| 2. Platform | automated release, logs, metrics | CI/CD, observability, on-call |
| 3. First services | 2–5 services | a gateway, database per service, timeouts and retries |
| 4. Consistency | operations across services | sagas, outbox, idempotency, events |
| 5. Reliable release | many releases | contract tests, canary, flags |
| 6. Scale | many teams and services | a mesh, versioning, regions, FinOps |

## Whole-system decisions

| Decision | Options | Selection criterion |
|---|---|---|
| service communication | synchronous / asynchronous | need for an immediate answer, acceptable coupling ([03 · Service communication](../03-communication/overview.en.md)) |
| data | database per service + events | independence versus consistency ([04 · Data in microservices](../04-data-management/overview.en.md)) |
| consistency | a saga by orchestration / choreography | the number of steps and participants ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)) |
| gateway | one / a BFF per client | the number of client types ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)) |
| regions | one / several | availability and latency requirements ([18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)) |
| mesh | needed / a library | the number of services and languages ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)) |

## End-to-end architecture health metrics

- the share of releases touching several services (must be low, [17 · Anti-patterns](../17-antipatterns/overview.en.md));
- lead time from commit to production for one service;
- the number of calls in a typical scenario and the chain depth ([09 · Observability](../09-observability/overview.en.md));
- the share of changes touching several teams ([16 · Organization and ownership](../16-organization/overview.en.md));
- cost per service and per transaction ([18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)).

## What is most often forgotten

- Cleanup: remove deprecated API versions, unused flags, obsolete services ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md), [17 · Anti-patterns](../17-antipatterns/overview.en.md)).
- Documentation of contracts and owners: a service catalogue ([16 · Organization and ownership](../16-organization/overview.en.md)).
- Failure drills and restoring data from backups ([18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)).
- Supply chain security: images, dependencies, secrets ([10 · Security](../10-security/overview.en.md)).

## When to use

| Situation | Approach |
|---|---|
| unclear where to start | the maturity map: monolith, platform, extraction |
| a decision must be justified | the "risk → pattern" table |
| suspected excess of patterns | remove those without a risk |
| the system has grown | architecture health metrics |
| not suitable: skipping stages | the platform and experience are not ready |

## Try it yourself

1. Which maturity stage must precede sagas and outbox?
2. Which metric shows that service boundaries are drawn wrongly?
3. Which decisions depend entirely on the number of client types?

<details><summary>Answers</summary>

1. The stage of the first services with a platform: without a gateway, a database per service and observability, sagas are hard to run.
2. A high share of releases and changes touching several services or teams.
3. The choice of one gateway or a BFF per client type.

</details>

## Common mistakes

- ❌ Skipping maturity stages.
- ❌ Not removing the obsolete.
- ❌ Choosing a pattern without tying it to a risk.

## Related materials

- [Previous module: multiple regions and cost](../18-multi-region-and-cost/overview.en.md)
- [Track overview](../../../microservices/overview.en.md)
- [System design: architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Microsoft. Microservices architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/microservices)
- [Martin Fowler. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microservices.io. Pattern language](https://microservices.io/patterns/index.html)
- [Sam Newman. Building Microservices (2nd ed.), O'Reilly 2021](https://www.oreilly.com/library/view/building-microservices-2nd/9781492034018/)
