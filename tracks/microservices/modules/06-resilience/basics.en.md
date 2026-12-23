---
title: "Resilience: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

Many failures are short: a lost packet, an instance restart. A **retry** is a second attempt of the same call.

```python
import random

def call_with_retries(p_fail, retries, rnd):
    for attempt in range(1 + retries):
        if rnd.random() >= p_fail:
            return True, attempt + 1
    return False, 1 + retries

rnd = random.Random(1)
for retries in (0, 1, 3):
    results = [call_with_retries(0.3, retries, rnd) for _ in range(10_000)]
    ok = sum(r[0] for r in results) / len(results)
    attempts = sum(r[1] for r in results) / len(results)
    print(f"retries={retries}: success {ok:.1%}, attempts per request {attempts:.2f}")

# When the dependency is completely down, retries only multiply the load.
rnd = random.Random(1)
total = sum(call_with_retries(1.0, 3, rnd)[1] for _ in range(1000))
print("dependency down, 1000 requests with 3 retries ->", total, "calls hit the dependency")
```

Output:

```text
retries=0: success 69.8%, attempts per request 1.00
retries=1: success 91.1%, attempts per request 1.30
retries=3: success 99.2%, attempts per request 1.42
dependency down, 1000 requests with 3 retries -> 4000 calls hit the dependency
```

### Walk-through

- With no retries and 30 % failures, 69.8 % of requests succeed. One retry raises success to 91.1 %, three retries to 99.2 %. Theory confirms it: with independent failures the probability of failure falls as `0.3^(retries+1)`.
- The price: the average number of calls grows from 1.00 to 1.42: the load on the dependency grows by only 42 %, because most requests succeed at the first attempt.
- The last line shows the other side. If the dependency is **completely unavailable**, each of the 1000 requests makes four calls, and the failed service receives 4000 calls instead of 1000. The load grows fourfold exactly when the service needs peace. This is a **retry storm**.
- The conclusion: a retry helps with short failures and hurts with long ones. To avoid amplifying a failure, retries are limited by the number of attempts, made with growing delay and complemented by a circuit breaker.

## Exponential backoff and jitter

Retrying at once is pointless: the dependency has not had time to recover. **Exponential backoff** grows the pause before each next attempt: 0.1 s, 0.2 s, 0.4 s and so on up to a limit. But if many clients failed at the same moment, they will retry at the same moments, creating peaks. Randomness, **jitter**, spreads retries over time.

```python
import random

def backoff_delays(attempts, base=0.1, cap=5.0, jitter=True, seed=3):
    rnd = random.Random(seed)
    out = []
    for n in range(attempts):
        ceiling = min(cap, base * 2 ** n)
        out.append(round(rnd.uniform(0, ceiling) if jitter else ceiling, 2))
    return out

print("exponential:        ", backoff_delays(7, jitter=False))
print("with full jitter:   ", backoff_delays(7, jitter=True))

# Why jitter: 1000 clients that failed at the same moment retry at the same moments
def busiest_second(jitter, clients=1000, seed=4):
    rnd = random.Random(seed)
    hits = {}
    for _ in range(clients):
        delay = rnd.uniform(0, 1.0) if jitter else 1.0   # first retry after ~1 s
        hits[int(delay * 10)] = hits.get(int(delay * 10), 0) + 1
    return max(hits.values())
print("peak retries in one 100 ms slot, no jitter:", busiest_second(False))
print("peak retries in one 100 ms slot, jitter:   ", busiest_second(True))
```

Output:

```text
exponential:         [0.1, 0.2, 0.4, 0.8, 1.6, 3.2, 5.0]
with full jitter:    [0.02, 0.11, 0.15, 0.48, 1.0, 0.21, 0.07]
peak retries in one 100 ms slot, no jitter: 1000
peak retries in one 100 ms slot, jitter:    120
```

### Walk-through

- The `exponential` line: pauses double and hit the limit of 5 seconds (the last element).
- The `with full jitter` line: each pause is random from zero to the current ceiling, so different clients wait differently.
- The retry peak: without jitter all 1000 clients arrive in the same 100-millisecond slot (1000); with jitter the busiest slot gets about 120. The load on the recovering dependency is smoothed nearly eight times.

## Circuit breaker: stop hitting the failed one

A **circuit breaker** is a component that after a series of failures stops calling the dependency and returns an error at once. It works like a fuse in an electrical panel. Three states:

```mermaid
stateDiagram-v2
    [*] --> Closed
    Closed --> Open: N failures in a row
    Open --> HalfOpen: the pause passed
    HalfOpen --> Closed: a trial call succeeded
    HalfOpen --> Open: a trial call failed
```

- **closed**: calls go as usual, failures are counted;
- **open**: calls do not go, an immediate "fast fail"; the dependency rests;
- **half-open**: after a pause a trial call is let through: success closes the breaker, failure opens it again.

```python
class CircuitBreaker:
    """closed -> open after N failures; open -> half-open after a pause; half-open -> closed on success."""
    def __init__(self, threshold=3, pause=10):
        self.threshold, self.pause = threshold, pause
        self.state, self.failures, self.opened_at, self.now = "closed", 0, 0, 0

    def call(self, fn):
        if self.state == "open":
            if self.now - self.opened_at < self.pause:
                raise RuntimeError("circuit open: failing fast")
            self.state = "half-open"
        try:
            result = fn()
        except ConnectionError:
            self.failures += 1
            if self.state == "half-open" or self.failures >= self.threshold:
                self.state, self.opened_at = "open", self.now
            raise
        self.failures, self.state = 0, "closed"
        return result

healthy = False
dependency_calls = 0
def dependency():
    global dependency_calls
    dependency_calls += 1
    if not healthy: raise ConnectionError("down")
    return "ok"

cb = CircuitBreaker()
log = []
for t in range(0, 26):
    cb.now = t
    if t == 20: healthy = True
    try:
        cb.call(dependency); outcome = "ok"
    except ConnectionError: outcome = "fail"
    except RuntimeError: outcome = "fast-fail"
    log.append((t, cb.state, outcome))
for t, state, outcome in log:
    if t in (0, 1, 2, 3, 12, 13, 21, 22, 23):
        print(f"t={t:>2} state={state:<9} {outcome}")
print("calls that reached the dependency:", dependency_calls, "of", len(log))
```

Output:

```text
t= 0 state=closed    fail
t= 1 state=closed    fail
t= 2 state=open      fail
t= 3 state=open      fast-fail
t=12 state=open      fail
t=13 state=open      fast-fail
t=21 state=open      fast-fail
t=22 state=closed    ok
t=23 state=closed    ok
calls that reached the dependency: 8 of 26
```

### Walk-through

- At `t=0` and `t=1` the calls fail, the breaker is closed and counts failures. The third failure (`t=2`) opens it.
- At `t=3` the call does not reach the dependency: `fast-fail`. The answer is instant, threads are not busy, the dependency is not loaded.
- At `t=12` the pause has passed: the breaker is half-open and makes a trial call, which fails again (the dependency has not recovered), and the breaker opens again for a new pause.
- The dependency recovered at `t=20`, but until the pause ends calls are still rejected (`t=21`: `fast-fail`).
- At `t=22` the trial call succeeded, the breaker closed, and everything works after that (`ok`).
- The result: only 8 calls of 26 reached the dependency (`calls that reached the dependency`), the rest were rejected instantly.

## Bulkhead

A ship is divided by bulkheads so that a hole floods one compartment, not the whole vessel. A **bulkhead** is resource isolation: each dependency has its own pool of threads or connections. Then a slow service occupies only its own threads.

```python
# Bulkhead: a slow dependency must not use up the threads that fast calls need.
def run(pool_for_slow, total_threads=10, slow_calls=30, fast_calls=30):
    """Each slow call holds a thread for the whole period; fast calls need a free thread."""
    slow_capacity = pool_for_slow if pool_for_slow is not None else total_threads
    slow_running = min(slow_calls, slow_capacity)           # slow calls grab threads first
    free_for_fast = total_threads - slow_running
    return min(fast_calls, free_for_fast), fast_calls

for name, limit in (("shared pool, no bulkhead", None), ("bulkhead: slow gets 4 threads", 4)):
    served, total = run(limit)
    print(f"{name:30}: fast calls served {served}/{total}")
```

Output:

```text
shared pool, no bulkhead      : fast calls served 0/30
bulkhead: slow gets 4 threads : fast calls served 6/30
```

### Walk-through

- A shared pool of 10 threads: 30 calls to the slow dependency grab all 10, and the fast calls get none (`0/30`). The service has effectively fallen, although the fast dependencies are healthy.
- With a bulkhead the slow dependency gets at most 4 threads, the other 6 are available to fast calls (`6/30` served at once, the rest wait their turn, but the system is alive).
- The price is inefficient use: some threads stand idle when one dependency peaks. Pool sizes are chosen by load.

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

1. In the retry model set 50 % failures and 2 retries. What is the success share?
2. In the breaker model set the threshold to 5 instead of 3. How many calls reach the dependency?
3. Why is it dangerous to retry a card payment without an idempotency key?

<details><summary>Answers</summary>

1. About 87.5 %: failure is possible only if all three attempts fail, which is `0.5^3 = 12.5 %`. Running the model gives 87.4 %.
2. Also 8 of 26: threshold 5 opens later (five failures), but the trial call after the pause and the following successful calls even out the total. With a pause of 5 instead of 10 there are 10: we probe more often, with more load on the dependency.
3. If the answer was lost but the payment went through, a retry charges the money twice. An idempotency key lets the server recognize the repeat and return the result of the first attempt.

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
