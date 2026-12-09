---
title: "Exercises: attacks and common mistakes"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: attacks and common mistakes

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A guessed word

**Task:** two messages are encrypted with one stream. Knowing the start of the first, recover the start of the second.

**Expected result:**

```text
b'password: '
```

<details><summary>Hint</summary>

The XOR of two ciphertexts does not depend on the key.

</details>

<details><summary>Solution</summary>

```python
def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

key = bytes(range(100, 116))
c1 = xor(b"meet me at 18:00", key)
c2 = xor(b"password: s3cr3t", key)

def crib(c1, c2, guess):
    return xor(xor(c1, c2), guess)

print(crib(c1, c2, b"meet me at"))
```

```text
b'password: '
```

By guessing words alternately in both messages, whole texts are recovered.

</details>

## 2. 🟡 No oracle

**Task:** move the "server" to AES-GCM and show that changing any byte yields one answer.

**Expected result:**

```text
{'bad request'}
```

<details><summary>Hint</summary>

Catch `InvalidTag`.

</details>

<details><summary>Solution</summary>

```python
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
import os

aead = AESGCM(AESGCM.generate_key(256))

def seal(data):
    nonce = os.urandom(12)
    return nonce + aead.encrypt(nonce, data, None)

def server(blob):
    try:
        aead.decrypt(blob[:12], blob[12:], None)
        return "ok"
    except (InvalidTag, ValueError):
        return "bad request"

blob = seal(b"PIN=4821")
answers = set()
for i in range(len(blob)):
    forged = bytearray(blob)
    forged[i] ^= 1
    answers.add(server(bytes(forged)))
print(answers)
```

```text
{'bad request'}
```

An identical answer and a refusal before parsing the plaintext remove the leak channel.

</details>

## 3. 🔴 Size gives away a character

**Task:** find the characters giving the shortest compressed response and check that the right one is among them.

**Expected result:**

```text
True
```

<details><summary>Hint</summary>

Try the alphabet.

</details>

<details><summary>Solution</summary>

```python
import zlib

SECRET = b"token=9f3k"
ALPHABET = b"0123456789abcdefghijklmnopqrstuvwxyz"

def length(reflected):
    return len(zlib.compress(SECRET + b"|" + reflected, 9))

def candidates(prefix):
    sizes = {c: length(prefix + bytes([c])) for c in ALPHABET}
    best = min(sizes.values())
    return bytes(c for c, size in sizes.items() if size == best)

print(ord("9") in candidates(b"token="))
```

```text
True
```

Rounding to bytes may leave several candidates; real attacks narrow them down with extra requests.

</details>
