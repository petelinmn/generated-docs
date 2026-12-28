---
title: "Communication: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Communication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~2 h

Nodes of a distributed system talk with **messages** over a network. The most frequent form is a remote procedure call (**RPC**): a client sends a request and waits for the reply as for an ordinary function call. But unlike a local call, a remote one may **not return**, may **return twice**, or may return with a response to a request that is no longer needed. The module shows how to live with this: timeouts, retries, exponential backoff with jitter, a circuit breaker and load shedding.

## What this module is about

Services communicate by messages, most often by a remote procedure call: a client sends a request and waits for the answer as for an ordinary function. But a remote call may not return, may return twice or may end with a timeout with an unknown result. The module explains three delivery guarantees (at most once, at least once, "exactly once"), shows where the last one comes from and demonstrates the main danger of retries: an avalanche of requests that finishes off an already overloaded server. The running example is an order counter and a pack of clients repeating requests. It builds on [module 01](../01-fundamentals/basics.en.md): the ambiguity of a timeout and idempotency.

By the end of the module the reader can:

- distinguish delivery guarantees and explain what "exactly once" is achieved by;
- choose a timeout by the latency distribution and not by eye;
- explain why immediate retries aggravate overload;
- apply an exponential pause with jitter (backoff with jitter).

## How a remote call differs from a local one

| | Local | Remote |
|---|---|---|
| Outcome | returned or an exception | returned, an exception, **a timeout (unknown)** |
| Latency | nanoseconds, stable | milliseconds, with a tail |
| Retry | usually safe | may execute twice |
| Failure | the whole program | part of the system |

The main consequence is the [ambiguity of a timeout](../01-fundamentals/basics.en.md): the client does not know whether the action was done.

## Delivery semantics

| Semantics | What the client does | What is possible |
|---|---|---|
| at-most-once | sends once, does not retry | loss |
| at-least-once | retries until acknowledged | duplicates |
| exactly-once | retries, and the server **deduplicates** by a key | no loss and no duplicates (in effect) |

The third row is not delivery magic but a combination of retries and idempotent processing (calculated in [module 01](../01-fundamentals/basics.en.md): 1000 requests — 1000 withdrawals).

## A timeout

Every network call must have a **timeout**: without it a hung server hangs the client (and its threads, connections) forever. The value is chosen from the latency distribution: slightly above the usual tail (for example p99.9), not "by eye". Too short a timeout causes false triggers and extra retries; too long holds resources.

## Retries

A retry helps with short-lived failures (a lost packet, a restart). But it:

1. is safe only for **idempotent** operations (or with an idempotency key);
2. **increases load** on an already struggling server.

The second point is the basis of the next section.

## Key points

- A remote call may end with an unknown outcome (a timeout).
- Exactly once = at least once + idempotency.
- Every call has a timeout chosen from measurements.
- A retry is needed but can worsen overload.

## An analogy: a queue at an enquiry desk

An enquiry window serves ten people a minute. If people who did not get an answer immediately join the queue again the queue grows faster than it is served and the window chokes: nobody gets an answer any more although the staff are working. If everyone waits longer each time and with their own random pause the flow stretches and the window manages to serve everyone. A pause with jitter is not politeness but a way not to synchronize the crowd.

```mermaid
flowchart LR
    C[client] -->|request| N{network}
    N -->|lost| T[timeout]
    N --> S[server executes]
    S -->|response lost| T
    S --> A[ack]
    T -->|retry after a pause| C
```

## A scenario: delivery and a retry avalanche

**Part 1: delivery guarantees.** 1000 "increment the counter" operations over a network losing 30% of messages in each direction.

```mermaid
flowchart TD
    Q[operation] --> M{mode}
    M -->|at-most-once| A[one send, no retries]
    M -->|at-least-once| B[retry until acknowledged]
    M -->|exactly-once| C[retry with a key,<br/>the server drops repeats]
```

| Mode | Calculation | Counter on average (should be 1000) |
|---|---|---|
| at-most-once | 1000 × 0.7 requests arrived | about 700 |
| at-least-once | 1 / 0.49 attempts per operation, 0.7 of them executed | about 1430 |
| exactly-once | every operation is executed once | 1000 |

**Part 2: a retry avalanche.** 40 clients call a server that handles 10 requests per tick and collapses (answers nobody) if more than 20 arrive at once — a simplifying assumption to demonstrate overload. Two retry policies are compared:

| Policy | When the client retries | Succeeded of 40 | Requests sent | Last success |
|---|---|---|---|---|
| immediate retry | on the next tick | 0 | 1600 in 40 ticks | none |
| backoff with jitter | after 1 tick plus a random 0…min(16, 2ⁿ) | 40 | 90 | tick 8 |

The numbers in the second row come from one run of the model: with different random jitter they will differ.

```mermaid
flowchart LR
    T0["tick 0: 40 arrived,<br/>more than 20"] --> F[nobody got an answer]
    F -->|immediate retry| T0
    F -->|random pauses| S[later ticks get<br/>fewer than 20] --> OK[the server keeps up]
```


### Walkthrough

- Without retries (at-most-once) the counter shows about 700 instead of 1000: every request that did not reach the server is lost. With retries until acknowledged (at-least-once) it is about 1430: lost responses make the client repeat operations already done, so there are more executions than operations. Only retries together with a key (exactly-once) give exactly 1000: the server recognises a repeat by the key and does not execute it again.
- "Exactly once" is not a property of the network but the sum of two techniques: retries on the client and deduplication on the server. So in a system description "exactly-once" should be read as "at-least-once plus idempotent processing", and one should check where the key table is kept and for how long.
- Part 2: clients that retry on the next tick create a simultaneous load of 40 > 20, the server collapses, and all 40 clients get no answer after sending 1600 requests. The server is healthy, but the retries sustain the overload by themselves: this is how metastable failures arise. With a pause that grows in powers of two and has random jitter, requests spread out in time: 40 of 40 succeed within a few ticks.
- Jitter matters as much as the growth of the pause: without it all clients that started together retry together and form a peak again. In addition the number of retries is limited (a retry budget), and the whole operation gets a common deadline, so that nested calls do not repeat each other along the chain.


## When to use what

| Guarantee | What the client does | When it suits |
|---|---|---|
| at most once | does not retry | loss is acceptable: metrics, logs, hints |
| at least once | retries until acknowledged | the operation is idempotent by nature |
| "exactly once" | retries, the server deduplicates by a key | payments, orders |
| a retry at once | the same, instantly | never under load |
| a pause with jitter and a budget | a growing random pause, a retry limit | almost always |

Comparison: retries with a pause are the same technique as in network protocols: Ethernet and Wi-Fi wait a random time after a collision and TCP lowers the rate on losses. A limiter on the server side (rate limiting) and a circuit breaker on the client side ([reliability in system design](../../../system-design/modules/09-reliability-patterns/basics.en.md)) complement retries and do not replace them.

## Try it yourself

The model from part 2.

1. The server's capacity is raised to 20 requests per tick, retries are immediate. What changes?
2. There are 15 clients instead of 40, retries are immediate. Is a pause needed here?
3. The policy with a pause and jitter is run with different random numbers. Will the result be the same?

<details>
<summary>Answers</summary>

1. The overload threshold (twice the capacity) becomes 40 and the peak does not exceed it: 20 clients are served on tick 0 and the other 20 on tick 1, 60 requests in total. Overload depends on spare capacity.
2. No: a load of 15 is below the threshold of 20, there is no avalanche, 10 are served on tick 0 and 5 on tick 1, 20 requests in total. A pause is needed where the load can exceed the threshold.
3. No: all clients will most likely succeed, but the number of requests and the time depend on the jitter, so a policy is judged over many runs and by the tail (p99).

</details>


## Summary

- A remote call may end with an unknown outcome; each call has a timeout based on measurements.
- "Exactly once" = at least once + idempotent processing.
- Immediate retries sustain overload.
- An exponential pause with jitter, a retry budget and an overall deadline are the minimum for safe retries.

**Next:** retries are possible only when it is known that the server is unavailable. How a node decides at all that another has failed and whether such a conclusion can be trusted is in the module [Failure detection](../04-failure-detection/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Marc Brooker. Timeouts, retries, and backoff with jitter (Amazon Builders' Library)
- Google SRE Book. Addressing Cascading Failures
- Nygard. Release It!, circuit breaker pattern (Pragmatic Bookshelf)
- Birrell, Nelson. Implementing Remote Procedure Calls, ACM TOCS 1984
- Bronson et al. Metastable Failures in Distributed Systems, HotOS 2021
- gRPC documentation: Deadlines
