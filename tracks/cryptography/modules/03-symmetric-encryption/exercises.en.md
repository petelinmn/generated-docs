---
title: "Exercises: symmetric encryption"
lang: en
track: cryptography
kind: module
doc: exercises
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Exercises: symmetric encryption

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Seal and open

**Task:** write `seal(key, data)` returning `nonce + ciphertext`, and `unseal(key, blob)`.

**Expected result:**

```text
b'hello'
```

<details><summary>Hint</summary>

The nonce takes the first 12 bytes.

</details>

<details><summary>Solution</summary>

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def seal(key, data):
    nonce = os.urandom(12)
    return nonce + AESGCM(key).encrypt(nonce, data, None)

def unseal(key, blob):
    return AESGCM(key).decrypt(blob[:12], blob[12:], None)

key = AESGCM.generate_key(256)
print(unseal(key, seal(key, b"hello")))
```

```text
b'hello'
```

The calling code does not control the nonce, so it cannot reuse it by mistake.

</details>

## 2. 🟡 Envelope encryption

**Task:** encrypt data with a random data key, and that key with a master key. Change the master key without re-encrypting the data.

**Expected result:**

```text
b'big payload' True
```

<details><summary>Hint</summary>

When the master key changes, only the data key is re-encrypted.

</details>

<details><summary>Solution</summary>

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def seal(key, data):
    nonce = os.urandom(12)
    return nonce + AESGCM(key).encrypt(nonce, data, None)

def unseal(key, blob):
    return AESGCM(key).decrypt(blob[:12], blob[12:], None)

master = AESGCM.generate_key(256)
data_key = AESGCM.generate_key(256)
record = {"key": seal(master, data_key), "body": seal(data_key, b"big payload")}

new_master = AESGCM.generate_key(256)
body_before = record["body"]
record["key"] = seal(new_master, unseal(master, record["key"]))

print(unseal(unseal(new_master, record["key"]), record["body"]), record["body"] == body_before)
```

```text
b'big payload' True
```

Rotation touches only the small encrypted key.

</details>

## 3. 🔴 Chunks without reordering

**Task:** encrypt a list of chunks so that reordering and cutting off the last one are detected.

**Expected result:**

```text
ok
reordered: InvalidTag
truncated: InvalidTag
```

<details><summary>Hint</summary>

Put the chunk number and a last-chunk flag into AAD.

</details>

<details><summary>Solution</summary>

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(256))           # one key per file

def aad(i, last):
    return i.to_bytes(8, "big") + bytes([last])

def nonce(i):
    return i.to_bytes(12, "big")                 # safe: the key is used for one file

def seal(chunks):
    return [box.encrypt(nonce(i), c, aad(i, i == len(chunks) - 1)) for i, c in enumerate(chunks)]

def unseal(parts):
    return [box.decrypt(nonce(i), p, aad(i, i == len(parts) - 1)) for i, p in enumerate(parts)]

parts = seal([b"one", b"two", b"three"])
print("ok" if unseal(parts) == [b"one", b"two", b"three"] else "bad")
for name, damaged in (("reordered", [parts[1], parts[0], parts[2]]), ("truncated", parts[:2])):
    try:
        unseal(damaged)
    except InvalidTag:
        print(f"{name}: InvalidTag")
```

```text
ok
reordered: InvalidTag
truncated: InvalidTag
```

A counter as a nonce is acceptable only because a new key is created for every file.

</details>
