---
title: "CRDT and conflict resolution: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# CRDT and conflict resolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~3 h

If replicas accept writes **independently** (leaderless or multi-datacenter), they are bound to get **concurrent** changes. Those must be merged so that all replicas reach one state. A **CRDT** (conflict-free replicated data type) is a data structure with that merge built in. The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## What this module is about

In [module 02](../02-time-and-ordering/basics.en.md) a cart on two devices would lose an item under the "last write wins" policy and vector clocks only detected the conflict leaving the merge to the program. A CRDT (conflict-free replicated data type) is a data structure whose merge is designed so that any copies converge to one state regardless of the order and number of exchanges, without coordination. The module shows such a merge on a cart (a set with removal) and on a likes counter, explains the three properties of a merge and the price: service marks that accumulate. The running example is a cart on three devices without a connection. It builds on [module 02](../02-time-and-ordering/basics.en.md) (concurrent edits) and [module 06](../06-consistency-models/basics.en.md) (eventual consistency); sets and dictionaries are from the [Python track](../../../python/modules/08-comprehensions-and-functional/basics.en.md).

By the end of the module the reader can:

- name the three properties of a merge: commutativity, associativity and idempotency;
- assemble a counter (G-Counter, PN-Counter) and a set with removal (OR-Set);
- explain the "add wins" semantics and its consequences;
- name the price of a CRDT: metadata and limits on operations.

## A counter that does not lose increments

A plain number cannot be merged: if both replicas added to it, `max` loses an increment and addition counts the shared past twice. A **G-Counter** (grow-only counter) keeps a separate slot for every replica.

```python
class GCounter:
    def __init__(self, me):
        self.me, self.counts = me, {}
    def inc(self, n=1):
        self.counts[self.me] = self.counts.get(self.me, 0) + n       # a replica only grows its own slot
    def merge(self, other):
        for k, v in other.counts.items():
            self.counts[k] = max(self.counts.get(k, 0), v)           # max: repeating a merge changes nothing
    def value(self):
        return sum(self.counts.values())

a, b = GCounter("a"), GCounter("b")
a.inc(); a.inc(); b.inc()                                            # concurrent increments
a.merge(b); b.merge(a); a.merge(b)                                   # repeated merge on purpose
print(a.value(), b.value(), sorted(a.counts.items()))
```

```text
3 3 [('a', 2), ('b', 1)]
```

Both replicas see 3 although a merge was repeated: a per-slot maximum does not change on repetition.

## Last-writer-wins and its price

An **LWW register** (last-writer-wins) stores a value with a timestamp and keeps the value with the larger one. The replica id breaks ties so that everyone picks the same.

```python
def lww(x, y):
    """Last-writer-wins register: (timestamp, replica, value); the replica id breaks ties."""
    return max(x, y)

first = (105, "a", "cart: book")        # replica a has a clock that runs ahead
second = (101, "b", "cart: book, pen")  # written LATER in real time, on a slower clock
print(lww(first, second)[2])
print(lww(second, first)[2])
```

```text
cart: book
cart: book
```

The replicas converged — on the **old** value: the clock of replica `a` runs ahead, and the write of `b`, made later, vanished without an error. On clocks see [time and ordering](../02-time-and-ordering/basics.en.md).

## A set with removal: OR-Set

A set is harder: which is stronger, a concurrent "add" or "remove"? An **OR-Set** (observed-remove set) answers: a removal affects only the additions the replica has **seen**. Every addition gets a unique tag.

```python
class ORSet:
    """Observed-remove set: every add gets a unique tag; remove deletes only the tags it has seen."""
    def __init__(self, me):
        self.me, self.n, self.adds, self.removed = me, 0, set(), set()
    def add(self, x):
        self.n += 1
        self.adds.add((x, f"{self.me}{self.n}"))
    def remove(self, x):
        self.removed |= {t for e, t in self.adds if e == x}
    def merge(self, o):
        self.adds |= o.adds
        self.removed |= o.removed
    def value(self):
        return sorted({e for e, t in self.adds if t not in self.removed})

a, b = ORSet("a"), ORSet("b")
a.add("milk"); b.merge(a)
a.remove("milk")                 # a removes what it has seen
b.add("milk")                    # b adds again concurrently
a.merge(b); b.merge(a)
print("concurrent add vs remove:", a.value(), b.value())
a.remove("milk"); b.merge(a)
print("after a remove that saw both tags:", a.value(), b.value())
print("metadata kept:", len(a.adds), "add tags,", len(a.removed), "tombstones, value size", len(a.value()))
```

```text
concurrent add vs remove: ['milk'] ['milk']
after a remove that saw both tags: [] []
metadata kept: 2 add tags, 2 tombstones, value size 0
```

The concurrent addition survived the removal (add-wins semantics). Note the last line: the value is empty, yet the tags and tombstones remain.

## What to remember

- A conflict means concurrent writes: neither has seen the other.
- Convergence comes from the merge: commutative, associative, idempotent.
- A G-Counter keeps a slot per replica and takes the maximum; a PN-Counter is two of them.
- LWW is simple but drops writes and depends on clocks.
- An OR-Set removes only the additions it has seen: a concurrent add wins.
- Convergence does not protect invariants such as "stock is not below zero".

## An analogy: a shared notebook where entries are only appended

Three people keep a shopping list in notebooks and sometimes compare them. If each only appends lines "added: milk (my mark 7)" and "crossed out: mark 7", then merging notebooks is just merging lines: the order of comparison does not matter, repeating a comparison changes nothing and one can cross out only what one has seen. If someone crossed out milk and another at the same time recorded a new pack with a new mark, in the end milk remains: the crossing out did not see this mark.

```mermaid
flowchart LR
    P[phone] -->|merge| S[server]
    L[laptop] -->|merge| S
    T[tablet] -->|merge| S
    S -->|same state in any order| R[book, ink]
```

## A scenario: a cart on three devices

`ORSet` stores additions with unique marks (`p1`, `l1`, ...) and a set of removed marks; a removal concerns only the marks that the replica has seen. `PNCounter` is two grow-only counters (increments and decrements). The phone adds a book and a pen, the laptop a book and ink, the tablet receives the phone data and removes the pen. Then the merge order (all six permutations), repeated merging, a conflict of add and remove and a counter with decrements are checked. The script `crdt.py` uses only the standard library (Python 3.13):

```python
from itertools import permutations

class ORSet:
    """Observed-remove set: every add gets a unique tag; remove deletes only the tags it has seen."""
    def __init__(self, me):
        self.me, self.n, self.adds, self.removed = me, 0, set(), set()
    def add(self, x):
        self.n += 1
        self.adds.add((x, f"{self.me}{self.n}"))
    def remove(self, x):
        self.removed |= {t for e, t in self.adds if e == x}
    def merge(self, o):
        self.adds |= o.adds
        self.removed |= o.removed
    def value(self):
        return sorted({e for e, t in self.adds if t not in self.removed})
    def copy(self):
        c = ORSet(self.me)
        c.n, c.adds, c.removed = self.n, set(self.adds), set(self.removed)
        return c

class PNCounter:
    """Counter that supports decrements: two grow-only maps, one for increments, one for decrements."""
    def __init__(self, me):
        self.me, self.p, self.n = me, {}, {}
    def inc(self, k=1): self.p[self.me] = self.p.get(self.me, 0) + k
    def dec(self, k=1): self.n[self.me] = self.n.get(self.me, 0) + k
    def merge(self, o):
        for mine, theirs in ((self.p, o.p), (self.n, o.n)):
            for r, v in theirs.items():
                mine[r] = max(mine.get(r, 0), v)
    def value(self): return sum(self.p.values()) - sum(self.n.values())

# three devices edit the same cart while offline
phone, laptop, tablet = ORSet("p"), ORSet("l"), ORSet("t")
phone.add("book"); phone.add("pen")
laptop.add("book")                                   # the same product added independently
tablet.merge(phone); tablet.remove("pen")             # the tablet saw the pen and removed it
laptop.add("ink")

print("1. every merge order gives the same cart")
results = set()
for order in permutations([phone, laptop, tablet]):
    r = ORSet("server")
    for replica in order:
        r.merge(replica)
    results.add(tuple(r.value()))
print("  distinct results over 6 orders:", results)

print("2. merging twice changes nothing (idempotent)")
r = ORSet("server"); [r.merge(x) for x in (phone, laptop, tablet)]
before = r.value(); [r.merge(x) for x in (phone, laptop, tablet)]
print("  same after repeating:", before == r.value(), before)

print("3. a concurrent add survives a remove that did not see it")
a, b = ORSet("a"), ORSet("b")
a.add("pen"); b.merge(a)
a.remove("pen"); b.add("pen")
a.merge(b); b.merge(a)
print("  pen present on both:", a.value(), b.value())

print("4. counter with decrements (likes)")
x, y = PNCounter("x"), PNCounter("y")
x.inc(5); y.inc(3); y.dec(1); x.dec(2)
x.merge(y); y.merge(x); x.merge(y)
print("  value:", x.value(), y.value())
```

```text
1. every merge order gives the same cart
  distinct results over 6 orders: {('book', 'ink')}
2. merging twice changes nothing (idempotent)
  same after repeating: True ['book', 'ink']
3. a concurrent add survives a remove that did not see it
  pen present on both: ['pen'] ['pen']
4. counter with decrements (likes)
  value: 5 5
```

### Walkthrough

- Block 1: of the six merge orders one result came out — `book`, `ink`. The book is there because devices added it independently (two marks: `p1` and `l1`) and the pen is not because the tablet saw the mark `p2` and removed it. The result does not depend on order (commutativity, associativity) so the server does not need to order incoming updates.
- Block 2: repeated merging of the same replicas changes nothing (idempotency): a union of sets does not grow from repeats. This matters because a network may deliver an update twice and bookkeeping of "already processed" is not needed.
- Block 3: `a` removed the pen which it saw and `b` at the same time added a new one (with another mark). After the merge the pen stayed on both replicas: "add wins". This is a deliberate choice of semantics: a user who added an item does not want the edit overwritten by someone else's removal. For other tasks the opposite is chosen.
- Block 4: a counter with decrements is built from two grow-only ones (`inc` is one map, `dec` the other) and takes a maximum per replica: the total `5 + 3 − 1 − 2 = 5` on both copies. A plain number cannot be merged: a maximum would lose increments and a sum would count the shared past twice.
- The price: marks and "tombstones" (removed marks) accumulate even after an item is removed so in industrial CRDTs they are cleaned periodically when all replicas have confirmed receipt. Besides, not every operation can be made a CRDT: "the balance is not below zero" requires coordination.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a CRDT | offline edits, many regions, collaborative editing | invariants ("stock ≥ 0"): coordination is needed |
| last write wins | caches, metrics where loss is acceptable | carts, documents |
| vector clocks + application merge | your own merge rules | hard to write correctly |
| a single leader | a simple model | no offline, latency to the leader region |
| operational transformation (OT) | text editors with a server | without a central server |

Comparison: a CRDT is Git where a merge always succeeds and needs no manual resolution. The price is a limit on operations and memory for marks. In industrial form CRDTs exist in Redis Enterprise, Riak, Automerge and Yjs (collaborative editing); about leaderless stores — in [module 13](../13-dynamo-and-leaderless/basics.en.md).

## Try it yourself

1. Suppose the tablet, without receiving the phone data, removes "book". Will the book disappear after the merge?
2. Add the pen again after removal on one replica. What is in the cart?
3. What does `PNCounter("c")` return after one `dec()`?

<details>
<summary>Answers</summary>

1. No: the tablet has no marks of the book, its removal is empty and `value()` still shows `book`. One cannot remove what one has not seen.
2. `['pen']`: a new addition gets a new mark and only the old ones are removed.
3. `-1`: the counter allows negative values; the limit "not below zero" cannot be built in without coordination.

</details>

## Summary

- CRDTs converge without coordination because the merge is commutative, associative and idempotent.
- A counter keeps a slot per replica and takes the maximum; a PN-Counter is two of them.
- An OR-Set removes only seen additions: a concurrent add wins.
- The price is metadata and the impossibility of expressing invariants that need coordination.

**Next:** when there is more data than fits on one node it must be divided between nodes. How this is done without mass movement when a node is added is in the module [Partitioning and hashing](../12-partitioning-and-hashing/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
