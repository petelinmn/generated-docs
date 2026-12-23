---
title: "Decomposition"
lang: en
track: microservices
kind: module
doc: overview
slug: 02-decomposition
part: 1
levels: [1, 2, 3, 4]
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Decomposition

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Decomposition is the choice of boundaries between services. A good boundary follows a business capability or a bounded context: most operations stay inside one service, and shared data shrinks to identifiers. A bad boundary (by entities or technical layers) turns every operation into a chain of calls. A boundary can be checked against data: how many operations cross it and which services change together.

## Key ideas

- Boundaries follow business capabilities and subdomains, not entities and not layers.
- A bounded context is an area where words and the data model have one meaning; the same "product" in the catalog, in the warehouse and in billing are different models.
- A good service has most operations entirely inside it.
- Between contexts, identifiers and events stay shared, not tables.
- Size is defined by the team and the speed of change, not by lines of code.
- Services changing together (change coupling) signals a wrong boundary.
- A boundary mistake is cheap to fix in a monolith and expensive between services.

## Minimal example

```python
from itertools import combinations
from collections import Counter

# Which services were changed by each pull request in the last quarter?
CHANGES = [
    {"orders", "payment"}, {"orders", "payment"}, {"orders", "payment", "stock"},
    {"catalog"}, {"catalog"}, {"catalog", "search"}, {"orders", "payment"},
    {"shipping"}, {"shipping"}, {"stock"}, {"orders", "payment"}, {"catalog"},
]

together = Counter()
alone = Counter()
for change in CHANGES:
    for s in change:
        alone[s] += 1
    for pair in combinations(sorted(change), 2):
        together[pair] += 1

for (a, b), n in together.most_common():
    share = n / min(alone[a], alone[b])
    print(f"{a}+{b}: changed together {n} times, {share:.0%} of the changes of the smaller one")
```

Output:

```text
orders+payment: changed together 5 times, 100% of the changes of the smaller one
orders+stock: changed together 1 times, 50% of the changes of the smaller one
payment+stock: changed together 1 times, 50% of the changes of the smaller one
catalog+search: changed together 1 times, 100% of the changes of the smaller one
```

## When to use and when not

- ✅ Before extracting the first service and when revisiting boundaries if releases block each other.
- ✅ To explain to a team why "a service per table" does not work.
- ❌ As a formula: not every domain fits, and the last word belongs to the analysis of real operations and changes.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | boundary analysis on models, bounded contexts, change coupling |
| [2. Advanced](advanced.en.md) | strategic DDD, context map, subdomains, relationship patterns between contexts |
| [3. Expert](expert.en.md) | size criteria, reversibility of decisions, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: what microservices are](../01-what-are-microservices/overview.en.md)
- Next module: 03 · Service communication
- [Architecture styles: DDD and the context map](../../../system-design/modules/11-architecture-styles/expert.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
