---
title: "CAP and PACELC: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# CAP and PACELC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Replication basics](../05-replication-basics/basics.en.md) · **Time:** ~1.5 h

The **CAP theorem** (Brewer, proved by Gilbert and Lynch) is the most quoted and most misunderstood statement about distributed systems. This module formulates it precisely and shows with a Python 3.14 simulation **what** a system chooses during a network partition. Output is copied from runs.

## What the theorem says

A replicated store has three properties:

- **C** (consistency) — here it is **linearizability** ([module 06](../06-consistency-models/basics.en.md)): reads see the last write.
- **A** (availability) — **every** request to a working node gets a response (not an error and not an endless wait).
- **P** (partition tolerance) — the system keeps working when the network is **split** into parts that cannot exchange messages.

The theorem: during a **network partition** C and A cannot both be provided. The argument is simple: a client wrote a value in one part, another client reads from the other. A node of the second part will either **answer** (possibly with a stale value — C is violated), or **refuse or wait** (A is violated). There is no third option.

> **A catch:** "pick two of three" is an unfortunate formulation. Network partitions **happen** (P is not optional), so the choice is between C and A **during a partition**. While the network is intact you can have both.

## Simulation: CP and AP

Five replicas, the network is split into `{A,B,C}` and `{D,E}`. The **CP** mode requires a majority (3 of 5) for a write; the **AP** mode accepts a write on any reachable node and after the network is restored picks the "last write".

```python
class Cluster:
    """5 replicas of one register. mode="CP": a write needs a majority (3) of the replicas it can reach.
    mode="AP": a write is accepted by any reachable replica; the sides reconcile after the partition heals (last write wins)."""
    def __init__(self, mode, names="ABCDE"):
        self.mode, self.names = mode, list(names)
        self.state = {n: (0, None) for n in names}                     # replica -> (version, value)
        self.clock = 0

    def write(self, reachable, value):
        self.clock += 1
        if self.mode == "CP" and len(reachable) < 3:
            return "REJECTED (only %d of 5 reachable)" % len(reachable)
        for n in reachable:
            self.state[n] = (self.clock, value)
        return "accepted by %s" % "".join(reachable)

    def heal(self):
        latest = max(self.state.values())                              # last write wins by version
        self.state = {n: latest for n in self.names}
        return latest
```

```python
# (Cluster from above)
majority, minority = list("ABC"), list("DE")                           # the network is split: {A,B,C} | {D,E}
for mode in ("CP", "AP"):
    c = Cluster(mode)
    print(f"--- {mode} ---")
    print(" client on majority side writes 'x1':", c.write(majority, "x1"))
    print(" client on minority side writes 'y1':", c.write(minority, "y1"))
    print(" states during the partition:", {n: c.state[n] for n in c.names})
    winner = c.heal()
    print(" after healing every replica holds:", winner)
```

```text
--- CP ---
 client on majority side writes 'x1': accepted by ABC
 client on minority side writes 'y1': REJECTED (only 2 of 5 reachable)
 states during the partition: {'A': (1, 'x1'), 'B': (1, 'x1'), 'C': (1, 'x1'), 'D': (0, None), 'E': (0, None)}
 after healing every replica holds: (1, 'x1')
--- AP ---
 client on majority side writes 'x1': accepted by ABC
 client on minority side writes 'y1': accepted by DE
 states during the partition: {'A': (1, 'x1'), 'B': (1, 'x1'), 'C': (1, 'x1'), 'D': (2, 'y1'), 'E': (2, 'y1')}
 after healing every replica holds: (2, 'y1')
```

- **CP**: the write on the majority side was accepted, on the minority side **rejected** (`REJECTED`). After the network is restored all replicas hold `x1` — consistent, but the minority's client got an error.
- **AP**: **both** writes were accepted (`x1` on `ABC`, `y1` on `DE`), the replicas diverged for a while, and after restoration `y1` "won": the write `x1`, acknowledged to its client, was **silently lost**. This is the price of availability without consistency.

Availability by side:

```python
# (Cluster from above)
# during a partition each side receives 50 write requests: how many does it accept?
for mode in ("CP", "AP"):
    c = Cluster(mode)
    on_majority = sum(not c.write(list("ABC"), i).startswith("REJECTED") for i in range(50))
    on_minority = sum(not c.write(list("DE"), i).startswith("REJECTED") for i in range(50))
    print(f"{mode}: accepted on the majority side {on_majority}/50, on the minority side {on_minority}/50")
```

```text
CP: accepted on the majority side 50/50, on the minority side 0/50
AP: accepted on the majority side 50/50, on the minority side 50/50
```

CP: the majority side accepts all 50 writes, the minority none. AP: both sides accept all.

## PACELC: there is a trade-off even without a partition

CAP speaks only about a partition. **PACELC** (Abadi) adds: *if* there is no partition (Else), you still have to choose between **latency** (Latency) and **consistency** (Consistency). For a write to be consistent it must be confirmed by several replicas — and that is network time:

```python
def write_latency(rtts_ms, w):
    """A write is acknowledged when W replicas confirmed: its latency is the W-th smallest round trip."""
    return sorted(rtts_ms)[w - 1]

def read_latency(rtts_ms, r):
    return sorted(rtts_ms)[r - 1]
```

```python
# (write_latency, read_latency from above)
# replicas in three regions; round trip from the client: local 1 ms, same continent 40 ms, other continent 120 ms
rtts = [1, 40, 120]
print("write latency by W:", {w: write_latency(rtts, w) for w in (1, 2, 3)}, "ms")
print("read  latency by R:", {r: read_latency(rtts, r) for r in (1, 2, 3)}, "ms")
print("W=2,R=2 (consistent):", write_latency(rtts, 2), "+", read_latency(rtts, 2), "ms   W=1,R=1 (fast, may be stale):", write_latency(rtts, 1), "+", read_latency(rtts, 1), "ms")
```

```text
write latency by W: {1: 1, 2: 40, 3: 120} ms
read  latency by R: {1: 1, 2: 40, 3: 120} ms
W=2,R=2 (consistent): 40 + 40 ms   W=1,R=1 (fast, may be stale): 1 + 1 ms
```

Replicas in three regions: the near one — 1 ms, the neighboring — 40 ms, the far — 120 ms. A write with `W=1` is acknowledged in 1 ms, `W=2` — in 40 ms, `W=3` — in 120 ms. The consistent configuration (`W=2, R=2`) costs 40 + 40 ms against 1 + 1 ms for the fast one, which may return a stale value.

## Key points

- CAP: during a partition one chooses between linearizability (C) and availability (A).
- P is not chosen: networks partition.
- "CP" refuses the minority, "AP" accepts writes with divergence and a risk of loss.
- PACELC: even without a partition consistency costs latency.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Gilbert, Lynch. Brewer's Conjecture and the Feasibility of Consistent, Available, Partition-Tolerant Web Services, SIGACT News 2002
- Brewer. CAP Twelve Years Later: How the "Rules" Have Changed, IEEE Computer 2012
- Abadi. Consistency Tradeoffs in Modern Distributed Database System Design, IEEE Computer 2012
- Kleppmann. Please stop calling databases CP or AP (martin.kleppmann.com, 2015)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
- Python: sorted
