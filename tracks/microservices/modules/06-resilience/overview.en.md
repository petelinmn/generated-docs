---
title: "Resilience"
lang: en
track: microservices
kind: module
doc: overview
slug: 06-resilience
part: 2
levels: [1, 2, 3, 4]
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Resilience

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In a distributed system a call can fail, hang or answer slowly, and that is normal. Resilience patterns limit the damage: a timeout stops endless waiting, a retry cures random failures, a circuit breaker stops hitting a failed dependency, a bulkhead isolates resources, a fallback returns a substitute answer. Applied wrongly they make a failure worse: unbounded retries cause a storm.

## Key ideas

- A timeout is mandatory for any network call: without it a slow dependency exhausts the caller's resources.
- A retry cures short failures but multiplies the load on a failed service: a limit, exponential delay and jitter are needed.
- A circuit breaker opens after a series of failures and fails instantly, letting the dependency recover.
- A bulkhead gives each dependency its own resource pool: a slow one does not eat everything.
- A fallback is a substitute answer (cache, default, simplified mode) instead of an error.
- Only idempotent operations may be retried.
- The patterns work together: timeout, retry, breaker, bulkhead and fallback in the right order.

## Minimal example

What retries give when the dependency fails 30% of calls, and what they do when it is completely down:

| Retries | Share of successful requests | Calls per request |
|---|---|---|
| 0 | 70% | 1.00 |
| 1 | 91% | 1.30 |
| 3 | 99.2% | 1.42 |

```mermaid
flowchart LR
    R["1,000 requests × 4 attempts"] --> D["failed service: 4,000 calls"]
```


## When to use and when not

- ✅ Every network call: a timeout is mandatory, the rest as the situation requires.
- ✅ Retries for idempotent operations and short failures.
- ✅ A circuit breaker when a dependency may fail for minutes.
- ❌ Retrying non-idempotent operations without an idempotency key.
- ❌ Endless retries without delay.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | timeout, retry, circuit breaker, bulkhead on diagrams |
| [2. Advanced](advanced.en.md) | order of patterns, load limiting, fallback, retry budget |
| [3. Expert](expert.en.md) | retry storm, metastable failures, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: gateway and service discovery](../05-gateway-and-discovery/overview.en.md)
- Next module: 07 · Sagas and consistency
- [Reliability in system design](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Failure detection](../../../distributed-systems/modules/04-failure-detection/overview.en.md)
- [Communication: timeouts and retries](../../../distributed-systems/modules/03-communication/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [07 · Resilience (Go microservices)](../../../go-microservices/modules/07-resilience/overview.en.md)
