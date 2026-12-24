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
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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
- Ownership boundaries must match bounded contexts ([[02]]).

## Minimal example

```python
# Conway's law: the system copies the communication structure of the teams that build it.
features = ["gift cards", "split payments", "stock alerts", "faster delivery"]

# Every feature needs UI, business logic and data changes.
layers = ("web", "backend", "db")

def handoffs_layered():
    # layered teams: each feature crosses every layer team
    return {f: len(layers) for f in features}

def handoffs_feature_teams():
    # feature teams: one team owns UI, logic and data of its area
    return {f: 1 for f in features}

layered, owned = handoffs_layered(), handoffs_feature_teams()
print("teams touched per feature, layered teams :", layered)
print("teams touched per feature, feature teams :", owned)
print("handoffs between teams for these 4 features:", sum(layered.values()) - len(features), "vs", sum(owned.values()) - len(features))
```

Output:

```text
teams touched per feature, layered teams : {'gift cards': 3, 'split payments': 3, 'stock alerts': 3, 'faster delivery': 3}
teams touched per feature, feature teams : {'gift cards': 1, 'split payments': 1, 'stock alerts': 1, 'faster delivery': 1}
handoffs between teams for these 4 features: 8 vs 0
```

## When to use and when not

- ✅ Many services and several teams: clear ownership boundaries are needed.
- ✅ Changes often touch several teams: revisit the boundaries.
- ❌ Do not split into microservices before there are teams to own them.
- ❌ Do not give one service to several teams without an owner.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Conway's law, feature teams, team load on models |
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
