---
title: "Resilience: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Resilience: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: metastable failures

A system can enter a state in which a failure sustains itself after its cause is gone. An example: a short load peak causes timeouts, clients retry, retries create even more load, and the service stays overloaded long after the original peak has passed. Such "metastable" failures are cured not by restoring the dependency but by removing load: limiting retries, shedding requests, switching off optional functions. So the client side needs a retry budget and a breaker, and the server side needs load shedding.

## Reference

| Parameter | What it defines | Typical choice |
|---|---|---|
| call timeout | the wait limit | above normal p99, below the request budget |
| number of retries | attempts after the first | 1–3 |
| base delay and cap | the exponential pause | tens–hundreds of ms, a cap of seconds |
| jitter | pause spread | "full": random from 0 to the current ceiling |
| breaker threshold | failures before opening | depends on traffic; by share, not count, at high traffic |
| breaker pause | time before a trial call | seconds–tens of seconds |
| bulkhead pool size | simultaneous calls | by Little's law with a margin |
| retry budget | share of retries in the flow | around 10 % |

## Gotchas

### The callee's timeout above the caller's

The caller gives up after a second while the callee keeps working for three: the work is wasted, and the caller's retries pile onto already busy resources. Timeouts are aligned along the chain: each next one is smaller than the previous.

### A retry after a timeout: the outcome is unknown

A timeout does not mean the operation was not executed: it may have completed and the answer got lost. Retrying is acceptable only with idempotency (see [03 · Service communication](../03-communication/overview.en.md)).

### A breaker on low traffic

If calls are few, three failures in a row may be a coincidence, and a pause of a few seconds will switch the function off for long. The threshold is set by the failure share in a window and a minimum number of calls.

### One breaker for all instances and methods

If one method or one instance of a dependency fails, a shared breaker will also cut off the healthy parts. Breakers are made at the "dependency plus operation" or instance level.

### A fallback that also fails

A fallback path (for example a second service) may depend on the same infrastructure and fail at the same time. A fallback is tested separately and not made more complex than the main path.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| client libraries (Polly, Resilience4j) | flexibility, clear responsibility | code in every service |
| a service mesh | a uniform policy without code | platform complexity, coarse configuration |
| an asynchronous queue instead of a call | a dependency failure is invisible to the user | delay, eventual consistency |
| avoiding the call (a copy of the data) | no dependency on read | data staleness |

The trade-off: **aggressive protection versus false failures**. A too sensitive breaker and a short timeout switch off what is healthy, too soft ones do not protect.

## Resilience review checklist

1. Every network call has a timeout, and it is smaller than the caller's timeout.
2. Retries are limited by count and budget, with exponential delay and jitter.
3. Only idempotent operations or operations with an idempotency key are retried.
4. Dependencies that can fail for long have a circuit breaker.
5. Critical dependencies are isolated by pools (bulkhead).
6. A fallback or a deliberate user-facing error is defined for a failure.
7. Behavior is verified by failure tests: the dependency is unavailable, slow, returns errors.

## Interview questions

<details><summary>1. Why is a timeout needed and how is it chosen?</summary>

It keeps a hung dependency from holding the caller's threads and connections and prevents a cascade. It is chosen above the normal p99 and below the overall request budget, on every network call.

</details>

<details><summary>2. When are retries harmful?</summary>

In a long unavailability of the dependency: retries multiply load (1,000 requests with three retries give 4,000 calls). They are also harmful for non-idempotent operations without a key.

</details>

<details><summary>3. Why is jitter needed?</summary>

Without it clients that failed at once retry at once and create peaks. Randomness spreads the retries (of 1,000 simultaneous retries about a hundred fall into one slot).

</details>

<details><summary>4. How does a circuit breaker work?</summary>

Three states: closed (calls go, failures are counted), open (fast fail), half-open (a trial call after a pause). It protects the dependency and the caller from pointless waiting.

</details>

<details><summary>5. What is a bulkhead?</summary>

Resource isolation: each dependency has its own pool of threads or connections, so a slow dependency does not take everything.

</details>

<details><summary>6. In what order are the patterns applied around a call?</summary>

From outside in: fallback, circuit breaker, retry, timeout; a bulkhead limits concurrency. A timeout on each attempt, retries inside the breaker.

</details>

<details><summary>7. What is a retry storm and a metastable failure?</summary>

Client retries create load that sustains overload even after its cause is gone. Cured by a retry budget, a breaker and load shedding.

</details>

<details><summary>8. Trick: a call timed out. Was the operation executed?</summary>

Unknown: it may have executed and the answer got lost. So a retry is safe only for idempotent operations.

</details>

<details><summary>9. Trick: the caller has a 1 s timeout, the callee 3 s. What is wrong?</summary>

The callee keeps working in vain, and the caller's retries pile onto busy resources. Timeouts decrease along the chain.

</details>

<details><summary>10. How is load shedding better than processing everything slowly?</summary>

A fast refusal of part of the requests frees resources for the rest; slow processing of everything makes all of them exceed the timeout.

</details>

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
