---
title: "Applied protocols: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Applied protocols: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [key exchange](../07-key-exchange/basics.en.md) · **Time:** ~1 h

## Why it matters

[TLS](../09-tls/overview.en.md) protects the way to the server, but the server sees everything. Sometimes neither the server nor a single person can be trusted.

## End-to-end encryption

```mermaid
flowchart LR
    A["Alice: encrypts"] --> S["Server: forwards ciphertext"] --> B["Bob: decrypts"]
```

Keys are created on the devices. The weak spot is the authenticity of public keys: the same server hands them out, so participants need a way to compare fingerprints.

## The symmetric ratchet

From a chain key you get a message key and the next chain key. It cannot be computed backwards, so stealing the current state does not reveal past messages.

```python
import hmac

def step(chain_key):
    message_key = hmac.digest(chain_key, b"\x01", "sha256")
    next_chain = hmac.digest(chain_key, b"\x02", "sha256")
    return next_chain, message_key

alice = bob = bytes(32)                    # agreed during the key exchange
for number in range(3):
    alice, key_a = step(alice)             # the old chain key is overwritten
    bob, key_b = step(bob)
    print(number, key_a == key_b, key_a.hex()[:8])
```

```text
0 True 3d7afb66
1 True e43cd1fa
2 True 7718295d
```

## Secret sharing: all of all

The simplest variant: random shares and their XOR. All shares are needed; with fewer nothing is known.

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

## Beginner mistakes

- ❌ Calling it end-to-end when the server holds the keys → ✅ that is encryption in transit and at rest.
- ❌ Cutting a key into pieces and handing them out → ✅ a piece reveals part of the secret; real shares are needed.
- ❌ Keeping all shares in one place → ✅ the point is lost.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Hash functions and MAC](../02-hashes-and-mac/overview.en.md)

## Sources

- [Signal: The Double Ratchet Algorithm](https://signal.org/docs/specifications/doubleratchet/)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
