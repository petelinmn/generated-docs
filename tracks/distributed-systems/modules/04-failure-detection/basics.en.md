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
updated: 2026-12-15
---

# Failure detection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md), [Communication](../03-communication/basics.en.md) · **Time:** ~2 h

To replace a crashed node, re-elect a leader or redistribute data, a system must **notice** a failure. But [in a network without guarantees](../01-fundamentals/basics.en.md) a crashed node is indistinguishable from a slow one. A **failure detector** is a component that produces **suspicions**: "node N may be unreachable". The module shows how they work and err, with Python 3.14 simulations (a random generator with a fixed seed, so the numbers are reproducible). Output is copied from runs.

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Python: statistics.NormalDist
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
