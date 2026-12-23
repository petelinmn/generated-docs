---
title: "Exercises: Organisation and Conway's law"
lang: en
track: microservices
kind: module
doc: exercises
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Organisation and Conway's law

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Handoffs

**Task:** For 5 features and three layers (one team per layer) count the handoffs between teams if every feature touches all layers; compare with teams by feature.

**Expected result:**

handoffs: 10 vs 0

<details><summary>Hint</summary>

Handoffs per feature are one fewer than the number of teams.

</details>

<details><summary>Solution</summary>

```python
features, layers = 5, 3
layered = features * (layers - 1)      # each feature crosses every layer team
owned = features * 0                   # one team owns the whole feature
print(f"handoffs: {layered} vs {owned}")
```

```text
handoffs: 10 vs 0
```

With layered teams each feature passes through three teams, that is two handoffs.

</details>

## 2. 🟡 The load limit

**Task:** Write `max_services(team_size, per_service=2.5, limit=3)` returning the largest number of services at which the load per person does not exceed the threshold. Check for a team of 5.

**Expected result:**

6

<details><summary>Hint</summary>

load = services * per_service / team_size; solve the inequality.

</details>

<details><summary>Solution</summary>

```python
def max_services(team_size, per_service=2.5, limit=3):
    return int(limit * team_size // per_service)

print(max_services(5))
```

```text
6
```

With 6 services the load is 6 × 2.5 / 5 = 3.0; a seventh would overload the team. The numbers are conventional: real load is measured by incidents and changes.

</details>

## 3. 🔴 Team boundaries

**Task:** An online shop: orders, payment, stock, shipping, reviews. Propose teams and justify which services to merge into one team.

<details><summary>Hint</summary>

Think about what changes together.

</details>

<details><summary>Solution</summary>

For example two or three value stream teams: **Checkout** (orders and payment: they change together, a shared business process and consistency, [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)), **Fulfilment** (stock and shipping: shared logistics), **Engagement** (reviews and mailings: weakly coupled to the rest, suitable for the first extraction, [13 · Migration from a monolith](../13-migration/overview.en.md)). A platform team provides the pipeline, observability and security ([09 · Observability](../09-observability/overview.en.md), [10 · Security](../10-security/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)). The boundaries match bounded contexts ([02 · Decomposition](../02-decomposition/overview.en.md)): typical changes touch one team.

</details>
