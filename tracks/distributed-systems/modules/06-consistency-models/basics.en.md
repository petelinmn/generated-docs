---
title: "Consistency models: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Consistency models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~2 h

When data is replicated and clients work in parallel we must agree on **what exactly a reader may see**. These agreements are **consistency models**. They form a hierarchy: the stronger the model, the easier it is for a programmer to reason, but the more expensive (latency, unavailability under failures). The module gives definitions and **checks** them in Python 3.14: it writes a linearizability check by brute force over orders. Output is copied from runs.

## Linearizability

**Linearizability** is the strongest common model for a single object: the system behaves as if there is **one copy** and each operation happens instantaneously at some moment between its start and end. Formally: there is a total order of all operations that

1. **respects real time**: if operation *a* finished before *b* started, then *a* is before *b*;
2. **is legal**: a read returns the value of the last write (for a register).

## Sequential consistency

**Sequential consistency** is weaker: a total order is needed that preserves only **each process's own operation order**; real time is ignored. Everyone sees the same order, but it may "lag" behind real time.

Let us check both models on small histories (`w` operations write a value, `r` operations are reads that returned a value; the register starts at 0):

```python
from itertools import permutations
from collections import namedtuple

Op = namedtuple("Op", "proc kind value start end")     # kind: "w" (write value) or "r" (read that returned value)

def legal(order):
    """A register that starts at 0: every read must return the last written value."""
    current = 0
    for op in order:
        if op.kind == "w":
            current = op.value
        elif op.value != current:
            return False
    return True

def linearizable(history):
    """Is there a total order that (1) respects real time: a finished before b started => a before b, and (2) is legal?"""
    for order in permutations(history):
        pos = {id(op): i for i, op in enumerate(order)}
        if all(pos[id(a)] < pos[id(b)] for a in history for b in history if a.end < b.start) and legal(order):
            return True
    return False

def sequentially_consistent(history):
    """Is there a total order that keeps each process's own program order (but ignores real time) and is legal?"""
    for order in permutations(history):
        pos = {id(op): i for i, op in enumerate(order)}
        ok = all(pos[id(a)] < pos[id(b)] for a in history for b in history if a.proc == b.proc and a.start < b.start)
        if ok and legal(order):
            return True
    return False
```

```python
# (Op, linearizable, sequentially_consistent from above)
histories = {
  "H1 read sees a completed write      ": [Op("P1","w",1,0,2), Op("P2","r",1,3,4)],
  "H2 stale read after write completed ": [Op("P1","w",1,0,2), Op("P2","r",0,3,4)],
  "H3 new value then old value (2 readers)": [Op("P1","w",1,0,1), Op("P2","r",1,2,3), Op("P3","r",0,4,5)],
  "H4 reader sees writes out of order  ": [Op("P1","w",1,0,1), Op("P1","w",2,2,3), Op("P2","r",2,4,5), Op("P2","r",1,6,7)],
  "H5 read overlaps the write          ": [Op("P1","w",1,0,5), Op("P2","r",0,1,2), Op("P3","r",1,3,4)],
}
print(f"{'history':42} linearizable  sequentially consistent")
for name, h in histories.items():
    print(f"{name:42} {str(linearizable(h)):12}  {sequentially_consistent(h)}")
```

```text
history                                    linearizable  sequentially consistent
H1 read sees a completed write             True          True
H2 stale read after write completed        False         True
H3 new value then old value (2 readers)    False         True
H4 reader sees writes out of order         False         False
H5 read overlaps the write                 True          True
```

- **H1**: a read that started after a write finished sees it — acceptable everywhere.
- **H2** is a **stale read**: the write of `1` finished at time 2, and a read that started at 3 returned 0. Not linearizable (real time is violated), but sequentially consistent: one can consider that the read "happened earlier" than the write.
- **H3** is "new, then old": P2 saw `1`, and P3 **after that** saw `0`. Not linearizable, but sequentially consistent.
- **H4**: P1 wrote `1`, then `2`, and P2 read `2`, then `1`. The order of one process's writes is violated: neither linearizable nor sequentially consistent.
- **H5**: a read of `0` and a read of `1` during a long write — acceptable: an operation "happens" somewhere inside its interval.

## Causal consistency

**Causal consistency** requires only that **causally related** operations ([happened-before](../02-time-and-ordering/basics.en.md)) are seen in the same order; concurrent ones may be seen in different orders. The classic example: a reply to a photo must not be visible before the photo itself.

```python
class Replica:
    """Applies updates (key, value, deps). With causal=True an update is held back until everything it depends on is applied."""
    def __init__(self, causal):
        self.causal, self.applied, self.store, self.pending, self.log = causal, set(), {}, [], []

    def receive(self, upd):
        uid, key, value, deps = upd
        if self.causal and not set(deps) <= self.applied:
            self.pending.append(upd)                                  # not yet: its cause has not arrived
            return
        self._apply(upd)
        progress = True
        while progress:                                               # maybe held-back updates became deliverable
            progress = False
            for p in list(self.pending):
                if set(p[3]) <= self.applied:
                    self.pending.remove(p); self._apply(p); progress = True

    def _apply(self, upd):
        uid, key, value, deps = upd
        self.applied.add(uid); self.store[key] = value; self.log.append(uid)

    def read(self, key):
        return self.store.get(key, 0)
```

```python
# (Replica from above)
post  = ("post",  "x", "photo uploaded", [])
reply = ("reply", "y", "nice photo!", ["post"])          # the reply was written after its author read the post
for causal in (False, True):
    r = Replica(causal)
    r.receive(reply)                                      # the network delivers the reply FIRST
    seen_y, seen_x = r.read("y"), r.read("x")             # a reader looks now
    r.receive(post)
    print(f"causal delivery={causal!s:5}: reader sees reply={seen_y!r}, photo={seen_x!r}   final={r.read('x')!r}, {r.read('y')!r}")
```

```text
causal delivery=False: reader sees reply='nice photo!', photo=0   final='photo uploaded', 'nice photo!'
causal delivery=True : reader sees reply=0, photo=0   final='photo uploaded', 'nice photo!'
```

The network delivered the reply to the replica before the photo. Without causal delivery the reader saw the reply `'nice photo!'` with no photo (`0`). With causal delivery the replica **held back** the reply until the write it depends on arrived; the reader did not see "a reply without a photo". In the end both replicas came to the same state.

## Eventual consistency

**Eventual consistency**: if new writes stop, all replicas will **eventually** come to one value. This is a very weak guarantee: it says nothing about what is visible in between and about **which** value they converge to. Convergence needs a conflict resolution rule:

```python
# (converge from above)
for strategy in ("last-arrival", "timestamp (LWW)"):
    diverged = 0
    for seed in range(1000):
        s = converge("last-arrival" if strategy == "last-arrival" else "lww", seed)
        diverged += len(set(s)) > 1
    print(f"{strategy:16}: replicas disagree after all messages arrived in {diverged} of 1000 runs")
```

```text
last-arrival    : replicas disagree after all messages arrived in 779 of 1000 runs
timestamp (LWW) : replicas disagree after all messages arrived in 0 of 1000 runs
```

If replicas simply apply the last arriving write, with different delivery orders they **diverge** in 779 of 1000 runs — forever. The rule "the last by timestamp wins" (LWW) makes the result independent of order: 0 divergences. But LWW can [lose a write](../02-time-and-ordering/basics.en.md); convergence without loss is given by [CRDTs](../11-crdt/overview.en.md).

## Key points

- Linearizability: "one copy" with real time; sequential — only per-process order.
- Causal: causally related operations are seen in one order.
- Eventual: they will converge, but when and to what is determined by the merge rule.
- The weaker the model, the higher the availability and speed, but the harder the application logic.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, TOPLAS 1990
- Lamport. How to Make a Multiprocessor Computer That Correctly Executes Multiprocess Programs, 1979
- Terry et al. Session Guarantees for Weakly Consistent Replicated Data, PDIS 1994
- Vogels. Eventually Consistent, CACM 2009
- Jepsen: Consistency Models (jepsen.io/consistency)
- Bailis et al. Highly Available Transactions: Virtues and Limitations, VLDB 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
