---
title: "Time and ordering of events: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Time and ordering of events: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Physical time.** Quartz clocks drift on the order of tens of parts per million (⚠️ from manufacturers' documentation): hundreds of milliseconds per day without synchronization. NTP synchronizes over the network, with error bounded by delay asymmetry; a step correction may move time back. For intervals inside a process use **monotonic** clocks (`time.monotonic()`), which never go back but are not comparable across machines. ⚠️ From RFC 5905, not run.

**Leap seconds.** Leap seconds introduce jumps (⚠️ from documentation).

**Lamport clocks.** The condition: `a → b ⇒ L(a) < L(b)` (verified: 1 < 3). The converse is false (verified: `c4` = 4 > `b` = 3 while concurrent). The total order `(L, pid)` is consistent with causality — Lamport's mutual exclusion and the whole idea of a replicated state machine are built on it ([module 08](../08-consensus-and-raft/expert.en.md)).

**Vector clocks.** The condition: `a → b ⇔ V(a) < V(b)` (componentwise, strict). They distinguish `before`, `after`, `concurrent`, `equal` (verified). The size is O(n) in the number of processes; leaderless systems use **version vectors** per replica, not per client, and truncation of old entries (risking false concurrency). ⚠️ From literature.

**Hybrid clocks.** The invariant: the timestamp does not decrease and `wall` does not lag the node's physical time; the divergence is bounded by the clock uncertainty (⚠️ from literature: Kulkarni et al., 2014). Verified: a step back of the physical clock did not decrease the timestamp; receiving a message from the "future" pulled `wall` up.

**TrueTime and bounded uncertainty.** Spanner uses an interval `[earliest, latest]` and commit wait ([the model example](../../../databases-internals/modules/13-distributed-transactions/advanced.en.md)); the approach replaces logical clocks with special hardware. ⚠️ From literature.

**Causality and delivery order.** Causal message delivery holds a message until all those it depends on have been delivered (by a vector). ⚠️ Described from literature.

> ⚠️ Verify: drift and NTP characteristics, leap seconds, vector truncation, the properties of HLC and TrueTime are described from literature and standards; the loss of a write under LWW, Lamport clocks, vector clocks and the HLC were verified on models by running.

## Reference

| Property | Lamport | Vector | HLC |
|---|---|---|---|
| `a → b ⇒ stamp(a) < stamp(b)` | yes | yes | yes |
| `stamp(a) < stamp(b) ⇒ a → b` | no | yes | no |
| recognizes concurrency | no | yes | no |
| closeness to physical time | no | no | yes |
| size | 1 | n | 2 |

| Vector comparison result | Condition |
|---|---|
| `before` | `x ≤ y` componentwise, `x ≠ y` |
| `after` | `x ≥ y`, `x ≠ y` |
| `equal` | `x = y` |
| `concurrent` | otherwise |

| Indicator | Value (verified) |
|---|---|
| LWW: node A is 50 ms ahead | B's later write is lost |
| Lamport: `a`, `b`, `c4` | 1, 3, 4 |
| vectors `a`, `b`, `c` | `(1,0,0)`, `(2,1,0)`, `(0,0,1)` |
| HLC after a step back | `(1005, 1)` |

## Gotchas

### Gotcha 1. LWW loses writes

A node with a clock ahead "wins" over a later write (verified).

### Gotcha 2. A smaller Lamport stamp does not mean "earlier"

`c4` = 4 is greater than `b` = 3, but the events are concurrent (verified).

### Gotcha 3. Concurrent events are incomparable

`compare(b, c)` returned `concurrent` (verified).

### Gotcha 4. Physical clocks go backwards

After the step 1005 → 990 the HLC gave `(1005, 1)`, not 990 (verified).

### Gotcha 5. A timestamp from the "future" pulls the HLC up

A node with a clock of 2000 made `wall` 2000 (verified); a strongly advanced clock harms everyone.

### Gotcha 6. Vectors grow

The size is O(n) in processes; truncation risks false concurrency. ⚠️ From literature.

## Code review checklist

- [ ] Event order is defined by causality or an HLC, not by physical timestamps of different machines.
- [ ] Write conflicts are detected (vectors), not suppressed by LWW without a deliberate decision.
- [ ] Intervals are measured with monotonic clocks.
- [ ] A node's clock deviation from the others is monitored and bounded.
- [ ] Vector size is bounded (per replica, not per client).
- [ ] The decision on a "last winner" is documented.

## Interview questions

**1. Why can LWW by physical timestamps lose a write?**

<details><summary>Answer</summary>

Clocks diverge: a node with a clock ahead stamps a value greater than a later write on another node (verified).

</details>

**2. What does "a happened before b" mean?**

<details><summary>Answer</summary>

Causal reachability: one process in order, send → receive, transitivity.

</details>

**3. (Trick) (Trick) If `L(a) < L(b)`, is `a → b`?**

<details><summary>Answer</summary>

No: events may be concurrent (verified: 4 > 3).

</details>

**4. How do Lamport clocks work?**

<details><summary>Answer</summary>

Increment per event; on receipt `max(local, received) + 1`.

</details>

**5. How to get a total order of events from Lamport clocks?**

<details><summary>Answer</summary>

Sort by the pair (stamp, process id).

</details>

**6. How are vector clocks better than Lamport?**

<details><summary>Answer</summary>

They recognize concurrency: `a → b ⇔ V(a) < V(b)`; the cost is O(n) memory.

</details>

**7. (Trick) (Trick) What does `compare((2,1,0), (0,0,1))` return?**

<details><summary>Answer</summary>

`concurrent`: neither vector is componentwise ≤ the other (verified).

</details>

**8. What does an HLC store?**

<details><summary>Answer</summary>

A pair `(wall, counter)`: the maximum of physical time and seen stamps plus a counter for ties.

</details>

**9. (Trick) (Trick) What happens to an HLC if the physical clock steps back?**

<details><summary>Answer</summary>

The timestamp will not decrease: `wall` stays, the counter grows (verified).

</details>

**10. How do monotonic clocks differ from wall clocks?**

<details><summary>Answer</summary>

Monotonic ones never go back (for intervals) but are not comparable across machines; wall clocks are synchronized but may step back.

</details>

**11. Where are vector clocks used?**

<details><summary>Answer</summary>

Detecting conflicts in leaderless systems (version vectors), causal delivery. ⚠️ From literature.

</details>

**12. How does Spanner solve clock divergence?**

<details><summary>Answer</summary>

TrueTime returns an uncertainty interval; the commit waits until the timestamp is surely in the past. ⚠️ From literature.

</details>

## Cheat sheet

```text
L: increment; recv: max+1; a→b ⇒ L(a)<L(b), not conversely; total order (L, pid)
vector: before/after/concurrent; HLC: (wall, counter), never goes back
LWW by physical timestamps loses writes; intervals — monotonic
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
