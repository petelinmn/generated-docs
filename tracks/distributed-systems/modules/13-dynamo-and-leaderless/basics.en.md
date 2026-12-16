---
title: "Leaderless systems: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Leaderless systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Partitioning and hashing](../12-partitioning-and-hashing/basics.en.md) · **Time:** ~3 h

**Leaderless replication** chooses no primary replica: a write goes to `N` nodes and succeeds after `W` acknowledgements, a read asks `R`. There is no leader failover — no downtime when one fails — but conflicts and divergence are yours to heal. "Dynamo style" comes from the Amazon paper; the DynamoDB service is built differently. The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## Sloppy quorum and hints

A key has a list of home nodes (preference list), here `A`, `B`, `C`. A **strict quorum** accepts a write only on them. A **sloppy quorum** writes to a stand-in instead of an unreachable node and leaves it a **hint**: whom the write is for.

```python
import hashlib

class Node:
    def __init__(self, name):
        self.name, self.up, self.data, self.hints = name, True, {}, []
    def store(self, key, ver, value):
        if ver > self.data.get(key, (0, None))[0]:
            self.data[key] = (ver, value)

nodes = {n: Node(n) for n in "ABCDE"}
HOME = ["A", "B", "C"]                      # preference list of the key, N = 3

def write(key, ver, value, w=2, sloppy=False):
    acks, spare = 0, [n for n in "DE" if nodes[n].up]
    for name in HOME:
        if nodes[name].up:
            nodes[name].store(key, ver, value); acks += 1
        elif sloppy and spare:
            s = nodes[spare.pop(0)]
            s.hints.append((name, key, ver, value)); acks += 1     # keeps the write for the absent owner
    return acks >= w

def read(key, names, r=2):
    seen = [nodes[n].data.get(key, (0, None)) for n in names if nodes[n].up][:r]
    return max(seen, key=lambda x: x[0]) if len(seen) == r else "unavailable"

nodes["B"].up = nodes["C"].up = False
print("strict quorum write:", write("k", 1, "v1"))
print("sloppy quorum write:", write("k", 2, "v2", sloppy=True))
print("hints:", {n: [h[0] for h in nodes[n].hints] for n in "DE"})
nodes["B"].up = nodes["C"].up = True
nodes["A"].up = False
print("read from the home nodes before handoff:", read("k", ["B", "C"]))
```

```text
strict quorum write: False
sloppy quorum write: True
hints: {'D': ['B'], 'E': ['C']}
read from the home nodes before handoff: (0, None)
```

The write is accepted, yet a read from the home nodes sees nothing: the `W=2` acknowledgements came from nodes outside the list. The condition `W + R > N` guarantees nothing here.

## Hinted handoff

When the owners come back, the stand-ins give them the writes.

```python
def handoff():
    moved = 0
    for n in nodes.values():
        keep = []
        for owner, key, ver, value in n.hints:
            if nodes[owner].up:
                nodes[owner].store(key, ver, value); moved += 1
            else:
                keep.append((owner, key, ver, value))
        n.hints = keep
    return moved

print("hints delivered:", handoff())
print("read from the home nodes after handoff:", read("k", ["B", "C"]))
nodes["A"].up = True
```

```text
hints delivered: 2
read from the home nodes after handoff: (2, 'v2')
```

Hints are an optimization, not a guarantee: if a stand-in loses its disk before the handoff, the write may remain in a minority of copies or be lost.

## Read repair

Reading from several replicas, the coordinator notices the stale ones and writes the new version to them.

```python
def read_repair(key, names):
    replies = {n: nodes[n].data.get(key, (0, None)) for n in names}
    newest = max(replies.values(), key=lambda x: x[0])
    stale = [n for n, v in replies.items() if v[0] < newest[0]]
    for n in stale:
        nodes[n].store(key, *newest)
    return newest, stale

nodes["C"].up = False
write("k", 3, "v3")
nodes["C"].up = True
print(read_repair("k", ["B", "C"]))
print(read_repair("k", ["B", "C"]))
```

```text
((3, 'v3'), ['C'])
((3, 'v3'), [])
```

The first read found the stale replica `C` and fixed it, the second saw no divergence.

## What to remember

- `W + R > N` makes quorums overlap but does not give linearizability.
- A sloppy quorum writes to stand-in nodes for availability and breaks the overlap.
- Hinted handoff returns writes to their owners.
- Read repair fixes what is read; anti-entropy fixes the rest.
- Merkle trees find differences by comparing a small share of hashes.
- A deletion is a write of a tombstone.

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
