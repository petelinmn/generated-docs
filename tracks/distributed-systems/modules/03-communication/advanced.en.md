---
title: "Communication: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Communication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A retry storm

Let us model a server that handles 100 requests per tick; the load is 80 requests per tick plus a brief burst of 800 requests. A client waits 5 ticks and gives up (after which it may retry), but the server **does not know** the client gave up and keeps spending capacity on stale requests.

```python
import random
from collections import deque, defaultdict

def simulate(policy, ticks=200, rate=80, capacity=100, burst_at=10, burst=800, timeout=5, seed=1):
    """A server handles `capacity` requests per tick from a FIFO queue. A client waits `timeout` ticks, then gives up
    (and maybe retries). The server cannot know the client gave up, so it still spends capacity on stale requests."""
    rng = random.Random(seed)
    shed = policy.endswith("+shed")                                 # the server skips requests that are already stale
    policy = policy.removesuffix("+shed")
    queue, retries, expiry, done = deque(), defaultdict(list), defaultdict(list), set()
    next_id = wasted = total_attempts = 0
    for t in range(ticks):
        n_new = rate + (burst if t == burst_at else 0)
        arrivals = [(next_id + i, 0) for i in range(n_new)] + retries.pop(t, [])
        next_id += n_new
        for rid, attempt in arrivals:
            queue.append((rid, t, attempt)); total_attempts += 1
            expiry[t + timeout + 1].append((rid, attempt))             # the client's own timer
        budget = capacity
        while budget and queue:                                     # the server works
            rid, enq, attempt = queue.popleft()
            if t - enq <= timeout and rid not in done:
                done.add(rid); budget -= 1
            else:
                wasted += 1                                         # nobody is waiting for this answer any more
                if not shed: budget -= 1                            # ...but without shedding it still costs a full slot
        for rid, attempt in expiry.pop(t, []):                      # clients whose patience just ran out
            if rid not in done:
                if policy == "immediate" and attempt < 5:
                    retries[t + 1].append((rid, attempt + 1))
                elif policy == "backoff" and attempt < 3:
                    retries[t + 1 + rng.randint(0, 2 ** (attempt + 2))].append((rid, attempt + 1))   # exponential backoff with full jitter
    return {"requests": next_id, "succeeded": len(done), "attempts": total_attempts, "wasted": wasted, "queue_left": len(queue)}
```

```python
# (simulate from above)
for policy in ("none", "immediate", "backoff", "backoff+shed"):
    r = simulate(policy)
    print(f"{policy:>9}: succeeded {r['succeeded']:>5} of {r['requests']}   attempts sent {r['attempts']:>6}   wasted server work {r['wasted']:>6}   queue left {r['queue_left']:>6}")
```

```text
     none: succeeded 15600 of 16800   attempts sent  16800   wasted server work   1200   queue left      0
immediate: succeeded  1400 of 16800   attempts sent  85400   wasted server work  18400   queue left  65600
  backoff: succeeded  1400 of 16800   attempts sent  57850   wasted server work  18400   queue left  38050
backoff+shed: succeeded 16800 of 16800   attempts sent  17140   wasted server work    340   queue left      0
```

- **No retries**: the burst cost 1200 failures (requests that waited too long), but the system returned to normal on its own: the queue is empty.
- **Immediate retries** (up to 5): 85,400 attempts instead of 16,800, and **only 1400 requests succeeded**. Retries added load, the queue filled with requests nobody waits for any more, and the overload became **self-sustaining**: even after the burst ended the server is busy with "dead" work. Such failures are called **metastable**.
- **Exponential backoff with jitter** reduced the number of attempts (57,850), but did not save the system by itself: the server still spent capacity on stale requests (18,400 wasted).
- **Backoff + shedding stale requests** (`backoff+shed`): the server skips requests nobody waits for any more, without spending a slot on them. The result — **all 16,800 requests completed** (some by retry), with only 17,140 attempts.

The conclusion: retries are needed, but unbounded they kill an overloaded service; three measures together help — bounded retries with backoff and jitter, shedding stale requests on the server, and (below) a circuit breaker.

## Exponential backoff with jitter

After the n-th failed attempt the client waits a random time from 0 to `min(cap, base · 2ⁿ)` ("full jitter"):

```python
import random

def backoff_delays(attempts, base=100, cap=5000, rng=None):
    """Exponential backoff with full jitter: sleep a random time in [0, min(cap, base * 2**n)] (milliseconds)."""
    rng = rng or random.Random(0)
    return [rng.randint(0, min(cap, base * 2 ** n)) for n in range(attempts)]
```

```python
# (backoff_delays from above)
print("ceiling per attempt:", [min(5000, 100 * 2 ** n) for n in range(8)])
print("one client's delays:", backoff_delays(8))
# many clients failing at the same moment: how spread out is their next attempt?
same = [100] * 1000                                          # no jitter: everyone sleeps exactly 100 ms
spread = [random.Random(i).randint(0, 100) for i in range(1000)]
print("no jitter : distinct retry times among 1000 clients =", len(set(same)))
print("full jitter: distinct retry times among 1000 clients =", len(set(spread)))
```

```text
ceiling per attempt: [100, 200, 400, 800, 1600, 3200, 5000, 5000]
one client's delays: [49, 194, 215, 41, 530, 2094, 3980, 3317]
no jitter : distinct retry times among 1000 clients = 1
full jitter: distinct retry times among 1000 clients = 101
```

The upper bound doubles and hits the 5000 ms ceiling; the randomness spreads clients over time. If 1000 clients failed at once and all sleep exactly 100 ms, they return **at once** (1 distinct time) and overload the server again; with jitter their retries are spread over 101 distinct moments.

## A circuit breaker

A **circuit breaker** stops calling a clearly broken service: after several consecutive errors the breaker **opens** and calls are rejected immediately, without loading the hung service and without tying up the client's threads. After a while it lets a **probe** call through (half-open): success closes the circuit, an error opens it again.

```python
class CircuitBreaker:
    """closed -> (too many failures) -> open -> (after `reset_after` calls rejected) -> half-open -> (probe ok) -> closed."""
    def __init__(self, threshold=3, reset_after=4):
        self.state, self.failures, self.rejected = "closed", 0, 0
        self.threshold, self.reset_after = threshold, reset_after

    def call(self, fn):
        if self.state == "open":
            self.rejected += 1
            if self.rejected < self.reset_after:
                return "rejected (fast fail)"
            self.state = "half-open"                               # let one probe through
        try:
            result = fn()
        except Exception:
            self.failures += 1
            if self.state == "half-open" or self.failures >= self.threshold:
                self.state, self.rejected = "open", 0
            return "failed"
        self.state, self.failures = "closed", 0
        return result
```

```python
# (CircuitBreaker from above)
healthy = {"up": False}
def backend():
    if not healthy["up"]:
        raise RuntimeError("down")
    return "ok"

cb, log = CircuitBreaker(), []
for i in range(12):
    if i == 9:
        healthy["up"] = True                                        # the backend recovers
    log.append((i, cb.call(backend), cb.state))
for row in log:
    print(row)
```

```text
(0, 'failed', 'closed')
(1, 'failed', 'closed')
(2, 'failed', 'open')
(3, 'rejected (fast fail)', 'open')
(4, 'rejected (fast fail)', 'open')
(5, 'rejected (fast fail)', 'open')
(6, 'failed', 'open')
(7, 'rejected (fast fail)', 'open')
(8, 'rejected (fast fail)', 'open')
(9, 'rejected (fast fail)', 'open')
(10, 'ok', 'closed')
(11, 'ok', 'closed')
```

The first three calls are `failed` (the closed state), at the third the breaker opens; calls 3–5 are a fast failure without touching the service; the 6th is a probe, it fails and the breaker is open again. After the service recovered (call 9), the probe call 10 succeeded and the circuit is closed.

## Deadlines

Instead of a timeout at each link of a chain, a **deadline** is used (the absolute time until which the answer is still needed); it is passed on (in gRPC as part of the call, ⚠️ from documentation), and each next service knows how much is left and does not start work that will not finish in time. This is the same idea as "shedding stale requests" in the simulation.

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
- Python: random
