---
title: "Organisation and Conway's law: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Organisation and Conway's law: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

Conway's law works because **an interface between modules is cheaper when one team agrees it and more expensive when agreement between teams is needed**. A part of the system between teams gets a formal interface; a part inside a team gets tight, informal coupling. So system boundaries tend to coincide with team boundaries. The reverse is also true: a system cannot be rebuilt without rebuilding the teams, it will return to its previous form.

**Cognitive load** divides into intrinsic (domain complexity), extraneous (environment and tools) and germane (learning). A platform and clear boundaries reduce the extraneous load, leaving the team capacity for the domain.

## Reference

| Concept | Meaning |
|---|---|
| Conway's law | the system's structure copies the communication structure |
| inverse Conway | design teams for the sake of architecture |
| stream-aligned team | a value stream team |
| platform team | an internal platform team |
| cognitive load | the load on a team's memory and attention |
| you build it, you run it | a team operates what it built |
| service catalog | a registry of services with owners |
| dependency (coupling) between teams | the need for agreements |

## Gotchas

### A reorganisation without changing architecture

Teams were renamed and regrouped while code and data stayed shared. The real links did not change, and soon the formal structure returns to the actual one.

### Microservices for one team

One small team gets the costs of a distributed system without the benefit of independence ([01 · What microservices are](../01-what-are-microservices/overview.en.md)). A modular monolith is often better.

### A shared database and shared code

A shared database or a shared library without an owner forces teams to agree on every change ([04 · Data in microservices](../04-data-management/overview.en.md)). This is a hidden coupling between teams.

### Heavy approvals

If every interface change needs a meeting, teams are not independent: contracts and compatible evolution are needed ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

### The platform as a queue

A platform team that accepts requests instead of providing self-service repeats the "DevOps team" problem.

### Metrics instead of understanding

Counting services per team does not replace understanding the real load: services differ in complexity and number of incidents.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| teams by layer | specialisation | handoffs, queues |
| teams by feature | independence, responsibility | duplicated knowledge |
| a platform team | lower load | risk of turning into a queue |
| shared code ownership | flexibility | blurred responsibility |

The trade-off: **specialisation versus independence**. The choice depends on the number of teams and the frequency of cross-team changes.

## Organisation checklist

1. Every service has one owning team known to everyone.
2. A team owns a service from code to operation and on-call.
3. A typical feature touches one team.
4. The team's load (number of services, incidents) is measured and bounded.
5. Team boundaries match bounded contexts.
6. There is a self-service platform, not a request queue.
7. Agreements between teams are formalised as contracts ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

## Interview questions

<details><summary>1. What is Conway's law?</summary>

Organisations design systems that copy the communication structure of the organisations themselves: module boundaries repeat team boundaries.

</details>

<details><summary>2. What is the inverse Conway manoeuvre?</summary>

First design the team structure to get the desired architecture: team boundaries are chosen by business capabilities and bounded contexts.

</details>

<details><summary>3. Why are teams by layers bad for microservices?</summary>

Every feature needs the work of several teams, handoffs and queues appear, and independent deployment is lost.

</details>

<details><summary>4. What does "you build it, you run it" mean?</summary>

The team is responsible for the service in production, including monitoring and on-call; feedback from operation goes back to the authors.

</details>

<details><summary>5. What is a team's cognitive load and how does it affect architecture?</summary>

The amount of knowledge and tasks a team can hold. It limits the team's number of services; when overloaded, services are merged or a platform is added.

</details>

<details><summary>6. How does a platform team differ from a DevOps team as a queue?</summary>

A platform provides self-service tools as a product; a queue team accepts requests and does the work for others.

</details>

<details><summary>7. Which team types does Team Topologies define?</summary>

Stream-aligned, platform, enabling and complicated-subsystem.

</details>

<details><summary>8. When should microservices not be used from an organisational viewpoint?</summary>

When there is one small team: the costs of a distributed system without the benefit of independence; a modular monolith is better.

</details>

<details><summary>9. Gotcha: is renaming teams enough to get a new architecture?</summary>

No: while code, data and links stay the same, the real structure returns the system to its original form.

</details>

<details><summary>10. Gotcha: is a shared library without an owner harmless?</summary>

No: it is a hidden coupling, any change needs agreement between teams and breaks independence.

</details>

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
