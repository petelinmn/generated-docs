---
title: "Time and ordering of events: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Time and ordering of events: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Hybrid logical clocks

Lamport and vector clocks have no relation to "wall" time: you cannot ask them "what was an hour ago". Physical clocks do, but are unreliable. A **hybrid logical clock** (HLC) stores a pair `(wall, counter)`: `wall` is the maximum of physical time and seen timestamps, `counter` breaks ties. The timestamp stays close to physical time and **never goes backwards**.

```python
class HLC:
    """Hybrid logical clock: (wall, counter). Stays close to physical time but never goes backwards."""
    def __init__(self, physical):
        self.physical, self.wall, self.counter = physical, 0, 0     # physical() returns milliseconds
    def now(self):                                                   # a local or send event
        pt = self.physical()
        if pt > self.wall:
            self.wall, self.counter = pt, 0
        else:
            self.counter += 1
        return (self.wall, self.counter)
    def receive(self, remote):
        pt, (rw, rc) = self.physical(), remote
        new_wall = max(self.wall, rw, pt)
        if new_wall == self.wall == rw:
            self.counter = max(self.counter, rc) + 1
        elif new_wall == self.wall:
            self.counter += 1
        elif new_wall == rw:
            self.counter = rc + 1
        else:
            self.counter = 0
        self.wall = new_wall
        return (self.wall, self.counter)
```

```python
# (HLC from above)
clock = {"t": 1000}
h = HLC(lambda: clock["t"])
print("t=1000:", h.now(), h.now())                 # two events in the same millisecond: counter breaks the tie
clock["t"] = 1005
print("t=1005:", h.now())
clock["t"] = 990                                   # the physical clock is stepped BACK (NTP correction)
print("t= 990:", h.now(), " <- still increasing")
other = HLC(lambda: 2000)                          # another node whose clock is far ahead
msg = other.now()
print("received from the fast node:", h.receive(msg))
clock["t"] = 1010
print("t=1010:", h.now(), " <- stays ahead of the message")
```

```text
t=1000: (1000, 0) (1000, 1)
t=1005: (1005, 0)
t= 990: (1005, 1)  <- still increasing
received from the fast node: (2000, 1)
t=1010: (2000, 2)  <- stays ahead of the message
```

Two events within one millisecond are told apart by the counter: `(1000, 0)` and `(1000, 1)`. When the physical clock stepped **back** (990), the timestamp did not decrease: `(1005, 1)`. On receiving a message from a node whose clock ran ahead (2000), the HLC caught up — `(2000, 1)` — and the next local timestamp `(2000, 2)` stayed greater although the physical time 1010 is less. This is how CockroachDB and other systems work (⚠️ from literature).

## Comparing clocks

| Clock | Timestamp | What it guarantees | What it lacks | Size |
|---|---|---|---|---|
| physical | time | closeness to real time | order across machines | 1 number |
| Lamport | number | `a → b ⇒ L(a) < L(b)` | recognizing concurrency | 1 number |
| vector | a vector per process | `a → b ⇔ V(a) < V(b)` | a link to time | n numbers |
| hybrid (HLC) | `(wall, counter)` | causality + closeness to physical | recognizing concurrency | 2 numbers |

## Where this is used

- **Version conflicts.** Leaderless systems keep vector clocks (or "version vectors") to see concurrent writes ([module 13](../13-dynamo-and-leaderless/overview.en.md), [module 11](../11-crdt/overview.en.md)).
- **LWW.** If conflicts are resolved by a timestamp, you need an HLC or a bounded clock uncertainty (TrueTime in [Spanner](../14-spanner-and-newsql/overview.en.md); see also [commit wait](../../../databases-internals/modules/13-distributed-transactions/advanced.en.md)).
- **Message ordering.** Causal delivery relies on vector clocks ([module 06](../06-consistency-models/overview.en.md)).
- **Logs and tracing.** The order of events across machines is reconstructed from causal links, not from timestamps.

## Checklist

- Do not compare physical-clock timestamps of different machines if correctness depends on order.
- If you need a "last winner", know that it is chosen arbitrarily among concurrent writes.
- Use vector clocks to detect conflicts, an HLC to order by time.
- Clocks can step back: use monotonic time sources to measure intervals.
- The vector size grows with the number of processes; bound or compress it.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
