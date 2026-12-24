---
title: "Replication basics: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Replication basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md), [Failure detection](../04-failure-detection/basics.en.md) · **Time:** ~2 h

**Replication** is keeping copies of data on several nodes. Why: to survive a node failure (**availability**), to read from the nearest or a less loaded copy (**read speed and scale**). The price: the copies must be **kept in sync**, which is the hard part. The module covers three basic schemes — primary-backup, chain replication and quorums — and the danger of "split brain". Output is copied from Python 3.14 simulations. Real experiments with PostgreSQL replication are in [module 11 of "Database internals"](../../../databases-internals/modules/11-replication/basics.en.md).

## What this module is about

Storing orders on a single node is dangerous: its failure would destroy data and stop the shop. Replication keeps copies on several nodes: to survive a failure, to read from the nearest copy and to spread load. The price is that the copies must stay consistent. The module shows the "leader and followers" scheme in three write acknowledgement modes, the loss of acknowledged writes on leader failure and stale reads from a lagging copy; then quorums that do without a dedicated leader. The running example is the shop order log. It builds on [module 01](../01-fundamentals/basics.en.md) (an acknowledgement of a write can be lost) and [module 04](../04-failure-detection/basics.en.md) (a leader failure is noticed late and with errors).

By the end of the module the reader can:

- compare synchronous, semi-synchronous and asynchronous replication by data loss and latency;
- explain stale reads from a copy and a way to avoid them;
- derive the quorum condition `W + R > N` and count how many failures it survives;
- choose a mode for data loss requirements.

## Primary-backup (a leader and followers)

One node — the **primary** (leader) — accepts all writes and forwards them to **backups** (followers, replicas). Reads can go to the primary (always fresh) or to backups (faster and scalable, but possibly stale).

| Mode | When the primary acknowledges a write | If the primary crashes |
|---|---|---|
| synchronous | after backups applied it | no loss, but a write waits for the slowest backup |
| asynchronous | at once, forwarding goes in the background | acknowledged writes may vanish |
| semi-synchronous | after confirmation from some of the backups | no loss with a single failure |

On real PostgreSQL 17.5 asynchronous replication lost 2 of 10 acknowledged writes, synchronous — none ([module 11 of "Database internals"](../../../databases-internals/modules/11-replication/basics.en.md)).

## Quorums

Instead of a leader one can write to **some** of the replicas and read from **some**. Let there be `N` replicas; a write is acknowledged when `W` replicas accepted it; a read asks `R` replicas and takes the **newest** version. If `W + R > N`, any write set and read set **intersect**, and the reader will see the last acknowledged write.

```python
import random
from itertools import combinations

class Replica:
    def __init__(self): self.version, self.value, self.up = 0, None, True

class QuorumStore:
    """N replicas. A write goes to W of the live replicas, a read asks R of the live replicas and takes the newest version."""
    def __init__(self, n, w, r, seed=0):
        self.replicas, self.n, self.w, self.r, self.rng, self.version = [Replica() for _ in range(n)], n, w, r, random.Random(seed), 0

    def live(self): return [x for x in self.replicas if x.up]

    def write(self, value):
        targets = self.rng.sample(self.live(), self.w) if len(self.live()) >= self.w else None
        if targets is None: return False                           # not enough live replicas: the write is refused
        self.version += 1
        for t in targets: t.version, t.value = self.version, value
        return True

    def read(self):
        if len(self.live()) < self.r: return None
        asked = self.rng.sample(self.live(), self.r)
        return max(asked, key=lambda x: x.version)                 # newest version among the answers

def stale_read_rate(n, w, r, trials=20_000, seed=1):
    s, stale = QuorumStore(n, w, r, seed), 0
    for i in range(trials):
        s.write(i)
        got = s.read()
        stale += got.value != i
    return stale / trials
```

```python
# (QuorumStore, stale_read_rate from above)
for n, w, r in ((3, 1, 1), (3, 2, 1), (3, 1, 2), (3, 2, 2), (5, 3, 3), (5, 2, 2)):
    print(f"N={n} W={w} R={r}   W+R>N: {str(w + r > n):5}   share of stale reads: {stale_read_rate(n, w, r):.3f}")
```

```text
N=3 W=1 R=1   W+R>N: False   share of stale reads: 0.669
N=3 W=2 R=1   W+R>N: False   share of stale reads: 0.335
N=3 W=1 R=2   W+R>N: False   share of stale reads: 0.334
N=3 W=2 R=2   W+R>N: True    share of stale reads: 0.000
N=5 W=3 R=3   W+R>N: True    share of stale reads: 0.000
N=5 W=2 R=2   W+R>N: False   share of stale reads: 0.292
```

The share of stale reads (we read right after each write):

- `N=3, W=1, R=1`: 67% stale;
- `W=2, R=1` and `W=1, R=2` (`W+R = N`): 33% each;
- `W=2, R=2` (`W+R = 4 > 3`): **0**;
- `N=5, W=3, R=3`: 0; `N=5, W=2, R=2` (`W+R = N−1`): 29%.

The condition `W + R > N` is not a probabilistic estimate but a guarantee of intersection. Let us check by brute force over all subsets:

```python
# (combinations from above)
def always_overlap(n, w, r):
    return all(set(a) & set(b) for a in combinations(range(n), w) for b in combinations(range(n), r))
print(" N  W  R | overlap guaranteed | writes survive failures of | reads survive failures of")
for w, r in ((1, 5), (2, 4), (3, 3), (4, 2), (5, 1), (2, 2), (3, 2)):
    print(f" 5  {w}  {r} | {str(always_overlap(5, w, r)):18} | {5 - w:>26} | {5 - r:>25}")
```

```text
 N  W  R | overlap guaranteed | writes survive failures of | reads survive failures of
 5  1  5 | True               |                          4 |                         0
 5  2  4 | True               |                          3 |                         1
 5  3  3 | True               |                          2 |                         2
 5  4  2 | True               |                          1 |                         3
 5  5  1 | True               |                          0 |                         4
 5  2  2 | False              |                          3 |                         3
 5  3  2 | False              |                          2 |                         3
```

At `N=5` all pairs with `W + R = 6` guarantee an intersection; `W=2, R=2` and `W=3, R=2` do not. The price is visible too: the larger `W`, the fewer failures a **write** survives (`N − W`), the larger `R` — the fewer a **read** survives. A popular configuration is `W = R = ⌊N/2⌋ + 1` (a majority); it survives `⌊(N−1)/2⌋` failures for both writes and reads:

```python
# (QuorumStore from above)
s = QuorumStore(5, 3, 3, seed=2)
for i in range(1000):
    s.write(i)
    s.replicas[i % 5].up = False                                   # two replicas are down at any moment...
    s.replicas[(i + 1) % 5].up = False
    got = s.read()
    assert got is not None and got.value == i, i
    for x in s.replicas: x.up = True
print("1000 writes and reads with 2 of 5 replicas down each time: always the latest value")
s.replicas[0].up = s.replicas[1].up = s.replicas[2].up = False     # three down: only 2 live < W = 3
print("write with 3 of 5 down accepted:", s.write("x"))
```

```text
1000 writes and reads with 2 of 5 replicas down each time: always the latest value
write with 3 of 5 down accepted: False
```

With `N=5, W=R=3` and two unavailable replicas each time (different ones) a read returned the last write 1000 times of 1000. When three replicas are unavailable, a write is **rejected** (`False`): fewer live replicas than `W`.

## Key points

- Replication gives availability and read scale at the price of keeping copies in sync.
- Synchronous replication does not lose data but is slower; asynchronous is faster but may lose.
- Quorums: `W + R > N` guarantees the write and read sets intersect.
- A majority `W = R = ⌊N/2⌋ + 1` survives the failure of a minority.

## An analogy: a journal copied into several notebooks

A secretary writes orders into a main notebook and copies them into two spare ones. They can tell the client "accepted" right after writing into the main one (fast but if the main one is stolen the last entries vanish), after the first spare (almost safe) or after both (safe but the client waits for the slowest copier). And someone reading a spare notebook may not see what the secretary has just written into the main one.

```mermaid
flowchart LR
    C[client] -->|write| P[primary]
    P -->|replicate| B1[backup 1]
    P -->|replicate| B2[backup 2]
    P -.->|ack after: 0 = async, 1 = semi, 2 = sync| C
    R[reader] -->|may be stale| B2
```

## A scenario: a leader failure under three acknowledgement modes

`Cluster` contains the leader `P` and two followers; a write is added to the leader's log and delivery to followers is queued. The mode determines how many deliveries the client waits for before the answer "ok": `sync` — two, `semi` — one, `async` — none. Background replication is slower than writing: one delivery manages to happen per write. Then the leader "dies", the follower with the longest log becomes the new leader and it is counted which acknowledged writes disappeared. The script `pb.py` uses only the standard library (Python 3.13):

```python
class Node:
    def __init__(self, name):
        self.name, self.log = name, []

class Cluster:
    """A primary and two backups. mode: 'sync' (all backups), 'semi' (one backup), 'async' (none)."""
    def __init__(self, mode):
        self.mode = mode
        self.primary, self.backups = Node("P"), [Node("B1"), Node("B2")]
        self.pending = []                            # (backup, value) deliveries still in flight
        self.acked = []                              # writes the client was told are done

    def write(self, value, background=True):
        self.primary.log.append(value)
        mine = [(b, value) for b in self.backups]
        self.pending += mine
        need = {"sync": 2, "semi": 1, "async": 0}[self.mode]
        for item in mine[:need]:                     # the client waits only for this many deliveries
            self.pending.remove(item)
            item[0].log.append(value)
        self.acked.append(value)                     # now the client gets "ok"
        if background:
            self.background()

    def background(self):
        """Replication in the background is slower than the writes: one delivery per write."""
        if self.pending:
            b, v = self.pending.pop(0)
            b.log.append(v)

    def crash_primary(self):
        """The primary dies; the backup with the longest log becomes the new primary."""
        self.pending.clear()                         # in-flight messages from the dead primary are lost
        return max(self.backups, key=lambda b: len(b.log))

for mode in ("async", "semi", "sync"):
    c = Cluster(mode)
    for i in range(1, 6):
        c.write(f"order-{i}")
    new_primary = c.crash_primary()
    lost = [w for w in c.acked if w not in new_primary.log]
    print(f"{mode:5}: acknowledged {len(c.acked)}, new primary {new_primary.name} has {len(new_primary.log)}, lost {lost}")

# reads from a lagging backup: read-your-writes
c = Cluster("async")
c.write("cart: book", background=False)
stale = c.backups[0].log[-1:] or ["(nothing yet)"]
print("read from backup right after the write:", stale)
c.background()
print("read from backup after replication:", c.backups[0].log[-1:])
```

```text
async: acknowledged 5, new primary B1 has 3, lost ['order-4', 'order-5']
semi : acknowledged 5, new primary B1 has 5, lost []
sync : acknowledged 5, new primary B1 has 5, lost []
read from backup right after the write: ['(nothing yet)']
read from backup after replication: ['cart: book']
```

### Walkthrough

- `async`: the client was told "accepted" five times but the new leader knows only three writes: `order-4` and `order-5` are lost although they were acknowledged. This is the price of speed: the answer was given before the write was copied even once. For an order log such a loss is unacceptable, for a news feed — acceptable.
- `semi`: waiting for one follower is enough and there are no losses with a single failure: some follower has all the acknowledged writes and it will be chosen as the new leader (provided that the fullest log is chosen). `sync` loses nothing but a write waits for the slowest follower and the unavailability of one of them stops writing entirely. So in practice a semi-synchronous mode is often taken.
- The last lines are a read from a follower. Right after the write the follower is still empty (`(nothing yet)`) and after replication it sees the write. A user who has just put an item into the cart and immediately reloaded the page may "lose" it if the read went to a lagging copy. This is a violation of "read-your-writes"; it is treated by reading from the leader for recent writes or by binding the client to a version mark.
- Quorums (the section below) do without a leader: with `N` replicas a write goes to `W` and a read to `R` and with `W + R > N` any two sets intersect so a read sees the last write. The larger `W`, the fewer failures a write survives (`N − W`), the larger `R` — the fewer a read survives.

## When to use what

| Mode | Loss on leader failure | Write latency | When |
|---|---|---|---|
| asynchronous | possible | minimal | feeds, metrics, replicas for analytics |
| semi-synchronous | none with a single failure | medium | the main option for orders |
| synchronous | none | maximal, depends on the slowest | strict requirements, close replicas |
| a quorum `W+R>N` | none with the right `W`, `R` | depends on `W` | no single leader, many regions |
| a single copy | complete on failure | minimal | a cache, data can be restored |

Comparison: in relational databases these modes are enabled by a setting (for example synchronous replication in PostgreSQL: [replication in "Database internals"](../../../databases-internals/modules/11-replication/basics.en.md)) and leaderless stores like Dynamo use quorums ([module 13](../13-dynamo-and-leaderless/basics.en.md)). The choice is determined by the price of losing the last second of data.

## Try it yourself

1. Make three writes in `async` mode without background delivery (`background=False`) and call `crash_primary()`. What does the new leader get?
2. Make eight writes in `async` mode with background delivery. How many writes are lost?
3. How many deliveries does the client wait for in the modes `sync`, `semi`, `async`?

<details>
<summary>Answers</summary>

1. An empty log `[]`: no write was copied. Speed without replication is a single copy.
2. Four: the follower received four writes out of eight. The lag grows while background replication is slower than writing.
3. Two, one and zero: exactly the number of awaited deliveries determines both reliability and write latency.

</details>

## Summary

- Replication gives availability and read scale at the price of copy consistency.
- The asynchronous mode can lose acknowledged writes; the synchronous one does not but is slower.
- A read from a lagging copy may not see one's own write.
- A quorum `W + R > N` guarantees the intersection of a write and a read; a majority survives the failure of a minority.

**Next:** copies can diverge and the "latest value" depends on whom you ask. What guarantees can be given to a reader at all and what they cost is in the module [Consistency models](../06-consistency-models/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- van Renesse, Schneider. Chain Replication for Supporting High Throughput and Availability, OSDI 2004
- Gifford. Weighted Voting for Replicated Data, SOSP 1979
- Schneider. Implementing Fault-Tolerant Services Using the State Machine Approach, ACM Computing Surveys 1990
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapters 5 and 8 (O'Reilly)
- Python: itertools.combinations
