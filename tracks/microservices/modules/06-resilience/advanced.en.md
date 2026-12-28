---
title: "Resilience: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Resilience: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics level](basics.en.md): timeout, retry, circuit breaker, bulkhead, fallback.

## Budgets: retries at the system level

Retries at every level of a chain multiply. If three levels of services make three attempts each, up to 27 calls reach the bottom for one user request. Techniques against amplification:

- a **retry budget**: retries are allowed while they are no more than, say, 10 % of the total flow; above that retries are switched off;
- **retry at one level**: usually closer to the client, inner levels do not retry;
- **respect headers** such as "do not retry" and overload signs (the "too many requests" answer, code 429).

## Load limiting and shedding

Resilience includes protecting the service itself:

- **rate limiting**: accept no more than N requests per second from a client ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md));
- **load shedding**: under overload quickly reject part of the requests (better at once than slowly for everyone);
- **backpressure**: tell the producer to slow down;
- **bounded queues**: an unbounded queue hides overload, a bounded one returns a refusal.

## Limiting concurrency

The simplest bulkhead is a semaphore limiting the number of simultaneous calls to a dependency (see [synchronization primitives in C#](../../../csharp/modules/18a-synchronization-primitives/overview.en.md) as an example). The limit is chosen by Little's law: the number of simultaneous calls is roughly the request rate times the response time.

## Fallback: degradation levels

Degradation is planned in advance: a full mode, a limited one (no recommendations), an emergency one (read only). Each level switches on when the corresponding dependency fails, and the user is, where possible, shown that part of the functions is unavailable.

## Hedged requests

To reduce tail latency, read requests are sent to a second instance if the first has not answered within p95, and the first answer is taken. This is also a retry, so it is acceptable only for idempotent requests and is limited by a budget.

## Retry amplification and the budget in numbers

Three attempts at every level of a chain look harmless while the dependency at the bottom works. When it fails completely, the calls multiply:

```mermaid
flowchart LR
    U["1 user request"] -->|3 attempts| A[service A]
    A -->|"3 for each: 9"| B[service B]
    B -->|"3 for each: 27"| C["failed C"]
```

| Levels with three attempts | Calls at the bottom per request |
|---|---|
| 1 | 3 |
| 2 | 9 |
| 3 | 27 |

A retry budget limits the extra load to a share of ordinary traffic. At one level, with the dependency down and 1,000 requests:

| Policy | Calls to the dependency |
|---|---|
| three attempts, no budget | 3,000 |
| 10% retry budget | 1,100 |

The load grows as a product, and does so when the dependency is at its worst. Single failures are still retried under a budget because it is not used up on them. Real implementations count the budget in a sliding window and add a small minimum of retries so that a service with rare requests is not left without any.


## When to use

| Situation | Approach |
|---|---|
| a cascade of retries across levels | a retry budget, retry at one level |
| service overload | rate limiting and load shedding |
| read tail latency matters | hedged requests with a budget |
| partial failure | degradation levels |
| not suitable: hedging a write | only idempotent reads |

## Try it yourself

1. How many calls to the bottom service does a chain of three levels with three attempts each give?
2. How is load shedding better than "process everything slowly"?
3. Which concurrency limit to choose for 100 requests per second and a 50 ms response time?

<details><summary>Answers</summary>

1. Up to 27 (3 × 3 × 3) per user request when the bottom service is completely unavailable.
2. A fast refusal of part of the requests frees resources for the rest, while slow processing of everything makes all of them exceed the timeout and get lost.
3. By Little's law: 100 × 0.05 = 5 simultaneous calls on average; the limit is set with a margin (for example 10–15) to withstand fluctuations.

</details>

## Common mistakes

- ❌ Retries at every level.
- ❌ Unbounded queues.
- ❌ Hedging non-idempotent operations.

## Related materials

- [Previous module: gateway and service discovery](../05-gateway-and-discovery/overview.en.md)
- Next module: 07 · Sagas and consistency
- [Reliability in system design](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Failure detection](../../../distributed-systems/modules/04-failure-detection/overview.en.md)
- [Communication: timeouts and retries](../../../distributed-systems/modules/03-communication/overview.en.md)

## Sources

- [Microsoft. Circuit Breaker pattern](https://learn.microsoft.com/azure/architecture/patterns/circuit-breaker)
- [Microsoft. Retry pattern](https://learn.microsoft.com/azure/architecture/patterns/retry)
- [Microsoft. Bulkhead pattern](https://learn.microsoft.com/azure/architecture/patterns/bulkhead)
- [AWS Builders Library. Timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
