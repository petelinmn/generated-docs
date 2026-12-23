---
title: "Exercises: what microservices are"
lang: en
track: microservices
kind: module
doc: exercises
slug: 01-what-are-microservices
part: 1
tags: [microservices, availability, coupling, exercises]
status: draft
updated: 2026-12-23
---

# Exercises: what microservices are

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Chain length for an availability target

**Task:** write a function `max_chain(target, per_service)` that returns the largest number of sequentially called services at which the chain availability is not lower than `target`. Check it on the pairs `(0.999, 0.9995)`, `(0.995, 0.999)`, `(0.99, 0.999)`.

**Expected result:**

```text
2
5
10
```

<details><summary>Hint</summary>

The availability of a chain of `n` services is `per_service ** n`. Find the largest `n` for which it is at least `target`: solve the inequality with logarithms.

</details>

<details><summary>Solution</summary>

```python
import math

def max_chain(target: float, per_service: float) -> int:
    """Longest chain of sequential services that still meets the target availability."""
    return math.floor(math.log(target) / math.log(per_service) + 1e-9)

print(max_chain(0.999, 0.9995))
print(max_chain(0.995, 0.999))
print(max_chain(0.99, 0.999))
```

Output:

```text
2
5
10
```

The inequality `per_service^n ≥ target` gives `n ≤ ln(target) / ln(per_service)`; the integer part is taken. The `1e-9` addend protects against rounding error when the result is exactly an integer.

</details>

## 2. 🟡 Find the "stars" of a graph

**Task:** given a graph of synchronous calls, find the services that the most other services depend on. Such services are points of failure and bottlenecks.

**Expected result** for the graph in the solution:

```text
customers 3
catalog 2
orders 1
stock 1
payment 1
```

<details><summary>Hint</summary>

Concatenate all dependency lists and count how many times each service occurs. `collections.Counter` fits.

</details>

<details><summary>Solution</summary>

```python
from collections import Counter

GRAPH = {
    "gateway": ["orders", "catalog", "customers"],
    "orders": ["stock", "payment", "customers"],
    "stock": ["catalog"],
    "payment": ["customers"],
    "customers": [],
    "catalog": [],
}

def dependents(graph):
    """How many services call each service directly."""
    return Counter(dep for deps in graph.values() for dep in deps)

for name, count in dependents(GRAPH).most_common():
    print(name, count)
```

Output:

```text
customers 3
catalog 2
orders 1
stock 1
payment 1
```

The `customers` service is called by three others: its unavailability affects everyone. It is a candidate for caching data at consumers or for splitting into "read" and "write" parts (more in the data module).

</details>

## 3. 🔴 Classify the coupling

**Task:** for each situation name the kind of coupling from the expert level (runtime, deploy, data, temporal, semantic, organizational) and suggest a way to loosen it.

1. The orders service fails when the recommendations service is unavailable.
2. Two services use one library with the classes `Order` and `Customer`; updating the library requires releasing both.
3. The shipping service reads the `orders` table from the orders service's database.
4. Two teams agree every release at a shared Friday meeting.

<details><summary>Hint</summary>

Ask what exactly prevents independence: a failure at runtime, releasing a version, data, the meaning of fields or people.

</details>

<details><summary>Solution</summary>

1. **Runtime.** Recommendations are optional: add a timeout and a fallback answer (an empty list), make the call optional (resilience).
2. **Deploy and semantic.** A shared domain model couples releases. Instead of a library, define each service's contracts separately and version them.
3. **Data.** Reading another's table. Instead, get the data through the owner's API or subscribe to events and keep an own copy.
4. **Organizational.** Release coordination points to coupling that is invisible in code: most often a sign of shared data or unstable contracts. Fix the cause rather than introducing regular meetings.

</details>
