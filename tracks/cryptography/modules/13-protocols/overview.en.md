---
title: "Applied protocols"
lang: en
track: cryptography
kind: module
doc: overview
slug: 13-protocols
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Applied protocols

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Primitives are assembled into protocols with stronger properties: messaging that even the server cannot read; a secret split among several people; proof of knowledge without revealing the knowledge. Here are the ideas of these constructions on small teaching examples.

## Key ideas

- End-to-end encryption: only the participants hold the keys.
- A ratchet changes keys with every message.
- Secret sharing: recovery only together.
- A commitment fixes a choice without revealing it.
- A zero-knowledge proof convinces without telling the secret.
- Ready protocols and libraries are safer than home-made ones.

## Minimal example

```python
import os

def split(secret, parts):
    shares = [os.urandom(len(secret)) for _ in range(parts - 1)]
    last = secret
    for share in shares:
        last = bytes(a ^ b for a, b in zip(last, share))
    return shares + [last]

def join(shares):
    result = bytes(len(shares[0]))
    for share in shares:
        result = bytes(a ^ b for a, b in zip(result, share))
    return result

shares = split(b"launch-code", 3)
print(join(shares), join(shares[:2]) == b"launch-code")
```

```text
b'launch-code' False
```

## When to use and when not

- ✅ A messenger or document exchange where the server must not read the content.
- ✅ Splitting a recovery key among several custodians.
- ❌ A home-made messaging protocol instead of a proven one.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | end-to-end encryption, ratchet, simple secret sharing |
| [2. Advanced](advanced.en.md) | Double Ratchet, X3DH, MLS, Shamir's scheme, commitments |
| [3. Expert](expert.en.md) | Schnorr proof, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn cryptography 13-protocols level 5` |
| 6. Tests | not generated yet — `/learn cryptography 13-protocols level 6` |

## Related materials

- Prerequisites: [07 · Key exchange](../07-key-exchange/overview.en.md), [10 · Key management](../10-key-management/overview.en.md)
- Next: [the track roadmap](../../overview.en.md)
- Distributed systems: [architecture and system design](../../../system-design/overview.en.md)
