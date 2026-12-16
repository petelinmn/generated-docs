---
title: "CRDT and conflict resolution: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# CRDT and conflict resolution: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The three laws of merge

CRDT states form a **join-semilattice**: the merge takes the least upper bound. Three properties are enough — then the order, repetition and grouping of messages do not affect the result.

```python
import random

def merge(x, y):
    return {k: max(x.get(k, 0), y.get(k, 0)) for k in x.keys() | y.keys()}

def add_merge(x, y):             # looks reasonable, is NOT a CRDT merge
    return {k: x.get(k, 0) + y.get(k, 0) for k in x.keys() | y.keys()}

def laws(m, trials=1000, seed=1):
    rng = random.Random(seed)
    def state():
        return {k: rng.randint(1, 9) for k in rng.sample("abc", rng.randint(1, 3))}
    bad = {"commutative": 0, "associative": 0, "idempotent": 0}
    for _ in range(trials):
        x, y, z = state(), state(), state()
        bad["commutative"] += m(x, y) != m(y, x)
        bad["associative"] += m(m(x, y), z) != m(x, m(y, z))
        bad["idempotent"] += m(x, x) != x
    return bad

print("max:", laws(merge))
print("sum:", laws(add_merge))
```

```text
max: {'commutative': 0, 'associative': 0, 'idempotent': 0}
sum: {'commutative': 0, 'associative': 0, 'idempotent': 1000}
```

Addition is commutative and associative but not idempotent: a redelivery changes the state. What that means in practice:

```python
def deliver(m, updates, seed):
    rng = random.Random(seed)
    msgs = updates + rng.sample(updates, 3)          # duplicates
    rng.shuffle(msgs)                                # reordering
    state = {}
    for u in msgs:
        state = m(state, u)
    return state

updates = [{"a": 1}, {"a": 2}, {"b": 1}, {"c": 5}, {"b": 3}]
for name, m in (("max", merge), ("sum", add_merge)):
    results = {tuple(sorted(deliver(m, updates, s).items())) for s in range(200)}
    print(name, "distinct final states:", len(results))
```

```text
max distinct final states: 1
sum distinct final states: 10
```

200 random orders with duplicates: `max` gives one state, addition gives 10.

## State-based and operation-based

| Approach | What is sent | Delivery requirement | Price |
|---|---|---|---|
| State-based (CvRDT) | the whole state | anyhow and eventually | large messages |
| Operation-based (CmRDT) | the operation | each takes effect exactly once, in causal order | needs reliable broadcast |
| Delta-state | the changed part of the state | as state-based (with causality for some types) | harder to implement |

Concurrent operations of an operation-based CRDT must commute.

## PN-Counter and invariants

```python
class PNCounter:
    def __init__(self, me):
        self.p, self.n = GCounter(me), GCounter(me)
    def inc(self): self.p.inc()
    def dec(self): self.n.inc()
    def merge(self, o):
        self.p.merge(o.p); self.n.merge(o.n)
    def value(self): return self.p.value() - self.n.value()

a, b = PNCounter("a"), PNCounter("b")
a.inc(); b.merge(a)              # stock is 1 on both replicas
a.dec(); b.dec()                 # both sell the last item while partitioned
a.merge(b); b.merge(a)
print("stock:", a.value(), b.value())
```

```text
stock: -1 -1
```

Both replicas converged — on `-1`. Each checked the stock locally and was right to sell. A CRDT guarantees an **identical** result, not an **admissible** one. An invariant across replicas needs coordination: [consensus](../08-consensus-and-raft/basics.en.md), a transaction, or a quota split in advance (escrow).

## Operational transformation

Collaborative text editing has historically used **operational transformation** (OT): a concurrent operation is shifted according to the one already applied (if someone inserted a character to the left, the deletion position grows by 1). Sequence CRDTs (RGA, Yjs, Automerge) instead give every character a permanent identifier. ⚠️ From literature; not verified by running.

## Choosing a conflict strategy

| Strategy | Loses data | When it fits |
|---|---|---|
| LWW | yes | caches, "last seen", recomputable values |
| Siblings (return all versions) | no | the application can merge itself |
| CRDT | no (within the semantics of the type) | counters, sets, presence, collaborative editing |
| Forbid the conflict (one leader, consensus) | no | money, uniqueness, stock |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
