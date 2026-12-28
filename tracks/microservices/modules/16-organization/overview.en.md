---
title: "Organisation and Conway's law"
lang: en
track: microservices
kind: module
doc: overview
slug: 16-organization
part: 3
levels: [1, 2, 3, 4]
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Organisation and Conway's law

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Microservices are not only a technology decision but an organisational one. Conway's law says: a system's structure copies the communication structure of the teams that build it. So service boundaries and team boundaries are designed together: a team owns services end to end, and its load is bounded. Without that, independent deployment turns into waiting for other teams.

## Key ideas

- Conway's law: a system copies the organisation's communication structure.
- The inverse Conway manoeuvre: design the teams first to get the architecture you want.
- A team owns a service from code to operation: "you build it, you run it".
- Teams by layers (UI, logic, database) create handoffs between them; teams by feature do not.
- A team's cognitive load limits the number of services it owns.
- A platform team provides internal tools rather than taking over other people's work.
- Ownership boundaries must match bounded contexts ([02 · Decomposition](../02-decomposition/overview.en.md)).

## Minimal example

The same features under two team structures.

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


## When to use and when not

- ✅ Many services and several teams: clear ownership boundaries are needed.
- ✅ Changes often touch several teams: revisit the boundaries.
- ❌ Do not split into microservices before there are teams to own them.
- ❌ Do not give one service to several teams without an owner.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Conway's law, feature teams, team load in calculations |
| [2. Advanced](advanced.en.md) | Team Topologies, the platform team, ownership and on-call |
| [3. Expert](expert.en.md) | reorganisation gotchas, anti-patterns, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)
- Next module: [17 · Anti-patterns](../17-antipatterns/overview.en.md)
- [Decomposition](../02-decomposition/overview.en.md)
- [Migration](../13-migration/overview.en.md)
- [Architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Track glossary](../../glossary.en.md)
