---
title: "Failure detection: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Failure detection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md), [Communication](../03-communication/basics.en.md) · **Time:** ~2 h

To replace a crashed node, re-elect a leader or redistribute data, a system must **notice** a failure. But [in a network without guarantees](../01-fundamentals/basics.en.md) a crashed node is indistinguishable from a slow one. A **failure detector** is a component that produces **suspicions**: "node N may be unreachable". The module shows how they work and err, with Python 3.14 simulations (a random generator with a fixed seed, so the numbers are reproducible). Output is copied from runs.

## What this module is about

To replace a crashed node, choose a new leader or redistribute data a system must notice a failure. But in a network without guarantees a crashed node is indistinguishable from a slow one. A failure detector is a component that voices a suspicion and not knowledge. The module shows detector properties (completeness and accuracy), the trade-off between speed and false alarms and the most dangerous scenario of a mistake: a "suspected" leader turned out to be merely slow and now there are two leaders. The running example is the leading write node of an order store and its replacement. It builds on [module 01](../01-fundamentals/basics.en.md) (a timeout is ambiguous) and [module 03](../03-communication/basics.en.md) (a retry and a pause); the formulas of the φ detector are in the existing section below.

By the end of the module the reader can:

- formulate completeness and accuracy of a detector and explain why both cannot be fully had;
- choose a timeout as a compromise between speed and false alarms;
- show how a false suspicion leads to two leaders;
- explain how a fencing token protects a store.

## Detector properties

A detector is characterized by two properties:

- **Completeness**: a real failure will **eventually** be noticed.
- **Accuracy**: a live node is not wrongly suspected.

A perfect detector is impossible in an asynchronous network: the faster and more sensitive the detector, the more often **false positives**; the more careful, the **later** it notices a real failure. This is the same timeout trade-off as in [module 01](../01-fundamentals/advanced.en.md).

## A heartbeat and a timeout

The simplest detector: a node sends a **heartbeat** once per period, a monitor suspects the node if there is no news for longer than a timeout. A fixed timeout has two drawbacks: it must be tuned to the network and it does not adapt when delays change.

## An adaptive detector: φ accrual

An **accrual detector** (φ accrual) does not output "alive/dead" but computes a number φ — how **unlikely** it is that the silence is still normal, judging by the history of intervals between heartbeats: `φ = −log₁₀ P(the interval is still normal)`. The application chooses the threshold itself (φ = 8 means an error probability of 10⁻⁸ in the model). In a normal-distribution model the φ threshold is an adaptive timeout `μ + σ·z`: it grows in a noisy network and shrinks in a calm one.

```python
import random
from statistics import NormalDist, mean, stdev

def heartbeat_gaps(n, jitter_ms, seed):
    """Intervals between heartbeat arrivals: 100 ms period, normal jitter, 1% of beats delayed by an extra 150 ms."""
    rng = random.Random(seed)
    return [max(1.0, 100 + rng.gauss(0, jitter_ms) + (150 if rng.random() < 0.01 else 0)) for _ in range(n)]

def fixed_threshold(_history, timeout_ms):
    return timeout_ms

def phi_threshold(history, phi):
    """Phi accrual: suspect when P(a gap this long is still normal) < 10**-phi. For a normal model that is a quantile."""
    mu, sigma = mean(history), max(stdev(history), 1.0)
    return NormalDist(mu, sigma).inv_cdf(1 - 10 ** -phi)

def evaluate(gaps, threshold_fn, param, window=100):
    """False alarms while the node is alive; and how long after the last heartbeat a real crash would be noticed."""
    false_alarms, history = 0, list(gaps[:window])
    for gap in gaps[window:]:
        if gap > threshold_fn(history, param):
            false_alarms += 1                                          # the node was alive, the detector gave up on it
        history = (history + [gap])[-window:]
    return false_alarms, threshold_fn(history, param)                  # the second number: time to detect a crash now
```

```python
# (heartbeat_gaps, fixed_threshold, phi_threshold, evaluate from above)
for name, jitter in (("calm network   (jitter 5 ms) ", 5), ("noisy network  (jitter 40 ms)", 40)):
    gaps = heartbeat_gaps(20_000, jitter, seed=11)
    print(name)
    for label, fn, param in (("fixed 250 ms ", fixed_threshold, 250), ("fixed 500 ms ", fixed_threshold, 500),
                             ("phi = 4      ", phi_threshold, 4), ("phi = 8      ", phi_threshold, 8)):
        fa, detect = evaluate(gaps, fn, param)
        print(f"   {label}: false alarms {fa:>4} of {len(gaps)}   crash noticed after about {detect:6.0f} ms")
```

```text
calm network   (jitter 5 ms)
   fixed 250 ms : false alarms  102 of 20000   crash noticed after about    250 ms
   fixed 500 ms : false alarms    0 of 20000   crash noticed after about    500 ms
   phi = 4      : false alarms  211 of 20000   crash noticed after about    160 ms
   phi = 8      : false alarms  193 of 20000   crash noticed after about    190 ms
noisy network  (jitter 40 ms)
   fixed 250 ms : false alarms  103 of 20000   crash noticed after about    250 ms
   fixed 500 ms : false alarms    0 of 20000   crash noticed after about    500 ms
   phi = 4      : false alarms   91 of 20000   crash noticed after about    272 ms
   phi = 8      : false alarms    5 of 20000   crash noticed after about    357 ms
```

The model: a heartbeat every 100 ms, normal jitter, and 1% of heartbeats delayed by another 150 ms.

- **A noisy network** (jitter 40 ms): φ = 8 gives only 5 false alarms of 20,000 and notices a failure after about 357 ms, whereas a fixed 250 ms gives 103 false alarms, and a safe 500 ms notices a failure only after 500 ms.
- **A calm network** (jitter 5 ms): the φ = 8 threshold drops to ~190 ms and a failure is noticed faster than with 250 or 500 ms. But the detector has **193 false alarms** here: 1% of delays of 150 ms is not a normal distribution, and the model underestimates the "tail" (see [expert](expert.en.md)).

The lesson: an adaptive threshold adapts better to the network, but its assumptions about the distribution may not hold.

## Key points

- A failure detector gives suspicions, not knowledge.
- Completeness — a failure is noticed; accuracy — no false alarms; you cannot have both fully.
- A fixed timeout is a trade-off "speed versus false alarms".
- φ accrual adapts the threshold to observed delays; the distribution assumption matters.

## An analogy: a duty officer who got no report

A duty officer expects a report from a shift engineer once every hundred minutes. If there is no report there are two possible reasons: the engineer lost consciousness or simply got stuck in an elevator. Waiting long risks leaving the system unattended in a real accident; waiting little means sending a replacement and the engineer, coming out of the elevator, will continue working alongside it. To keep such "double" work from doing harm each shift has a number and the warehouse accepts commands only from the freshest shift.

```mermaid
sequenceDiagram
    participant A as Leader A
    participant M as Monitor
    participant B as Replica B
    participant S as Storage
    A->>M: heartbeat
    Note over A: pause (GC or crash)
    M->>M: no heartbeat > timeout: suspect A
    M->>B: promote with token 2
    B->>S: write (token 2)
    Note over A: wakes up, still thinks it is leader
    A->>S: write (token 1)
    S-->>A: rejected: 1 < 2
```

## A scenario: a slow leader and a fencing token

The leader `A` sends a heartbeat every 100 ms. At 1000 ms it freezes (garbage collection, disk overload or a real failure). The monitor suspects `A` if there is no heartbeat for longer than the timeout and makes `B` the leader with a new token (the number of the leadership "epoch"). `Storage` accepts writes and with fencing on rejects a write with a token smaller than one already seen. Four runs: a real failure, a slow node without fencing, with fencing and with a longer timeout. The script `detect.py` uses only the standard library (Python 3.13):

```python
class Storage:
    """A storage that can reject writes with an outdated fencing token."""
    def __init__(self, fencing):
        self.fencing, self.max_token, self.log = fencing, 0, []
    def write(self, who, token, value):
        if self.fencing and token < self.max_token:
            self.log.append(f"  REJECTED {who} (token {token} < {self.max_token})")
            return False
        self.max_token = max(self.max_token, token)
        self.log.append(f"  accepted {who} (token {token}): {value}")
        return True

def simulate(pause_ms, timeout_ms, fencing):
    """Leader A sends a heartbeat every 100 ms; at t=1000 it freezes for pause_ms (a GC pause or a crash).
    A monitor suspects A when no heartbeat arrives for timeout_ms and promotes B with a new token."""
    storage = Storage(fencing)
    token_a, token_b = 1, None
    storage.write("A", token_a, "write #1")
    last_beat, b_promoted_at = 1000, None
    for t in range(1000, 4000, 100):
        a_alive = not (1000 < t < 1000 + pause_ms)           # A is frozen in (1000, 1000 + pause)
        if a_alive:
            last_beat = t
        if b_promoted_at is None and t - last_beat > timeout_ms:
            token_b, b_promoted_at = 2, t                    # the monitor suspects A and promotes B
            storage.write("B", token_b, "write #2")
    if pause_ms < 3000 and b_promoted_at:                    # A wakes up and does not know it was replaced
        storage.write("A", token_a, "write #3 (stale leader)")
    return b_promoted_at, storage.log

for title, pause, timeout, fencing in [
    ("real crash, timeout 300 ms (A never returns)", 99999, 300, False),
    ("slow node (pause 800 ms), timeout 300 ms, no fencing", 800, 300, False),
    ("slow node (pause 800 ms), timeout 300 ms, with fencing", 800, 300, True),
    ("slow node (pause 800 ms), timeout 1000 ms, no fencing", 800, 1000, False),
]:
    promoted, log = simulate(pause, timeout, fencing)
    print(f"{title}\n  B promoted at t={promoted}")
    print("\n".join(log))
```

```text
real crash, timeout 300 ms (A never returns)
  B promoted at t=1400
  accepted A (token 1): write #1
  accepted B (token 2): write #2
slow node (pause 800 ms), timeout 300 ms, no fencing
  B promoted at t=1400
  accepted A (token 1): write #1
  accepted B (token 2): write #2
  accepted A (token 1): write #3 (stale leader)
slow node (pause 800 ms), timeout 300 ms, with fencing
  B promoted at t=1400
  accepted A (token 1): write #1
  accepted B (token 2): write #2
  REJECTED A (token 1 < 2)
slow node (pause 800 ms), timeout 1000 ms, no fencing
  B promoted at t=None
  accepted A (token 1): write #1
```

### Walkthrough

- Run 1 is a real failure: `B` is appointed at 1400 ms (the freeze from 1000 ms plus the timeout of 300 ms with a check step of 100 ms) and the writes of `A` and `B` go in order. This is the speed a short timeout wants: the shorter it is the faster a failed node is replaced.
- Run 2 has the same timeout but `A` only freezes for 800 ms. The monitor was wrong: `B` is appointed at 1400 ms and in the end the awakened `A` writes `write #3 (stale leader)` without checks. Two nodes considered themselves leaders and the stale one overwrote new data: this is split-brain. The monitor is not to blame: it could not tell a pause from a failure.
- Run 3 has the same conditions but the store checks the token: the write of `A` with token 1 is rejected because token 2 was already seen (`REJECTED A (token 1 < 2)`). The mistaken suspicion remains but the harm from it is removed: correctness is ensured by a check on the resource side and not by detector accuracy. The token must be issued by a reliable coordinator ([consensus](../08-consensus-and-raft/basics.en.md)), otherwise two monitors will issue the same number.
- Run 4 has the timeout of 1000 ms: no replacement happened (`B promoted at t=None`) and `A` came back and continued. There is no false alarm but with a real failure the replacement would also come only after a second or more (see "Try it yourself"). A long timeout buys accuracy at the price of speed.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a short timeout | fast switchover, loss is acceptable | false alarms are expensive |
| a long timeout | rare false alarms | downtime is expensive |
| a φ detector (adaptive) | changing network latency | the latency distribution is far from normal |
| fencing tokens | any leader with side effects | the resource cannot check a token |
| a time lease of leadership | a simple scheme | strongly diverging clocks |

Comparison: a fencing token is an analogue of optimistic locking in a database (a row version): a stale writer cannot overwrite a newer one. A time lease of leadership without a token is an analogue of a lock without a check: a frozen process wakes up and believes the lock is still its own.

## Try it yourself

1. Run `simulate(800, 600, False)`. When is `B` appointed and does the stale leader write?
2. Run `simulate(99999, 1000, False)`. How long is the downtime with a real failure?
3. Turn fencing on for a real failure: `simulate(99999, 300, True)`. What changes?

<details>
<summary>Answers</summary>

1. `B` is appointed at 1700 ms; `A` wakes at 1800 and writes the stale value — even at a doubled timeout a pause of 800 ms leads to a split. A timeout does not remove the need for a token.
2. The replacement at 2100 ms that is 1100 ms of downtime after the freeze at 1000 ms: safety was bought at the price of availability.
3. Nothing: the log is the same because `A` does not return. Fencing costs nothing in the normal mode and saves only under a false suspicion.

</details>

## Summary

- A failure detector gives suspicion and not knowledge.
- Completeness and accuracy conflict: a fast detector errs more often, a careful one notices more slowly.
- A false suspicion without protection gives two leaders and split-brain.
- A fencing token makes a false suspicion harmless; it is issued by a reliable coordinator.

**Next:** when a failure is noticed data must be stored so that the loss of a node does not destroy it. This is the topic of the module [Replication basics](../05-replication-basics/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Python: statistics.NormalDist
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
