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
updated: 2026-12-24
---

# Communication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~2 h

Nodes of a distributed system talk with **messages** over a network. The most frequent form is a remote procedure call (**RPC**): a client sends a request and waits for the reply as for an ordinary function call. But unlike a local call, a remote one may **not return**, may **return twice**, or may return with a response to a request that is no longer needed. The module shows how to live with this: timeouts, retries, exponential backoff with jitter, a circuit breaker and load shedding. Output is copied from Python 3.14 simulations.

## What this module is about

Services communicate by messages, most often by a remote procedure call: a client sends a request and waits for the answer as for an ordinary function. But a remote call may not return, may return twice or may end with a timeout with an unknown result. The module explains three delivery guarantees (at most once, at least once, "exactly once"), shows where the last one comes from and demonstrates the main danger of retries: an avalanche of requests that finishes off an already overloaded server. The running example is an order counter and a pack of clients repeating requests. It builds on [module 01](../01-fundamentals/basics.en.md): the ambiguity of a timeout and idempotency; randomness and dictionaries are from the [Python track](../../../python/modules/03-control-flow-and-functions/basics.en.md).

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

Part 1: 1000 operations "increment a counter" over a network that loses 30% of messages in each direction; three modes: without retries, with retries until acknowledged, with retries and a key. Part 2: 40 clients call a server that handles 10 requests per tick and "chokes" (answers nobody) if more than 20 arrive at once — a simplified assumption to demonstrate overload. Immediate retries are compared with exponential pause with jitter (the `seed` is set so the result is reproducible). The script `comm.py` uses only the standard library (Python 3.13):

```python
import random

# Part 1: delivery semantics over a lossy network
class Counter:
    def __init__(self):
        self.value, self.seen = 0, set()
    def inc(self, key=None):
        if key is not None and key in self.seen:
            return
        self.value += 1
        if key is not None:
            self.seen.add(key)

def send(counter, rng, key=None, loss=0.3):
    """Returns True if the client got an acknowledgement. Request or response may be lost."""
    if rng.random() < loss:
        return False
    counter.inc(key)
    return rng.random() >= loss

def deliver(mode, n=1000, seed=7):
    rng, c = random.Random(seed), Counter()
    for i in range(n):
        if mode == "at-most-once":
            send(c, rng)
        else:
            key = f"op-{i}" if mode == "exactly-once" else None
            while not send(c, rng, key):
                pass
    return c.value

print("1. delivery semantics, 1000 increments, 30% loss in each direction")
for mode in ("at-most-once", "at-least-once", "exactly-once"):
    print(f"  {mode:14} counter = {deliver(mode)}")

# Part 2: a retry storm against a server with limited capacity
def storm(policy, clients=40, capacity=10, ticks=40, seed=3):
    rng = random.Random(seed)
    next_try = {c: 0 for c in range(clients)}
    attempts = {c: 0 for c in range(clients)}
    done, sent = {}, 0
    for t in range(ticks):
        due = [c for c in next_try if c not in done and next_try[c] <= t]
        sent += len(due)
        ok = set(due[:capacity]) if len(due) <= capacity * 2 else set()     # overload: nothing succeeds
        for c in due:
            attempts[c] += 1
            if c in ok:
                done[c] = t
            elif policy == "immediate":
                next_try[c] = t + 1
            else:                                             # exponential backoff with full jitter
                next_try[c] = t + 1 + rng.randint(0, min(16, 2 ** attempts[c]))
    return len(done), sent, max(done.values()) if done else None

print("2. 40 clients, a server that handles 10 requests per tick and collapses above 20")
for policy in ("immediate", "backoff+jitter"):
    ok, sent, last = storm(policy)
    print(f"  {policy:15} succeeded {ok}/40, requests sent {sent}, last success at tick {last}")
```

```text
1. delivery semantics, 1000 increments, 30% loss in each direction
  at-most-once   counter = 673
  at-least-once  counter = 1445
  exactly-once   counter = 1000
2. 40 clients, a server that handles 10 requests per tick and collapses above 20
  immediate       succeeded 0/40, requests sent 1600, last success at tick None
  backoff+jitter  succeeded 40/40, requests sent 90, last success at tick 8
```

### Walkthrough

- Without retries (`at-most-once`) the counter shows 673 instead of 1000: about a third of operations are lost. With retries until acknowledged (`at-least-once`) — 1445: lost responses make the client repeat already executed operations so there are more executions than operations. Only retries together with a key (`exactly-once`) give exactly 1000: the server recognizes a repeat by the key and does not execute it again.
- "Exactly once" is not a property of the network but the sum of two techniques: retries on the client and deduplication on the server. So in a system description "exactly-once" must be read as "at-least-once plus idempotent processing" and one must check where the table of keys is stored and for how long.
- Part 2: clients repeating a request in the next tick create a simultaneous load of 40 > 20, the server "chokes" and all 40 clients remain without an answer for 40 ticks (`succeeded 0/40`) having sent 1600 requests. The server is healthy but the retries themselves sustain the overload: this is how metastable failures arise. With a pause growing by powers of two and with random jitter the requests spread over time: success 40/40 in 8 ticks with 90 requests.
- Jitter matters as much as the growth of the pause: without it all clients that started at once will repeat at once and form a peak again. The number of retries is additionally limited (a retry budget) and the whole operation gets an overall deadline so that nested calls do not repeat each other in a chain.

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

1. Call `storm("immediate", capacity=20)`. What changes?
2. Call `storm("immediate", clients=15)`. Is a pause needed here?
3. Call `storm("backoff+jitter", seed=4)`. Does the result always match `seed=3`?

<details>
<summary>Answers</summary>

1. `(40, 60, 1)`: the peak of 40 does not exceed the threshold of 40 (the doubled capacity) and all manage in two ticks with 60 requests. Overload depends on spare capacity.
2. `(15, 20, 1)`: the load of 15 is below the threshold, there is no avalanche and an immediate retry is harmless. A pause is needed where the load can exceed the threshold.
3. No: `(40, 95, 12)`. All clients succeed but the number of requests and the time depend on random jitter so the quality of a policy is evaluated over many runs and by the tail (p99).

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
- Python: random
