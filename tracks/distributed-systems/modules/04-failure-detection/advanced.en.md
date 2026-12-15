---
title: "Failure detection: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Failure detection: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Spreading rumors (gossip)

A central monitor is a single point of failure and a bottleneck. An alternative is **gossip** ("epidemic" dissemination): in each round every node that knows the news tells it to a random node.

```python
import random

def gossip_rounds(n, fanout=1, seed=0):
    """Push gossip: every informed node tells `fanout` random nodes per round. Returns rounds until everyone knows."""
    rng, informed, rounds = random.Random(seed), {0}, 0
    while len(informed) < n:
        for _ in list(informed):
            for _ in range(fanout):
                informed.add(rng.randrange(n))
        rounds += 1
    return rounds
```

```python
# (gossip_rounds from above)
import math
for n in (10, 100, 1_000, 10_000, 100_000):
    avg = sum(gossip_rounds(n, seed=s) for s in range(5)) / 5
    print(f"nodes {n:>7}: rounds to inform everyone = {avg:5.1f}   (log2 n = {math.log2(n):4.1f})")
```

```text
nodes      10: rounds to inform everyone =   6.0   (log2 n =  3.3)
nodes     100: rounds to inform everyone =  12.4   (log2 n =  6.6)
nodes    1000: rounds to inform everyone =  17.6   (log2 n = 10.0)
nodes   10000: rounds to inform everyone =  24.0   (log2 n = 13.3)
nodes  100000: rounds to inform everyone =  28.6   (log2 n = 16.6)
```

The number of rounds grows **logarithmically** with cluster size: 10 nodes — 6 rounds, 1000 — 17.6, 100,000 — 28.6. The load per node is constant (one message per round), so gossip scales. The price is probabilistic delivery and redundant messages (a node may learn the news several times).

## SWIM: probing with helpers

The **SWIM** protocol builds membership on probing: in each period a node picks a random member and sends it a `ping`. If there is no answer, it does **not** declare the node dead at once but asks `k` random helpers to probe the target (an **indirect probe**). Only if they also got no answer does the target become **suspect**, and only after one more timeout is it removed.

```python
import random

def probe(rng, loss, indirect):
    """One SWIM period: ping the target directly; if no ack, ask `indirect` other members to ping it for us.
    The target is ALIVE; every message (ping, ack, and each hop of an indirect probe) is lost with probability `loss`."""
    def msg(): return rng.random() >= loss
    if msg() and msg():                                                # ping + ack
        return True
    for _ in range(indirect):
        if msg() and msg() and msg() and msg():                        # me -> helper -> target -> helper -> me
            return True
    return False                                                       # no evidence of life: the target becomes "suspect"

def false_suspicion_rate(loss, indirect, trials=200_000, seed=5):
    rng = random.Random(seed)
    return sum(not probe(rng, loss, indirect) for _ in range(trials)) / trials
```

```python
# (probe, false_suspicion_rate from above)
for loss in (0.05, 0.10, 0.20):
    row = "  ".join(f"k={k}: {false_suspicion_rate(loss, k):.4f}" for k in (0, 1, 3, 5))
    print(f"message loss {loss:.0%}:  {row}")
```

```text
message loss 5%:  k=0: 0.0975  k=1: 0.0180  k=3: 0.0007  k=5: 0.0000
message loss 10%:  k=0: 0.1904  k=1: 0.0657  k=3: 0.0078  k=5: 0.0009
message loss 20%:  k=0: 0.3594  k=1: 0.2126  k=3: 0.0740  k=5: 0.0256
```

The target is always alive; messages are lost with probability `loss`. The table shows the share of periods in which a live node is **wrongly suspected**:

- at 10% loss: direct probing only (`k=0`) gives 19% false suspicions, three helpers (`k=3`) — 0.78%, five — 0.09%;
- at 20% loss: 36%, 7.4% and 2.6%.

An indirect probe distinguishes "a failure on the path between me and the target" from "the target died": if a path through another node works, the target is alive. A suspicion is not fatal: a node can **refute** it by increasing its "incarnation" counter (⚠️ from literature).

## Comparing approaches

| Approach | Scales | Detection speed | False positives |
|---|---|---|---|
| central monitor | no | a timeout | depends on the timeout |
| all to all (heartbeat) | poorly, O(n²) | a timeout | depends on the timeout |
| φ accrual | yes (per pair) | adaptive | tuned by the threshold |
| gossip | yes, O(log n) rounds | rounds × period | possible |
| SWIM | yes, constant load per node | period + suspicion timeout | reduced by indirect probing |

## Checklist

- Decide what the system does on a false alarm: removing a healthy node is expensive (rebalancing, loss of quorum).
- A two-step decision: first "suspect", then "remove".
- Choose the threshold and timeouts from a measured delay distribution and recheck when the network changes.
- For large clusters use gossip or SWIM instead of "all to all".
- Test the detector against packet loss and garbage collector pauses.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Python: statistics.NormalDist
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
