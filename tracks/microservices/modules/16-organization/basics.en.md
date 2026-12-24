---
title: "Organisation and Conway's law: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

In 1968 Melvin Conway noticed: *an organisation that designs a system produces a design whose structure copies the communication structure of that organisation*. An analogy: if four departments write a compiler, you get a four-pass compiler.

As a consequence, if teams are split by layers (interface, backend, database), the system ends up split by layers, and every feature needs the work of all the teams.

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

### Walkthrough

- Teams by layers: each of the four features touches three teams (`web`, `backend`, `db`). Handoffs between teams are needed: 8 handoffs for these four features.
- Teams by feature (feature teams): each team owns the interface, logic and data of its area; there are no handoffs.
- The model sets a structure rather than measuring real lead times. In life handoffs mean waiting, approvals and queues, so the independence of services is lost.

## The inverse Conway manoeuvre

If the organisation's structure determines the system's structure, one can act in reverse: first **design the teams** so as to get the desired architecture. This is called the **inverse Conway manoeuvre**. Team boundaries are chosen by business capabilities and bounded contexts ([02 · Decomposition](../02-decomposition/overview.en.md)).

```python
# Inverse Conway: design the team structure to get the architecture you want.
changes = [
    {"feature": "gift cards",       "touches": {"orders", "payment"}},
    {"feature": "faster delivery",  "touches": {"shipping"}},
    {"feature": "stock alerts",     "touches": {"stock"}},
    {"feature": "split payments",   "touches": {"orders", "payment", "shipping"}},
]

def teams_needed(changes, ownership):
    return {c["feature"]: len({ownership[s] for s in c["touches"]}) for c in changes}

by_layer   = {"orders": "backend", "payment": "backend", "shipping": "backend", "stock": "backend"}
by_service = {"orders": "orders-team", "payment": "payment-team", "shipping": "shipping-team", "stock": "stock-team"}
by_domain  = {"orders": "checkout-team", "payment": "checkout-team", "shipping": "fulfilment-team", "stock": "fulfilment-team"}

for name, own in (("by service", by_service), ("by domain ", by_domain)):
    res = teams_needed(changes, own)
    print(name, res, "cross-team changes:", sum(v > 1 for v in res.values()))
```

Output:

```text
by service {'gift cards': 2, 'faster delivery': 1, 'stock alerts': 1, 'split payments': 3} cross-team changes: 2
by domain  {'gift cards': 1, 'faster delivery': 1, 'stock alerts': 1, 'split payments': 2} cross-team changes: 1
```

### Walkthrough

- Typical changes touch different services. With ownership "by service" the feature "gift cards" needs two teams, "split payments" three: two cross-team features out of four.
- If services are grouped by domain (orders and payment as "checkout", shipping and stock as "fulfilment"), the cross-team features drop to one: "split payments" still touches both areas.
- Conclusion: ownership boundaries are chosen so that typical changes fit in one team. The remaining cross-team changes are handled with contracts and agreements ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

## Ownership "from code to operation"

The principle "you build it, you run it". The team is responsible for the service in production: deployment, monitoring, on-call ([09 · Observability](../09-observability/overview.en.md)). If another team handles operation, feedback disappears: the authors do not feel the pain of their own mistakes.

## Team load

A team can hold a limited amount. The more services it maintains, the more incidents, changes and knowledge.

```python
# Cognitive load: how many services one team can own before it drowns.
def load(team_size, services, incidents_per_service=0.5, change_per_service=2):
    # a crude model: load = work per service / people, flagged above a threshold
    work = services * (incidents_per_service + change_per_service)
    return work / team_size

TEAM = 5
for services in (2, 4, 8, 16):
    l = load(team_size=TEAM, services=services)
    status = "ok" if l <= 3 else "overloaded"
    print(f"{services:2} services, team of {TEAM}: load {l:4.1f} per person -> {status}")
```

Output:

```text
 2 services, team of 5: load  1.0 per person -> ok
 4 services, team of 5: load  2.0 per person -> ok
 8 services, team of 5: load  4.0 per person -> overloaded
16 services, team of 5: load  8.0 per person -> overloaded
```

### Walkthrough

- The model is crude: the load per person grows in proportion to the number of services and in inverse proportion to team size. The threshold of 3 is arbitrary.
- A team of five copes with 2–4 services and is overloaded at 8 and more.
- If there are more services than the team can hold, services should be merged rather than handed to more foreign teams. This signals that the boundaries are too fine ([17 · Anti-patterns](../17-antipatterns/overview.en.md)).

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

1. In the load model set a team of 10. How many services will it hold at the same threshold?
2. In the ownership model move payment to "fulfilment". How many cross-team features result?
3. Add a fifth feature to the Conway model. How many handoffs with teams by layers?

<details><summary>Answers</summary>

1. Up to 8 services (load 2.0 is fine); at 16 services the load is 4.0 and the team is overloaded.
2. Two: "gift cards" (orders in checkout, payment in fulfilment) and "split payments" remain cross-team, so regrouping gives no gain. Boundaries must be chosen by what actually changes together.
3. Ten handoffs: five features by three teams give 15 touches minus five features.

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
