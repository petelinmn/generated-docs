---
title: "Communication: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Communication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~2 h

Nodes of a distributed system talk with **messages** over a network. The most frequent form is a remote procedure call (**RPC**): a client sends a request and waits for the reply as for an ordinary function call. But unlike a local call, a remote one may **not return**, may **return twice**, or may return with a response to a request that is no longer needed. The module shows how to live with this: timeouts, retries, exponential backoff with jitter, a circuit breaker and load shedding. Output is copied from Python 3.14 simulations.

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

The third row is not delivery magic but a combination of retries and idempotent processing (verified by the simulation in [module 01](../01-fundamentals/basics.en.md): 1000 requests — 1000 withdrawals).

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Marc Brooker. Timeouts, retries, and backoff with jitter (Amazon Builders' Library)
- Google SRE Book. Addressing Cascading Failures
- Nygard. Release It!, circuit breaker pattern (Pragmatic Bookshelf)
- Birrell, Nelson. Implementing Remote Procedure Calls, ACM TOCS 1984
- Bronson et al. Metastable Failures in Distributed Systems, HotOS 2021
- gRPC documentation: Deadlines
- Python: random
