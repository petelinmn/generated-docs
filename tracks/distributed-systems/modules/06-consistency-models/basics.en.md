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
updated: 2026-12-24
---

# Consistency models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~2 h

When data is replicated and clients work in parallel we must agree on **what exactly a reader may see**. These agreements are **consistency models**. They form a hierarchy: the stronger the model, the easier it is for a programmer to reason, but the more expensive (latency, unavailability under failures). The module gives definitions and **checks** them in Python 3.14: it writes a linearizability check by brute force over orders. Output is copied from runs.

## What this module is about

A user changed an avatar in a profile and on refreshing the page sees the old one. The data did not vanish: the read went to a lagging copy. What guarantees can be given to a reader at all and what do they cost? These are consistency models: from the strongest (linearizability, "as if there were one copy") to weak ones (eventual consistency). The module shows the hierarchy of models, checking histories of operations for admissibility and "session" guarantees — reading your own writes and monotonic reads — which suffice for most applications. The running example is the profile of a shop user with an avatar. It builds on [module 05](../05-replication-basics/basics.en.md) (lagging copies and a read from a follower) and [module 02](../02-time-and-ordering/basics.en.md) (order by causality).

By the end of the module the reader can:

- name the main consistency models and tell strong from weak;
- check a short history of operations for linearizability and sequential consistency;
- describe session guarantees and ways to provide them without linearizability;
- explain why strong models are more expensive in latency and availability.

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

## An analogy: several newspaper kiosks

A newspaper comes out at the main printing house and kiosks get it with different delays. A strict model is a ban on selling yesterday's issue until the printing house has confirmed there is no new one: reliable but a kiosk is sometimes closed. A weak model is to sell what is there: fast but a reader who bought a fresh issue in the morning may see yesterday's at another kiosk in the evening. A session guarantee is that the reader carries the number of the last issue bought and a kiosk must sell no older.

```mermaid
flowchart TD
    L[linearizability] --> SC[sequential consistency]
    SC --> CC[causal consistency]
    CC --> SG[session guarantees: read-your-writes, monotonic reads]
    SG --> EV[eventual consistency]
```

## A scenario: an avatar and a lagging copy

`Store` imitates a leader and a follower with a lag of one write. The function `run` conducts the same session — writing an avatar, a read, another write, a read, synchronization — under three read policies: from any copy, always from the leader and "by version token" (the session remembers the maximum version it wrote or read and goes to the leader if the follower is behind it). The script `session.py` uses only the standard library (Python 3.13):

```python
class Replica:
    def __init__(self, name):
        self.name, self.version, self.value = name, 0, "empty"
    def apply(self, version, value):
        if version > self.version:
            self.version, self.value = version, value

class Store:
    """The leader accepts writes; the follower receives them after `lag` more writes (replication lag)."""
    def __init__(self, lag=1):
        self.leader, self.follower, self.lag = Replica("leader"), Replica("follower"), lag
        self.history, self.version = [], 0
    def write(self, value):
        self.version += 1
        self.history.append((self.version, value))
        self.leader.apply(self.version, value)
        if len(self.history) > self.lag:                  # the follower is `lag` writes behind
            self.follower.apply(*self.history[-1 - self.lag])
        return self.version
    def sync(self):
        self.follower.apply(*self.history[-1])

def run(policy):
    store = Store(lag=1)
    last_written = 0       # the version this session wrote
    last_seen = 0          # the highest version this session has read
    out = []
    def read():
        nonlocal last_seen
        replica = store.follower
        if policy == "sticky-leader":
            replica = store.leader                         # always read the leader
        elif policy == "version-token" and replica.version < max(last_written, last_seen):
            replica = store.leader                         # follower is behind what this session knows
        last_seen = max(last_seen, replica.version)
        return replica.name, replica.version, replica.value
    last_written = store.write("avatar=1")
    out.append(("after own write", read()))
    last_written = store.write("avatar=2")
    out.append(("after 2nd write", read()))
    store.sync()
    out.append(("after sync", read()))
    return out

for policy in ("any-replica", "version-token", "sticky-leader"):
    print(policy)
    for step, (name, version, value) in run(policy):
        print(f"  {step:16} read from {name:8} -> v{version} {value}")

# monotonic reads: two reads in a row going to different replicas
store = Store(lag=1)
store.write("a"); store.write("b")
first = store.leader.value                                  # a request routed to the leader sees "b"
second = store.follower.value                               # the next one routed to the follower sees "a"
print("monotonic reads violated:", first, "then", second)
```

```text
any-replica
  after own write  read from follower -> v0 empty
  after 2nd write  read from follower -> v1 avatar=1
  after sync       read from follower -> v2 avatar=2
version-token
  after own write  read from leader   -> v1 avatar=1
  after 2nd write  read from leader   -> v2 avatar=2
  after sync       read from follower -> v2 avatar=2
sticky-leader
  after own write  read from leader   -> v1 avatar=1
  after 2nd write  read from leader   -> v2 avatar=2
  after sync       read from leader   -> v2 avatar=2
monotonic reads violated: b then a
```

### Walkthrough

- `any-replica`: right after the write a read from the follower returns `v0 empty` — the user does not see their own avatar. After the second write they see the first (`v1`) and not the second. Only after synchronization does `v2` appear. The system lost no data but violated the "read-your-writes" guarantee.
- `version-token`: the session remembers the version it wrote and if the follower lags it reads from the leader: both writes are visible at once and after synchronization the reading returns to the follower. The load on the leader grows only in short windows after a write. This is a session guarantee: it concerns one user and does without expensive linearizability for everybody.
- `sticky-leader` gives the same result at the price that all reads go to the leader: the followers do not relieve it. The choice between policies is a choice between simplicity and load on the leader.
- The last line is a violation of monotonic reads: the first read went to the leader and returned `b`, the next to the follower and returned `a`: the user sees time going backward. It is treated by binding a session to one copy or by the same version token. The formal models in the section below (linearizability, sequential consistency, causal) define which histories are admissible; session guarantees are a practical minimum on top of a weak model.

## When to use what

| Model | Guarantee | Price | When |
|---|---|---|---|
| linearizability | one copy in real time | latency, unavailability on a partition | locks, uniqueness, balances |
| sequential | a total order without real time | high | rarely needed on its own |
| causal | causes are visible before effects | dependency marks | comments, feeds |
| session guarantees | own writes, monotonicity | a version token | profiles, carts |
| eventual consistency | copies will converge sometime | minimal | view counters, caches |

Comparison: a strong model is like a transaction with a lock, a weak one is like a cache with a time to live. The price of a strong one is described by the CAP theorem ([module 07](../07-cap-and-pacelc/basics.en.md)): under a network partition one cannot keep both linearizability and availability. Session guarantees are a convenient compromise: the user does not notice the weakness of the model.

## Try it yourself

1. Set `lag=0`. What does a read from the follower return right after a write?
2. Make three writes with `lag=2`. Which version does the follower see?
3. Does `sticky-leader` violate monotonic reads?

<details>
<summary>Answers</summary>

1. Version 1: zero lag means synchronous replication and all session guarantees hold by themselves but writing becomes slower.
2. Version 1 (`a`): the follower lags by two writes so the staleness window grows with the lag.
3. No: the single copy answers consistently and versions do not decrease; the price is the whole load on the leader and unavailability of reads on its failure.

</details>

## Summary

- A consistency model defines which values a reader is entitled to see.
- Linearizability is "as if one copy" in real time; weaker are sequential, causal, eventual.
- Session guarantees (read-your-writes, monotonic reads) are cheap and cover most application needs.
- The stronger the model, the higher the latency and the lower the availability under network failures.

**Next:** why one cannot have strong consistency and availability at once under a network partition — the exact statement is in the module [CAP and PACELC](../07-cap-and-pacelc/basics.en.md).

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
