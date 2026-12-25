---
title: "Hash functions and MAC: basics"
lang: en
track: cryptography
kind: module
doc: basics
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Hash functions and MAC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cryptography basics](../01-crypto-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 01](../01-crypto-basics/basics.en.md) separated encoding, hashing and encryption and showed that protection comes in different kinds. Here two integrity tools are studied: a hash function and a message authentication code. By the end of the module the reader can:

- explain the properties of a hash function: preimage, second preimage and collision resistance;
- compute SHA-256 for data and streams;
- understand why a plain hash does not protect from substitution and use HMAC;
- compare signatures safely.

## The model: a fingerprint and a seal with a secret stamp

A **hash function** turns data of any length into a short fingerprint of fixed size: SHA-256 — 256 bits. The analogy is a fingerprint: it is uniquely tied to a person but the person cannot be restored from it. A good hash function has three properties: the data cannot be found from the fingerprint (**preimage resistance**), other data with the same fingerprint cannot be picked (**second preimage resistance**) and no pair of different data with one fingerprint can be found (**collision resistance**). There is also the **avalanche effect**: changing one bit changes about half of the fingerprint bits. But a hash vouches for no one: whoever changes the data will recompute the hash. So a secret key is added: **HMAC** (hash-based message authentication code) computes a fingerprint over the pair “key + message” and the tag cannot be forged without the key. The analogy is a seal with a stamp only the server owns.

```mermaid
flowchart LR
  M["message"] --> H["SHA-256"] --> D["fingerprint<br/>(anyone can recompute)"]
  M --> HM["HMAC-SHA256<br/>+ secret key"] --> T["tag<br/>(only the key owner)"]
```

## Preparation for the scenario

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries (only `hashlib`, `hmac`, `json` are used). The key is written in code for repeatability: in real systems it is stored outside the code.

## Why it matters

You need to know whether a file, message or record changed — without comparing the whole content.

## Properties

| Property | What cannot be found |
|---|---|
| preimage resistance | data from its fingerprint |
| second preimage resistance | other data with the same fingerprint as given data |
| collision resistance | any pair of different data with one fingerprint |

## SHA-256

```python
import hashlib

a = hashlib.sha256(b"hello").digest()
b = hashlib.sha256(b"hellp").digest()
print(a.hex()[:16], len(a) * 8)
print(b.hex()[:16])
print(sum((x ^ y).bit_count() for x, y in zip(a, b)))
```

```text
2cf24dba5fb0a30e 256
fdd7585e08c4e2af
131
```

One changed character, and about half of the 256 bits differ.

Large data is fed in parts:

```python
import hashlib
import io

h = hashlib.sha256()
for chunk in (b"hello ", b"world"):
    h.update(chunk)
print(h.hexdigest() == hashlib.sha256(b"hello world").hexdigest())

stream = io.BytesIO(b"hello world")            # a file opened in "rb" works the same way
print(hashlib.file_digest(stream, "sha256").hexdigest() == h.hexdigest())
```

```text
True
True
```

## HMAC

If the attacker can replace both the data and the fingerprint, a hash does not help. HMAC depends on a secret key:

```python
import hmac
import secrets

key = secrets.token_bytes(32)

def sign(message):
    return hmac.digest(key, message, "sha256")

def verify(message, tag):
    return hmac.compare_digest(sign(message), tag)

tag = sign(b"user=ann")
print(verify(b"user=ann", tag), verify(b"user=admin", tag))
```

```text
True False
```

A MAC does not hide the message: it only protects it from tampering.

## Beginner mistakes

- ❌ "Hashed means encrypted" → ✅ a hash cannot be decrypted, and a MAC does not hide.
- ❌ Using MD5 or SHA-1 → ✅ SHA-256 or SHA-3.
- ❌ Comparing tags with `==` → ✅ `hmac.compare_digest`.

## Preparation for the scenario

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries (only `hashlib`, `hmac`, `json` are used). The key is written in code for repeatability: in real systems it is stored outside the code.

## A scenario: signing a request and why a plain hash does not protect

A server gives the client a package `{body, digest}` and accepts it back. If `digest` is a plain SHA-256 of the body, an attacker substitutes the body and recomputes the hash: the check passes. If the signature is an HMAC-SHA256 with the server's secret key, it cannot be recomputed without the key. Then it is shown that a signature must be bound to the context (method, path), and how fast a collision of a truncated hash is found is measured.

`app.py`:

```python
import hashlib
import hmac
import json

SECRET = b"server-side-secret-key-32-bytes!!"

# 1. A bare hash does not authenticate: whoever changes the message simply recomputes it
def bare_package(body):
    return {"body": body, "digest": hashlib.sha256(body).hexdigest()}

package = bare_package(b'{"user":"ann","role":"user"}')
forged_body = b'{"user":"ann","role":"admin"}'
forged = {"body": forged_body, "digest": hashlib.sha256(forged_body).hexdigest()}
check = lambda p: hashlib.sha256(p["body"]).hexdigest() == p["digest"]
print("bare hash accepts the forgery:", check(forged))

# 2. HMAC needs the key: the attacker cannot produce a valid tag
def sign(body):
    return hmac.new(SECRET, body, "sha256").hexdigest()

def verify(body, tag):
    return hmac.compare_digest(sign(body), tag)

tag = sign(package["body"])
print("original verifies:", verify(package["body"], tag))
print("forged body, old tag:", verify(forged_body, tag))
print("forged body, recomputed bare hash as tag:", verify(forged_body, forged["digest"]))

# 3. A tag covers exactly what it was computed over: bind the context to prevent reuse
def sign_request(method, path, body):
    message = json.dumps([method, path, body], separators=(",", ":")).encode()
    return hmac.new(SECRET, message, "sha256").hexdigest()

t = sign_request("POST", "/transfer", "100")
print("same tag for another path:", t == sign_request("POST", "/refund", "100"))

# 4. A truncated hash collides quickly (birthday bound): why length matters
def find_collision(bits):
    seen = {}
    i = 0
    while True:
        h = int.from_bytes(hashlib.sha256(str(i).encode()).digest(), "big") >> (256 - bits)
        if h in seen:
            return seen[h], i, i + 1
        seen[h] = i
        i += 1

for bits in (16, 24, 32):
    a, b, tries = find_collision(bits)
    print(f"{bits}-bit hash: collision after {tries} tries (2^{bits // 2} = {2 ** (bits // 2)})")

# 5. Avalanche: one changed character flips about half of the 256 bits
x, y = hashlib.sha256(b"hello").digest(), hashlib.sha256(b"hellp").digest()
print("bits changed:", sum((p ^ q).bit_count() for p, q in zip(x, y)), "of 256")
```

```text
bare hash accepts the forgery: True
original verifies: True
forged body, old tag: False
forged body, recomputed bare hash as tag: False
same tag for another path: False
16-bit hash: collision after 252 tries (2^8 = 256)
24-bit hash: collision after 8865 tries (2^12 = 4096)
32-bit hash: collision after 95304 tries (2^16 = 65536)
bits changed: 131 of 256
```

### Walkthrough

- A body substitution with a recomputed plain hash is accepted (`True`): a hash protects only against accidental corruption because anyone can compute it again. Integrity against an active adversary needs a key.
- HMAC: the signature of the original passes, and with a substituted body and the old signature the check fails. A signature recomputed with a plain hash is also rejected: without the key a correct tag cannot be obtained. The comparison is done by `hmac.compare_digest` — in constant time so that the tag cannot be guessed byte by byte from the response time.
- A signature computed only over the body (`100`) would fit any path. When the method and path are included in the message, the tag for `/transfer` does not fit `/refund`: `same tag for another path: False`. The message format must be unambiguous (JSON here), otherwise different sets of fields glue into one string.
- Truncated hashes break by the birthday paradox: 16 bits — a collision in 252 tries (about `2⁸`), 24 bits — in 8865 (of order `2¹²`), 32 bits — in 95304 (of order `2¹⁶`). For full SHA-256 about `2¹²⁸` tries are needed, so collisions are practically unreachable; a fingerprint must not be cut to 32 bits.
- Changing one letter (`hello` → `hellp`) flipped 131 of 256 bits (the avalanche effect): close inputs give unrelated hashes.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| checking that a downloaded file is not damaged | SHA-256 and a published fingerprint | MD5, SHA-1: collisions found |
| signing a token, a cookie, a webhook between services with a shared secret | HMAC-SHA256 | a plain hash: forgeable |
| a signature verified publicly (without a shared secret) | a digital signature ([module 06](../06-digital-signatures/overview.en.md)) | HMAC: both sides have the key |
| storing passwords | slow salted functions ([module 04](../04-password-storage/overview.en.md)) | SHA-256: too fast |
| content address, deduplication | SHA-256 as an identifier | a truncated hash: collisions |
| comparing tags | `hmac.compare_digest` | `==`: timing leak |

Comparison with analogues: Hash functions are used in data structures ([hash tables](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) use fast non-cryptographic hashes, not SHA-256), in version control ([Git](../../../git/overview.en.md) addresses objects by hash), in blockchains and in certificate signatures. HMAC underlies webhook signatures, JWT tokens with the HS256 algorithm ([identity](../../../identity/overview.en.md)) and key derivation. Unlike a digital signature, HMAC has one shared secret: the verifier can also forge the signature, so HMAC gives no non-repudiation. The effect of collisions is estimated by the birthday paradox from [combinatorics](../../../theory-of-computation/modules/03-combinatorics-and-probability/overview.en.md).

## Try it yourself

1. Replace `hmac.compare_digest` with `==` in `verify`. Do the results of the experiments change and what is the problem then?
2. Run `find_collision(40)`. About how many tries are expected?
3. Remove the path from `sign_request` (keep the method and the body). What happens to the rejected `/refund` signature?

<details>
<summary>Answers</summary>

1. The results of the experiments do not change: both operators return the same `True` and `False`. The difference is in security: `==` can stop at the first mismatching byte, and by the response time an attacker guesses the tag piece by piece. `compare_digest` compares in constant time.
2. About `2²⁰`, that is around a million tries (following the trend 252, 8865, 95304 at 16, 24, 32 bits). A collision is found in the square root of the space size, not in its size.
3. The `/refund` signature becomes equal to the `/transfer` one: `same tag for another path: True`. A request to one address can be replayed at another — a signature must cover everything that affects the meaning of the request.

</details>

## Summary

- A hash function gives a fingerprint of fixed length; properties are preimage, second preimage and collision resistance, and the avalanche effect.
- A plain hash does not vouch for data: whoever substitutes it recomputes the hash.
- HMAC adds a secret key: without it the tag cannot be forged; it protects integrity but does not hide the message.
- Tags are compared in constant time (`hmac.compare_digest`), a signature is bound to the whole context of the request.
- MD5 and SHA-1 are not used for security; a fingerprint must not be truncated to a small number of bits.

**Next:** how to hide data from outsiders — symmetric encryption — is in [module 03](../03-symmetric-encryption/basics.en.md).

## Related materials

- [Working with files in Python](../../../python/modules/11-files-and-io/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
