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
updated: 2026-12-24
---

# Leaderless systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Partitioning and hashing](../12-partitioning-and-hashing/basics.en.md) · **Time:** ~3 h

**Leaderless replication** chooses no primary replica: a write goes to `N` nodes and succeeds after `W` acknowledgements, a read asks `R`. There is no leader failover — no downtime when one fails — but conflicts and divergence are yours to heal. "Dynamo style" comes from the Amazon paper; the DynamoDB service is built differently. The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## What this module is about

For a shop cart downtime while a new leader is chosen is unacceptable: a customer must always be able to add an item. Leaderless replication (the Dynamo style) does not choose a leader: a write goes to several nodes and is successful after `W` acknowledgements, a read asks `R` nodes. The section below shows a sloppy quorum and hinted handoff when a node is unavailable. This module adds the second half of the picture: how concurrent versions (siblings) are stored, how vector clocks detect them, how an application merges them and how copies find divergence with a background exchange. The running example is the cart `cart:7`. It builds on [module 05](../05-replication-basics/basics.en.md) (quorums), [module 02](../02-time-and-ordering/basics.en.md) (vector clocks), [module 11](../11-crdt/basics.en.md) (merge without coordination) and [module 12](../12-partitioning-and-hashing/basics.en.md) (which nodes are responsible for a key).

By the end of the module the reader can:

- explain how a leaderless system stays available during failures;
- describe storing concurrent versions and the role of vector clocks;
- merge versions in the application and write the result with a dominating clock;
- explain how background reconciliation (anti-entropy) finds divergence of copies.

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

## An analogy: several secretaries without a boss

In a company three secretaries keep one client folder and there is no boss: a client may come to any of them. If two recorded different edits at once, on reconciliation both versions will be in the folder and the one who sees them decides how to combine and signs the result so that it "covers" both. And to avoid checking the whole card file the secretaries compare checksums of drawers and sort out only those where the sums differ.

```mermaid
flowchart LR
    C1[client 1] -->|write| R0[replica 0]
    C2[client 2] -->|write| R1[replica 1]
    R0 <-->|anti-entropy: compare bucket hashes| R1
    R0 --> S[siblings: book | pen]
    S -->|application merges| M["[book, pen] with dominating clock"]
```

## A scenario: concurrent cart edits and background reconciliation

`Replica` stores for a key a list of "clock — value" versions: a new version displaces the ones it "covers", ignores an old write and keeps both for concurrent ones (siblings). `digest` is a simplified replacement for a Merkle tree: one hash per bucket of keys. `anti_entropy` compares the hashes of two replicas and exchanges only those keys whose buckets differ. The script `dynamo.py` uses only the standard library (Python 3.13):

```python
import hashlib

def compare(x, y):
    le, ge = all(a <= b for a, b in zip(x, y)), all(a >= b for a, b in zip(x, y))
    return "equal" if le and ge else "before" if le else "after" if ge else "concurrent"

class Replica:
    """Stores siblings per key: a list of (vector clock, value). Newer versions replace the ones they dominate."""
    def __init__(self, idx):
        self.idx, self.data = idx, {}
    def put(self, key, clock, value):
        kept = []
        for c, v in self.data.get(key, []):
            rel = compare(c, clock)
            if rel in ("before", "equal"):
                continue                               # dominated by the new version
            if rel == "after":
                return                                 # the stored version is newer: ignore the write
            kept.append((c, v))                        # concurrent: keep both as siblings
        kept.append((clock, value))
        self.data[key] = kept
    def get(self, key):
        return self.data.get(key, [])

def digest(replica, buckets=4):
    """A flat stand-in for a Merkle tree: one hash per bucket of keys."""
    out = []
    for b in range(buckets):
        items = sorted((k, str(v)) for k, v in replica.data.items() if int(hashlib.md5(k.encode()).hexdigest(), 16) % buckets == b)
        out.append(hashlib.md5(str(items).encode()).hexdigest()[:6])
    return out

def anti_entropy(a, b, buckets=4):
    da, db = digest(a, buckets), digest(b, buckets)
    differ = [i for i in range(buckets) if da[i] != db[i]]
    for k in set(a.data) | set(b.data):
        if int(hashlib.md5(k.encode()).hexdigest(), 16) % buckets in differ:
            for c, v in list(a.get(k)):
                b.put(k, c, v)
            for c, v in list(b.get(k)):
                a.put(k, c, v)
    return differ

r0, r1, r2 = Replica(0), Replica(1), Replica(2)
print("1. two clients write the same cart concurrently through different replicas")
r0.put("cart:7", (1, 0, 0), ["book"])
r1.put("cart:7", (0, 1, 0), ["pen"])
print("  r0 holds:", r0.get("cart:7"))
print("  r1 holds:", r1.get("cart:7"))

print("2. anti-entropy exchange")
differ = anti_entropy(r0, r1)
print("  buckets that differed:", differ)
print("  r0 holds:", r0.get("cart:7"))
print("  r1 holds:", r1.get("cart:7"))

print("3. the application merges the siblings and writes the result with a dominating clock")
sibs = r0.get("cart:7")
merged_clock = tuple(max(c[i] for c, _ in sibs) for i in range(3))
merged_clock = (merged_clock[0] + 1, merged_clock[1], merged_clock[2])
merged_value = sorted({x for _, v in sibs for x in v})
r0.put("cart:7", merged_clock, merged_value)
print("  r0 holds:", r0.get("cart:7"))
anti_entropy(r0, r1)
print("  r1 after exchange:", r1.get("cart:7"))
print("  digests equal:", digest(r0) == digest(r1))
```

```text
1. two clients write the same cart concurrently through different replicas
  r0 holds: [((1, 0, 0), ['book'])]
  r1 holds: [((0, 1, 0), ['pen'])]
2. anti-entropy exchange
  buckets that differed: [3]
  r0 holds: [((0, 1, 0), ['pen']), ((1, 0, 0), ['book'])]
  r1 holds: [((0, 1, 0), ['pen']), ((1, 0, 0), ['book'])]
3. the application merges the siblings and writes the result with a dominating clock
  r0 holds: [((2, 1, 0), ['book', 'pen'])]
  r1 after exchange: [((2, 1, 0), ['book', 'pen'])]
  digests equal: True
```

### Walkthrough

- Block 1: two clients wrote the cart through different replicas without seeing each other. Each replica knows only its own version: `(1,0,0)` with a book and `(0,1,0)` with a pen. Without a leader nobody chose a winner and the system stayed available for writes.
- Block 2: the reconciliation found that one bucket of hashes differs (`[3]`) and exchanged keys only from it. After the exchange both replicas hold two incomparable versions. A read returns both and the client sees that there is a conflict. Comparing all the content would be expensive; a hash tree saves transfer when there are few divergences.
- Block 3: the application merges the versions (the union of items `[book, pen]`) and writes the result with the clock `(2,1,0)` which is larger than both and therefore displaces them. After the exchange the second replica also has one version and the hashes are equal. The merge is the application's responsibility (or a CRDT, [module 11](../11-crdt/basics.en.md)): the store only keeps the conflict and does not resolve it.
- The last price of leaderlessness: weak guarantees. A sloppy quorum (the section below) does not guarantee that a read sees the last write even with `W + R > N` and a deleted value can return if the "tombstone" was cleaned before reconciliation reached a lagging copy.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| leaderless (Dynamo, Cassandra, Riak) | always available writes, many regions | strong consistency, transactions |
| with a leader | a simple model, transactions | long downtime when the leader fails |
| merge in the application | your own rules, siblings | hard: easy to make a mistake |
| a CRDT | automatic merge | operations with invariants |
| "last write wins" | loss is acceptable | carts, documents |

Comparison: the model is close to a distributed version control system: branches diverge without locks and the merge is done by a person or a rule. The historical example is the Amazon cart from the Dynamo paper; modern descendants: Cassandra (with a choice of consistency level), DynamoDB, Riak.

## Try it yourself

1. Write the versions `(1,0,0)` then `(2,0,0)` to one replica. How many versions remain?
2. Then write the stale version `(0,0,0)`. What happens?
3. Do the `digest` of an empty replica and of a replica with one key match?

<details>
<summary>Answers</summary>

1. One: `(2,0,0)` covers `(1,0,0)` and the old version is displaced.
2. Nothing: the write is ignored because the stored version is newer. Old updates arriving late do not roll data back.
3. No (`False`): the hash of the bucket with a key differs and reconciliation will transfer this key.

</details>

## Summary

- Without a leader a write is always accepted but concurrent versions coexist (siblings).
- Vector clocks tell "newer" from "concurrent"; the merge is done by the application or a CRDT.
- Background reconciliation by hash trees finds divergence without a full comparison.
- The price is weak guarantees: a read need not see the latest write.

**Next:** if weak guarantees do not suit and both scale and transactions are needed, systems like Spanner are used which combine consensus and precise clocks. This is the topic of the module [Spanner and NewSQL](../14-spanner-and-newsql/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
