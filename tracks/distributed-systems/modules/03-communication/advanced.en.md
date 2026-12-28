---
title: "Communication: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Communication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A retry storm

The model: a server handles 100 requests per tick from a FIFO queue; the load is 80 requests per tick plus one burst of 800 requests; 200 ticks in total. A client waits 5 ticks and gives up (and may then retry), but the server **does not know** that the client gave up and keeps spending capacity on stale requests.

```mermaid
flowchart LR
    L[load + burst] --> Q[FIFO queue]
    Q --> S[server, 100 per tick]
    S -->|client still waiting| OK[success]
    S -->|client gave up| W[wasted work]
    L -.->|timeout 5 ticks| R[retry] --> Q
```

| Policy | Succeeded of 16,800 | Attempts sent | Wasted | Left in the queue |
|---|---|---|---|---|
| no retries | 15,600 | 16,800 | 1,200 | 0 |
| immediate retries (up to 5) | 1,400 | 85,400 | 18,400 | 65,600 |
| exponential backoff with jitter (up to 3) | 1,400 | 57,850 | 18,400 | 38,050 |
| backoff and shedding stale requests on the server | 16,800 | 17,140 | 340 (skipped without spending a slot) | 0 |

- **No retries**: the burst cost 1200 failures (requests that waited too long), but the system returned to normal by itself: the queue is empty.
- **Immediate retries**: 85,400 attempts instead of 16,800 and **only 1400** requests succeeded. Retries added load, the queue filled with requests nobody waits for, and the overload became **self-sustaining**: even after the burst ended the server is busy with dead work. Such failures are called **metastable**.
- **Exponential backoff with jitter** reduced the number of attempts (57,850) but did not save the system by itself: the server still spent capacity on stale requests.
- **Backoff and shedding**: the server skips requests the client no longer waits for, without spending a slot on them. The result: **all 16,800 requests are served** (some by a retry) with only 17,140 attempts.

Conclusion: retries are needed, but without limits they kill an overloaded service; three measures help together — bounded retries with backoff and jitter, shedding stale requests on the server and (below) a circuit breaker.


## Exponential backoff with jitter

After the n-th failed retry the client waits a random time from 0 to `min(cap, base · 2ⁿ)` ("full jitter"). With `base` = 100 ms and `cap` = 5000 ms:

| Attempt number n | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| Upper bound of the pause, ms | 100 | 200 | 400 | 800 | 1600 | 3200 | 5000 | 5000 |

```mermaid
flowchart TB
    F["1000 clients failed at once"] --> A["a pause of exactly 100 ms"] --> A1["all come back at one moment:<br/>a new peak"]
    F --> B["a random pause from 0 to 100 ms"] --> B1["retries are spread over<br/>101 possible moments"]
```

The upper bound doubles and hits the ceiling of 5000 ms; randomness separates the clients in time. If 1000 clients failed at once and all sleep exactly 100 ms, they come back **at the same time** (1 distinct moment) and overload the server again; with jitter their retries are spread over 101 distinct moments.


## A circuit breaker

A **circuit breaker** stops calling a service that is evidently not working: after several errors in a row the breaker **opens**, and calls are rejected immediately, neither loading the stuck service nor occupying the client's threads. After a while it lets a **probe** call through (half-open): success closes the circuit, failure opens it again.

```mermaid
stateDiagram-v2
    [*] --> closed
    closed --> open: 3 errors in a row
    open --> half_open: a call after the pause
    half_open --> closed: the probe succeeds
    half_open --> open: the probe fails
```

A trace: the threshold is 3 errors, the fourth call after opening becomes the probe; the service recovers before call 9.

| Calls | What happens | State afterwards |
|---|---|---|
| 0, 1 | error | closed |
| 2 | error, the threshold is reached | open |
| 3–5 | fast rejection without calling the service | open |
| 6 | probe call, error | open |
| 7–9 | fast rejection although the service already works | open |
| 10 | the probe call succeeds | closed |
| 11 | success | closed |

The breaker does not learn about recovery instantly: call 9 is rejected although the service is healthy again. This is the price of not loading a fallen service.


## Deadlines

Instead of a timeout at each link of a chain, a **deadline** is used (the absolute time until which the answer is still needed); it is passed on (in gRPC as part of the call, ⚠️ from documentation), and each next service knows how much is left and does not start work that will not finish in time. This is the same idea as "shedding stale requests" in the model.

## Checklist

- Retry only idempotent operations and bound the number of retries and the total budget (for example ≤ 10% extra load).
- Exponential backoff with jitter, a delay ceiling.
- The server drops requests whose time has expired and bounds the queue.
- A breaker on calls to unstable dependencies.
- Pass the deadline along the call chain.
- Load-test with bursts: check whether the system returns to normal on its own.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Marc Brooker. Timeouts, retries, and backoff with jitter (Amazon Builders' Library)
- Google SRE Book. Addressing Cascading Failures
- Nygard. Release It!, circuit breaker pattern (Pragmatic Bookshelf)
- Birrell, Nelson. Implementing Remote Procedure Calls, ACM TOCS 1984
- Bronson et al. Metastable Failures in Distributed Systems, HotOS 2021
- gRPC documentation: Deadlines
