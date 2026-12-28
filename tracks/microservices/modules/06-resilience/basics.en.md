---
title: "Resilience: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Resilience: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In a monolith a function call either works or throws an exception. A call over the network may not arrive, arrive and get no answer, answer after a minute or answer with an error, and the caller cannot always tell these cases apart ([01 · What microservices are](../01-what-are-microservices/overview.en.md)). This module covers the techniques that keep a failure of one dependency from bringing down the whole system.

From earlier modules synchronous calls and their price ([03 · Service communication](../03-communication/overview.en.md)), the availability of a chain ([01 · What microservices are](../01-what-are-microservices/overview.en.md)) and the role of the gateway at the entrance ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)) are needed. By the end of the module the reader can:

- explain why a timeout is needed and choose a reasonable one;
- configure retries so that they help rather than harm;
- describe the states of a circuit breaker and show how it protects a dependency;
- isolate dependencies with a bulkhead and design a fallback.

## Timeout: a limit on waiting

An analogy: a queue at a till. If the cashier has frozen and you stand without a limit, you lose a day. It is sensible to decide in advance: "I wait five minutes, then I leave". A **timeout** is a limit on waiting for an answer: once it expires the call is considered failed. Without a timeout a hung service holds the caller's threads and connections, they run out, and the calling service fails, then its callers: a cascade.

Rules of choice: the timeout is smaller than the overall request budget (if the user waits two seconds, a chain of three calls cannot give two seconds to each), larger than the normal response time (by a high percentile such as p99, otherwise normal answers would be cut off) and set on **every** network call.

## Retry: cures random failures

Many failures are short-lived: a lost packet, an instance restart. A **retry** is a second attempt of the same call. What retries give when the dependency fails 30% of calls and the failures are independent:

| Retries | Share of successful requests | Calls per request on average |
|---|---|---|
| 0 | 70% | 1.00 |
| 1 | 91% | 1.30 |
| 3 | 99.2% | 1.42 |

And when the dependency is completely down:

```mermaid
flowchart LR
    R["1,000 requests"] -->|"each: 1 attempt + 3 retries"| D["failed service: 4,000 calls"]
```


### Walk-through

- With independent failures the probability of failure drops as `0.3^(retries+1)`: one retry raises success from 70% to 91%.
- The price is small: the load on the dependency grows only by 42%, because most requests succeed on the first attempt.
- The flip side: if the dependency is **completely down**, the load grows fourfold exactly when the service needs rest. This is a **retry storm**.
- Conclusion: retries help with short failures and harm with long ones. To avoid amplifying a failure, they are limited in number, spaced with growing delays and complemented by a circuit breaker.


## Exponential backoff and jitter

Retrying immediately is pointless: the dependency has not recovered yet. **Exponential backoff** grows the pause before every next attempt up to a set cap. But if many clients failed at the same moment, they will retry at the same moments, creating peaks. Randomness — **jitter** — spreads retries over time: the pause is random between zero and the current cap.

| Attempt | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|
| without jitter, s | 0.1 | 0.2 | 0.4 | 0.8 | 1.6 | 3.2 | 5.0 (cap) |
| with jitter, s | 0…0.1 | 0…0.2 | 0…0.4 | 0…0.8 | 0…1.6 | 0…3.2 | 0…5.0 |

```mermaid
flowchart TB
    subgraph N["without jitter: 1,000 clients failed at the same moment"]
        A["after 1 s all 1,000 retries arrive in one 100 ms slot"]
    end
    subgraph J["with jitter from 0 to 1 s"]
        B["about 100 retries in each of ten 100 ms slots"]
    end
```


### Walk-through

- The pauses double and hit the cap: there is no point waiting indefinitely.
- With jitter different clients wait differently, so their retries do not coincide.
- Without jitter all 1,000 clients arrive at the same moment; with jitter the load on the recovering dependency is smoothed by about an order of magnitude.


## Circuit breaker: stop hitting the failed one

A **circuit breaker** is a component that, after a series of failures, stops calling the dependency and returns an error at once. It works like a fuse in an electrical panel. Three states:

```mermaid
stateDiagram-v2
    [*] --> Closed
    Closed --> Open: N failures in a row
    Open --> HalfOpen: the pause has passed
    HalfOpen --> Closed: the trial call succeeded
    HalfOpen --> Open: the trial call failed
```

- **closed**: calls go through as usual, failures are counted;
- **open**: calls do not go through, they "fail fast"; the dependency rests;
- **half-open**: after a pause one trial call is let through: success closes the breaker, failure opens it again.

A trace: threshold of 3 failures, pause of 10 units, one call per time unit, the dependency recovers at time 20.

| Time | State after the call | What happened |
|---|---|---|
| 0, 1 | closed | the call failed, failures are counted |
| 2 | open | the third failure opened the breaker |
| 3–11 | open | fail fast, the dependency is not called |
| 12 | open | the pause passed: the trial call failed |
| 13–21 | open | fail fast, although the dependency is alive from time 20 |
| 22 | closed | the trial call succeeded |
| 23–25 | closed | everything works |


### Walk-through

- The third failure opens the breaker; before that it only counts.
- In the open state the answer is instant, threads are not held and the dependency gets no load.
- The trial call after the pause fails, so the breaker opens again for a new pause.
- The dependency recovered at unit 20, but calls are still rejected until the pause ends: that is the price of the pause.
- Of 26 calls only 8 reached the dependency; the rest were rejected instantly.


## Bulkhead

A ship is divided by bulkheads so that a breach floods one compartment, not the whole vessel. A **bulkhead** isolates resources: each dependency has its own pool of threads or connections. A slow service then occupies only its own threads.

A pool of 10 threads, 30 calls to a slow dependency and 30 fast calls arrive at once:

```mermaid
flowchart TB
    subgraph A["shared pool: 10 threads"]
        A1["all 10 held by slow calls"] --> A2["fast calls served: 0"]
    end
    subgraph B["bulkhead: the slow dependency gets at most 4"]
        B1["4 threads: slow"]
        B2["6 threads: fast"]
    end
```

| Setup | Fast calls served at once |
|---|---|
| shared pool | 0 of 30 |
| at most 4 threads for the slow dependency | 6 of 30, the rest wait their turn |


### Walk-through

- With a shared pool the slow dependency grabs all threads: the service is effectively down although the fast dependencies are healthy.
- With a bulkhead fast calls always keep their share and the system stays alive.
- The price is less efficient use: some threads idle when one dependency peaks. Pool sizes are tuned to the load.


## Fallback: a substitute answer

When a call fails it is better to give a substitute answer than an error: recommendations from a cache, a general list instead of a personal one, a "default price", a simplified mode. A fallback must be deliberate: returning a stale price while paying is not allowed, while showing non-personal recommendations is.

## Patterns together

A typical order around one call, from outside in: fallback → circuit breaker → retry → timeout. The timeout limits each attempt, retries run inside the breaker, and when the breaker is open there are no retries (fast fail) and the fallback returns a substitute answer. A bulkhead limits the number of simultaneous calls to the dependency.

## When to use

| Situation | Pattern |
|---|---|
| any network call | timeout |
| short random failures | a retry with exponential delay and jitter |
| a dependency fails for minutes | circuit breaker |
| one dependency slows down and drags the others | bulkhead |
| the answer can be replaced with a substitute | fallback |
| not suitable: retrying a non-idempotent operation without a key | do not retry or introduce an idempotency key ([03 · Service communication](../03-communication/overview.en.md)) |

Comparison:

| Pattern | What it protects from | Price |
|---|---|---|
| timeout | hanging, thread exhaustion | false failures if too short |
| retry | random failures | load growth, duplicates |
| circuit breaker | failure amplification, pointless waiting | false opening, pauses |
| bulkhead | spreading a failure to neighbors | idle resources |
| fallback | an error to the user | stale or simplified data |

More on reliability is in [system design](../../../system-design/modules/09-reliability-patterns/overview.en.md); libraries with these patterns exist in every ecosystem, for example Polly for .NET ([C# track](../../../csharp/libraries/polly/overview.en.md)).

## Try it yourself

1. The dependency fails half of the calls, with two retries. What is the success share?
2. In the breaker trace the pause is cut from 10 to 5 units. What changes for the dependency and for users?
3. Why is it dangerous to retry a card payment without an idempotency key?

<details><summary>Answers</summary>

1. 87.5%: failure requires all three attempts to fail, which is `0.5^3 = 12.5%`.
2. Trial calls become more frequent: the dependency gets more calls while it is down, but the breaker closes sooner after recovery.
3. If the answer was lost but the payment went through, a retry charges twice. An idempotency key lets the server recognise the repeat and return the result of the first attempt.

</details>


## Common beginner mistakes

- ❌ A call without a timeout: one day everything hangs.
- ❌ Retries at once and without a limit: a retry storm.
- ❌ Retrying a non-idempotent operation: duplicates.
- ❌ One shared thread pool for all dependencies.
- ❌ A fallback hiding an error where an honest error is needed (payments).
- ❌ The callee's timeout larger than the caller's: the caller gives up earlier while the work goes on in vain.

## Summary

- A timeout is mandatory for every network call.
- Retries cure short failures but multiply load in a long outage: a limit, delay with jitter and a cap are needed.
- A circuit breaker fails fast after a series of failures and tries to recover after a pause.
- A bulkhead isolates the resources of dependencies; a fallback returns a deliberate substitute answer.
- Only idempotent operations may be retried.

**Next:** how to change data in several services consistently when any step can fail — in module 07 · Sagas and consistency; how to see these failures in the system — in module 09 · Observability.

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
