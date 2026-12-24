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
updated: 2026-12-24
---

# Spanner and NewSQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed transactions](../10-distributed-transactions/basics.en.md), [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~3 h

Manual sharding takes transactions and cross-shard JOINs away from a database. **NewSQL**, or distributed SQL, systems (Spanner, CockroachDB, YugabyteDB, TiDB) keep SQL and transactions and handle distribution themselves. You have seen their building blocks: [partitioning](../12-partitioning-and-hashing/basics.en.md), [consensus](../08-consensus-and-raft/basics.en.md) and [2PC](../10-distributed-transactions/basics.en.md). The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## What this module is about

Manual splitting of data into shards takes transactions and cross-shard joins away from a database. Distributed SQL systems (NewSQL: Spanner, CockroachDB, YugabyteDB, TiDB) keep SQL and transactions and take distribution upon themselves: tables are cut into ranges, each range is replicated by a consensus group and transactions across ranges go through two-phase commit. The module shows three ideas: versioning (MVCC) and reading a snapshot by a timestamp, the problem of timestamps from different clocks and commit wait in Spanner. The running example is a money transfer between two accounts in different ranges. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (consensus groups), [module 10](../10-distributed-transactions/basics.en.md) (2PC), [module 02](../02-time-and-ordering/basics.en.md) (clocks diverge) and [module 12](../12-partitioning-and-hashing/basics.en.md) (key ranges); row versions in an ordinary DBMS are in [Database internals](../../../databases-internals/overview.en.md).

By the end of the module the reader can:

- explain how a distributed SQL system is built: ranges, consensus groups, 2PC;
- read a consistent snapshot of data by a timestamp without locks;
- show how timestamps from different clocks break the order of transactions;
- explain commit wait and its price `2ε`.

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

## An analogy: a bank statement as of a date

A statement "as of the 25th" does not depend on what happens today: the bank stores all versions of a balance with dates and on request takes the last version not later than the given date. So the statement always adds up: the sum on two accounts after a transfer equals the sum before it or the transfer is seen entirely or not seen. But if clocks in two branches diverged a transfer could get a later date in one branch than a transaction that started after it and the order would be broken. A bank with precise clocks first waits until the "transfer date" has certainly arrived everywhere and only then answers the client.

```mermaid
flowchart LR
    T[transaction: alice -30, bob +30] --> C{touches how many ranges?}
    C -->|1| G1[one consensus group: cheap]
    C -->|2+| P[2PC across groups]
    P --> W[commit wait: ts is certainly past]
    W --> A[answer client]
    R[read-only query] --> S[snapshot at ts: no locks]
```

## A scenario: a transfer across ranges and snapshots by timestamp

`Range` stores for a key versions "commit timestamp — value"; `read(key, ts)` returns the last version not later than `ts` and needs no locks. The function `transfer` writes to both ranges with one common timestamp (in a real system atomicity is ensured by 2PC). Two transfers go at timestamps 20 and 30; then snapshot reads, a read of the "latest" from different ranges and the number of ranges touched by a transaction are checked. The script `mvcc.py` uses only the standard library (Python 3.13):

```python
class Range:
    """One key range (a consensus group in a real system) storing versions: key -> [(commit_ts, value)]."""
    def __init__(self, name):
        self.name, self.versions = name, {}
    def write(self, key, ts, value):
        self.versions.setdefault(key, []).append((ts, value))
    def read(self, key, ts):
        """A snapshot read: the newest version with commit timestamp <= ts. No locks needed."""
        visible = [v for t, v in self.versions.get(key, []) if t <= ts]
        return visible[-1] if visible else None

r1, r2 = Range("range-1 (alice)"), Range("range-2 (bob)")
r1.write("alice", 10, 100); r2.write("bob", 10, 100)

def transfer(ts, amount, apply_second=True):
    """Both writes carry the SAME commit timestamp; in a real system 2PC makes them atomic."""
    a = r1.read("alice", ts - 1) - amount
    b = r2.read("bob", ts - 1) + amount
    r1.write("alice", ts, a)
    if apply_second:
        r2.write("bob", ts, b)

transfer(ts=20, amount=30)
transfer(ts=30, amount=50)

print("1. snapshot reads at different timestamps (sum must always be 200)")
for ts in (10, 20, 25, 30, 99):
    a, b = r1.read("alice", ts), r2.read("bob", ts)
    print(f"  as of ts={ts:2}: alice={a:3} bob={b:3} sum={a + b}")

print("2. reading 'the latest' from each range at different moments mixes snapshots")
r1.write("alice", 40, r1.read("alice", 39) - 20)          # the first half of a transfer is visible ...
a_now = r1.read("alice", 10**9)
b_now = r2.read("bob", 10**9)                               # ... the second half is not yet
print(f"  latest alice={a_now} latest bob={b_now} sum={a_now + b_now}  <- inconsistent")
print("  a snapshot at ts=39 instead:", r1.read("alice", 39) + r2.read("bob", 39))

print("3. why 2PC is needed: ranges that take part in a transaction")
for keys in (["alice"], ["alice", "bob"]):
    parts = {"range-1" if k == "alice" else "range-2" for k in keys}
    print(f"  keys {keys}: {len(parts)} range(s) -> {'one consensus group, no 2PC' if len(parts) == 1 else '2PC across consensus groups'}")
```

```text
1. snapshot reads at different timestamps (sum must always be 200)
  as of ts=10: alice=100 bob=100 sum=200
  as of ts=20: alice= 70 bob=130 sum=200
  as of ts=25: alice= 70 bob=130 sum=200
  as of ts=30: alice= 20 bob=180 sum=200
  as of ts=99: alice= 20 bob=180 sum=200
2. reading 'the latest' from each range at different moments mixes snapshots
  latest alice=0 latest bob=180 sum=180  <- inconsistent
  a snapshot at ts=39 instead: 200
3. why 2PC is needed: ranges that take part in a transaction
  keys ['alice']: 1 range(s) -> one consensus group, no 2PC
  keys ['alice', 'bob']: 2 range(s) -> 2PC across consensus groups
```

### Walkthrough

- Block 1: a snapshot read at any timestamp gives the sum 200: at timestamp 20 the first transfer is already visible entirely (70 and 130), at 25 the same, at 30 both. A reader does not block writers and does not see half a transfer. This is how long analytical queries work without stopping writes.
- Block 2: if the "latest" is read from each range at different moments a mix of snapshots can be obtained — here the second half of a transfer is not yet written and the sum is 180 instead of 200. So a reader picks one timestamp and reads all ranges at it: the snapshot at timestamp 39 gives 200.
- Block 3: a transaction in one range goes through one consensus group and is cheap; a transaction touching two ranges requires 2PC between groups. So keys that change together are put into one range (a parent and child rows). Because the groups are replicated 2PC does not hang when one machine fails, unlike the naive variant from [module 10](../10-distributed-transactions/basics.en.md).
- But the commit timestamp must reflect the real order. If taken from local clocks a transaction that started after another was acknowledged may get a smaller timestamp and be ordered earlier — this is shown in the section "The timestamp problem" below. Spanner takes the upper bound of the TrueTime interval and waits until it has certainly passed: ordering violations 0, the price of waiting `2ε` (in the measurements below: 2 ms at `ε` = 1 ms and 14 ms at `ε` = 7 ms). The more precise the clocks the cheaper the guarantee.

## When to use what

| Solution | Suits | Does not suit, better |
|---|---|---|
| distributed SQL (Spanner, CockroachDB) | transactions and scale at once | small data: a single DBMS is simpler and faster |
| one DBMS with replicas | data fits, simplicity is needed | writes do not scale beyond one node |
| manual sharding | full control | no transactions across shards |
| leaderless stores ([module 13](../13-dynamo-and-leaderless/basics.en.md)) | always available writes | transactions are needed |
| NoSQL with local transactions | access by key | joins and integrity constraints |

Comparison: distributed SQL takes write latency (consensus in several zones plus commit wait) in exchange for consistency at scale. For many systems PostgreSQL with a replica is enough ([PostgreSQL](../../../postgresql/overview.en.md)) and a move to NewSQL is justified when a single write node cannot cope or geo-distribution is needed.

## Try it yourself

1. Read a snapshot at timestamp 19. What do you see?
2. Call `transfer(40, 10, apply_second=False)` and check the sum at timestamp 40. What does this show?
3. Why does a reading transaction not block writers?

<details>
<summary>Answers</summary>

1. `100` and `100`: the state before the first transfer. A snapshot "in the past" does not change until versions are removed by garbage collection.
2. The sum is 190: half the writes without the other side. Atomicity is not provided by MVCC itself — it is provided by commit (2PC or consensus) which writes either both sides with one timestamp or neither.
3. It reads versions committed not later than its timestamp and writers create new versions with a larger timestamp: reads and writes work with different versions of the same data.

</details>

## Summary

- Distributed SQL cuts tables into ranges, replicates each by a consensus group and joins transactions across ranges via 2PC.
- MVCC stores versions: a snapshot read at a timestamp is consistent and does not block writes.
- Timestamps from different clocks break the order; Spanner bounds the clock error and waits `2ε` before answering.
- The price of distributed SQL is write latency; it is not needed for small data.

**Next:** so far nodes were assumed honest and simply failing. What if a node deliberately lies or acts maliciously is in the module [Byzantine faults](../15-byzantine-faults/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
