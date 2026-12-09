---
title: "Hash functions and MAC: advanced"
lang: en
track: cryptography
kind: module
doc: advanced
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Hash functions and MAC: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The birthday paradox

Finding a collision is far easier than finding a preimage. For a hash truncated to 24 bits, thousands of attempts are enough, not millions:

```python
import hashlib

seen = {}
i = 0
while True:
    short = hashlib.sha256(str(i).encode()).digest()[:3]     # 24 bits
    if short in seen:
        break
    seen[short] = i
    i += 1
print(500 < i < 20_000, seen[short] != i)
```

```text
True True
```

So an `n`-bit hash gives only `n/2` bits of collision resistance, and fingerprints should not be truncated without calculation.

## Verifying a webhook

The request body is signed together with a timestamp: an old request cannot be replayed later.

```python
import hmac

SECRET = b"demo-secret"

def sign(body, timestamp):
    return hmac.new(SECRET, f"{timestamp}.".encode() + body, "sha256").hexdigest()

def verify(body, timestamp, signature, now, tolerance=300):
    if abs(now - timestamp) > tolerance:
        return False
    return hmac.compare_digest(sign(body, timestamp), signature)

signature = sign(b'{"paid":true}', 1000)
print(verify(b'{"paid":true}', 1000, signature, now=1100))
print(verify(b'{"paid":false}', 1000, signature, now=1100))
print(verify(b'{"paid":true}', 1000, signature, now=2000))
```

```text
True
False
False
```

The time window limits replay, but inside the window you must also remember the identifiers of processed events.

## Unambiguous encoding

Signing concatenated fields is dangerous:

```python
import hmac
import json

key = b"k" * 32
print(hmac.digest(key, b"ab" + b"c", "sha256") == hmac.digest(key, b"a" + b"bc", "sha256"))

first = json.dumps(["ab", "c"]).encode()
second = json.dumps(["a", "bc"]).encode()
print(hmac.digest(key, first, "sha256") == hmac.digest(key, second, "sha256"))
```

```text
True
False
```

## Merkle tree

Blocks are hashed, then pairs of fingerprints, until a root remains. Checking one block needs only `log n` neighbouring fingerprints. Git-like stores, certificate transparency logs and blockchains work this way.

```python
import hashlib

def h(data):
    return hashlib.sha256(data).digest()

def merkle_root(blocks):
    level = [h(b"\x00" + b) for b in blocks]                 # leaf prefix
    while len(level) > 1:
        if len(level) % 2:
            level.append(level[-1])
        level = [h(b"\x01" + level[i] + level[i + 1]) for i in range(0, len(level), 2)]
    return level[0]

print(merkle_root([b"a", b"b", b"c"]) != merkle_root([b"a", b"b", b"d"]))
```

```text
True
```

Different prefixes for leaves and nodes prevent passing a node off as a block. Duplicating the last fingerprint is a simplification here: real schemes need extra protection for it.

## Best practices

- Different purposes get different keys.
- An HMAC key is at least as long as the hash output and comes from `secrets`.
- Verify the signature over the bytes you received, not over a re-serialized object.

## Common mistakes

- ❌ A file fingerprint from the same site as the file → ✅ it must come over a trusted path or be signed.
- ❌ A signature without expiry → ✅ include time and an identifier.
- ❌ Using Python's `hash()` → ✅ it is not a cryptographic hash.

## Comparison with other tracks

In .NET these are `SHA256.HashData`, `HMACSHA256.HashData` and `CryptographicOperations.FixedTimeEquals`.

## Related materials

- Next: [expert theory](expert.en.md)
- [Idempotency and reliability](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [Python: hmac](https://docs.python.org/3/library/hmac.html)
- [RFC 2104: HMAC](https://www.rfc-editor.org/rfc/rfc2104)
- [RFC 6962: Certificate Transparency](https://www.rfc-editor.org/rfc/rfc6962)
- [.NET: CryptographicOperations.FixedTimeEquals](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals)
