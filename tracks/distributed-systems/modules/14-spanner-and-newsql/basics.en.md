---
title: "Spanner and NewSQL: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Spanner and NewSQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed transactions](../10-distributed-transactions/basics.en.md), [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~3 h

Manual sharding takes transactions and cross-shard JOINs away from a database. **NewSQL**, or distributed SQL, systems (Spanner, CockroachDB, YugabyteDB, TiDB) keep SQL and transactions and handle distribution themselves. You have seen their building blocks: [partitioning](../12-partitioning-and-hashing/basics.en.md), [consensus](../08-consensus-and-raft/basics.en.md) and [2PC](../10-distributed-transactions/basics.en.md). The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## The architecture in a minute

A table is split into key ranges (splits in Spanner, ranges in CockroachDB, regions in TiKV). Every range is replicated by a Paxos or Raft group with a leader. A transaction touching several ranges goes through 2PC where **a participant is a group, not a machine**: a node failure is survived by electing a new leader, and the decision is not lost.

## The timestamp problem

MVCC and transaction ordering need a timestamp for every commit. It cannot simply come from the local clock.

```python
def commit(true_time, clock_offset):
    return true_time + clock_offset          # a timestamp taken from the node's own clock, ms

t1 = commit(true_time=1000, clock_offset=+5)   # T1 commits first, on a fast clock
t2 = commit(true_time=1002, clock_offset=-4)   # T2 starts after T1 has committed, on a slow clock
print("T1 ts:", t1, " T2 ts:", t2, " T2 ordered before T1:", t2 < t1)
```

```text
T1 ts: 1005  T2 ts: 998  T2 ordered before T1: True
```

`T2` started after `T1` was acknowledged yet got a smaller timestamp: a reader going by timestamps would see `T2` without `T1`. The guarantee that timestamp order matches real order is called **external consistency**, that is [strict serializability](../06-consistency-models/expert.en.md).

## TrueTime and commit wait

**TrueTime** returns not an instant but an interval `[earliest, latest]` containing the true time; `ε` is half its width. A transaction takes the timestamp `s = latest` and **waits** until `earliest > s` before announcing the commit.

```python
import random

def run(eps, wait, seed, pairs=10_000):
    """Clock error is within [-eps, +eps]. Returns (ordering violations, average added latency)."""
    rng = random.Random(seed)
    violations, waited = 0, 0.0
    for _ in range(pairs):
        e1, e2 = rng.uniform(-eps, eps), rng.uniform(-eps, eps)
        now = 1000.0
        s1 = now + e1 + eps                  # s = TT.now().latest
        done = s1 - e1 + eps if wait else now  # wait until TT.now().earliest > s
        start2 = done + rng.uniform(0, 1)    # T2 starts after T1 is reported committed
        s2 = start2 + e2 + eps
        violations += s2 <= s1
        waited += done - now
    return violations, round(waited / pairs, 1)

for eps in (1, 7):
    for wait in (False, True):
        v, w = run(eps, wait, seed=1)
        print(f"eps={eps} ms commit_wait={wait!s:5} violations={v:5} added latency={w} ms")
```

```text
eps=1 ms commit_wait=False violations= 2933 added latency=0.0 ms
eps=1 ms commit_wait=True  violations=    0 added latency=2.0 ms
eps=7 ms commit_wait=False violations= 4641 added latency=0.0 ms
eps=7 ms commit_wait=True  violations=    0 added latency=14.0 ms
```

Without waiting the order breaks often, with waiting never, and the added latency equals `2ε`. Hence the interest in precise clocks: the smaller the error, the cheaper the guarantee.

## What to remember

- Data is split into ranges, each a separate consensus group.
- A transaction within a group is cheaper than one across groups.
- 2PC over replicated participants does not hang on the failure of one machine.
- Timestamps from different clocks without a correction break ordering.
- Commit wait: do not report a commit until its timestamp is certainly in the past.
- MVCC gives consistent snapshot reads without locks.

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
