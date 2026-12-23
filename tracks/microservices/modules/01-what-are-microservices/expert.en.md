---
title: "What microservices are: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 01-what-are-microservices
part: 1
tags: [microservices, coupling, tail-latency, retry-storm, interview, architecture-review]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# What microservices are: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: what "independence" really means

The word "independent" in the definition of a microservice breaks down into several kinds of coupling. Services can be independent in one and coupled in another, so "we cut into services" guarantees nothing yet.

| Kind of coupling | Check question | Typical source |
|---|---|---|
| runtime | does A fail if B is unavailable | a synchronous call without a fallback path |
| deploy | can A be released without B | an incompatible contract change, a shared library |
| data | do A and B share tables | a shared database "for now" |
| temporal | must B answer within A's request time | a chain of synchronous calls |
| semantic | does the meaning of a field in A change if B changes its interpretation | a common data model for all services |
| organizational | do changes need agreement between teams | shared owners, a shared release |

A good cut reduces coupling of all kinds, but not entirely: services by definition must talk to each other. The goal is to make the remaining link **explicit** (a contract), **narrow** (a minimum of fields and operations) and **loose** (asynchronous where possible).

## Reference: characteristics of the three approaches

| Characteristic | Monolith | Modular monolith | Microservices |
|---|---|---|---|
| call between parts | in process, nanoseconds–microseconds | in process | network, milliseconds |
| failures between parts | the process fails as a whole | the process fails as a whole | partial: timeout, error, unavailability |
| consistency | ACID transaction | ACID transaction | eventual, sagas |
| debugging | one stack trace | one stack trace | distributed tracing, log correlation |
| refactoring boundaries | cheap: rename and move | cheap | expensive: contracts, data migration |
| deployment | one | one | per service, with version compatibility |
| testing | in one process | in one process | contract and component tests |
| scaling | as a whole | as a whole | per service |
| platform cost | minimal | minimal | high |

The asymmetry: **moving boundaries inside a monolith is cheap, between services it is expensive**. So when boundaries are uncertain, it is cheaper to be wrong in a monolith.

## Gotchas

### Tail latency accumulates

If a service answers faster than a threshold in 99 % of cases (p99), then with one call a slow answer is 1 %. But a page assembled from a hundred parallel calls is slow when at least one of them turns out slow.

```python
"""Numbers behind two expert-level claims: communication paths and tail latency."""
import random

for n in (5, 10, 50):
    print(f"{n:>3} people: {n * (n - 1) // 2:>4} communication paths")

for calls in (1, 10, 100):
    print(f"{calls:>3} parallel calls: P(at least one slower than its p99) = {1 - 0.99 ** calls:.1%}")

random.seed(3)
def slow_share(calls, trials=50_000):
    return sum(any(random.random() < 0.01 for _ in range(calls)) for _ in range(trials)) / trials
print("simulated, 100 calls:", f"{slow_share(100):.1%}")

# Retries without budget: a failing dependency multiplies the load
for retries in (0, 2, 3):
    print(f"{retries} retries per call at 100% failure: load x{1 + retries}")
```

Output:

```text
  5 people:   10 communication paths
 10 people:   45 communication paths
 50 people: 1225 communication paths
  1 parallel calls: P(at least one slower than its p99) = 1.0%
 10 parallel calls: P(at least one slower than its p99) = 9.6%
100 parallel calls: P(at least one slower than its p99) = 63.4%
simulated, 100 calls: 63.5%
0 retries per call at 100% failure: load x1
2 retries per call at 100% failure: load x3
3 retries per call at 100% failure: load x4
```

Walk-through:

- For 10 calls the probability of at least one slow is `9.6 %`, for 100 it is `63.4 %` (a simulation gave `63.5 %`). So a "rare" p99 of one service becomes ordinary for a request that touches many services.
- People reason by the average and p50 but suffer from p99 and p999: that is why latency budgets target the tails and requests are fanned out carefully.
- Brooks' formula for communication channels: there are `n(n−1)/2` of them; from 5 people (10 channels) to 50 (1225) the links grow by two orders of magnitude. The same numbers apply to services: a full graph of links grows quadratically.
- Retries without a budget multiply the load on an already failing service: with three retries the stream of requests to it grows fourfold, and a "retry storm" finishes off what could have recovered (see resilience).

### "We split the database" — but not the data

Different schemas in one DBMS do not make data independent if a service still joins against another's schema or reads it. Check ownership, not physical placement.

### A shared library is a hidden monolith

A shared library with a business model forces all services to update on every model change. Sharing technical libraries (logging, clients) is acceptable, a domain model is not.

### A microservice per entity

Splitting "by nouns" (a customers service, an addresses service, a phones service) produces nano-services that cannot be changed one at a time: any business action touches several.

## Trade-offs and alternatives

| Alternative | When it beats microservices |
|---|---|
| modular monolith | one or two teams, boundaries still unclear |
| monolith + separate workers | heavy background processing, the rest simple |
| serverless functions | rare, event-driven, uneven loads |
| "macroservices" (a few large services) | boundaries are clear at the level of large contexts, not small ones |
| a shared platform with plugins | many similar extensions of one core |

The trade-off is always the same: **team independence versus the cost of distribution**. The more independence is needed and the more mature the platform, the stronger the case for microservices.

## Architecture review checklist

1. Every service has a named owner (team) and the business capability it is responsible for.
2. Every service has its own data; no reading of other services' tables.
3. The graph of synchronous calls has no cycles; chain depth fits the latency and availability budget.
4. A service can be deployed without coordination with others: contracts are backward compatible.
5. For operations that touch several services a saga or another consistency method is described.
6. Timeouts, bounded retries and behavior when dependencies are unavailable are defined.
7. There are metrics, logs and tracing with a common request identifier.

## Interview questions

<details><summary>1. How do microservices differ from SOA?</summary>

SOA was built around a shared enterprise bus, centralized governance and shared data schemas. Microservices stress autonomous services, "smart endpoints and dumb pipes", data ownership and independent deployment. The ideas overlap, but microservices reject the centralized bus and the common model.

</details>

<details><summary>2. How can you tell a system has become a distributed monolith?</summary>

Releases are coordinated between teams, services read a shared database, there are cycles and long chains of synchronous calls, and one contract change breaks many. The test: can a service be released without the others and without coordination.

</details>

<details><summary>3. Why is the availability of a chain of services lower than that of each one?</summary>

With a sequential dependency a request succeeds only when all links are available: availabilities multiply. Five services at 99.9 % give ≈99.5 %. The effect can be reduced by removing synchronous links, adding fallback paths (fallback, cache) and using asynchronous interaction.

</details>

<details><summary>4. What is "monolith first" and when is it wrong?</summary>

The approach "monolith first": boundaries are not known yet, and a mistake in a monolith is cheaper. It is wrong when boundaries are obvious from the start (for example a separate regulated payment perimeter) or when there are already many teams blocking each other.

</details>

<details><summary>5. Can there be microservices with one shared database?</summary>

Technically yes, but the key property is lost — independent deployment and data ownership: the schema becomes a shared contract and a table change breaks everyone. That is a distributed monolith; acceptable only as a temporary migration step.

</details>

<details><summary>6. How does Conway's law influence the choice of boundaries?</summary>

Service boundaries end up copying team boundaries. So either boundaries are drawn along business capabilities and cross-functional teams are formed for them (the inverse Conway maneuver), or the system will repeat the organization's structure with its inefficiencies.

</details>

<details><summary>7. Why does moving to microservices often slow development at first?</summary>

A platform has to be built (CI/CD, observability, gateway), consistency and cross-service testing questions solved, and processes changed. The gain from independent releases appears only after these investments and with several teams.

</details>

<details><summary>8. Why is tail latency dangerous in microservices?</summary>

A request touching many services is slow if even one is slow: with 100 calls and a 1 % p99 the probability of a slow request is ≈63 %. Timeouts, hedged requests, caches and fewer synchronous calls are needed.

</details>

<details><summary>9. Is service size measured in lines of code or otherwise?</summary>

Size is defined by the boundaries of responsibility: a service should fit in one team's head and change without coordination. Lines of code are a poor criterion; better questions are "how many teams change it" and "can it be rewritten in reasonable time".

</details>

<details><summary>10. Trick question: after extracting a "users" service, is decomposition solved?</summary>

No. If every other service depends synchronously on "users" for every request, it becomes a single point of failure and a bottleneck, and changes to its contract affect everyone. One still has to decide which data is copied into other services and how it is updated; more in data.

</details>

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md), [quiz](quiz.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/expert.en.md)
- [Consistency models](../../../distributed-systems/modules/06-consistency-models/overview.en.md)
- Resilience, anti-patterns

## Sources

- [Dean, Barroso. The Tail at Scale](https://research.google/pubs/the-tail-at-scale/)
- [Newman. Building Microservices](https://samnewman.io/books/building_microservices_2nd_edition/)
- [Brooks. The Mythical Man-Month, ch. 2](https://en.wikipedia.org/wiki/The_Mythical_Man-Month)
