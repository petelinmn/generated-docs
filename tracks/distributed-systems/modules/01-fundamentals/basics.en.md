---
title: "Distributed systems fundamentals: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Distributed systems fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Networks](../../../networks/overview.en.md) (general idea) · **Time:** ~2 h

A program on one machine either works or crashes as a whole. A distributed system — a set of machines talking over a network — behaves differently: some nodes may work and some not, messages are lost, delayed and duplicated, and what happened often **cannot** be determined. The module examines why this is hard.

## What this module is about

A program on one machine either works or crashes as a whole. A distributed system — a set of machines talking over a network — behaves differently: some nodes are alive and some are not, messages are lost, delayed and duplicated, and what actually happened is often impossible to know. The module explains why this is fundamentally hard and introduces three tools: the timeout as the only signal, idempotency as a way to retry requests safely, and availability arithmetic for chains and replicas. The running example is charging money for an online shop order. The prerequisite is a general idea of [networks](../../../networks/overview.en.md): a request and a response travel over an unreliable channel.

By the end of the module the reader can:

- list the outcomes of one request and explain why the client cannot tell them apart;
- explain why retrying a request without idempotency is dangerous;
- compute the availability of a dependency chain and of a set of replicas;
- name the assumption of independent failures and when it breaks.


## Partial failure

On one machine failure is all or nothing. A distributed system can suffer a **partial failure**: one node has crashed, another is slow, the network between a third and a fourth is cut, and the rest works. Worse, failures are **nondeterministic**: the same request sometimes gets through and sometimes does not.

The main difficulty: the client sent a request and got no response. What happened?

1. the request was lost — the work was not done;
2. the server did the work but the response was lost — the work **was done**;
3. the server is still working or stuck — the response will come later;
4. the server crashed.

To the client all four cases look the same: a **timeout**.

```mermaid
flowchart TD
    C[client: withdraw 1] --> A{request arrived?}
    A -->|no, 10%| T1[timeout<br/>not done]
    A -->|yes| W[server withdrew]
    W --> B{response arrived?}
    B -->|no, 10%| T2[timeout<br/>done]
    B -->|yes| OK[ok]
```

If the network loses 10% of messages in each direction, then out of 1000 calls on average:

| Outcome | Calculation | Calls | Withdrawal done | What the client sees |
|---|---|---|---|---|
| request lost | 1000 × 0.1 | 100 | no | timeout |
| response lost | 1000 × 0.9 × 0.1 | 90 | **yes** | timeout |
| all arrived | 1000 × 0.9 × 0.9 | 810 | yes | ok |

Of about 190 timeouts nearly half, 90, are cases where the work was done: the client does not know whether it was.


## A retry is dangerous without idempotency

The simplest solution is to retry until "ok" arrives. But a retry after a lost **response** does the work twice:

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server, balance 1000
    C->>S: withdraw 1
    Note over S: balance 999
    S--xC: response lost
    C->>S: retry: withdraw 1
    Note over S: without a key: balance 998<br/>with a request key: balance 999
    S-->>C: ok
```

For 1000 payments with 10% loss in each direction one attempt succeeds with probability 0.81, so a payment takes 1 / 0.81 attempts on average, and the server receives the request in 0.9 of them:

| Retries | Withdrawals per 1000 payments | Balance from an initial 1000 |
|---|---|---|
| without an identifier | about 1000 × 0.9 / 0.81 ≈ 1111 | about −111 |
| with a request identifier | 1000 | 0 |

Naive retries take too much, and the balance goes negative. If a request has a unique **identifier** and the server remembers the processed ones, a retry is harmless. This property is called **idempotency**: executing again gives the same result as executing once. More in [module 03](../03-communication/basics.en.md).


## Tail latency and request fan-out

A user request often calls dozens of services. If each call is slow with probability 1%, a request with a fan-out of 100 calls is slow most of the time:

```mermaid
flowchart LR
    U[user request] --> S1[call 1]
    U --> S2[call 2]
    U --> SN[... call n]
    S1 & S2 & SN --> R[the response waits for the slowest]
```

| Fan-out | Share of slow user requests: 1 − 0.99ⁿ |
|---|---|
| 1 | 1.0% |
| 10 | 9.6% |
| 100 | 63.4% |

With a fan-out of 1 the share of slow requests is 1%, with 10 about 10%, with 100 it is **63%**. So in distributed systems what matters is not the average but the **tail latency**: rare slow calls dominate when there are many of them.


## Availability: a chain and redundancy

```mermaid
flowchart LR
    subgraph Chain: all are needed
      A[99.9%] --> B[99.9%] --> C[99.9%]
    end
    subgraph Replicas: one is enough
      D[99%]
      E[99%]
      F[99%]
    end
```

| Layout | Calculation | Availability | Downtime per year |
|---|---|---|---|
| three 99.9% services in a chain | 0.999³ | 99.70% | about 1575 min |
| one 99% server | 0.99 | 99% | about 5256 min |
| three independent 99% replicas | 1 − 0.01³ | 99.9999% | about 0.5 min |

Three services in a row at 99.9% give only 99.7%: a chain is **less** reliable than any of its links. Three independent replicas at 99% give 99.9999%: redundancy raises availability. But "independent" is a strong assumption: common causes (one rack, one update, one bug) make failures dependent.


## Key points

- A distributed system is distinguished by partial failures and an unreliable network.
- A timeout does not say whether the work was done; the solution is idempotent requests.
- Tail latency grows with fan-out.
- A chain of dependencies lowers availability, independent replicas raise it.

## An analogy: a letter without a delivery receipt

You sent a registered letter asking to transfer money and got no reply. Three cases are possible: the letter did not arrive, the addressee did what was asked but the reply got lost or they have not yet replied. From outside they are indistinguishable. Sending a second letter "just in case" is dangerous: if the first arrived the money will be transferred twice. The way out is to put a reference number in each letter: the addressee, seeing a repeated number, answers "already done" and does not transfer again.

```mermaid
sequenceDiagram
    participant C as Client
    participant N as Network
    participant S as Server
    C->>N: pay(30, key)
    N--xS: request lost (case 1)
    C->>N: pay(30, key)
    N->>S: delivered
    S-->>N: ok
    N--xC: response lost (case 2)
    Note over C: timeout in both cases
    C->>N: retry pay(30, key)
    N->>S: delivered
    S-->>C: ok (already done, balance unchanged)
```

## A scenario: charging money and three outcomes of a call

The server holds a balance of 100 and accepts withdrawals. If the client passes an idempotency key, the server remembers the result and answers a repeat with the same key with it, withdrawing nothing.

```mermaid
flowchart TD
    R[withdrawal with a key] --> K{key already<br/>in the table?}
    K -->|yes| S[return the stored response]
    K -->|no| P[withdraw, store key and response] --> S
```

What the client sees and what really happened when withdrawing 30:

| Fate of the call | The client sees | Balance on the server |
|---|---|---|
| request lost | timeout | 100 |
| response lost | timeout | 70 |
| all arrived | ok | 70 |

A retry after a timeout in the worst case (work done, response lost):

| Idempotency key | Response to the retry | Balance (should be 70) |
|---|---|---|
| none | ok | 40 |
| `pay-42` | ok | 70 |

Availability for the same shop: a chain of three services at 99.9% gives 99.7003%, three independent replicas at 99% give 99.9999%.


### Walkthrough

- Fate of a call: in two cases the client sees the same thing — a timeout — but the server's state differs: balance 100 (request lost) and 70 (response lost). From its own observation the client cannot know whether the money was taken. This is the main difficulty of distributed systems: a timeout says "I got no response", not "the work was not done".
- Retry: the worst case is work done and response lost. Without a key the money is taken twice: balance 40 instead of 70. With the key `pay-42` the server found the repeated key, returned the earlier result and did not withdraw again: balance 70. An operation is idempotent if repeating it has the same effect as doing it once; for a withdrawal this is ensured by a key the client generates once per logical operation.
- Availability: a chain of three services at 99.9% gives 99.7%: a chain is less available than any link because all are needed (`0.999³`). Three independent replicas at 99% give 99.9999%: all three failing is unlikely (`1 − 0.01³`). But "independent" is a strong assumption: a shared rack, a shared update and a shared bug make failures dependent, and the gain disappears.


## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a retry with an idempotency key | payments, order creation | safe reads: no key is needed |
| a retry without a key | operations idempotent by nature (`PUT` of a value, a read) | charging, sending a letter: a key is needed |
| not retrying, showing an error | the action is not critical, a user will repeat | automatic background processes |
| redundancy (replicas) | high availability is needed | failures are dependent: different zones, versions are needed |
| a single machine | data fits, downtime is acceptable | availability requirements are higher than one machine gives |

Comparison: on one machine a function call either returned a result or threw an exception; on a network there is a third outcome — "unknown". Idempotency is an analogue of the "exactly once" transaction which a network cannot give by itself: it is imitated by a key and a table of already executed requests ([messaging in system design](../../../system-design/modules/08-messaging-and-events/basics.en.md)).

## Try it yourself

1. Repeat the payment with another key (`pay-43`) instead of `pay-42`. What is the balance?
2. Compute the availability of a chain of five services at 99.9%.
3. Compute the availability of three independent replicas at 90%.

<details>
<summary>Answers</summary>

1. 40: for the server it is a new operation and it is executed a second time. The key must stay constant for one logical operation and be generated by the client once before the first attempt.
2. `0.999⁵ ≈ 0.995`, that is 99.5%: each link of the chain takes away a share of availability.
3. `1 − 0.1³ = 0.999`, that is 99.9%: even unreliable replicas together give high availability — on condition that failures are independent.

</details>

## Summary

- A distributed system is distinguished by partial failures and an unreliable network.
- A timeout does not say whether the work was done; a safe retry requires idempotency.
- A chain of dependencies lowers availability, independent replicas raise it.
- Independence of failures is an assumption and not a given.

**Next:** if events on different nodes cannot be ordered by clocks, how to say what happened earlier at all? This is the topic of the module [Time and ordering](../02-time-and-ordering/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Lamport. Distribution (email, 1987)
