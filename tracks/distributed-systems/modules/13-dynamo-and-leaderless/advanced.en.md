---
title: "Leaderless systems: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Leaderless systems: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Anti-entropy and Merkle trees

Read repair will not fix keys nobody reads. A background process compares replicas; to avoid sending all the data they compare **Merkle trees**: a leaf is the hash of a record, a node is the hash of its children. If the roots match, the replicas match; otherwise descend only into the differing branches.

```python
def digest(*parts):
    return hashlib.sha256("|".join(parts).encode()).hexdigest()[:12]

def tree(data, keys):
    level = [digest(k, str(data.get(k))) for k in keys]
    levels = [level]
    while len(level) > 1:
        level = [digest(*level[i:i + 2]) for i in range(0, len(level), 2)]
        levels.append(level)
    return levels

def diff(a, b):
    compared, suspects = 0, [0]
    for depth in range(len(a) - 1, -1, -1):
        compared += len(suspects)
        bad = [i for i in suspects if a[depth][i] != b[depth][i]]
        if depth == 0:
            return bad, compared
        suspects = [c for i in bad for c in (2 * i, 2 * i + 1) if c < len(a[depth - 1])]

keys = [f"k{i:04d}" for i in range(1024)]
left = {k: 1 for k in keys}
right = dict(left, k0700=2)
bad, compared = diff(tree(left, keys), tree(right, keys))
print("differing keys:", [keys[i] for i in bad], "| hashes compared:", compared, "of", len(keys), "keys")
```

```text
differing keys: ['k0700'] | hashes compared: 21 of 1024 keys
```

One difference among 1024 keys was found with 21 comparisons: two hashes per level plus one at the root.

## Deletion and tombstones

```python
def anti_entropy(x, y):
    for k in x.keys() | y.keys():
        best = max(x.get(k, (0, None)), y.get(k, (0, None)), key=lambda v: v[0])
        if best[0]:
            x[k] = y[k] = best

a, b = {"k": (1, "v")}, {"k": (1, "v")}
del a["k"]                                   # naive delete while b is offline
anti_entropy(a, b)
print("naive delete, after sync:", a)

a, b = {"k": (1, "v")}, {"k": (1, "v")}
a["k"] = (2, None)                           # tombstone: a newer version that means "deleted"
anti_entropy(a, b)
print("tombstone, after sync:  ", a)

c = {"k": (1, "v")}                          # a replica that was away too long
a.pop("k"); b.pop("k")                       # the tombstone was garbage-collected
anti_entropy(a, c)
print("old replica returns:    ", a)
```

```text
naive delete, after sync: {'k': (1, 'v')}
tombstone, after sync:   {'k': (2, None)}
old replica returns:     {'k': (1, 'v')}
```

Three scenarios. A naive deletion lost: synchronization brought the value back. A tombstone — a newer version meaning "deleted" — won. But after garbage collection a replica that had been away longer than the tombstone retention **resurrected** the record. So such a replica is rebuilt rather than returned to service (in Cassandra the period is `gc_grace_seconds` ⚠️).

## Concurrent writes

A numeric version in the model simplifies things. Concurrent writes are resolved by [LWW on a timestamp](../11-crdt/basics.en.md) (loses data), [vector clocks](../02-time-and-ordering/basics.en.md) returning all concurrent versions (siblings), or [CRDTs](../11-crdt/overview.en.md).

## Tuning N, W, R

| N=3 | Property |
|---|---|
| W=3, R=1 | fast reads; a write does not survive a replica failure |
| W=2, R=2 | quorum overlap, survives one failure |
| W=1, R=1 | minimal latency, stale reads are normal |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
