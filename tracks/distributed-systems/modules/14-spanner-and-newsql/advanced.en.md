---
title: "Spanner and NewSQL: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Spanner and NewSQL: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Snapshot reads

All changes of a transaction get **one** timestamp, and old versions are kept ([MVCC](../../../databases-internals/modules/07-mvcc/basics.en.md)). A read "as of `t`" sees a consistent state without locks.

```python
class Versioned:
    def __init__(self):
        self.versions = {}                   # key -> [(commit_ts, value)], ascending
    def write(self, ts, **changes):
        for k, v in changes.items():
            self.versions.setdefault(k, []).append((ts, v))
    def read(self, key, ts):
        return [v for t, v in self.versions[key] if t <= ts][-1]

db = Versioned()
db.write(10, alice=100, bob=0)
db.write(20, alice=70, bob=30)               # a transfer: both rows get ONE commit timestamp
for ts in (15, 20, 25):
    a, b = db.read("alice", ts), db.read("bob", ts)
    print(f"snapshot at {ts}: alice={a} bob={b} total={a + b}")
```

```text
snapshot at 15: alice=100 bob=0 total=100
snapshot at 20: alice=70 bob=30 total=100
snapshot at 25: alice=70 bob=30 total=100
```

The sum holds at any timestamp: the transfer is visible as a whole or not at all. Such reads can run on the nearest replica if it has already caught up to `t` (Spanner calls this safe time ⚠️).

## The price of commit across geography

Latency is set by the distance to a majority of replicas.

```python
def quorum_rtt(leader, replicas, rtt):
    """Time until a Paxos group leader has a majority (itself plus the fastest followers)."""
    others = sorted(rtt[frozenset((leader, r))] for r in replicas if r != leader)
    return others[len(replicas) // 2 - 1]

rtt = {frozenset(p): ms for p, ms in {("eu", "us"): 90, ("eu", "asia"): 160, ("us", "asia"): 110,
                                      ("eu", "eu2"): 10, ("eu2", "us"): 95, ("eu2", "asia"): 165}.items()}
for name, group in (("3 regions", ["eu", "us", "asia"]), ("2 close + 1 far", ["eu", "eu2", "us"])):
    q = quorum_rtt("eu", group, rtt)
    print(f"{name:16} one-group commit ~{q} ms, two-group 2PC (prepare + commit record) ~{2 * q} ms")
```

```text
3 regions        one-group commit ~90 ms, two-group 2PC (prepare + commit record) ~180 ms
2 close + 1 far  one-group commit ~10 ms, two-group 2PC (prepare + commit record) ~20 ms
```

Two close replicas and one far one give fast commits, but losing the region with two replicas leaves the group without a majority. 2PC adds another replication round. The numbers in the model are made-up RTTs; real systems merge and parallelize rounds (parallel commits in CockroachDB, for example ⚠️). On choosing, see [PACELC](../07-cap-and-pacelc/basics.en.md).

## Retrying transactions

Under serializable isolation the system may abort a transaction because of a conflict. The application must retry the **whole** transaction, reads included.

```python
class Conflict(Exception):
    pass

class Store:
    def __init__(self):
        self.value, self.version = 0, 0
    def read(self):
        return self.value, self.version
    def commit(self, new, seen_version):
        if seen_version != self.version:
            raise Conflict
        self.value, self.version = new, self.version + 1

def transfer(store, interfere, attempts=3):
    for attempt in range(1, attempts + 1):
        value, version = store.read()        # the whole read-modify-write is inside the loop
        interfere(attempt)
        try:
            store.commit(value + 10, version)
            return attempt
        except Conflict:
            continue
    raise Conflict

s = Store()
def other(attempt):
    if attempt == 1:
        s.commit(s.value + 1, s.version)     # a concurrent transaction wins the first round

print("committed on attempt", transfer(s, other), "value:", s.value)
```

```text
committed on attempt 2 value: 11
```

A competitor changed the value during the first attempt; the second read again and did not lose that change. External effects (emails, payments) inside such a loop would repeat — take them out through an [outbox](../10-distributed-transactions/basics.en.md).

## Without atomic clocks

CockroachDB and YugabyteDB use [hybrid logical clocks](../02-time-and-ordering/basics.en.md) and a configured skew bound: on ambiguity a transaction restarts or waits. TiDB gets timestamps from a central service (the timestamp oracle in PD). These are different trade-offs with different guarantees. ⚠️ From papers and documentation.

## Choosing a key

A monotonic primary key (auto-increment, time) sends all inserts to one range — the same problem as in [partitioning](../12-partitioning-and-hashing/basics.en.md). Use UUIDv4, a hash prefix or a compound key.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
