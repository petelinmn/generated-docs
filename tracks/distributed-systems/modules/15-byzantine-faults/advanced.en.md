---
title: "Byzantine faults: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Byzantine faults: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## PBFT

**Practical Byzantine Fault Tolerance** (Castro and Liskov) works with a leader (primary) and `3f+1` replicas:

| Phase | What happens | Why |
|---|---|---|
| pre-prepare | the leader assigns the request a number and broadcasts it | ordering |
| prepare | replicas confirm to each other that they saw it | at most one value per number |
| commit | replicas confirm they collected a prepare quorum | the decision survives a leader change |

```python
def pbft(n, f, proposals):
    """proposals: what the (possibly lying) primary sends to each replica. f replicas vote for everything."""
    q = 2 * f + 1
    honest = list(proposals)
    decided = {}
    prepared = {}
    for r in honest:
        v = proposals[r]
        votes = sum(proposals[o] == v for o in honest) + f      # honest PREPAREs for v + faulty ones
        prepared[r] = v if votes >= q else None
    for r in honest:
        v = prepared[r]
        commits = sum(prepared[o] == v for o in honest) + f
        decided[r] = v if v is not None and commits >= q else None
    return decided

print("honest primary: ", pbft(4, 1, {1: "x", 2: "x", 3: "x"}))
print("lying primary:  ", pbft(4, 1, {1: "x", 2: "x", 3: "y"}))
print("split in half:  ", pbft(4, 1, {1: "x", 2: "y", 3: "z"}))
```

```text
honest primary:  {1: 'x', 2: 'x', 3: 'x'}
lying primary:   {1: 'x', 2: 'x', 3: None}
split in half:   {1: None, 2: None, 3: None}
```

An honest leader: everyone decides `x`. A lying leader: those who got the majority decide `x`, the third replica decides nothing (it catches up later). If the leader splits everyone, nobody decides: safety holds, and a **view change** will pick a new leader. The model is simplified: no view change, sequence numbers or delays.

Now shrink the quorum to `f+1`:

```python
def pbft_small_quorum(proposals, q, f=1):
    out = {}
    for r, v in proposals.items():
        votes = sum(p == v for p in proposals.values()) + f
        out[r] = v if votes >= q else None
    return out

print("quorum f+1:", pbft_small_quorum({1: "x", 2: "x", 3: "y"}, q=2))
```

```text
quorum f+1: {1: 'x', 2: 'x', 3: 'y'}
```

Honest replicas accepted different values.

## What signatures and MACs give

```python
import hmac, hashlib

KEYS = {"A": b"key-a", "B": b"key-b"}        # real BFT uses public-key signatures or per-pair MACs

def sign(node, msg):
    return hmac.new(KEYS[node], msg.encode(), hashlib.sha256).hexdigest()[:16]

def verify(node, msg, tag):
    return hmac.compare_digest(sign(node, msg), tag)

tag = sign("A", "view=1 seq=7 value=x")
print("original:", verify("A", "view=1 seq=7 value=x", tag))
print("altered: ", verify("A", "view=1 seq=7 value=y", tag))
print("replayed in another view:", verify("A", "view=2 seq=7 value=x", tag))
```

```text
original: True
altered:  False
replayed in another view: False
```

A message altered or replayed in another view fails verification because the view number is part of the signed data. But a traitor can still sign two different messages — a provable lie, noticed by comparing messages. More on [MACs](../../../cryptography/modules/02-hashes-and-mac/basics.en.md) and [signatures](../../../cryptography/modules/06-digital-signatures/basics.en.md).

## The price

The prepare and commit phases are all-to-all, `O(n²)` messages, so classic PBFT is meant for tens of nodes. **HotStuff** makes communication linear by collecting votes at the leader. ⚠️ From the paper.

## Blockchains: an overview

In an open network nobody registers participants, and one adversary can create thousands of identities (a **Sybil attack**). A vote is therefore tied to a resource: **proof of work** (computation) or **proof of stake** (a deposit).

```python
def block_hash(prev, data, nonce):
    return hashlib.sha256(f"{prev}|{data}|{nonce}".encode()).hexdigest()

def mine(prev, data, zeros=4):
    nonce = 0
    while not block_hash(prev, data, nonce).startswith("0" * zeros):
        nonce += 1
    return nonce, block_hash(prev, data, nonce)

def build(items):
    chain, prev = [], "genesis"
    for d in items:
        nonce, hsh = mine(prev, d)
        chain.append((prev, d, nonce, hsh)); prev = hsh
    return chain

def valid(chain):
    prev = "genesis"
    for p, d, nonce, hsh in chain:
        if p != prev or block_hash(p, d, nonce) != hsh or not hsh.startswith("0000"):
            return False
        prev = hsh
    return True

chain = build(["a->b 5", "b->c 2", "c->a 1"])
print("valid:", valid(chain))
p, d, nonce, hsh = chain[0]
chain[0] = (p, "a->b 500", nonce, hsh)
print("after editing block 0:", valid(chain))
```

```text
valid: True
after editing block 0: False
```

A hash chain makes changing the past visible: to hide an edit one must redo the work of that and all later blocks. Finality under proof of work is **probabilistic** — the deeper a block, the safer; in quorum-based BFT protocols it is deterministic. ⚠️ From literature.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Lamport, Shostak, Pease. The Byzantine Generals Problem, ACM TOPLAS 1982
- Castro, Liskov. Practical Byzantine Fault Tolerance, OSDI 1999
- Yin et al. HotStuff: BFT Consensus with Linearity and Responsiveness, PODC 2019
- Nakamoto. Bitcoin: A Peer-to-Peer Electronic Cash System, 2008
