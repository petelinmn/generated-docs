---
title: "Decomposition: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 02-decomposition
part: 1
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Decomposition: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics level](basics.en.md): capabilities, bounded contexts, checking boundaries.

## Strategic DDD

A **subdomain** is a part of the problem domain. Three kinds are usually distinguished:

| Kind | What it is | What to do |
|---|---|---|
| core | what makes the company different from competitors | build in-house, invest the best people, a separate high-quality service |
| supporting | needed but not distinguishing | build simpler or take off the shelf |
| generic | the same for everyone (authentication, email, payments) | buy or use a ready service |

In the shop the core is recommendations and pricing (if the business is built on them), supporting is the warehouse, generic are email sending, authentication, a payment gateway. The split shows where to invest in own development.

A **context map** shows bounded contexts and the **kinds of relationships** between them:

| Relationship | Meaning |
|---|---|
| partnership | two teams develop a shared interface together |
| customer–supplier | the consumer influences the supplier's plans |
| conformist | the consumer accepts the supplier's model as it is |
| anti-corruption layer | the consumer translates a foreign model into its own |
| open host service | the supplier publishes one stable contract |
| shared kernel | two contexts share a piece of code and model; dangerous |

A practical rule: at the border with a foreign, poorly designed or unstable model put an anti-corruption layer (13 · Migration from a monolith), and avoid the shared kernel.

## Event storming as a way to find boundaries

**Event storming** is a workshop where domain experts and developers lay out events ("order placed", "payment received", "parcel shipped") along a timeline on a wall. Groups of events around the same terms and owners are candidates for contexts. Signs of a boundary:

- a change of terms: the word "customer" in sales and "recipient" in delivery;
- a change of owners: the event needs another department or role;
- "hot spots": a place where participants argue about meaning;
- events after which the data is needed in another form.

It is not code, so it cannot be run, but the result is turned into models as in the basics level and checked against operations.

## Granularity: larger or smaller

Granularity is a trade-off:

- **smaller**: more independence and release speed for each part, but more network chains, infrastructure and coordination;
- **larger**: less overhead, but the service becomes a "mini-monolith" with tight coupling inside.

Start with large contexts ("macroservices") and divide further only by measurable pain: frequent joint releases with another owner, different loads, different availability requirements. Merging services back is also an acceptable decision.

## Signs of a bad cut

| Sign | What it means |
|---|---|
| services often change together | the boundary runs through one capability |
| a service calls another on every request | data lives in the wrong place |
| two services reference each other | a cycle: merge or extract a third |
| a service cannot work without a "directory" on each request | a copy of data or events are needed |
| a service name is a noun without a verb ("Addresses") | a nano-service without operations |
| a "common" service that everyone depends on | a dump of shared logic |

## Checking boundaries against change history

A bad cut shows in tasks that have to be done in several services at once. Take from the tracker or commits which services each task touched and count the pairs.

```python
# Co-change: services that are changed by the same tasks are not really separate.
from collections import Counter
from itertools import combinations

tasks = [
    {"orders", "pricing"}, {"orders", "pricing"}, {"catalog"}, {"orders", "pricing"},
    {"shipping"}, {"orders"}, {"catalog", "search"}, {"orders", "pricing"},
    {"shipping"}, {"catalog"},
]

single = Counter(s for task in tasks for s in task)
pairs = Counter(p for task in tasks for p in combinations(sorted(task), 2))

for (a, b), together in pairs.most_common():
    share = together / min(single[a], single[b])
    print(f"{a} + {b}: {together} tasks together, {share:.0%} of the rarer one")
```

Output:

```text
orders + pricing: 4 tasks together, 100% of the rarer one
catalog + search: 1 tasks together, 100% of the rarer one
```

`orders` and `pricing` changed together in all four tasks that involved `pricing`: they are candidates for merging or for moving part of the behaviour across the boundary. The second line shows the trap of the same calculation: 100% over one task means nothing. So look at both the share and the absolute number over several months.

A high share is a reason to investigate, not a verdict. A one-off cross-cutting rework or a common requirement (a new order field everyone needs) gives the same picture without a boundary mistake.

## When to use

| Situation | Approach |
|---|---|
| a new area, unclear boundaries | event storming and a modular monolith |
| the core of the business | a separate service with a strong team |
| generic functions | buy or take ready, do not build |
| two teams argue about one model | two contexts with an anti-corruption layer between them |
| not suitable: any "common" service for everyone | split its parts by owners |

## Try it yourself

1. Determine the subdomain kind for: recommendations, accepting payments through an external gateway, stock accounting.
2. Which relationship between contexts to choose for integration with a partner's legacy accounting system?
3. Two services change together in 90 % of changes. Name two courses of action.

<details><summary>Answers</summary>

1. Recommendations are the core (if the advantage is built on them), accepting payments through a gateway is generic (take ready), stock accounting is supporting.
2. An anti-corruption layer: it translates the partner's model into yours and keeps foreign terms out.
3. Merge the services into one (the boundary runs inside one capability) or narrow and stabilize the contract between them so changes do not cross the boundary.

</details>

## Common mistakes

- ❌ A shared kernel between services "for convenience": it couples releases.
- ❌ Building generic functions in-house when ready ones exist.
- ❌ Dividing deeper than the organization allows: no team, no owner.
- ❌ Treating the result of event storming as final: it is checked with operations and changes.

## Related materials

- [Previous module: what microservices are](../01-what-are-microservices/overview.en.md)
- Next module: 03 · Service communication
- [Architecture styles: DDD and the context map](../../../system-design/modules/11-architecture-styles/expert.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Evans. Domain-Driven Design Reference](https://www.domainlanguage.com/ddd/reference/)
- [Microservices.io. Decompose by business capability](https://microservices.io/patterns/decomposition/decompose-by-business-capability.html)
- [Microservices.io. Decompose by subdomain](https://microservices.io/patterns/decomposition/decompose-by-subdomain.html)
- [Microsoft. Identify microservice boundaries](https://learn.microsoft.com/azure/architecture/microservices/model/microservice-boundaries)
