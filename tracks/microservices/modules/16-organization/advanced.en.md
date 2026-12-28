---
title: "Organisation and Conway's law: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Organisation and Conway's law: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): Conway's law, the inverse manoeuvre, team load, the platform team.

## Team Topologies: team types

| Type | Task |
|---|---|
| stream-aligned | the value stream: carries a feature from idea to operation |
| platform | an internal self-service platform |
| enabling | helps other teams adopt a practice, temporarily |
| complicated-subsystem | a hard area needing rare knowledge |

Most teams are stream-aligned; the others lower their cognitive load.

## Interaction modes

| Mode | What it means |
|---|---|
| collaboration | close joint work, temporary |
| X-as-a-Service | one team provides a service, others use it without joint work |
| facilitating | one team helps another adopt a practice |

Permanent "collaboration" between everyone is a sign of wrong boundaries.

## On-call and ownership

A team that owns a service is on call for it. Responsibility must be clear at night: there is a schedule, instructions and rollback rights ([12 · Deployment and releases](../12-deployment/overview.en.md)). A service catalogue with owners helps find the responsible team.

## Changes touching several teams

If such changes are frequent, the boundaries are drawn wrongly ([02 · Decomposition](../02-decomposition/overview.en.md)). Rare cross-team changes are handled like this: the provider publishes a compatible extension ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)), the consumer moves over independently.

## Inner source

Teams are allowed to propose changes to other teams' services through pull requests, and the owner decides. This lowers queues without blurring responsibility.

## When to use

| Situation | Approach |
|---|---|
| teams wait for each other | revisit boundaries, self-service |
| a team is overloaded | a platform or merging services |
| it is unclear who is on call | a service catalogue with owners |
| a feature is needed in someone else's service | a pull request into that service |
| not suitable: a shared "DevOps team" that deploys for everyone | queues and handoffs again |

## Try it yourself

1. What does an enabling team do and how does it differ from a platform team?
2. What does permanent collaboration between all teams mean?
3. How to reduce queues without blurring responsibility for a service?

<details><summary>Answers</summary>

1. It helps others adopt a practice, temporarily; a platform team provides permanent self-service.
2. Team boundaries are drawn wrongly: too many joint changes.
3. Allow pull requests into other teams' services while the owner keeps the right to decide.

</details>

## Common mistakes

- ❌ A dedicated DevOps team as a queue.
- ❌ A service catalogue without owners.
- ❌ On-call without rollback rights.

## Related materials

- [Previous module: versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)
- Next module: [17 · Anti-patterns](../17-antipatterns/overview.en.md)
- [Decomposition](../02-decomposition/overview.en.md)
- [Migration](../13-migration/overview.en.md)
- [Architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources

- [Melvin Conway. How Do Committees Invent? (1968)](https://www.melconway.com/Home/Committees_Paper.html)
- [Martin Fowler. Conway's Law](https://martinfowler.com/bliki/ConwaysLaw.html)
- [Team Topologies. Key concepts](https://teamtopologies.com/key-concepts)
- [Microsoft. Microservices architecture: team organization](https://learn.microsoft.com/azure/architecture/microservices/design/)
