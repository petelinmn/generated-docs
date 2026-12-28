---
title: "Organisation and Conway's law: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Organisation and Conway's law: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The previous modules were about technique. But microservices are needed first of all so that teams can work independently ([01 · What microservices are](../01-what-are-microservices/overview.en.md)). If teams stay coupled, the independence of services disappears. The module shows how organisation and architecture influence each other. By the end the reader can:

- explain Conway's law and its inverse application;
- compare teams by layers and by feature;
- assess a team's load and the number of services it can own.

The module relies on bounded contexts ([02 · Decomposition](../02-decomposition/overview.en.md)), independent deployment ([01 · What microservices are](../01-what-are-microservices/overview.en.md)) and contracts ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

## Conway's law

In 1968 Melvin Conway observed: *an organization that designs a system produces a design that copies the organization's communication structure*. An analogy: if four departments write a compiler, you get a four-pass compiler.

So if teams are split by layer (UI, backend, database), the system ends up split by layer, and every feature needs the work of all the teams.

```mermaid
flowchart LR
    subgraph Layer teams
      F1[feature] --> W[web] --> B[backend] --> D[db]
    end
    subgraph Feature team
      F2[feature] --> T[one team:<br/>screen, logic, data]
    end
```

Four features: gift cards, split payments, stock alerts, faster delivery; each needs UI, logic and data.

| Team structure | Teams per feature | Handoffs between teams for four features |
|---|---|---|
| by layer | 3 | 8 |
| by feature | 1 | 0 |


### Walkthrough

- Layer teams: each of the four features touches three teams (`web`, `backend`, `db`). Work has to be handed between teams: two handoffs per feature, 8 in total.
- Feature teams: each team owns the UI, logic and data of its area; there are no handoffs.
- The table describes structure, it does not measure delivery time. In real life handoffs mean waiting, approvals and queues, so service independence is lost.


## The inverse Conway manoeuvre

If the organization's structure determines the system's structure, you can work backwards: **design the teams first** to get the architecture you want. This is the **inverse Conway maneuver**. Team boundaries are chosen by business capabilities and bounded contexts ([02 · Decomposition](../02-decomposition/overview.en.md)).

| Feature | Services that change | Teams: one per service | Teams: by domain |
|---|---|---|---|
| gift cards | orders, payment | 2 | 1 |
| faster delivery | shipping | 1 | 1 |
| stock alerts | stock | 1 | 1 |
| split payments | orders, payment, shipping | 3 | 2 |
| **cross-team features** | | **2** | **1** |

```mermaid
flowchart LR
    subgraph checkout
      O[orders] --- P[payment]
    end
    subgraph fulfilment
      S[shipping] --- K[stock]
    end
```


### Walkthrough

- Typical changes touch different services. With ownership by service, gift cards need two teams and split payments three: two cross-team features out of four.
- Grouping services by domain (orders and payment in `checkout`, shipping and stock in `fulfilment`) leaves one cross-team feature: split payments still touches both areas.
- The conclusion: ownership boundaries are chosen so that typical changes fit inside one team. The remaining cross-team changes are handled with contracts and agreements ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).


## Ownership "from code to operation"

The principle "you build it, you run it". The team is responsible for the service in production: deployment, monitoring, on-call ([09 · Observability](../09-observability/overview.en.md)). If another team handles operation, feedback disappears: the authors do not feel the pain of their own mistakes.

## Team load

A team can hold only so much. The more services it keeps, the more incidents, changes and knowledge.

A rough calculation: keeping one service costs 0.5 incidents and 2 changes per period, the team has 5 people, the overload threshold is 3 units of work per person.

```mermaid
flowchart LR
    S[services × 2.5 work] --> D[divide by people] --> C{3 or less?}
    C -->|yes| OK[manageable]
    C -->|no| X[overload]
```

| Services | Total work | Per person | Assessment |
|---|---|---|---|
| 2 | 5 | 1.0 | manageable |
| 4 | 10 | 2.0 | manageable |
| 8 | 20 | 4.0 | overloaded |
| 16 | 40 | 8.0 | overloaded |


### Walkthrough

- The calculation is rough: the load per person grows with the number of services and falls with team size. The coefficients and threshold are arbitrary.
- A team of five copes with 2–4 services and is overloaded at 8 and more.
- If there are more services than the team can hold, merge services instead of handing them to more outside teams. It signals that the boundaries are too fine ([17 · Antipatterns](../17-antipatterns/overview.en.md)).


## The platform team

If every team solves deployment, monitoring and security anew, the load grows. A **platform team** is set apart to give the others self-service tools (a service template, a pipeline, observability). It works as a product supplier for other teams, not as a request queue.

## A scenario: a team that waits for others

A shop of five services is developed by three teams: "interface", "backend" and "database". Gift cards must be added. Let us see what happens.

### How work goes with teams by layers

1. The interface team draws a screen and waits for an API. It files a request to the backend team.
2. The backend team designs the API, but needs new tables. It files a request to the database team.
3. The database team has a queue two weeks ahead. The migration ships, then the backend writes the logic, then the interface connects.
4. At every seam there are approvals, waiting and a risk of misunderstanding. Gift cards ship in two months although the work itself would take two weeks.

Nobody is to blame: each team is efficient in its layer. But the feature passes through three queues. This is Conway's law in action: the team structure has determined the structure of the process and of the system.

### How work goes with a feature team

The "Checkout" team owns checkout entirely: the screen, logic and data of its services. Gift cards are one team's task. It changes the interface, the API and the table in one piece of work and releases independently. Approvals are needed only at seams with other contexts (payment, stock), and they are formalised by contracts ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

### What a team needs in order to cope

| What | Why |
|---|---|
| ownership of services from code to operation | feedback from production returns to the authors |
| skills within the team: interface, backend, data, operation | no waiting for specialists |
| a self-service platform | no waiting for a "DevOps" team |
| clear contracts with neighbours | changes need no meetings |
| a limited number of services | the load stays manageable |

### How to reorganise gradually

A sharp change of structure is risky. A practical path:

1. Find the functionality that most often needs several teams (from the change history, [02 · Decomposition](../02-decomposition/overview.en.md)).
2. Assemble a team with the needed skills around it (it may be temporary).
3. Give the team ownership of the services of that area.
4. Measure how the time from idea to production and the number of approvals changed.
5. Repeat for the next area.

### When not to reorganise

If there is one small team, layers and features coincide: there is nothing to separate. If processes work and changes rarely touch several teams, a reorganisation brings costs without benefit. Conway's law is a diagnostic tool, not a reason to change structure for its own sake.

### Signs that team boundaries are drawn wrongly

- Most features need approvals between several teams.
- Teams often release together and are on call together.
- Services have no owner, or a service has several owners.
- A team cannot say who uses its interface.
- A platform team has turned into a request queue.

Each sign hints where to revisit the ownership boundaries.

## When to use

| Situation | Approach |
|---|---|
| changes often touch several teams | revisit the ownership boundaries |
| a specific architecture is wanted | the inverse Conway manoeuvre |
| a team has too many services | merge services or add a team |
| every team solves infrastructure anew | a platform team |
| not suitable: microservices with one small team | costs without benefit |

Comparison of models:

| Criterion | Teams by layer | Teams by feature | Shared code with no owner |
|---|---|---|---|
| handoffs | many | few | conflicts |
| independent deployment | no | yes | no |
| responsibility | blurred | clear | absent |
| when appropriate | a small system | microservices | never |

Architecture styles are in [system design](../../../system-design/modules/11-architecture-styles/overview.en.md).

## Try it yourself

1. In the load calculation take a team of 10 people. How many services can it hold with the same threshold?
2. In the ownership table payment moves to `fulfilment`. How many cross-team features are there?
3. A fifth feature is added to the four. How many handoffs are there with layer teams?

<details><summary>Answers</summary>

1. Up to 12: 12 × 2.5 / 10 = 3.0. At 16 services the load is 4.0 and the team is overloaded.
2. Two: gift cards (orders in `checkout`, payment in `fulfilment`) and split payments remain cross-team, so this regrouping only makes things worse. Boundaries should follow what actually changes together.
3. Ten: five features across three teams give 15 touches, and there are five fewer handoffs than touches.

</details>


## Common beginner mistakes

- ❌ Splitting the system into services without changing the team structure.
- ❌ Teams by layers with microservices.
- ❌ Giving a service no owner or several teams at once.
- ❌ Handing operation to another team rather than to the authors.
- ❌ Giving a team as many services as is convenient without measuring load.

## Summary

- A system copies the communication structure of teams (Conway's law).
- Teams are designed together with architecture: the inverse Conway manoeuvre.
- A team owns a service from code to operation.
- Team load limits the number of its services.
- A platform team gives self-service tools.

**Next:** how not to turn microservices into a problem, and which mistakes are most common, is in module [17 · Anti-patterns](../17-antipatterns/overview.en.md).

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
