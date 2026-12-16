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
updated: 2026-12-16
---

# CRDT and conflict resolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~3 h

If replicas accept writes **independently** (leaderless or multi-datacenter), they are bound to get **concurrent** changes. Those must be merged so that all replicas reach one state. A **CRDT** (conflict-free replicated data type) is a data structure with that merge built in. The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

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

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
