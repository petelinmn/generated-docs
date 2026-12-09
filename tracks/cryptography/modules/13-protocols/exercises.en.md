---
title: "Exercises: applied protocols"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: applied protocols

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Messages with a ratchet

**Task:** encrypt every message with its own key from a chain.

**Expected result:**

```text
b'hi'
b'bye'
```

<details><summary>Hint</summary>

Both sides make the same number of steps.

</details>

<details><summary>Solution</summary>

```python
import hmac
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

class Chain:
    def __init__(self, root):
        self.key, self.number = root, 0

    def next(self):
        message_key = hmac.digest(self.key, b"\x01", "sha256")
        self.key = hmac.digest(self.key, b"\x02", "sha256")
        nonce = self.number.to_bytes(12, "big")
        self.number += 1
        return AESGCM(message_key), nonce

sender, receiver = Chain(bytes(32)), Chain(bytes(32))
for text in (b"hi", b"bye"):
    aead, nonce = sender.next()
    box = aead.encrypt(nonce, text, None)
    aead, nonce = receiver.next()
    print(aead.decrypt(nonce, box, None))
```

```text
b'hi'
b'bye'
```

A real protocol sends the message number and keeps the keys of skipped ones to survive reordering.

</details>

## 2. 🟡 Checking shares

**Task:** add a tag to a share that detects tampering.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

An HMAC of the number and value.

</details>

<details><summary>Solution</summary>

```python
import hashlib
import hmac

def tag(key, share):
    x, y = share
    return hmac.digest(key, f"{x}:{y}".encode(), "sha256")

def verify(key, share, expected):
    return hmac.compare_digest(tag(key, share), expected)

dealer_key = hashlib.sha256(b"dealer").digest()
share = (2, 110)
issued = tag(dealer_key, share)
print(verify(dealer_key, share, issued), verify(dealer_key, (2, 111), issued))
```

```text
True False
```

This requires trusting whoever deals the shares and keeps the key. Verifiable secret sharing does without it.

</details>

## 3. 🔴 A Schnorr signature

**Task:** turn the proof into a message signature.

**Expected result:**

```text
True
```

<details><summary>Hint</summary>

Include the message in the challenge hash.

</details>

<details><summary>Solution</summary>

```python
import hashlib
import secrets

p, q, g = 2039, 1019, 4

def challenge(y, t, message):
    return int.from_bytes(hashlib.sha256(f"{y},{t},".encode() + message).digest(), "big") % q

def sign(x, message):
    k = secrets.randbelow(q - 1) + 1
    t = pow(g, k, p)
    return t, (k + challenge(pow(g, x, p), t, message) * x) % q

def verify(y, message, signature):
    t, s = signature
    return pow(g, s, p) == t * pow(y, challenge(y, t, message), p) % p

x = 321
print(verify(pow(g, x, p), b"pay 10", sign(x, b"pay 10")))
```

```text
True
```

This is the idea behind Schnorr signatures and EdDSA. The group here is a teaching one and protects nothing.

</details>
