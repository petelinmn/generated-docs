---
title: "Communication: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Communication: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**A metastable failure.** A system has a stable "good" state and a stable "bad" one: a short trigger (a burst) moves it into the bad one, where feedback (retries, queues of stale work) sustains the overload after the trigger is gone. Verified on the model: after a burst of 800 requests immediate retries gave 1400 successes of 16,800 and the queue did not drain. ⚠️ From literature (Bronson et al., 2021).

**A retry budget.** Limit the share of retries to the total number of requests (for example ≤ 10%) with a token bucket: in a mass failure the budget runs out fast and retries stop. Retry at **one** level of the stack, not at each (otherwise exponential: 3 retries at 3 levels — 27 attempts). ⚠️ From literature.

**Load shedding and queues.** A bounded queue with rejection on overflow, a deadline check when a request is dequeued, prioritization. LIFO instead of FIFO under overload serves the freshest requests (the client still waits for them). ⚠️ From literature.

**Hedging.** Send a duplicate request to another replica if no answer arrived by p95; it reduces the tail at the cost of ~5% extra load; applicable only to idempotent calls. ⚠️ From literature.

**An idempotency key.** The client generates a unique key per logical operation (not per attempt); the server stores the result by key for at least as long as the client may retry; a request with the same key and a different body is an error. Verified: deduplication by key gave 1000 withdrawals of 1000 ([module 01](../01-fundamentals/expert.en.md)).

**The breaker.** Parameters: an error threshold, a window, the time to the probe call, the number of probes. States `closed → open → half-open` (verified). A breaker protects both the client (threads) and the service (load); there must be one **per** dependency.

**Backpressure.** A slow consumer tells the producer to slow down (bounded queues, windows) instead of accumulating an unbounded buffer. ⚠️ From literature.

**Transport.** HTTP/gRPC distinguish error codes that are safe to retry (for example "unavailable") from unsafe ones ("already exists"); concrete codes and retry policies depend on the library. ⚠️ From documentation, not run.

> ⚠️ Verify: metastability, retry budgets, LIFO, hedging, backpressure and gRPC retry policies are described from literature and documentation; the queue model (a retry storm and shedding of stale requests), backoff with jitter and the breaker were verified by running.

## Reference

| Policy | Succeeded of 16,800 | Attempts | Conclusion |
|---|---|---|---|
| no retries | 15,600 | 16,800 | recovers but loses requests |
| immediate retries | 1,400 | 85,400 | a metastable failure |
| backoff + jitter | 1,400 | 57,850 | less load but does not save |
| backoff + jitter + shedding stale | 16,800 | 17,140 | what is needed |

| Breaker state | Behavior |
|---|---|
| closed | calls go through; errors are counted |
| open | a fast failure without a call |
| half-open | a probe call decides: closed or open |

| Technique | Purpose |
|---|---|
| timeout | not to hang forever |
| retry + idempotency | survive a short-lived failure |
| backoff + jitter | spread retries |
| retry budget | do not amplify overload |
| shedding stale | do not waste capacity |
| breaker | do not hit a failed service |
| deadline | do not start what will not finish |

## Gotchas

### Gotcha 1. Retries kill an overloaded service

Immediate retries: 1400 successes of 16,800 (verified).

### Gotcha 2. Backoff alone is not enough

With backoff+jitter also 1400: the server spent slots on stale requests (verified).

### Gotcha 3. The server does not know the client gave up

18,400 units of work wasted without shedding (verified).

### Gotcha 4. Without jitter clients synchronize

1 distinct retry time for 1000 clients against 101 with jitter (verified).

### Gotcha 5. Retries at each level multiply

3 retries at 3 levels give 27 attempts. ⚠️ Arithmetic.

### Gotcha 6. A breaker needs a probe call

Probe call 6 failed and returned the open state (verified).

## Code review checklist

- [ ] Every network call has a timeout and a deadline chosen from a measured distribution.
- [ ] Only idempotent operations are retried, there is a retry budget.
- [ ] Exponential backoff and jitter are used.
- [ ] The server drops requests whose time expired and bounds the queue.
- [ ] A breaker sits on each unstable dependency.
- [ ] Retries are done at one level of the stack.

## Interview questions

**1. What outcomes does a remote call have?**

<details><summary>Answer</summary>

A reply, an exception or a timeout with an unknown outcome.

</details>

**2. How to get exactly-once?**

<details><summary>Answer</summary>

At-least-once plus idempotent processing (deduplication by key).

</details>

**3. (Trick) (Trick) Does a retry always raise reliability?**

<details><summary>Answer</summary>

No: under overload retries amplify it; in the model — 1400 successes of 16,800.

</details>

**4. What is a metastable failure?**

<details><summary>Answer</summary>

An overload sustained by feedback (retries, stale work) after the trigger has gone.

</details>

**5. Why jitter?**

<details><summary>Answer</summary>

It spreads clients' retries so they do not return at once (101 distinct moments against 1).

</details>

**6. (Trick) (Trick) Why did backoff without shedding not help?**

<details><summary>Answer</summary>

The server kept spending slots on requests nobody waits for (18,400 wasted).

</details>

**7. How does a circuit breaker work?**

<details><summary>Answer</summary>

After a series of errors it opens and rejects calls fast; then tries one call (half-open).

</details>

**8. What is a deadline and how is it better than a timeout at each link?**

<details><summary>Answer</summary>

The absolute time until which the answer is needed; passed along the chain so as not to start what will not finish.

</details>

**9. (Trick) (Trick) How many attempts with 3 retries at each of 3 levels?**

<details><summary>Answer</summary>

Up to 27 (3×3×3): retries at different levels multiply.

</details>

**10. What is a retry budget?**

<details><summary>Answer</summary>

A limit on the share of retries (a token bucket) so a mass failure does not double the load. ⚠️ From literature.

</details>

**11. What is request hedging?**

<details><summary>Answer</summary>

Sending a duplicate to another replica if the answer is late; for idempotent calls. ⚠️ From literature.

</details>

**12. Why an idempotency key per logical operation and not per attempt?**

<details><summary>Answer</summary>

So that retries of one operation are recognized as one; a per-attempt key does not protect against duplicates.

</details>

## Cheat sheet

```text
call outcome: a reply / an exception / a timeout (unknown)
retry: idempotency + backoff with jitter + a budget; server: shed stale, a bounded queue
without shedding retries → a metastable failure; breaker: closed → open → half-open; a deadline along the chain
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Marc Brooker. Timeouts, retries, and backoff with jitter (Amazon Builders' Library)
- Google SRE Book. Addressing Cascading Failures
- Nygard. Release It!, circuit breaker pattern (Pragmatic Bookshelf)
- Birrell, Nelson. Implementing Remote Procedure Calls, ACM TOCS 1984
- Bronson et al. Metastable Failures in Distributed Systems, HotOS 2021
- gRPC documentation: Deadlines
- Python: random
